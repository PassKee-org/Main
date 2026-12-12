using PassKee.Web.Server.Models;
using PassKee.Web.Server.Seo;

namespace PassKee.Web.Server.Components.Pages;

public partial class CompareOnePasswordPage
{
    private string CanonicalBaseUrl => SearchIndexingPolicy.CanonicalBaseUrl;

    private string CanonicalUrl => $"{CanonicalBaseUrl}/compare/passkee-vs-1password";

    private string JsonLd => LandingContentData.BuildCompareOnePasswordJsonLd(CanonicalBaseUrl);
}
