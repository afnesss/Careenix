using Careenix.Business.Errors;
using Careenix.Business.Exceptions;
using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace Careenix.Business.Services.Implementations;

public sealed class CvTextExtractor : ICvTextExtractor
{
    private const int MaxPages = 5;
    private const int MinTextLength = 100;
    public string Extract(Stream stream)
    {
        var header = new byte[5];
        try
        {
            stream.ReadExactly(header);
        }
        catch (EndOfStreamException)
        {
            throw new HandledException(ErrorCodes.Cv.InvalidFileType);
        }

        if (!header.AsSpan().SequenceEqual("%PDF-"u8))
        {
            throw new HandledException(ErrorCodes.Cv.InvalidFileType);
        }

        stream.Position = 0;
        using var document = OpenDocument(stream);

        if (document.NumberOfPages > MaxPages)
        {
            throw new HandledException(ErrorCodes.Cv.TooManyPages);
        }
        List<string> pages = [];
        foreach (var page in document.GetPages())
        {
            pages.Add(ContentOrderTextExtractor.GetText(page));
        }
        string text = string.Join("\n\n", pages);

        if (text.Trim().Length < MinTextLength)
        {
            throw new HandledException(ErrorCodes.Cv.ScannedPdf);
        }
        return text;
    }

    private static PdfDocument OpenDocument(Stream stream)
    {
        try
        {
            return PdfDocument.Open(stream);
        }
        catch
        {
            throw new HandledException(ErrorCodes.Cv.InvalidFileType);
        }
    }

}
