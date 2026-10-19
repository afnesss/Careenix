using System.Text.RegularExpressions;
using AngleSharp.Dom;
using Careenix.Data.ValueObjects;
using Careenix.Jobs.Html;
using Microsoft.Extensions.Logging;

namespace Careenix.Jobs.Sources.CoolJobs;

public class CoolJobsDescriptionParser(ILogger<CoolJobsDescriptionParser> logger)
{
    public ParsedDescription Parse(IElement? bodyHtml, string? additionalWarning)
    {
        if (bodyHtml is null)
        {
            logger.LogWarning("CoolJobs vacancy page has no description body.");
            return new ParsedDescription([], string.Empty);
        }

        var paragraphs = bodyHtml.Children
            .Where(c => c.TagName == "P")
            .Where(p =>
            {
                var text = p.TextContent.Trim();
                return text.Length > 0 && !text.StartsWith("#LI-"); ;
            }).ToList();

        var document = bodyHtml.Owner!;
        ICollection<string> lines = [];
        foreach (var p in paragraphs)
        {
            foreach (var br in p.QuerySelectorAll("br").ToArray())
                br.Replace(document.CreateTextNode("\n"));

            foreach (var strong in p.QuerySelectorAll("strong").ToArray())
                strong.Replace(document.CreateTextNode($"\u0002{strong.TextContent}\u0003"));

            foreach (var line in p.TextContent
                .Replace('\u00A0', ' ')
                .Split('\n')
                .Select(l => l.Trim())
                .Where(l => l.Length > 0))
            {
                lines.Add(line);
            }
        }

        ICollection<DescriptionBlock> blocks = [];
        ICollection<string> pendingListItems = [];

        if (!string.IsNullOrWhiteSpace(additionalWarning))
        {
            blocks.Add(new DescriptionBlock { Type = "warning", Text = additionalWarning });
        }

        void SaveListItems()
        {
            if (pendingListItems.Count > 0)
            {
                blocks.Add(new DescriptionBlock { Type = "list", Items = pendingListItems.ToArray() });
                pendingListItems = [];
            }
        }

        foreach (var line in lines)
        {
            if (line.StartsWith("-"))
            {
                pendingListItems.Add(line[2..].Trim());
                continue;
            }

            SaveListItems();

            var match = Regex.Match(line, @"^.{0,3}\u0002(.+)\u0003$");
            if (match.Success)
            {
                blocks.Add(new DescriptionBlock { Type = "heading", Text = match.Groups[1].Value.Trim() });
            }
            else
            {
                var text = line.Replace("\u0002", "").Replace("\u0003", "");
                blocks.Add(new DescriptionBlock { Type = "paragraph", Text = text });
            }
        }
        SaveListItems();
        var plainText = string.Join('\n', blocks.SelectMany(b => b.Items ?? [b.Text!]));

        return new ParsedDescription(blocks, plainText);
    }
}