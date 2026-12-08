using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts;

public partial class EncryptedSharingFaqBlock
{
    private IReadOnlyList<EncryptedSharingFaqItemModel> FaqItems => LandingContentData.EncryptedSharingFaqItems;
}
