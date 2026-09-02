using AngleSharp.Html.Parser;
using Careenix.Data.Entities;

namespace Careenix.Jobs.Html;

public class DescriptionParser
{

  public record ParsedDescription(ICollection<DescriptionBlock> Blocks, string PlainText);
  private static readonly HtmlParser Parser = new();

  public ParsedDescription Parse(string? html)
  {
    if (string.IsNullOrWhiteSpace(html))
    {
      return new ParsedDescription([], string.Empty);
    }
    var document = Parser.ParseDocument(html);

    foreach (var br in document.QuerySelectorAll("br").ToArray())
      br.Replace(document.CreateTextNode(" "));

    List<DescriptionBlock> blocks = [];

    foreach (var node in document.Body!.Children)
    {
      var text = node.TextContent.Replace('\u00A0', ' ').Trim();
      if (text.Length == 0)
      {
        continue;
      }

      switch (node.TagName.ToLowerInvariant())
      {
        case "h1" or "h2" or "h3":
          blocks.Add(new DescriptionBlock { Type = "heading", Text = text });
          break;
        case "p":
          blocks.Add(new DescriptionBlock { Type = "paragraph", Text = text });
          break;
        case "ul" or "ol":
          var items = node.Children.Where(c => c.TagName == "LI")
          .Select(li => li.TextContent.Replace('\u00A0', ' ').Trim())
          .Where(t => t.Length > 0)
          .ToArray();

          if (items.Length == 0)
          {
            break;
          }
          blocks.Add(new DescriptionBlock { Type = "list", Items = items });

          break;
      }
    }
    var plainText = string.Join('\n', blocks.SelectMany(b => b.Items ?? [b.Text!]));

    return new ParsedDescription(blocks, plainText);
  }
}
