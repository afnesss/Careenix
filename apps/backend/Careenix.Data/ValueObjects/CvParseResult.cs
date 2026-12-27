namespace Careenix.Data.ValueObjects;

public class CvParseResult
{
    public CvPersonal Personal { get; set; } = new();
    public CvContent Content { get; set; } = new();
}
