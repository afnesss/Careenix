using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Careenix.Jobs.Sources.Jobspin;

public class JobspinReader
{
  public ICollection<JobspinOffer> ReadJobspinOffers(string xmlString)
  {
    var fixedXml = Regex.Replace(xmlString, "\"(xmlns:)", "\" xmlns:");

    XNamespace content = "http://purl.org/rss/1.0/modules/content/";
    XNamespace job_listing = "https://www.jobspin.cz";

    var document = XDocument.Parse(fixedXml);

    return document.Descendants("item")
      .Select(item => new JobspinOffer(
        item.Element("guid")!.Value,
        item.Element("title")!.Value,
        item.Element("guid")!.Value,
        item.Element(job_listing + "company")?.Value,
        item.Element(job_listing + "location")?.Value,
        item.Element(content + "encoded")?.Value,
        DateTimeOffset.Parse(item.Element("pubDate")!.Value, CultureInfo.InvariantCulture),
        item.Element("enclosure")?.Attribute("url")?.Value
      )).ToList();
  }
}