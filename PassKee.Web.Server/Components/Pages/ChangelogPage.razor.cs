using PassKee.Web.Server.Models;
using PassKee.Web.Server.Seo;

namespace PassKee.Web.Server.Components.Pages;

public partial class ChangelogPage
{
    private const string BaseUrl = SearchIndexingPolicy.CanonicalBaseUrl;

    private string CanonicalUrl => $"{BaseUrl}/changelog";

    private string JsonLd => LandingContentData.BuildChangelogJsonLd(BaseUrl);

    private static IReadOnlyList<ChangelogReleaseModel> Releases => LandingContentData.ChangelogReleases;
}
