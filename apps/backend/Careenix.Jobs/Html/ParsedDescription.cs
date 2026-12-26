using Careenix.Data.ValueObjects;

namespace Careenix.Jobs.Html;

public record ParsedDescription(ICollection<DescriptionBlock> Blocks, string PlainText);
