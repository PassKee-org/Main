(function () {
    "use strict";

    function initVaultPreview() {
        var previewRoot = document.querySelector("[data-vault-preview]");
        if (!previewRoot) return;

        var tabs = previewRoot.querySelectorAll("[data-preview-tab]");
        var panels = previewRoot.querySelectorAll("[data-preview-panel]");

        tabs.forEach(function (tab) {
            tab.addEventListener("click", function () {
                var target = tab.getAttribute("data-preview-tab");
                tabs.forEach(function (t) {
                    var active = t.getAttribute("data-preview-tab") === target;
                    t.setAttribute("aria-selected", active ? "true" : "false");
                    if (active) {
                        t.classList.add("border-indigo-200", "bg-indigo-50/70");
                        t.classList.remove("border-stone-200/90", "bg-white");
                    } else {
                        t.classList.remove("border-indigo-200", "bg-indigo-50/70");
                        t.classList.add("border-stone-200/90", "bg-white");
                    }
                });

                panels.forEach(function (panel) {
                    if (panel.getAttribute("data-preview-panel") === target) {
                        panel.classList.remove("hidden");
                    } else {
                        panel.classList.add("hidden");
                    }
                });
            });
        });
    }

    function initHelpSearch() {
        var container = document.querySelector("[data-faq-container]");
        if (!container) return;

        var searchForm = document.querySelector("[data-help-search-form]");
        var searchInput = document.querySelector("[data-help-search-input]");
        var categoryLinks = document.querySelectorAll("[data-help-category]");
        var items = container.querySelectorAll("[data-faq-item]");
        var emptyState = document.querySelector("[data-faq-empty-state]");
        var resetBtn = document.querySelector("[data-faq-reset]");
        var countStatus = document.querySelector("[data-faq-count-status]");

        var supportsUntilFound = "onbeforematch" in HTMLElement.prototype;
        var activeCategory = "all";

        var urlParams = new URLSearchParams(window.location.search);
        if (urlParams.get("category")) {
            activeCategory = urlParams.get("category").toLowerCase();
        }

        function setHiddenState(el, shouldHide) {
            if (!shouldHide) {
                el.removeAttribute("hidden");
                el.classList.remove("hidden");
            } else if (supportsUntilFound) {
                el.setAttribute("hidden", "until-found");
            } else {
                el.removeAttribute("hidden");
            }
        }

        function updateCategoryPills() {
            categoryLinks.forEach(function (link) {
                var cat = link.getAttribute("data-help-category");
                var isActive = cat === activeCategory;
                if (isActive) {
                    link.className = "inline-flex items-center gap-2 rounded-md border border-stone-900 bg-stone-900 px-3.5 py-2 text-xs sm:text-sm font-semibold text-white shadow-xs transition-colors cursor-pointer";
                } else {
                    link.className = "inline-flex items-center gap-2 rounded-md border border-stone-200/90 bg-white px-3.5 py-2 text-xs sm:text-sm font-medium text-stone-700 hover:border-stone-300 hover:bg-stone-50 transition-colors cursor-pointer";
                }
            });
        }

        function applyFilter() {
            var q = searchInput ? searchInput.value.trim().toLowerCase() : "";
            var visibleCount = 0;

            items.forEach(function (item) {
                var cat = item.getAttribute("data-faq-category") || "";
                var searchBlob = item.getAttribute("data-faq-search") || "";
                var matchesCat = activeCategory === "all" || cat === activeCategory;
                var matchesQuery = !q || searchBlob.indexOf(q) !== -1;

                if (matchesCat && matchesQuery) {
                    setHiddenState(item, false);
                    if (q) item.open = true;
                    visibleCount++;
                } else {
                    setHiddenState(item, true);
                }
            });

            if (emptyState) {
                if (visibleCount === 0) {
                    emptyState.classList.remove("hidden");
                } else {
                    emptyState.classList.add("hidden");
                }
            }

            if (countStatus) {
                countStatus.textContent = "Showing " + visibleCount + " of " + items.length + " questions";
            }
        }

        container.addEventListener("beforematch", function (e) {
            var matchedDetails = e.target.closest ? e.target.closest("details[data-faq-item]") : null;
            if (matchedDetails) {
                activeCategory = "all";
                if (searchInput) searchInput.value = "";
                updateCategoryPills();
                applyFilter();
                matchedDetails.open = true;
            }
        });

        if (searchForm) {
            searchForm.addEventListener("submit", function (e) {
                e.preventDefault();
                applyFilter();
            });
        }

        if (searchInput) {
            searchInput.addEventListener("input", applyFilter);
        }

        categoryLinks.forEach(function (link) {
            link.addEventListener("click", function (e) {
                e.preventDefault();
                activeCategory = link.getAttribute("data-help-category") || "all";
                updateCategoryPills();
                applyFilter();
            });
        });

        if (resetBtn) {
            resetBtn.addEventListener("click", function (e) {
                e.preventDefault();
                activeCategory = "all";
                if (searchInput) searchInput.value = "";
                updateCategoryPills();
                applyFilter();
            });
        }

        if (!supportsUntilFound) {
            document.querySelectorAll('[hidden="until-found"]').forEach(function (el) {
                el.removeAttribute("hidden");
            });
        }
    }

    function initSecretKeyCopyDemo() {
        var btn = document.querySelector("[data-copy-secret-demo]");
        if (!btn) return;
        var label = btn.querySelector("[data-copy-secret-label]");
        btn.addEventListener("click", function () {
            var sampleKey = "PK-NFT6-G4F7-LNRY-TJPU-V7GV-8K2M";
            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(sampleKey).then(function () {
                    if (label) {
                        var prev = label.textContent;
                        label.textContent = "Copied!";
                        setTimeout(function () {
                            label.textContent = prev;
                        }, 1800);
                    }
                });
            }
        });
    }

    function initNavDropdowns() {
        var dropdowns = document.querySelectorAll("[data-nav-dropdown]");
        if (!dropdowns.length) return;

        var supportsHover = window.matchMedia && window.matchMedia("(hover: hover)").matches;

        dropdowns.forEach(function (container) {
            var trigger = container.querySelector("[data-nav-dropdown-trigger]");
            var panel = container.querySelector("[data-nav-dropdown-panel]");
            var chevron = container.querySelector("[data-nav-dropdown-chevron]");
            if (!trigger || !panel) return;

            var isOpen = false;
            var openedByHover = false;

            function setOpen(nextOpen, byHover) {
                isOpen = nextOpen;
                openedByHover = nextOpen && Boolean(byHover);
                trigger.setAttribute("aria-expanded", nextOpen ? "true" : "false");
                if (nextOpen) {
                    panel.classList.remove("hidden");
                    if (chevron) chevron.classList.add("rotate-180");
                } else {
                    panel.classList.add("hidden");
                    if (chevron) chevron.classList.remove("rotate-180");
                }
            }

            trigger.addEventListener("click", function () {
                if (isOpen && openedByHover) {
                    openedByHover = false;
                    return;
                }
                setOpen(!isOpen, false);
            });

            if (supportsHover) {
                container.addEventListener("pointerenter", function (e) {
                    if (e.pointerType === "touch") return;
                    if (!isOpen) {
                        setOpen(true, true);
                    }
                });

                container.addEventListener("pointerleave", function (e) {
                    if (e.pointerType === "touch") return;
                    if (isOpen && openedByHover) {
                        setOpen(false, false);
                    }
                });
            }

            container.addEventListener("keydown", function (e) {
                if (e.key === "Escape" && isOpen) {
                    e.preventDefault();
                    setOpen(false, false);
                    trigger.focus();
                }
            });

            container.addEventListener("focusout", function (e) {
                if (isOpen && e.relatedTarget && !container.contains(e.relatedTarget)) {
                    setOpen(false, false);
                }
            });

            document.addEventListener("click", function (e) {
                if (isOpen && !container.contains(e.target)) {
                    setOpen(false, false);
                }
            });
        });
    }

    function initSharePreview() {
        var root = document.querySelector("[data-share-preview]");
        if (!root) return;

        var expirySelect = root.querySelector("[data-share-expiry]");
        var onceCheckbox = root.querySelector("[data-share-once]");
        var copyBtn = root.querySelector("[data-share-copy]");
        var copyLabel = root.querySelector("[data-share-copy-label]");
        var copyIcon = root.querySelector("[data-share-copy-icon]");
        var outputBox = root.querySelector("[data-share-output]");
        var summaryEl = root.querySelector("[data-share-summary]");
        if (!expirySelect || !onceCheckbox || !copyBtn) return;

        var sampleUrl = "https://passkee.org/share/sample-item-preview#example-unlock-key";
        var resetTimer = null;

        function getSummaryText() {
            var selectedOption = expirySelect.options[expirySelect.selectedIndex];
            var expiryText = selectedOption ? selectedOption.text : "7 days";
            var viewText = onceCheckbox.checked ? ", single view enabled" : "";
            return "Preview only: expires after " + expiryText + viewText + ". Create a free vault to generate real links.";
        }

        function resetCopyButton() {
            if (resetTimer) {
                clearTimeout(resetTimer);
                resetTimer = null;
            }
            if (copyLabel) copyLabel.textContent = "Copy link";
            if (copyIcon) copyIcon.className = "fa-solid fa-link text-xs";
        }

        function refreshSummaryIfVisible() {
            if (outputBox && !outputBox.classList.contains("hidden") && summaryEl) {
                summaryEl.textContent = getSummaryText();
            }
            resetCopyButton();
        }

        expirySelect.addEventListener("change", refreshSummaryIfVisible);
        onceCheckbox.addEventListener("change", refreshSummaryIfVisible);

        copyBtn.addEventListener("click", function () {
            if (outputBox) outputBox.classList.remove("hidden");
            if (summaryEl) summaryEl.textContent = getSummaryText();

            if (navigator.clipboard && navigator.clipboard.writeText) {
                navigator.clipboard.writeText(sampleUrl).catch(function () {});
            }

            if (copyLabel) copyLabel.textContent = "Sample link copied";
            if (copyIcon) copyIcon.className = "fa-solid fa-check text-xs";

            if (resetTimer) clearTimeout(resetTimer);
            resetTimer = setTimeout(resetCopyButton, 2000);
        });
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", function () {
            initNavDropdowns();
            initSharePreview();
            initVaultPreview();
            initHelpSearch();
            initSecretKeyCopyDemo();
        });
    } else {
        initNavDropdowns();
        initSharePreview();
        initVaultPreview();
        initHelpSearch();
        initSecretKeyCopyDemo();
    }
})();

