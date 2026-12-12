using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts.CompareOnePassword;

public partial class CompareOnePasswordFaqBlock
{
    private IReadOnlyList<CompareFaqItemModel> FaqItems => LandingContentData.CompareOnePasswordFaqItems;
}
