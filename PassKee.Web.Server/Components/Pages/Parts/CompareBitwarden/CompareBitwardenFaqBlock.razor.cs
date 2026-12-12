using PassKee.Web.Server.Models;

namespace PassKee.Web.Server.Components.Pages.Parts.CompareBitwarden;

public partial class CompareBitwardenFaqBlock
{
    private IReadOnlyList<CompareFaqItemModel> FaqItems => LandingContentData.CompareBitwardenFaqItems;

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
