

namespace Careenix.Jobs.Common;

public record ScrapeResult(int Seen, int Added, int Updated, int Skipped = 0);
