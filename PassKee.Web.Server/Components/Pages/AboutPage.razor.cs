using PassKee.Web.Server.Models;
using PassKee.Web.Server.Seo;

namespace PassKee.Web.Server.Components.Pages;

public partial class AboutPage
{
    private const string BaseUrl = SearchIndexingPolicy.CanonicalBaseUrl;

    private string CanonicalUrl => $"{BaseUrl}/about";

    private string JsonLd => LandingContentData.BuildAboutJsonLd(BaseUrl);
}
