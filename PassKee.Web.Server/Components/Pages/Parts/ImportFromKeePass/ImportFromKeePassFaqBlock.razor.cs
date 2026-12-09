using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts.ImportFromKeePass;

public partial class ImportFromKeePassFaqBlock
{
    private IReadOnlyList<ImportFromKeePassFaqItemModel> FaqItems => LandingContentData.ImportFromKeePassFaqItems;
}
