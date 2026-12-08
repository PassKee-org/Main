using Microsoft.AspNetCore.Components;
using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages;

public partial class EncryptedSharingLandingPage
{
    [CascadingParameter]
    private HttpContext? HttpContext { get; set; }

    private string BaseUrl =>
        HttpContext?.Request.Host.HasValue == true
            ? $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host.Value}"
            : "https://passkee.org";

    private string CanonicalUrl => $"{BaseUrl}/features/encrypted-sharing";

    private string JsonLd => LandingContentData.BuildEncryptedSharingJsonLd(BaseUrl);
}
