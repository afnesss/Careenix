using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using Careenix.Data.ValueObjects;

namespace Careenix.Jobs.Html;

public class DescriptionParser(HtmlParser parser)
{
  public ParsedDescription Parse(string? html)
  {
    if (string.IsNullOrWhiteSpace(html))
    {
      return new ParsedDescription([], string.Empty);
    }
    var document = parser.ParseDocument(html);

    foreach (var br in document.QuerySelectorAll("br").ToArray())
      br.Replace(document.CreateTextNode(" "));

    List<DescriptionBlock> blocks = [];

    RecursiveNodeParser(document.Body!.Children, blocks);

    var textContent = document.Body.TextContent.Replace('\u00A0', ' ').Trim();

    if (blocks.Count == 0 && !string.IsNullOrWhiteSpace(textContent))
    {
      blocks.Add(new DescriptionBlock { Type = "paragraph", Text = textContent });
    }

    var plainText = string.Join('\n', blocks.SelectMany(b => b.Items ?? [b.Text!]));

    return new ParsedDescription(blocks, plainText);
  }

  private void RecursiveNodeParser(IEnumerable<IElement> nodes, List<DescriptionBlock> blocks)
  {
    foreach (var node in nodes)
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
          var boldChildren = node.Children.Where(c => c.TagName is "STRONG" or "B").ToArray();
          var isFullyBold = boldChildren.Length == 1
            && boldChildren[0].TextContent.Replace('\u00A0', ' ').Trim() == text;

          blocks.Add(new DescriptionBlock { Type = isFullyBold ? "heading" : "paragraph", Text = text });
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
        default:
          if (node.Children.Length > 0)
            RecursiveNodeParser(node.Children, blocks);
          break;
      }
    }

  }
}
