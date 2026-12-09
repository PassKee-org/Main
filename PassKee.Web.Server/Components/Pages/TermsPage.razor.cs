using PassKee.Web.Server.Models;
using PassKee.Web.Server.Seo;

namespace PassKee.Web.Server.Components.Pages;

public partial class TermsPage
{
    private const string BaseUrl = SearchIndexingPolicy.CanonicalBaseUrl;

    private string CanonicalUrl => $"{BaseUrl}/terms";

    private string JsonLd => LandingContentData.BuildTermsJsonLd(BaseUrl);
}
