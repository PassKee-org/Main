using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts.PasswordGenerator;

public partial class PasswordGeneratorFaqBlock
{
    private IReadOnlyList<PasswordGeneratorFaqItemModel> FaqItems => LandingContentData.PasswordGeneratorFaqItems;
}
