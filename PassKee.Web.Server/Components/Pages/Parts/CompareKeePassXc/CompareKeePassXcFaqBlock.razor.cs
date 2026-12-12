using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts.CompareKeePassXc;

public partial class CompareKeePassXcFaqBlock
{
    private IReadOnlyList<CompareFaqItemModel> FaqItems => LandingContentData.CompareKeePassXcFaqItems;

    private static (string Before, string? LinkText, string? LinkHref, string After) SplitAnswer(CompareFaqItemModel item)
    {
        if (string.IsNullOrEmpty(item.LinkText) || string.IsNullOrEmpty(item.LinkHref))
        {
            return (item.Answer, null, null, string.Empty);
        }

        var index = item.Answer.IndexOf(item.LinkText, StringComparison.Ordinal);
        if (index < 0)
        {
            return (item.Answer, null, null, string.Empty);
        }

        return (
            item.Answer[..index],
            item.LinkText,
            item.LinkHref,
            item.Answer[(index + item.LinkText.Length)..]);
    }
}
