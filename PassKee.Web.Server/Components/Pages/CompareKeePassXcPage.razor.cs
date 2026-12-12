using PassKee.Web.Server.Models;
using PassKee.Web.Server.Seo;

namespace PassKee.Web.Server.Components.Pages;

public partial class CompareKeePassXcPage
{
    private string CanonicalBaseUrl => SearchIndexingPolicy.CanonicalBaseUrl;

    private string CanonicalUrl => $"{CanonicalBaseUrl}/compare/passkee-vs-keepassxc";

    private string JsonLd => LandingContentData.BuildCompareKeePassXcJsonLd(CanonicalBaseUrl);
}
