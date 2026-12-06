using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts;

public partial class PricingFaqBlock
{
    private IReadOnlyList<PricingFaqItemModel> FaqItems => LandingContentData.PricingFaqItems;
}
