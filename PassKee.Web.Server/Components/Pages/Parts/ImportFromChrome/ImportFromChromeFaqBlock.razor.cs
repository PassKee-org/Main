using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts.ImportFromChrome;

public partial class ImportFromChromeFaqBlock
{
    private IReadOnlyList<ImportFromChromeFaqItemModel> FaqItems => LandingContentData.ImportFromChromeFaqItems;
}
