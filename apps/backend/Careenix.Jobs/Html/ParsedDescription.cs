using Careenix.Data.Objects;

namespace Careenix.Jobs.Html;

public record ParsedDescription(ICollection<DescriptionBlock> Blocks, string PlainText);
