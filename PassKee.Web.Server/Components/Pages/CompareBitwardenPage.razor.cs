using PassKee.Web.Server.Models;
using PassKee.Web.Server.Seo;

namespace PassKee.Web.Server.Components.Pages;

public partial class CompareBitwardenPage
{
    private string CanonicalBaseUrl => SearchIndexingPolicy.CanonicalBaseUrl;

    private string CanonicalUrl => $"{CanonicalBaseUrl}/compare/passkee-vs-bitwarden";

    private string JsonLd => LandingContentData.BuildCompareBitwardenJsonLd(CanonicalBaseUrl);
}
