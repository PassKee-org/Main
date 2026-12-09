using PassKee.Web.Server.Models;
using PassKee.Web.Server.Seo;

namespace PassKee.Web.Server.Components.Pages;

public partial class PrivacyPage
{
    private const string BaseUrl = SearchIndexingPolicy.CanonicalBaseUrl;

    private string CanonicalUrl => $"{BaseUrl}/privacy";

    private string JsonLd => LandingContentData.BuildPrivacyJsonLd(BaseUrl);
}
