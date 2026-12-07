window.PassKeeInterop = {
    getLocationHash: function () {
        return window.location.hash || '';
    },
    copyToClipboard: async function (text, clearAfterSeconds = 60) {
        if (!navigator.clipboard || !text) {
            return false;
        }
        await navigator.clipboard.writeText(text);
        if (clearAfterSeconds > 0) {
            setTimeout(async () => {
                try {
                    const currentText = await navigator.clipboard.readText();
                    if (currentText === text) {
                        await navigator.clipboard.writeText('');
                    }
                } catch {
                    // Clipboard read may be blocked if tab is inactive; safe to ignore
                }
            }, clearAfterSeconds * 1000);
        }
        return true;
    },
    downloadFileFromStream: async (fileName, contentStreamReference) => {
        const arrayBuffer = await contentStreamReference.arrayBuffer();
        const blob = new Blob([arrayBuffer]);
        const url = URL.createObjectURL(blob);
        const anchorElement = document.createElement('a');
        anchorElement.href = url;
        anchorElement.download = fileName ?? '';
        anchorElement.click();
        anchorElement.remove();
        URL.revokeObjectURL(url);
    },
    inactivityTracker: {
        _dotNetHelper: null,
        _activityHandler: null,
        _visibilityHandler: null,
        init: function (dotNetHelper) {
            this.dispose();
            this._dotNetHelper = dotNetHelper;
            this._activityHandler = () => {
                if (this._dotNetHelper) {
                    this._dotNetHelper.invokeMethodAsync('OnUserClickActivity');
                }
            };
            this._visibilityHandler = () => {
                if (this._dotNetHelper) {
                    if (document.visibilityState === 'hidden') {
                        // When user leaves tab, notify inactivity service
                        this._dotNetHelper.invokeMethodAsync('OnTabHiddenActivity');
                    } else if (document.visibilityState === 'visible') {
                        // When user returns to tab, check if session exceeded timeout
                        this._dotNetHelper.invokeMethodAsync('OnTabVisibleActivity');
                    }
                }
            };

            window.addEventListener('click', this._activityHandler, { capture: true, passive: true });
            window.addEventListener('keydown', this._activityHandler, { capture: true, passive: true });
            window.addEventListener('touchstart', this._activityHandler, { capture: true, passive: true });
            document.addEventListener('visibilitychange', this._visibilityHandler, { passive: true });
        },
        dispose: function () {
            if (this._activityHandler) {
                window.removeEventListener('click', this._activityHandler, { capture: true });
                window.removeEventListener('keydown', this._activityHandler, { capture: true });
                window.removeEventListener('touchstart', this._activityHandler, { capture: true });
                this._activityHandler = null;
            }
            if (this._visibilityHandler) {
                document.removeEventListener('visibilitychange', this._visibilityHandler);
                this._visibilityHandler = null;
            }
            this._dotNetHelper = null;
        }
    },
    viewportTracker: {
        _dotNetHelper: null,
        _mediaQuery: null,
        _changeHandler: null,
        init: function (dotNetHelper) {
            this.dispose();
            this._dotNetHelper = dotNetHelper;
            this._mediaQuery = window.matchMedia('(max-width: 768px)');
            this._changeHandler = (e) => {
                if (this._dotNetHelper) {
                    this._dotNetHelper.invokeMethodAsync('OnBrowserResize', e.matches);
                }
            };
            if (this._mediaQuery.addEventListener) {
                this._mediaQuery.addEventListener('change', this._changeHandler);
            } else if (this._mediaQuery.addListener) {
                this._mediaQuery.addListener(this._changeHandler);
            }
            return this._mediaQuery.matches;
        },
        dispose: function () {
            if (this._mediaQuery && this._changeHandler) {
                if (this._mediaQuery.removeEventListener) {
                    this._mediaQuery.removeEventListener('change', this._changeHandler);
                } else if (this._mediaQuery.removeListener) {
                    this._mediaQuery.removeListener(this._changeHandler);
                }
            }
            this._changeHandler = null;
            this._mediaQuery = null;
            this._dotNetHelper = null;
        }
    },
    initViewportListener: function (dotNetHelper) {
        return this.viewportTracker.init(dotNetHelper);
    },
    disposeViewportListener: function () {
        this.viewportTracker.dispose();
    }
};

window.popupPortal = {
    showPopover: function (element) {
        if (!element || typeof element.showPopover !== "function" || element.matches(":popover-open")) {
            return;
        }

        element.showPopover();
    },

    hidePopover: function (element) {
        if (!element || typeof element.hidePopover !== "function" || !element.matches(":popover-open")) {
            return;
        }

        element.hidePopover();
    },

    getPanelStyle: function (anchor, panelWidth, estimatedPanelHeight, offset, viewportPadding, alignment) {
        if (!anchor) {
            return "";
        }

        const rect = anchor.getBoundingClientRect();
        const width = Math.min(panelWidth, window.innerWidth - viewportPadding * 2);
        const preferredLeft = alignment === "left" ? rect.left : rect.right - width;
        const left = Math.min(
            Math.max(preferredLeft, viewportPadding),
            window.innerWidth - width - viewportPadding
        );

        const spaceBelow = window.innerHeight - rect.bottom - viewportPadding;
        const isOpenAbove = spaceBelow < estimatedPanelHeight && rect.top > spaceBelow;
        const top = isOpenAbove
            ? Math.max(rect.top - estimatedPanelHeight - offset, viewportPadding)
            : Math.min(rect.bottom + offset, window.innerHeight - viewportPadding);

        return `left:${left}px;top:${top}px;width:${width}px;max-width:calc(100vw - ${viewportPadding * 2}px);`;
    },

    getAnchoredPanelStyle: function (anchor, options) {
        if (!anchor) {
            return "";
        }

        const opts = options || {};
        const alignment = opts.alignment || "left";
        const offset = typeof opts.offset === "number" ? opts.offset : 6;
        const viewportPadding = typeof opts.viewportPadding === "number" ? opts.viewportPadding : 12;
        const estimatedHeight = typeof opts.estimatedHeight === "number" ? opts.estimatedHeight : 280;
        const maxWidth = typeof opts.maxWidth === "number" ? opts.maxWidth : 448;
        const matchTriggerWidth = opts.matchTriggerWidth !== false;
        const preferDropUp = opts.preferDropUp === true;

        const rect = anchor.getBoundingClientRect();
        const viewportMaxWidth = Math.max(160, window.innerWidth - viewportPadding * 2);
        const resolvedMaxWidth = Math.min(maxWidth, viewportMaxWidth);
        const minWidth = matchTriggerWidth ? Math.min(rect.width, viewportMaxWidth) : 0;

        const spaceBelow = window.innerHeight - rect.bottom - viewportPadding - offset;
        const spaceAbove = rect.top - viewportPadding - offset;
        const isOpenAbove = preferDropUp
            ? (spaceAbove >= estimatedHeight || spaceAbove >= spaceBelow)
            : (spaceBelow < estimatedHeight && spaceAbove > spaceBelow);
        const verticalStyle = isOpenAbove
            ? `bottom:${Math.max(window.innerHeight - rect.top + offset, viewportPadding)}px;`
            : `top:${Math.min(rect.bottom + offset, window.innerHeight - viewportPadding)}px;`;

        let horizontalStyle;
        if (alignment === "right") {
            const right = Math.max(viewportPadding, window.innerWidth - rect.right);
            horizontalStyle = `right:${right}px;`;
        } else {
            const minExpectedWidth = Math.max(minWidth, 200);
            const left = Math.max(
                viewportPadding,
                Math.min(rect.left, window.innerWidth - Math.min(minExpectedWidth, viewportMaxWidth) - viewportPadding)
            );
            horizontalStyle = `left:${left}px;`;
        }

        const minWidthStyle = minWidth > 0 ? `min-width:${minWidth}px;` : "";
        return `${horizontalStyle}${verticalStyle}${minWidthStyle}max-width:${resolvedMaxWidth}px;`;
    }
};

window.passKeeModalA11y = (function () {
    const activeModals = new WeakMap();
    const focusableSelector =
        'a[href], button:not([disabled]), input:not([disabled]):not([type="hidden"]), select:not([disabled]), textarea:not([disabled]), [tabindex]:not([tabindex="-1"])';

    const getFocusableElements = (container) => {
        if (!container) return [];
        return Array.from(container.querySelectorAll(focusableSelector)).filter((el) => {
            if (el.hasAttribute("disabled") || el.getAttribute("aria-hidden") === "true") {
                return false;
            }
            const style = window.getComputedStyle(el);
            return style.display !== "none" && style.visibility !== "hidden";
        });
    };

    const activate = (rootEl, dotNetHelper, closeOnEscape) => {
        if (!rootEl) return;
        deactivate(rootEl);

        const previousFocus = document.activeElement;
        const card = rootEl.querySelector(".app-modal-card") || rootEl;

        requestAnimationFrame(() => {
            if (!rootEl.isConnected) return;
            const autoFocusTarget = card.querySelector("[autofocus]");
            const focusables = getFocusableElements(card);
            const initialTarget = autoFocusTarget || focusables[0] || card;
            if (initialTarget && typeof initialTarget.focus === "function") {
                initialTarget.focus({ preventScroll: true });
            }
        });

        const onKeyDown = (event) => {
            const roots = document.querySelectorAll(".app-modal-root");
            if (roots.length === 0 || roots[roots.length - 1] !== rootEl) {
                return;
            }

            if (event.key === "Escape" && closeOnEscape) {
                event.preventDefault();
                if (dotNetHelper) {
                    dotNetHelper.invokeMethodAsync("HandleEscapeFromJs").catch(() => {});
                }
                return;
            }

            if (event.key === "Tab") {
                const focusables = getFocusableElements(card);
                if (focusables.length === 0) {
                    event.preventDefault();
                    card.focus({ preventScroll: true });
                    return;
                }

                const first = focusables[0];
                const last = focusables[focusables.length - 1];
                const active = document.activeElement;

                if (event.shiftKey) {
                    if (active === first || !card.contains(active)) {
                        event.preventDefault();
                        last.focus();
                    }
                } else if (active === last || !card.contains(active)) {
                    event.preventDefault();
                    first.focus();
                }
            }
        };

        document.addEventListener("keydown", onKeyDown, true);
        activeModals.set(rootEl, { previousFocus, onKeyDown });
    };

    const deactivate = (rootEl) => {
        if (!rootEl) return;
        const entry = activeModals.get(rootEl);
        if (!entry) return;

        document.removeEventListener("keydown", entry.onKeyDown, true);
        activeModals.delete(rootEl);

        if (entry.previousFocus && typeof entry.previousFocus.focus === "function" && entry.previousFocus.isConnected) {
            entry.previousFocus.focus({ preventScroll: true });
        }
    };

    return { activate, deactivate };
})();
