(function () {
    "use strict";

    var WORDLIST = "acid acorn acre acts afar affix aged agent agile aging agony ahead aide aids aim ajar alarm alias alibi alien alike alive aloe aloft aloha alone amend amino ample amuse angel anger angle ankle apple april apron aqua area arena argue arise armed armor army aroma array arson art ashen ashes atlas atom attic audio avert avoid awake award awoke axis bacon badge bagel baggy baked baker balmy banjo barge barn bash basil bask batch bath baton bats blade blank blast blaze bleak blend bless blimp blink bloat blob blog blot blunt blurt blush boast boat body boil bok bolt boned boney bonus bony book booth boots boss botch both boxer breed bribe brick bride brim bring brink brisk broad broil broke brook broom brush buck bud buggy bulge bulk bully bunch bunny bunt bush bust busy buzz cable cache cadet cage cake calm cameo canal candy cane canon cape card cargo carol carry carve case cash cause cedar chain chair chant chaos charm chase cheek cheer chef chess chest chew chief chili chill chip chomp chop chow chuck chump chunk churn chute cider cinch city civic civil clad claim clamp clap clash clasp class claw clay clean clear cleat cleft clerk click cling clink clip cloak clock clone cloth cloud clump coach coast coat cod coil coke cola cold colt coma come comic comma cone cope copy coral cork cost cot couch cough cover cozy craft cramp crane crank crate crave crawl crazy creme crepe crept crib cried crisp crook crop cross crowd crown crumb crush crust cub cult cupid cure curl curry curse curve curvy cushy cut cycle dab dad daily dairy daisy dance dandy darn dart dash data date dawn deaf deal dean debit debt debug decaf decal decay deck decor decoy deed delay denim dense dent depth derby desk dial diary dice dig dill dime dimly diner dingy disco dish disk ditch ditzy dizzy dock dodge doing doll dome donor donut dose dot dove down dowry doze drab drama drank draw dress dried drift drill drive drone droop drove drown drum dry duck duct dude dug duke duo dusk dust duty dwarf dwell eagle early earth easel east eaten eats ebay ebony ebook echo edge eel eject elbow elder elf elk elm elope elude elves email emit empty emu enter entry envoy equal erase error erupt essay etch evade even evict evil evoke exact exit fable faced fact fade fall false fancy fang fax feast feed femur fence fend ferry fetal fetch fever fiber fifth fifty film filth final finch fit five flag flaky flame flap flask fled flick fling flint flip flirt float flock flop floss flyer foam foe fog foil folic folk food fool found fox foyer frail frame fray fresh fried frill frisk from front frost froth frown froze fruit gag gains gala game gap gas gave gear gecko geek gem genre gift gig gills given giver glad glass glide gloss glove glow glue goal going golf gong good gooey goofy gore gown grab grain grant grape graph grasp grass grave gravy gray green greet grew grid grief grill grip grit groom grope growl grub grunt guide gulf gulp gummy guru gush gut guy habit half halo halt happy harm hash hasty hatch hate haven hazel hazy heap heat heave hedge hefty help herbs hers hub hug hula hull human humid hump hung hunk hunt hurry hurt hush hut ice icing icon icy igloo image ion iron islam issue item ivory ivy jab jam jaws jazz jeep jelly jet jiffy job jog jolly jolt jot joy judge juice juicy july jumbo jump junky juror jury keep keg kept kick kilt king kite kitty kiwi knee knelt koala kung ladle lady lair lake lance land lapel large lash lasso last latch late lazy left legal lemon lend lens lent level lever lid life lift lilac lily limb limes line lint lion lip list lived liver lunar lunch lung lurch lure lurk lying lyric mace maker malt mama mango manor many map march mardi marry mash match mate math moan mocha moist mold mom moody mop morse most motor motto mount mouse mousy mouth move movie mower mud mug mulch mule mull mumbo mummy mural muse music musky mute nacho nag nail name nanny nap navy near neat neon nerd nest net next niece ninth nutty oak oasis oat ocean oil old olive omen onion only ooze opal open opera opt otter ouch ounce outer oval oven owl ozone pace pagan pager palm panda panic pants panty paper park party pasta patch path patio payer pecan penny pep perch perky perm pest petal petri petty photo plank plant plaza plead plot plow pluck plug plus poach pod poem poet pogo point poise poker polar polio polka polo pond pony poppy pork poser pouch pound pout power prank press print prior prism prize probe prong proof props prude prune pry pug pull pulp pulse puma punch punk pupil puppy purr purse push putt quack quake query quiet quill quilt quit quota quote rabid race rack radar radio raft rage raid rail rake rally ramp ranch range rank rant rash raven reach react ream rebel recap relax relay relic remix repay repel reply rerun reset rhyme rice rich ride rigid rigor rinse riot ripen rise risk ritzy rival river roast robe robin rock rogue roman romp rope rover royal ruby rug ruin rule runny rush rust rut sadly sage said saint salad salon salsa salt same sandy santa satin sauna saved savor sax say scale scam scan scare scarf scary scoff scold scoop scoot scope score scorn scout scowl scrap scrub scuba scuff sect sedan self send sepia serve set seven shack shade shady shaft shaky sham shape share sharp shed sheep sheet shelf shell shine shiny ship shirt shock shop shore shout shove shown showy shred shrug shun shush shut shy sift silk silly silo sip siren sixth size skate skew skid skier skies skip skirt skit sky slab slack slain slam slang slash slate slaw sled sleek sleep sleet slept slice slick slimy sling slip slit slob slot slug slum slurp slush small smash smell smile smirk smog snack snap snare snarl sneak sneer sniff snore snort snout snowy snub snuff speak speed spend spent spew spied spill spiny spoil spoke spoof spool spoon sport spot spout spray spree spur squad squat squid stack staff stage stain stall stamp stand stank stark start stash state stays steam steep stem step stew stick sting stir stock stole stomp stony stood stool stoop stop storm stout stove straw stray strut stuck stud stuff stump stung stunt suds sugar sulk surf sushi swab swan swarm sway swear sweat sweep swell swept swim swing swipe swirl swoop swore syrup tacky taco tag take tall talon tamer tank taper taps tarot tart task taste tasty taunt thank thaw theft theme thigh thing think thong thorn those throb thud thumb thump thus tiara tidal tidy tiger tile tilt tint tiny trace track trade train trait trap trash tray treat tree trek trend trial tribe trick trio trout truce truck trump trunk try tug tulip tummy turf tusk tutor tutu tux tweak tweet twice twine twins twirl twist uncle uncut undo unify union unit untie upon upper urban used user usher utter value vapor vegan venue verse vest veto vice video view viral virus visa visor vixen vocal voice void volt voter vowel wad wafer wager wages wagon wake walk wand wasp watch water wavy wheat whiff whole whoop wick widen widow width wife wifi wilt wimp wind wing wink wipe wired wiry wise wish wispy wok wolf womb wool woozy word work worry wound woven wrath wreck wrist xerox yahoo yam yard year yeast yelp yield yacht yodel yoga yoyo yummy zebra zero zesty zippy zone zoom".split(" ");

    var CHARSETS = {
        upper: "ABCDEFGHIJKLMNOPQRSTUVWXYZ",
        lower: "abcdefghijklmnopqrstuvwxyz",
        digits: "0123456789",
        symbols: "!@#$%^&*()-_=+?"
    };

    var SIMILAR_REGEX = /[0O1lI]/g;

    function randomInt(max) {
        if (max <= 1) return 0;
        var limit = Math.floor(0x100000000 / max) * max;
        var buf = new Uint32Array(1);
        do {
            window.crypto.getRandomValues(buf);
        } while (buf[0] >= limit);
        return buf[0] % max;
    }

    function filterSimilar(chars, excludeSimilar) {
        return excludeSimilar ? chars.replace(SIMILAR_REGEX, "") : chars;
    }

    function legacyCopy(text) {
        var previousFocus = document.activeElement;
        var field = document.createElement("textarea");
        field.value = text;
        field.setAttribute("readonly", "");
        field.style.cssText = "position:fixed;inset-block-start:0;opacity:0";
        document.body.appendChild(field);
        field.select();
        try {
            return document.execCommand("copy");
        } catch (e) {
            return false;
        } finally {
            field.remove();
            if (previousFocus && typeof previousFocus.focus === "function") {
                previousFocus.focus({ preventScroll: true });
            }
        }
    }

    function initPasswordGenerator() {
        var root = document.querySelector("[data-password-generator]");
        if (!root) return;

        var modeTabs = root.querySelectorAll("[data-pw-mode]");
        var panels = root.querySelectorAll("[data-pw-panel]");
        var outputEl = root.querySelector("[data-pw-output]");
        var regenBtn = root.querySelector("[data-pw-regenerate]");
        var copyBtn = root.querySelector("[data-pw-copy]");
        var copyIcon = root.querySelector("[data-pw-copy-icon]");
        var copyLabel = root.querySelector("[data-pw-copy-label]");
        var copyStatus = root.querySelector("[data-pw-copy-status]");

        var strengthBadge = root.querySelector("[data-pw-strength-badge]");
        var strengthIcon = root.querySelector("[data-pw-strength-icon]");
        var strengthText = root.querySelector("[data-pw-strength-text]");
        var detailText = root.querySelector("[data-pw-detail-text]");
        var crackInline = root.querySelector("[data-pw-crack-inline]");
        var meter = root.querySelector("[data-pw-meter]");

        var lengthInput = root.querySelector("[data-pw-length]");
        var lengthValEl = root.querySelector("[data-pw-length-value]");
        var upperInput = root.querySelector("[data-pw-upper]");
        var lowerInput = root.querySelector("[data-pw-lower]");
        var digitsInput = root.querySelector("[data-pw-digits]");
        var symbolsInput = root.querySelector("[data-pw-symbols]");
        var excludeSimilarInput = root.querySelector("[data-pw-exclude-similar]");

        var wordsInput = root.querySelector("[data-pw-words]");
        var wordsValEl = root.querySelector("[data-pw-words-value]");
        var separatorInputs = root.querySelectorAll("[data-pw-separator]");
        var capitalizeInput = root.querySelector("[data-pw-capitalize]");
        var includeNumberInput = root.querySelector("[data-pw-include-number]");

        var activeMode = "random";
        var copyTimer = null;
        var lastAnnouncement = "";

        function updateStrengthUI(tier, detail, crackTime) {
            var config = {
                weak: {
                    label: "Weak",
                    width: "25%",
                    barClass: "bg-red-500",
                    badgeClass: "text-red-700",
                    iconClass: "fa-solid fa-triangle-exclamation text-red-600"
                },
                fair: {
                    label: "Fair",
                    width: "50%",
                    barClass: "bg-amber-500",
                    badgeClass: "text-amber-700",
                    iconClass: "fa-solid fa-shield-halved text-amber-600"
                },
                strong: {
                    label: "Strong",
                    width: "78%",
                    barClass: "bg-indigo-600",
                    badgeClass: "text-indigo-700",
                    iconClass: "fa-solid fa-shield-halved text-indigo-600"
                },
                veryStrong: {
                    label: "Very Strong",
                    width: "100%",
                    barClass: "bg-emerald-500",
                    badgeClass: "text-emerald-700",
                    iconClass: "fa-solid fa-shield-check text-emerald-600"
                }
            }[tier];

            if (strengthText) strengthText.textContent = config.label;
            if (detailText) detailText.textContent = detail;
            if (crackInline) crackInline.textContent = "Crack time: " + crackTime;
            if (strengthBadge) {
                strengthBadge.className = "inline-flex items-center gap-1.5 " + config.badgeClass;
            }
            if (strengthIcon) {
                strengthIcon.className = config.iconClass;
            }
            if (meter) {
                meter.style.width = config.width;
                meter.className = "h-full rounded-full transition-all duration-300 " + config.barClass;
            }
        }

        function generateRandomPassword() {
            var length = parseInt(lengthInput && lengthInput.value, 10) || 20;
            if (length < 8) length = 8;
            if (length > 64) length = 64;
            if (lengthValEl) lengthValEl.textContent = String(length);

            var excludeSimilar = Boolean(excludeSimilarInput && excludeSimilarInput.checked);
            var activeSets = [];

            if (upperInput && upperInput.checked) {
                activeSets.push(filterSimilar(CHARSETS.upper, excludeSimilar));
            }
            if (lowerInput && lowerInput.checked) {
                activeSets.push(filterSimilar(CHARSETS.lower, excludeSimilar));
            }
            if (digitsInput && digitsInput.checked) {
                activeSets.push(filterSimilar(CHARSETS.digits, excludeSimilar));
            }
            if (symbolsInput && symbolsInput.checked) {
                activeSets.push(filterSimilar(CHARSETS.symbols, excludeSimilar));
            }

            if (activeSets.length === 0) {
                if (lowerInput) lowerInput.checked = true;
                activeSets.push(filterSimilar(CHARSETS.lower, excludeSimilar));
            }

            var pool = activeSets.join("");
            var chars = [];

            for (var s = 0; s < activeSets.length && chars.length < length; s++) {
                var set = activeSets[s];
                chars.push(set[randomInt(set.length)]);
            }

            while (chars.length < length) {
                chars.push(pool[randomInt(pool.length)]);
            }

            for (var i = chars.length - 1; i > 0; i--) {
                var j = randomInt(i + 1);
                var tmp = chars[i];
                chars[i] = chars[j];
                chars[j] = tmp;
            }

            if (outputEl) outputEl.textContent = chars.join("");

            var score = length * Math.log2(pool.length);
            if (score < 50) {
                updateStrengthUI("weak", length + " characters", "Minutes to hours");
            } else if (score < 70) {
                updateStrengthUI("fair", length + " characters", "Months to years");
            } else if (score < 95) {
                updateStrengthUI("strong", length + " characters", "Millions of years");
            } else {
                updateStrengthUI("veryStrong", length + " characters", "> 500 billion years");
            }
        }

        function getSelectedSeparator() {
            for (var i = 0; i < separatorInputs.length; i++) {
                if (separatorInputs[i].checked) {
                    return separatorInputs[i].value;
                }
            }
            return "-";
        }

        function generatePassphrase() {
            var wordCount = parseInt(wordsInput && wordsInput.value, 10) || 4;
            if (wordCount < 3) wordCount = 3;
            if (wordCount > 8) wordCount = 8;
            if (wordsValEl) wordsValEl.textContent = String(wordCount);

            var separator = getSelectedSeparator();
            var capitalize = Boolean(capitalizeInput && capitalizeInput.checked);
            var includeNumber = Boolean(includeNumberInput && includeNumberInput.checked);

            var chosen = [];
            for (var i = 0; i < wordCount; i++) {
                var word = WORDLIST[randomInt(WORDLIST.length)];
                if (capitalize) {
                    word = word.charAt(0).toUpperCase() + word.slice(1);
                }
                chosen.push(word);
            }

            if (includeNumber && chosen.length > 0) {
                var targetIndex = randomInt(chosen.length);
                chosen[targetIndex] = chosen[targetIndex] + String(randomInt(10));
            }

            if (outputEl) outputEl.textContent = chosen.join(separator);

            var detail = wordCount + " words";
            if (wordCount === 3 && !includeNumber) {
                updateStrengthUI("weak", detail, "Minutes to hours");
            } else if ((wordCount === 3 && includeNumber) || (wordCount === 4 && !includeNumber)) {
                updateStrengthUI("fair", detail, "Months to years");
            } else if ((wordCount === 4 && includeNumber) || wordCount === 5) {
                updateStrengthUI("strong", detail, "Centuries");
            } else {
                updateStrengthUI("veryStrong", detail, "> 500 billion years");
            }
        }

        function generate() {
            if (activeMode === "passphrase") {
                generatePassphrase();
            } else {
                generateRandomPassword();
            }
        }

        function setMode(mode) {
            activeMode = mode === "passphrase" ? "passphrase" : "random";

            modeTabs.forEach(function (tab) {
                var isSelected = tab.getAttribute("data-pw-mode") === activeMode;
                tab.setAttribute("aria-selected", isSelected ? "true" : "false");
                if (isSelected) {
                    tab.className = "flex-1 rounded-md bg-white px-3 py-2 text-xs sm:text-sm font-semibold text-stone-900 shadow-xs transition-colors cursor-pointer";
                } else {
                    tab.className = "flex-1 rounded-md px-3 py-2 text-xs sm:text-sm font-medium text-stone-600 hover:text-stone-900 transition-colors cursor-pointer";
                }
            });

            panels.forEach(function (panel) {
                var isTarget = panel.getAttribute("data-pw-panel") === activeMode;
                if (isTarget) {
                    panel.removeAttribute("hidden");
                } else {
                    panel.setAttribute("hidden", "");
                }
            });

            if (outputEl) {
                outputEl.setAttribute("for", activeMode === "passphrase" ? "pw-words-slider" : "pw-length-slider");
            }
            if (regenBtn) {
                regenBtn.setAttribute("aria-label", activeMode === "passphrase" ? "Generate new passphrase" : "Generate new password");
            }

            generate();
        }

        function reportCopy(ok) {
            if (copyTimer) clearTimeout(copyTimer);

            var message = ok ? "Copied" : "Copy failed";
            if (message === lastAnnouncement) {
                message += "\u00A0";
            }
            lastAnnouncement = message;

            if (copyStatus) {
                copyStatus.textContent = "";
                requestAnimationFrame(function () {
                    copyStatus.textContent = message;
                });
            }

            if (copyIcon) {
                copyIcon.className = ok ? "fa-solid fa-check text-emerald-300" : "fa-solid fa-triangle-exclamation text-amber-300";
            }
            if (copyLabel) {
                copyLabel.textContent = ok ? "Copied" : "Failed";
            }

            copyTimer = setTimeout(function () {
                if (copyIcon) copyIcon.className = "fa-regular fa-copy";
                if (copyLabel) copyLabel.textContent = "Copy";
                if (copyStatus) copyStatus.textContent = "";
            }, 2000);
        }

        modeTabs.forEach(function (tab, idx) {
            tab.addEventListener("click", function () {
                setMode(tab.getAttribute("data-pw-mode"));
            });
            tab.addEventListener("keydown", function (e) {
                if (e.key === "ArrowRight" || e.key === "ArrowLeft") {
                    e.preventDefault();
                    var nextIndex = e.key === "ArrowRight"
                        ? (idx + 1) % modeTabs.length
                        : (idx - 1 + modeTabs.length) % modeTabs.length;
                    var nextTab = modeTabs[nextIndex];
                    nextTab.focus();
                    setMode(nextTab.getAttribute("data-pw-mode"));
                }
            });
        });

        if (lengthInput) lengthInput.addEventListener("input", generate);
        [upperInput, lowerInput, digitsInput, symbolsInput, excludeSimilarInput].forEach(function (el) {
            if (el) el.addEventListener("change", generate);
        });

        if (wordsInput) wordsInput.addEventListener("input", generate);
        separatorInputs.forEach(function (el) {
            el.addEventListener("change", generate);
        });
        [capitalizeInput, includeNumberInput].forEach(function (el) {
            if (el) el.addEventListener("change", generate);
        });

        if (regenBtn) regenBtn.addEventListener("click", generate);

        if (copyBtn && outputEl) {
            copyBtn.addEventListener("click", function () {
                var text = (outputEl.textContent || "").trim();
                if (!text) return;

                if (navigator.clipboard && navigator.clipboard.writeText) {
                    navigator.clipboard.writeText(text).then(function () {
                        reportCopy(true);
                    }, function () {
                        reportCopy(legacyCopy(text));
                    });
                } else {
                    reportCopy(legacyCopy(text));
                }
            });
        }

        generate();
    }

    if (document.readyState === "loading") {
        document.addEventListener("DOMContentLoaded", initPasswordGenerator);
    } else {
        initPasswordGenerator();
    }
})();
