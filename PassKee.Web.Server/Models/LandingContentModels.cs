using System.Text.Encodings.Web;
using System.Text.Json;

namespace PassKee.Web.Server.Models;

public sealed record FaqItemModel(
    string Id,
    string CategoryId,
    string CategoryLabel,
    string Question,
    string Answer,
    string[] Keywords,
    bool ShowOnHome = false);

public sealed record FaqCategoryModel(
    string Id,
    string Label,
    string IconClass);

public sealed record PricingFaqItemModel(
    string Id,
    string Question,
    string Answer);

public sealed record PasswordGeneratorFaqItemModel(
    string Id,
    string Question,
    string Answer,
    string? LinkHref = null,
    string? LinkText = null);

public sealed record EncryptedSharingFaqItemModel(
    string Id,
    string Question,
    string Answer);

public sealed record ImportFromKeePassFaqItemModel(
    string Id,
    string Question,
    string Answer);

public sealed record ImportFromChromeFaqItemModel(
    string Id,
    string Question,
    string Answer);

public sealed record CompareFaqItemModel(
    string Id,
    string Question,
    string Answer,
    string? LinkText = null,
    string? LinkHref = null);

public sealed record ChangelogTextSegment(
    string Text,
    string? Href = null,
    bool IsExternal = false,
    bool IsCode = false);

public sealed record ChangelogItemModel(
    string Category,
    IReadOnlyList<ChangelogTextSegment> Segments);

public sealed record ChangelogReleaseModel(
    string Id,
    string IsoDate,
    string DisplayDate,
    string Title,
    string Summary,
    IReadOnlyList<ChangelogItemModel> Highlights,
    IReadOnlyList<ChangelogItemModel> MaintenanceItems,
    bool IsLatest = false);

public static class LandingContentData
{
    public static readonly IReadOnlyList<FaqCategoryModel> FaqCategories =
    [
        new("all", "All Topics", "fa-solid fa-layer-group"),
        new("secret-key", "Emergency Secret Key", "fa-solid fa-key"),
        new("device-login", "Sign-In & Quick Unlock", "fa-solid fa-laptop-medical"),
        new("sharing", "Private Link Sharing", "fa-solid fa-share-nodes"),
        new("keepass-import", "KeePass Import & Backup", "fa-solid fa-file-import"),
        new("session-security", "Auto-Lock & Zero-Knowledge", "fa-solid fa-shield-halved")
    ];

    public static readonly IReadOnlyList<FaqItemModel> FaqItems =
    [
        new(
            Id: "what-is-secret-key",
            CategoryId: "secret-key",
            CategoryLabel: "Emergency Secret Key",
            Question: "What is the Emergency Secret Key and when is it generated?",
            Answer: "Your Emergency Secret Key is a unique personal code (formatted as PK-XXXX-XXXX-XXXX-XXXX-XXXX-XXXX) created directly in your browser when you sign up. It pairs with your Master Password so nobody can sign in to your vault from a new device using your password alone. During sign-up, copy and store this Secret Key in a safe place before continuing.",
            Keywords: ["secret key", "emergency secret key", "pk-", "registration", "copy secret key"],
            ShowOnHome: true),

        new(
            Id: "lost-password-or-secret-key",
            CategoryId: "secret-key",
            CategoryLabel: "Emergency Secret Key",
            Question: "What should I do if I forgot my Master Password or lost my Secret Key?",
            Answer: "PassKee never stores your Master Password or Secret Key, so our servers cannot reset or recover them. If you lose your Secret Key while you still have an open session on a signed-in device, open Vault Actions and choose Backup (Export to KeePass .kdbx) to save your data, then create a new account. If you lose your Master Password or Secret Key with no active session, nobody can open the vault.",
            Keywords: ["forgot password", "lost secret key", "recovery", "reset password", "no remote reset", "backup", "kdbx"],
            ShowOnHome: true),

        new(
            Id: "enter-secret-key-every-time",
            CategoryId: "device-login",
            CategoryLabel: "Sign-In & Quick Unlock",
            Question: "Do I have to enter my Emergency Secret Key every time I unlock my vault?",
            Answer: "No. When signing in, check 'Remember Secret Key while this tab stays open'. PassKee keeps your Secret Key encrypted in your current browser tab while it stays open. If your session locks after inactivity, you only need your Master Password to open your vault again.",
            Keywords: ["every time", "new device", "quick unlock", "remember secret key", "unlock session", "browser tab"],
            ShowOnHome: true),

        new(
            Id: "inactivity-auto-lock",
            CategoryId: "session-security",
            CategoryLabel: "Auto-Lock & Zero-Knowledge",
            Question: "What happens after 15 minutes of inactivity or when I click Lock?",
            Answer: "After 15 minutes of inactivity, or when you click Lock in the header, PassKee closes open windows, clears temporary keys from your device memory, and locks your vault. Closing the browser tab or clicking Logout signs you out completely.",
            Keywords: ["auto-lock", "15 minutes", "inactivity", "close tab", "lock", "logout", "timeout"],
            ShowOnHome: false),

        new(
            Id: "one-time-link-sharing",
            CategoryId: "sharing",
            CategoryLabel: "Private Link Sharing",
            Question: "How does 'Share a link to this item' protect my shared credentials?",
            Answer: "When you share an item, PassKee removes any attached files, encrypts the item on your device, and creates a private link whose decryption key is never sent to PassKee servers. You can set the link to expire after 1 hour, 1 day, 7 days, or 30 days, and optionally allow only a single view.",
            Keywords: ["share link", "private link", "one-time view", "can be viewed only once", "expires after", "files attached"],
            ShowOnHome: false),

        new(
            Id: "keepass-kdbx-migration",
            CategoryId: "keepass-import",
            CategoryLabel: "KeePass Import & Backup",
            Question: "Which files are supported for KeePass import and backup?",
            Answer: "From the Vault Actions menu in the sidebar, choose Import to load a KeePass (.kdbx) file (up to 100 MB) using its database password. Your browser opens the file privately on your device and keeps your folders, entries, tags, and attached files. You can also choose Backup at any time to download an encrypted KeePass (.kdbx) backup file, with archived items placed in an Archive folder.",
            Keywords: ["keepass", "kdbx", "import", "backup", "export", "100 mb", "archive"],
            ShowOnHome: false),

        new(
            Id: "server-breach-protection",
            CategoryId: "session-security",
            CategoryLabel: "Auto-Lock & Zero-Knowledge",
            Question: "Can PassKee servers or administrators read my vault or folder names?",
            Answer: "No. PassKee is zero-knowledge, which means PassKee never sees your passwords or keys. Your browser encrypts folder names, logins, notes, and files before sending them, so our servers only store unreadable encrypted data. For technical cryptographic details, read our Security page.",
            Keywords: ["administrators", "breach", "zero-knowledge", "server", "encryption", "privacy"],
            ShowOnHome: false),

        new(
            Id: "supported-credential-types",
            CategoryId: "device-login",
            CategoryLabel: "Sign-In & Quick Unlock",
            Question: "What item types and generators are built into PassKee?",
            Answer: "PassKee supports 8 item types: Login, Secure Note, Card, Password, File, Database, SSH Key, and Server. Entries support custom icons, custom fields, sections, tags, file attachments, and an Archive folder. The top header also includes built-in password and PIN generators.",
            Keywords: ["types", "login", "secure note", "card", "password", "file", "database", "ssh key", "server", "generator"],
            ShowOnHome: false)
    ];

    public static readonly IReadOnlyList<PricingFaqItemModel> PricingFaqItems =
    [
        new(
            Id: "will-passkee-charge",
            Question: "Will PassKee start charging later?",
            Answer: "No. PassKee has no paid plans and no plans to put your vault behind a subscription. Basic password protection should stay accessible to everyone, and optional community donations help cover ongoing maintenance. You can also export your entire vault as an encrypted KeePass backup file at any time."),

        new(
            Id: "if-passkee-shuts-down",
            Question: "What happens to my passwords if PassKee shuts down?",
            Answer: "You stay in control of your data through built-in KeePass export. Open Vault Actions and choose Backup whenever you want to download an encrypted KeePass backup of your vaults, folders, tags, and attached files. That backup opens offline in KeePass, KeePassXC, or KeePassDX without PassKee servers."),

        new(
            Id: "device-and-entry-limits",
            Question: "Are there limits on devices or entries?",
            Answer: "PassKee places no limits on the number of devices, vaults, folders, or passwords in your account. Upload limits apply only to large files: individual file attachments can be up to 20 MB, and KeePass imports support files up to 100 MB. To sign in on a new browser or device, enter your email, Master Password, and personal Emergency Secret Key."),

        new(
            Id: "how-passkee-is-funded",
            Question: "How does PassKee make money if there are no ads?",
            Answer: "PassKee has no ads and no data selling. Because encryption happens directly on your device and our servers only store small encrypted records, hosting costs stay low, and optional community donations help support ongoing maintenance."),

        new(
            Id: "export-and-leave",
            Question: "Can I export my data if I decide to leave?",
            Answer: "Yes. From any signed-in session, open the Vault Actions menu next to your vault name and select Backup. Your browser creates an encrypted KeePass backup file on your device, placing archived items in an Archive folder, so you can move to KeePass, KeePassXC, or another password manager in minutes.")
    ];

    public static readonly IReadOnlyList<PasswordGeneratorFaqItemModel> PasswordGeneratorFaqItems =
    [
        new(
            Id: "does-passkee-store-passwords",
            Question: "Does PassKee see or store the passwords I generate here?",
            Answer: "No. Every password and passphrase is generated inside your browser tab. Nothing goes to PassKee servers, and refreshing or closing the tab clears the output."),

        new(
            Id: "how-long-strong-password",
            Question: "How long should a strong password be?",
            Answer: "Aim for at least 16 characters for important accounts like email, banking, and cloud storage, and 20 characters where a site allows it. For a passphrase, pick 4 or 5 random words."),

        new(
            Id: "when-use-passphrase",
            Question: "When should I use a passphrase instead of a random password?",
            Answer: "Use a passphrase when you have to type the password by hand, such as a device login, Wi-Fi network, or your PassKee Master Password. For websites saved in a password manager, a 20-character random password works better."),

        new(
            Id: "where-save-passwords",
            Question: "Where should I save my new passwords?",
            Answer: "Save them in an encrypted password manager. Notes apps and spreadsheets leave logins readable if someone gets into your device or cloud drive. PassKee stores unlimited vaults and entries for free."),

        new(
            Id: "is-passkee-really-free",
            Question: "Is PassKee really free?",
            Answer: "Yes. PassKee costs $0, with no paid tiers, subscriptions, or ads. Optional community donations help cover hosting costs.",
            LinkHref: "/pricing",
            LinkText: "View the pricing page")
    ];

    public static readonly IReadOnlyList<EncryptedSharingFaqItemModel> EncryptedSharingFaqItems =
    [
        new(
            Id: "recipient-account-needed",
            Question: "Does the other person need a PassKee account?",
            Answer: "No. Anyone with the link can open it in a browser on a phone or computer."),

        new(
            Id: "one-time-view-behavior",
            Question: "What happens when one-time view is turned on?",
            Answer: "The link works once. As soon as the recipient opens it to read the item, the link expires and our server deletes the stored copy."),

        new(
            Id: "cancel-link-after-sending",
            Question: "Can I cancel a link after I send it?",
            Answer: "You cannot revoke a link manually once it is created. It stays active until the timer runs out, or until the first open if one-time view is on. If you sent the wrong login, change that password on the site itself. For sensitive logins, pick a 1-hour timer and turn on one-time view."),

        new(
            Id: "attached-files-shared",
            Question: "Are attached files included when I share an item?",
            Answer: "Attached files are excluded. Private links share only the text fields of an item, such as username, password, custom fields, and notes."),

        new(
            Id: "encrypted-sharing-pricing",
            Question: "Do I have to pay for encrypted sharing?",
            Answer: "Private link sharing is free with every PassKee account, with no cap on how many links you create.")
    ];

    public static readonly IReadOnlyList<ImportFromKeePassFaqItemModel> ImportFromKeePassFaqItems =
    [
        new(
            Id: "supported-keepass-apps",
            Question: "Which KeePass apps and file versions work with PassKee?",
            Answer: "PassKee imports KDBX 3 and KDBX 4 files created by KeePass 2.x, KeePassXC, KeePassDX, Strongbox, KeePassium, and other apps that write standard .kdbx databases. Files can be up to 100 MB. CSV and XML exports are not supported."),

        new(
            Id: "key-files-and-yubikey",
            Question: "Does PassKee support KeePass key files or YubiKey unlock?",
            Answer: "Master password authentication is required during import. Key files, YubiKey challenge-response, and Windows user account protection are not supported yet. If your database uses a key file, export a temporary password-protected KDBX copy in KeePass or KeePassXC, import it into PassKee, and delete the temporary file."),

        new(
            Id: "what-transfers-over",
            Question: "Will my folders, tags, custom fields, and attachments be kept?",
            Answer: "Yes. PassKee keeps your nested folder tree (skipping the KeePass Recycle Bin), login fields, notes, custom fields with their protected status, tags, and file attachments up to 20 MB per file. You can import into Vault root or pick an existing directory as the destination."),

        new(
            Id: "import-privacy",
            Question: "Does PassKee see my KeePass password or unencrypted logins?",
            Answer: "Your browser unlocks the .kdbx file in local memory, then encrypts every folder, entry, and attachment with your PassKee vault key before uploading it. PassKee servers never receive your KeePass database password or plaintext logins."),

        new(
            Id: "export-back-to-kdbx",
            Question: "Can I export my vault back to a .kdbx file later?",
            Answer: "Yes. Open the Vault actions menu next to Current Vault and choose Backup. Your browser builds an encrypted KDBX 4 database containing your directories, entries, tags, and attachments, placing archived items in an Archive folder. The downloaded file opens offline in KeePass, KeePassXC, or KeePassDX."),

        new(
            Id: "import-pricing",
            Question: "Is importing from KeePass free?",
            Answer: "Importing and exporting .kdbx files is free for every PassKee account, with no caps on entries, folders, vaults, or synced devices.")
    ];

    public static readonly IReadOnlyList<ImportFromChromeFaqItemModel> ImportFromChromeFaqItems =
    [
        new(
            Id: "chrome-export-deletes-passwords",
            Question: "Does exporting delete my passwords from Chrome?",
            Answer: "No. Exporting makes a copy in a .csv file and leaves your saved logins in Chrome as they are. After you check that your logins are in PassKee, you can turn off password saving in Chrome and delete the old entries there."),

        new(
            Id: "chrome-imported-fields",
            Question: "Which fields get imported from Chrome?",
            Answer: "PassKee imports the title (name), website address (url), username, password, and optional note from UTF-8 Chrome .csv files up to 10 MB. When an entry has no title, PassKee uses the website domain or Android app package name instead. Chrome's password export does not include payment methods, addresses, or passkeys."),

        new(
            Id: "chrome-export-mobile",
            Question: "Can I export passwords from Chrome on Android or iOS?",
            Answer: "Yes. In Chrome on Android or iOS, open Settings > Google Password Manager (or Password Manager on iOS) > Settings > Export passwords, confirm with your screen lock, and save the .csv file. Import it in your mobile browser by tapping Import under Active Vault, or move it to a computer and delete the file from both devices once you finish."),

        new(
            Id: "chrome-chromium-browsers",
            Question: "What about Edge, Brave, or Opera?",
            Answer: "Microsoft Edge, Brave, Opera, and Vivaldi all use Chromium and export passwords in the same .csv column layout. Export your passwords from the browser's password settings, then pick Google Chrome as the provider in PassKee."),

        new(
            Id: "chrome-import-cost",
            Question: "How much does PassKee cost after I import?",
            Answer: "PassKee costs $0, with no paid tiers and no limits on entries, vaults, or devices. Every account includes encrypted link sharing and .kdbx backup export. See our pricing page for details.")
    ];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        WriteIndented = false
    };

    public static string BuildHomeJsonLd(string baseUrl)
    {
        var homeFaqs = FaqItems.Where(f => f.ShowOnHome).ToList();
        var graph = new object[]
        {
            new
            {
                @context = "https://schema.org",
                @type = "SoftwareApplication",
                name = "PassKee",
                url = $"{baseUrl}/",
                operatingSystem = "All",
                applicationCategory = "SecurityApplication",
                applicationSubCategory = "Password Manager",
                description = "Zero-knowledge cloud password manager with two-key protection (Master Password + personal Emergency Secret Key), automatic encryption on your device, KeePass import and backup, and private link sharing.",
                featureList = new[]
                {
                    "Zero-Knowledge Encryption on Your Device",
                    "Two-Key Protection (Master Password + Emergency Secret Key)",
                    "Quick Session Lock and Unlock",
                    "8 Item Types: Login, Secure Note, Card, Password, File, Database, SSH Key, Server",
                    "In-Browser KeePass Import and Backup Export",
                    "Private Expiring Link Sharing",
                    "Built-in Password and PIN Generators",
                    "Automatic 15-Minute Inactivity Lock"
                },
                offers = new
                {
                    @type = "Offer",
                    price = "0",
                    priceCurrency = "USD"
                }
            },
            new
            {
                @context = "https://schema.org",
                @type = "FAQPage",
                mainEntity = homeFaqs.Select(f => new
                {
                    @type = "Question",
                    name = f.Question,
                    acceptedAnswer = new
                    {
                        @type = "Answer",
                        text = f.Answer
                    }
                }).ToArray()
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildSecurityJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new
            {
                @context = "https://schema.org",
                @type = "TechArticle",
                headline = "PassKee security architecture: zero-knowledge and two-key protection",
                description = "Detailed explanation of PassKee's Zero-Knowledge architecture, Two-Key protection (Master Password + 128-bit Emergency Secret Key), Curve25519 + AES-256-GCM encryption, and URL fragment encrypted sharing.",
                url = $"{baseUrl}/security",
                author = new
                {
                    @type = "Organization",
                    name = "PassKee"
                },
                publisher = new
                {
                    @type = "Organization",
                    name = "PassKee",
                    url = $"{baseUrl}/"
                }
            },
            new
            {
                @context = "https://schema.org",
                @type = "BreadcrumbList",
                itemListElement = new[]
                {
                    new { @type = "ListItem", position = 1, name = "PassKee", item = $"{baseUrl}/" },
                    new { @type = "ListItem", position = 2, name = "Security & Privacy", item = $"{baseUrl}/security" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildHelpJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new
            {
                @context = "https://schema.org",
                @type = "FAQPage",
                mainEntity = FaqItems.Select(f => new
                {
                    @type = "Question",
                    name = f.Question,
                    acceptedAnswer = new
                    {
                        @type = "Answer",
                        text = f.Answer
                    }
                }).ToArray()
            },
            new
            {
                @context = "https://schema.org",
                @type = "HowTo",
                name = "How to set up an encrypted PassKee vault in 3 steps",
                description = "Step-by-step quick start guide from creating your account and saving your Emergency Secret Key to storing or importing your first encrypted credentials.",
                step = new[]
                {
                    new
                    {
                        @type = "HowToStep",
                        position = 1,
                        name = "Create PassKee Account & Master Password",
                        text = "Enter your Email Address and create a Master Password (at least 10 characters with uppercase, lowercase Latin letters, and digits). PassKee creates your personal Emergency Secret Key on your device."
                    },
                    new
                    {
                        @type = "HowToStep",
                        position = 2,
                        name = "Copy & Confirm Your Emergency Secret Key",
                        text = "On the 'Save Your Emergency Secret Key' screen, click Copy Secret Key, store it in a safe place, and check 'I have saved my Secret Key and understand PassKee cannot recover it'."
                    },
                    new
                    {
                        @type = "HowToStep",
                        position = 3,
                        name = "Sign In & Add Items or Import KeePass (.kdbx)",
                        text = "Sign in to your vault, organize folders, create items across 8 types, or import an existing KeePass (.kdbx) file directly in your browser."
                    }
                }
            },
            new
            {
                @context = "https://schema.org",
                @type = "BreadcrumbList",
                itemListElement = new[]
                {
                    new { @type = "ListItem", position = 1, name = "PassKee", item = $"{baseUrl}/" },
                    new { @type = "ListItem", position = 2, name = "Help Center & FAQ", item = $"{baseUrl}/help" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildPricingJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new
            {
                @context = "https://schema.org",
                @type = "SoftwareApplication",
                name = "PassKee",
                url = $"{baseUrl}/pricing",
                operatingSystem = "Web",
                applicationCategory = "SecurityApplication",
                applicationSubCategory = "Password Manager",
                description = "PassKee is a free ($0) zero-knowledge cloud password manager with automatic encryption on your device, a personal Emergency Secret Key, private link sharing, and KeePass import and backup.",
                offers = new
                {
                    @type = "Offer",
                    price = "0",
                    priceCurrency = "USD"
                }
            },
            new
            {
                @context = "https://schema.org",
                @type = "FAQPage",
                mainEntity = PricingFaqItems.Select(f => new
                {
                    @type = "Question",
                    name = f.Question,
                    acceptedAnswer = new
                    {
                        @type = "Answer",
                        text = f.Answer
                    }
                }).ToArray()
            },
            new
            {
                @context = "https://schema.org",
                @type = "BreadcrumbList",
                itemListElement = new[]
                {
                    new { @type = "ListItem", position = 1, name = "PassKee", item = $"{baseUrl}/" },
                    new { @type = "ListItem", position = 2, name = "Pricing", item = $"{baseUrl}/pricing" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildPasswordGeneratorJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "WebApplication",
                ["name"] = "PassKee password generator",
                ["url"] = $"{baseUrl}/password-generator",
                ["applicationCategory"] = "SecurityApplication",
                ["operatingSystem"] = "Any",
                ["description"] = "Generate random passwords and passphrases directly in your browser. Everything runs on your device with nothing sent to our servers and no account required.",
                ["offers"] = new Dictionary<string, object>
                {
                    ["@type"] = "Offer",
                    ["price"] = "0",
                    ["priceCurrency"] = "USD"
                }
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "FAQPage",
                ["mainEntity"] = PasswordGeneratorFaqItems.Select(f => new Dictionary<string, object>
                {
                    ["@type"] = "Question",
                    ["name"] = f.Question,
                    ["acceptedAnswer"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Answer",
                        ["text"] = f.Answer
                    }
                }).ToArray()
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = new[]
                {
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "Password generator", ["item"] = $"{baseUrl}/password-generator" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildEncryptedSharingJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "WebPage",
                ["name"] = "Share passwords safely with expiring links | PassKee",
                ["url"] = $"{baseUrl}/features/encrypted-sharing",
                ["description"] = "Send a login or note with an expiring or one-time link. Encrypted in your browser, free to use, and recipients do not need a PassKee account."
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "FAQPage",
                ["mainEntity"] = EncryptedSharingFaqItems.Select(f => new Dictionary<string, object>
                {
                    ["@type"] = "Question",
                    ["name"] = f.Question,
                    ["acceptedAnswer"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Answer",
                        ["text"] = f.Answer
                    }
                }).ToArray()
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = new[]
                {
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "Encrypted sharing", ["item"] = $"{baseUrl}/features/encrypted-sharing" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildImportFromKeePassJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "WebPage",
                ["name"] = "Import from KeePass (.kdbx) to a cloud vault | PassKee",
                ["url"] = $"{baseUrl}/features/import-from-keepass",
                ["description"] = "Move your KeePass or KeePassXC .kdbx database to PassKee in a few clicks. Decrypted locally in your browser, synced across devices, and exportable back to .kdbx anytime. Free to use."
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "HowTo",
                ["name"] = "How to import your KeePass (.kdbx) file into PassKee",
                ["description"] = "Import a KeePass, KeePassXC, or KeePassDX .kdbx database into an encrypted PassKee cloud vault in three steps inside your browser.",
                ["step"] = new[]
                {
                    new Dictionary<string, object>
                    {
                        ["@type"] = "HowToStep",
                        ["position"] = 1,
                        ["name"] = "Locate your .kdbx file",
                        ["text"] = "Find the .kdbx database used by KeePass, KeePassXC, KeePassDX, Strongbox, or KeePassium. If your database uses an older format, open KeePass and choose File > Export > KeePass KDBX (2.x) to save a KDBX 3 or 4 file."
                    },
                    new Dictionary<string, object>
                    {
                        ["@type"] = "HowToStep",
                        ["position"] = 2,
                        ["name"] = "Open the import menu in your vault",
                        ["text"] = "Create a free PassKee account and save your Emergency Secret Key. Open your vault, click the three-dot Vault actions menu next to Current Vault in the sidebar, and choose Import (From KeePass .kdbx). On mobile, open the gear menu and tap Import (.kdbx)."
                    },
                    new Dictionary<string, object>
                    {
                        ["@type"] = "HowToStep",
                        ["position"] = 3,
                        ["name"] = "Unlock the file in your browser",
                        ["text"] = "Select KeePass as the provider, choose an optional destination directory (or leave Vault root), pick your .kdbx file, enter your Database password, and click Import. Your browser unlocks the database locally and saves an encrypted copy to your vault."
                    }
                }
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "FAQPage",
                ["mainEntity"] = ImportFromKeePassFaqItems.Select(f => new Dictionary<string, object>
                {
                    ["@type"] = "Question",
                    ["name"] = f.Question,
                    ["acceptedAnswer"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Answer",
                        ["text"] = f.Answer
                    }
                }).ToArray()
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = new[]
                {
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "Import from KeePass", ["item"] = $"{baseUrl}/features/import-from-keepass" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildImportFromChromeJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "WebPage",
                ["name"] = "Export and import passwords from Google Chrome | PassKee",
                ["url"] = $"{baseUrl}/features/import-from-chrome",
                ["description"] = "Move your saved passwords out of Google Chrome into a free, encrypted PassKee vault. Export your Chrome CSV, import it locally in your browser, and keep your logins synced across devices."
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "HowTo",
                ["name"] = "How to import your Chrome passwords into PassKee",
                ["description"] = "Export your saved logins from Google Chrome as a .csv file and import them locally in your browser into an encrypted PassKee vault in three steps.",
                ["step"] = new[]
                {
                    new Dictionary<string, object>
                    {
                        ["@type"] = "HowToStep",
                        ["position"] = 1,
                        ["name"] = "Export your passwords from Chrome",
                        ["text"] = "Open Chrome and go to Settings > Autofill and passwords > Google Password Manager > Settings > Export passwords, or enter chrome://password-manager/settings in the address bar. Confirm with your system password and save the .csv file to your computer."
                    },
                    new Dictionary<string, object>
                    {
                        ["@type"] = "HowToStep",
                        ["position"] = 2,
                        ["name"] = "Open the import menu in your vault",
                        ["text"] = "Create a free PassKee account, save your Emergency Secret Key, and open your vault. Click the three-dot Vault actions menu next to Current Vault in the sidebar and choose Import. On mobile, tap Import under Active Vault."
                    },
                    new Dictionary<string, object>
                    {
                        ["@type"] = "HowToStep",
                        ["position"] = 3,
                        ["name"] = "Select Google Chrome and pick the file",
                        ["text"] = "Choose Google Chrome from the provider list and click Next. Leave Vault root selected or pick a destination directory, choose your exported .csv file (up to 10 MB), and click Import. PassKee reads the entries in your browser and saves an encrypted copy to your vault."
                    }
                }
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "FAQPage",
                ["mainEntity"] = ImportFromChromeFaqItems.Select(f => new Dictionary<string, object>
                {
                    ["@type"] = "Question",
                    ["name"] = f.Question,
                    ["acceptedAnswer"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Answer",
                        ["text"] = f.Answer
                    }
                }).ToArray()
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = new[]
                {
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "Import from Chrome", ["item"] = $"{baseUrl}/features/import-from-chrome" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildPrivacyJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "WebPage",
                ["name"] = "Privacy policy | PassKee",
                ["url"] = $"{baseUrl}/privacy",
                ["description"] = "How PassKee handles your data: zero-knowledge encryption in your browser, minimal account metadata, Google Analytics disclosure, Nginx server logs, and permanent account deletion.",
                ["dateModified"] = "2026-12-09",
                ["publisher"] = new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/"
                }
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = new[]
                {
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "Privacy Policy", ["item"] = $"{baseUrl}/privacy" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildTermsJsonLd(string baseUrl)
    {
        var graph = new object[]
        {
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "WebPage",
                ["name"] = "Terms of service | PassKee",
                ["url"] = $"{baseUrl}/terms",
                ["description"] = "Terms of service for PassKee: free password manager with strict No Remote Reset, backup responsibility, private link sharing rules, acceptable use, and as-is disclaimer.",
                ["dateModified"] = "2026-12-09",
                ["publisher"] = new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/"
                }
            },
            new Dictionary<string, object>
            {
                ["@context"] = "https://schema.org",
                ["@type"] = "BreadcrumbList",
                ["itemListElement"] = new[]
                {
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                    new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "Terms of Service", ["item"] = $"{baseUrl}/terms" }
                }
            }
        };

        return JsonSerializer.Serialize(graph, JsonOptions);
    }

    public static string BuildAboutJsonLd(string baseUrl)
    {
        var document = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = new object[]
            {
                new Dictionary<string, object>
                {
                    ["@type"] = "AboutPage",
                    ["name"] = "About PassKee",
                    ["url"] = $"{baseUrl}/about",
                    ["mainEntity"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#software"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["@id"] = $"{baseUrl}/#organization",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["email"] = "mailto:support@passkee.org",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "SoftwareApplication",
                    ["@id"] = $"{baseUrl}/#software",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["applicationCategory"] = "SecurityApplication",
                    ["operatingSystem"] = "Web",
                    ["license"] = "https://www.apache.org/licenses/LICENSE-2.0",
                    ["codeRepository"] = "https://github.com/PassKee-org/Main",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    },
                    ["offers"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Offer",
                        ["price"] = "0",
                        ["priceCurrency"] = "USD"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "BreadcrumbList",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "About PassKee", ["item"] = $"{baseUrl}/about" }
                    }
                }
            }
        };

        return JsonSerializer.Serialize(document, JsonOptions);
    }

    public static readonly IReadOnlyList<ChangelogReleaseModel> ChangelogReleases =
    [
        new(
            Id: "release-2026-12-11",
            IsoDate: "2026-12-11",
            DisplayDate: "December 11, 2026",
            Title: "Open-source release and public trust pages",
            Summary: "PassKee's source code is now public on GitHub under the Apache 2.0 license. We also opened a Discord server for community support and published our legal and project pages.",
            Highlights:
            [
                new("Added",
                [
                    new("Published the full source code on "),
                    new("GitHub", "https://github.com/PassKee-org/Main", IsExternal: true),
                    new(" under the Apache 2.0 license so anyone can inspect the code or open issues.")
                ]),
                new("Added",
                [
                    new("Opened the PassKee "),
                    new("Discord", "https://discord.gg/xxJD3f9yA", IsExternal: true),
                    new(" community for support questions and feature feedback.")
                ]),
                new("Added",
                [
                    new("Published the "),
                    new("About", "/about"),
                    new(" page explaining how PassKee stays free with no ads and no data selling.")
                ]),
                new("Added",
                [
                    new("Published the "),
                    new("Privacy Policy", "/privacy"),
                    new(" and "),
                    new("Terms of Service", "/terms"),
                    new(" with clear details on analytics, temporary server logs, and permanent account deletion.")
                ])
            ],
            MaintenanceItems:
            [
                new("Improved",
                [
                    new("Set up "),
                    new("support@passkee.org", "mailto:support@passkee.org", IsCode: true),
                    new(" for private security reports and account deletion requests.")
                ])
            ],
            IsLatest: true),

        new(
            Id: "release-2026-12-08",
            IsoDate: "2026-12-08",
            DisplayDate: "December 8, 2026",
            Title: "Google Chrome CSV import and feature guides",
            Summary: "You can now move saved logins out of Google Chrome and other Chromium browsers directly inside your browser. We also added step-by-step guides for importing vaults and sharing private links.",
            Highlights:
            [
                new("Added",
                [
                    new("Added client-side CSV import for Google Chrome, Edge, Brave, Opera, and Vivaldi, with an option to import into the vault root or a specific folder.")
                ]),
                new("Added",
                [
                    new("Published the "),
                    new("Import from Chrome", "/features/import-from-chrome"),
                    new(" guide with export steps for desktop and mobile browsers, plus a reminder to delete the plain-text CSV file afterward.")
                ]),
                new("Added",
                [
                    new("Published the "),
                    new("Import from KeePass", "/features/import-from-keepass"),
                    new(" and "),
                    new("Encrypted Sharing", "/features/encrypted-sharing"),
                    new(" guides explaining what transfers over and how expiring links work.")
                ])
            ],
            MaintenanceItems:
            [
                new("Fixed",
                [
                    new("Handled special characters, quoted values, commas, and multi-line notes cleanly during CSV imports, and fell back to the website domain when an entry has no title.")
                ])
            ]),

        new(
            Id: "release-2026-12-07",
            IsoDate: "2026-12-07",
            DisplayDate: "December 7, 2026",
            Title: "Swiss Safe interface refresh and standalone password generator",
            Summary: "PassKee moved to a calmer, high-contrast interface across both the vault and public website. The password generator now has its own public page with passphrase support.",
            Highlights:
            [
                new("Improved",
                [
                    new("Refreshed the vault and public site with the Swiss Safe visual style, higher contrast, and cleaner credential rows, along with plainer security copy.")
                ]),
                new("Added",
                [
                    new("Launched the standalone "),
                    new("Password Generator", "/password-generator"),
                    new(" with Random Password and Passphrase modes, an option to exclude look-alike characters, and crack-time estimates.")
                ]),
                new("Added",
                [
                    new("Published the "),
                    new("Pricing", "/pricing"),
                    new(" page explaining PassKee's $0 model and how to export your vault at any time.")
                ])
            ],
            MaintenanceItems:
            [
                new("Improved",
                [
                    new("Updated mobile controls with clearer accessibility labels, visible keyboard focus, and a retry screen if a vault fails to load.")
                ])
            ]),

        new(
            Id: "release-2026-11-15",
            IsoDate: "2026-11-15",
            DisplayDate: "November 15, 2026",
            Title: "Mobile vault navigation and archive restore",
            Summary: "Browsing folders and entries on phones now uses a dedicated mobile layout that can be installed to your home screen. Archived entries can also be restored without recreating them.",
            Highlights:
            [
                new("Added",
                [
                    new("Built a dedicated mobile folder explorer with drill-down navigation and cleaner empty states for smaller screens.")
                ]),
                new("Added",
                [
                    new("Added installable web app (PWA) support with home-screen icons and updated app branding.")
                ]),
                new("Added",
                [
                    new("Added single and bulk restore for archived entries across desktop and mobile views.")
                ])
            ],
            MaintenanceItems:
            [
                new("Fixed",
                [
                    new("Fixed vault search so filtering works reliably while a specific folder is selected.")
                ])
            ]),

        new(
            Id: "release-2026-10-26",
            IsoDate: "2026-10-26",
            DisplayDate: "October 26, 2026",
            Title: "Initial web vault with KeePass backup and expiring links",
            Summary: "PassKee launched as a browser-encrypted password vault protected by a Master Password and a personal Emergency Secret Key. Every login, folder name, and attached file is encrypted on your device before syncing.",
            Highlights:
            [
                new("Added",
                [
                    new("Built encrypted vaults supporting 8 item types (Login, Secure Note, Card, Password, File, Database, SSH Key, and Server), custom fields, tags, emoji icons, drag-and-drop ordering, and encrypted file attachments up to 20 MB.")
                ]),
                new("Added",
                [
                    new("Separated credential View and Edit modes with one-click copy, built-in password and ID generators, folder moves, item duplication, and safe archiving when deleting folders.")
                ]),
                new("Added",
                [
                    new("Added in-browser KeePass (.kdbx) import and full encrypted .kdbx vault backup export so you can move your data offline at any time.")
                ]),
                new("Added",
                [
                    new("Added expiring private share links with 1 hour, 1 day, 7 days, or 30 days timers and an optional one-time view limit.")
                ]),
                new("Added",
                [
                    new("Published the "),
                    new("Security", "/security"),
                    new(" page explaining two-key protection, local encryption, and why PassKee cannot reset lost account keys.")
                ])
            ],
            MaintenanceItems:
            [
                new("Improved",
                [
                    new("Added 15-minute automatic inactivity lock (which closes open modals and clears memory), optional quick unlock while the current browser tab stays open, automatic clipboard clearing, and stricter session cookie protection.")
                ]),
                new("Fixed",
                [
                    new("Corrected KeePass backup format compatibility for exported vaults and ensured bulk-deleting archived items cleans up unused attachments.")
                ])
            ])
    ];

    public static string BuildChangelogJsonLd(string baseUrl)
    {
        var document = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = new object[]
            {
                new Dictionary<string, object>
                {
                    ["@type"] = "WebPage",
                    ["@id"] = $"{baseUrl}/changelog#webpage",
                    ["name"] = "Changelog | PassKee",
                    ["url"] = $"{baseUrl}/changelog",
                    ["description"] = "Product updates, new features, and fixes for PassKee, the free open-source web password manager.",
                    ["dateModified"] = "2026-12-11",
                    ["about"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#software"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["@id"] = $"{baseUrl}/#organization",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["email"] = "mailto:support@passkee.org",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "SoftwareApplication",
                    ["@id"] = $"{baseUrl}/#software",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["applicationCategory"] = "SecurityApplication",
                    ["operatingSystem"] = "Web",
                    ["license"] = "https://www.apache.org/licenses/LICENSE-2.0",
                    ["codeRepository"] = "https://github.com/PassKee-org/Main",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    },
                    ["offers"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Offer",
                        ["price"] = "0",
                        ["priceCurrency"] = "USD"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "BreadcrumbList",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "Changelog", ["item"] = $"{baseUrl}/changelog" }
                    }
                }
            }
        };

        return JsonSerializer.Serialize(document, JsonOptions);
    }

    public static readonly IReadOnlyList<CompareFaqItemModel> CompareOnePasswordFaqItems =
    [
        new(
            Id: "is-passkee-free-alternative",
            Question: "Is PassKee really a free alternative to 1Password?",
            Answer: "Yes. PassKee costs $0 with no paid tiers, no trial limits, no ads, and no data selling. Both managers use a Master Password and a personal Secret Key with encryption on your device, though PassKee is a web vault without native apps, browser autofill extensions, or team administration."),

        new(
            Id: "secret-key-comparison",
            Question: "How does PassKee's Emergency Secret Key compare to 1Password's Secret Key?",
            Answer: "Both work the same way: your device generates a long personal key that pairs with your password, so a leaked password alone cannot open your vault on a new device. PassKee never receives or stores your Emergency Secret Key, so save it during registration because we cannot reset or recover it."),

        new(
            Id: "browser-extension-or-mobile-app",
            Question: "Does PassKee have a browser extension or mobile app?",
            Answer: "No. PassKee currently runs as a web app in desktop and mobile browsers, and you can install it to a phone home screen as a web app, though you copy credentials manually from your vault. If automatic browser autofill or native desktop and mobile apps are essential for your daily routine, 1Password is the better choice today."),

        new(
            Id: "export-passwords-later",
            Question: "Can I export my passwords out of PassKee later?",
            Answer: "Yes. Open Vault actions and choose Backup at any time to export your entire vault, including folders, tags, and file attachments, into an encrypted KeePass (.kdbx) file. You can open that backup offline in KeePass, KeePassXC, or KeePassDX, or import it into another password manager."),

        new(
            Id: "how-passkee-is-funded",
            Question: "How is PassKee funded if there are no paid plans?",
            Answer: "Because encryption runs in your browser and our servers only store small encrypted records, hosting costs remain low. PassKee is maintained as an independent open-source project supported by optional community donations, with no ads and no data selling.")
    ];

    public static string BuildCompareOnePasswordJsonLd(string baseUrl)
    {
        var document = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = new object[]
            {
                new Dictionary<string, object>
                {
                    ["@type"] = "WebPage",
                    ["@id"] = $"{baseUrl}/compare/passkee-vs-1password#webpage",
                    ["name"] = "PassKee vs 1Password: Free Two-Key Alternative | PassKee",
                    ["url"] = $"{baseUrl}/compare/passkee-vs-1password",
                    ["description"] = "Compare PassKee (passkee.org) and 1Password. Both use a Master Password and Secret Key model. See where free, open-source PassKee fits and when 1Password is the better choice.",
                    ["about"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#software"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["@id"] = $"{baseUrl}/#organization",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["email"] = "mailto:support@passkee.org",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "SoftwareApplication",
                    ["@id"] = $"{baseUrl}/#software",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["applicationCategory"] = "SecurityApplication",
                    ["applicationSubCategory"] = "Password Manager",
                    ["operatingSystem"] = "Web",
                    ["license"] = "https://www.apache.org/licenses/LICENSE-2.0",
                    ["codeRepository"] = "https://github.com/PassKee-org/Main",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    },
                    ["offers"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Offer",
                        ["price"] = "0",
                        ["priceCurrency"] = "USD"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "FAQPage",
                    ["@id"] = $"{baseUrl}/compare/passkee-vs-1password#faq",
                    ["mainEntity"] = CompareOnePasswordFaqItems.Select(f => new Dictionary<string, object>
                    {
                        ["@type"] = "Question",
                        ["name"] = f.Question,
                        ["acceptedAnswer"] = new Dictionary<string, object>
                        {
                            ["@type"] = "Answer",
                            ["text"] = f.Answer
                        }
                    }).ToArray()
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "BreadcrumbList",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "PassKee vs 1Password", ["item"] = $"{baseUrl}/compare/passkee-vs-1password" }
                    }
                }
            }
        };

        return JsonSerializer.Serialize(document, JsonOptions);
    }

    public static readonly IReadOnlyList<CompareFaqItemModel> CompareKeePassXcFaqItems =
    [
        new(
            Id: "import-keepassxc-directly",
            Question: "Can I import my KeePassXC database directly into PassKee?",
            Answer: "Yes. Open Vault actions and choose Import to load a password-protected .kdbx database (KDBX 3 or KDBX 4, up to 100 MB) directly in your browser. Your device unlocks the file locally, preserves nested folders, tags, and file attachments, and encrypts everything with your vault key before syncing."),

        new(
            Id: "return-to-keepassxc-later",
            Question: "If I switch to PassKee, can I go back to KeePassXC later?",
            Answer: "Yes. Open Vault actions and choose Backup at any time to download an encrypted .kdbx file containing your folders, entries, tags, and file attachments. That backup opens offline in KeePassXC, KeePass, or KeePassDX without extra conversion."),

        new(
            Id: "cloud-vault-vs-local-privacy",
            Question: "Is a cloud vault as private as a local KeePassXC file?",
            Answer: "PassKee encrypts your logins, folders, and attachments on your device before syncing, so our servers only store encrypted records and cannot read your vault. Even so, a local KeePassXC file stays entirely offline with no server storing encrypted copies at all. You can read the full technical details on our Security page.",
            LinkText: "Security page",
            LinkHref: "/security"),

        new(
            Id: "key-files-or-yubikey",
            Question: "Does PassKee support KeePassXC key files or YubiKey?",
            Answer: "No. PassKee currently imports .kdbx databases protected by a master password only, and does not support key files or YubiKey challenge-response yet. If your KeePassXC database uses a key file or hardware key, export a temporary password-protected .kdbx copy first if you want to import it."),

        new(
            Id: "desktop-app-or-browser-extension",
            Question: "Does PassKee have a desktop app or browser extension like KeePassXC?",
            Answer: "No. PassKee runs as a web app in desktop and mobile browsers, and you copy credentials from your vault manually. If you need a native desktop program with an official browser autofill extension, KeePassXC is the better option today.")
    ];

    public static string BuildCompareKeePassXcJsonLd(string baseUrl)
    {
        var document = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = new object[]
            {
                new Dictionary<string, object>
                {
                    ["@type"] = "WebPage",
                    ["@id"] = $"{baseUrl}/compare/passkee-vs-keepassxc#webpage",
                    ["name"] = "PassKee vs KeePassXC: Cloud Vault vs Local File | PassKee",
                    ["url"] = $"{baseUrl}/compare/passkee-vs-keepassxc",
                    ["description"] = "Compare PassKee (passkee.org) and KeePassXC. Both are free, open-source, and support .kdbx files. See when built-in cloud sync fits better than a local offline database.",
                    ["about"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#software"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["@id"] = $"{baseUrl}/#organization",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["email"] = "mailto:support@passkee.org",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "SoftwareApplication",
                    ["@id"] = $"{baseUrl}/#software",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["applicationCategory"] = "SecurityApplication",
                    ["applicationSubCategory"] = "Password Manager",
                    ["operatingSystem"] = "Web",
                    ["license"] = "https://www.apache.org/licenses/LICENSE-2.0",
                    ["codeRepository"] = "https://github.com/PassKee-org/Main",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    },
                    ["offers"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Offer",
                        ["price"] = "0",
                        ["priceCurrency"] = "USD"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "FAQPage",
                    ["@id"] = $"{baseUrl}/compare/passkee-vs-keepassxc#faq",
                    ["mainEntity"] = CompareKeePassXcFaqItems.Select(f => new Dictionary<string, object>
                    {
                        ["@type"] = "Question",
                        ["name"] = f.Question,
                        ["acceptedAnswer"] = new Dictionary<string, object>
                        {
                            ["@type"] = "Answer",
                            ["text"] = f.Answer
                        }
                    }).ToArray()
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "BreadcrumbList",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "PassKee vs KeePassXC", ["item"] = $"{baseUrl}/compare/passkee-vs-keepassxc" }
                    }
                }
            }
        };

        return JsonSerializer.Serialize(document, JsonOptions);
    }

    public static readonly IReadOnlyList<CompareFaqItemModel> CompareBitwardenFaqItems =
    [
        new(
            Id: "security-difference-two-key",
            Question: "What is the main security difference between PassKee and Bitwarden?",
            Answer: "PassKee requires two keys by default: your Master Password plus a personal Emergency Secret Key generated on your device, so an offline attack against stolen vault data needs both keys. Bitwarden encrypts vaults with a single Master Password and protects account sign-in with optional 2FA. Read more on our Security page.",
            LinkText: "Security page",
            LinkHref: "/security"),

        new(
            Id: "completely-free-vs-freemium",
            Question: "Is PassKee completely free compared to Bitwarden's freemium model?",
            Answer: "Yes. PassKee costs $0 with no paid tiers, no trial timers, and no features locked behind an upgrade. Bitwarden includes a free personal plan and charges for Premium features such as built-in TOTP codes, encrypted file attachments, and Family or Business plans. See our Pricing page for full details.",
            LinkText: "Pricing page",
            LinkHref: "/pricing"),

        new(
            Id: "browser-extensions-and-mobile-apps",
            Question: "Does PassKee have browser extensions and mobile apps like Bitwarden?",
            Answer: "No. PassKee currently runs as a web app in desktop and mobile browsers, and you copy credentials manually from your vault. If automatic browser autofill and native desktop or mobile apps are essential for your daily routine, Bitwarden is the better choice today."),

        new(
            Id: "export-standard-format",
            Question: "Can I export my passwords from PassKee in a standard format?",
            Answer: "Yes. Open Vault actions and choose Backup at any time to download your entire vault, including folders, tags, and file attachments, as an encrypted KeePass (.kdbx) file. That backup opens offline in KeePass, KeePassXC, or KeePassDX."),

        new(
            Id: "open-source-like-bitwarden",
            Question: "Is PassKee open source like Bitwarden?",
            Answer: "Yes. PassKee's full source code is published on GitHub under the Apache 2.0 license, while Bitwarden is published under GPLv3 and AGPLv3. You can inspect the repository, open issues, or read more about the project on our About page.",
            LinkText: "About page",
            LinkHref: "/about")
    ];

    public static string BuildCompareBitwardenJsonLd(string baseUrl)
    {
        var document = new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org",
            ["@graph"] = new object[]
            {
                new Dictionary<string, object>
                {
                    ["@type"] = "WebPage",
                    ["@id"] = $"{baseUrl}/compare/passkee-vs-bitwarden#webpage",
                    ["name"] = "PassKee vs Bitwarden: Two-Key Vault vs Freemium Suite | PassKee",
                    ["url"] = $"{baseUrl}/compare/passkee-vs-bitwarden",
                    ["description"] = "Compare PassKee (passkee.org) and Bitwarden. Both are open-source password managers with free tiers. See how PassKee's two-key model and .kdbx backups compare to Bitwarden's apps and autofill.",
                    ["about"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#software"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "Organization",
                    ["@id"] = $"{baseUrl}/#organization",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["email"] = "mailto:support@passkee.org",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "SoftwareApplication",
                    ["@id"] = $"{baseUrl}/#software",
                    ["name"] = "PassKee",
                    ["url"] = $"{baseUrl}/",
                    ["applicationCategory"] = "SecurityApplication",
                    ["applicationSubCategory"] = "Password Manager",
                    ["operatingSystem"] = "Web",
                    ["license"] = "https://www.apache.org/licenses/LICENSE-2.0",
                    ["codeRepository"] = "https://github.com/PassKee-org/Main",
                    ["sameAs"] = new[]
                    {
                        "https://github.com/PassKee-org",
                        "https://discord.gg/xxJD3f9yA"
                    },
                    ["publisher"] = new Dictionary<string, object>
                    {
                        ["@id"] = $"{baseUrl}/#organization"
                    },
                    ["offers"] = new Dictionary<string, object>
                    {
                        ["@type"] = "Offer",
                        ["price"] = "0",
                        ["priceCurrency"] = "USD"
                    }
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "FAQPage",
                    ["@id"] = $"{baseUrl}/compare/passkee-vs-bitwarden#faq",
                    ["mainEntity"] = CompareBitwardenFaqItems.Select(f => new Dictionary<string, object>
                    {
                        ["@type"] = "Question",
                        ["name"] = f.Question,
                        ["acceptedAnswer"] = new Dictionary<string, object>
                        {
                            ["@type"] = "Answer",
                            ["text"] = f.Answer
                        }
                    }).ToArray()
                },
                new Dictionary<string, object>
                {
                    ["@type"] = "BreadcrumbList",
                    ["itemListElement"] = new[]
                    {
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 1, ["name"] = "PassKee", ["item"] = $"{baseUrl}/" },
                        new Dictionary<string, object> { ["@type"] = "ListItem", ["position"] = 2, ["name"] = "PassKee vs Bitwarden", ["item"] = $"{baseUrl}/compare/passkee-vs-bitwarden" }
                    }
                }
            }
        };

        return JsonSerializer.Serialize(document, JsonOptions);
    }
}
