using System.Text.RegularExpressions;
using Careenix.Data.Common;

namespace Careenix.Data.Constants;

public static class CityNames
{
    private static readonly Regex DistrictPattern = new(@"\s+\d+(-.*)?$", RegexOptions.Compiled);

    public static readonly Dictionary<string, CityName> ByCanonical = new()
    {
        ["Prague"] = new("Praha", ["Prag", "Praga", "Прага"]),
        ["Brno"] = new("Brno", ["Brünn", "Брно"]),
        ["Ostrava"] = new("Ostrava", ["Острава"]),
        ["Plzeň"] = new("Plzeň", ["Pilsen", "Пльзень"]),
        ["Olomouc"] = new("Olomouc", ["Olmütz", "Оломоуць"]),
        ["Liberec"] = new("Liberec", ["Reichenberg", "Ліберець"]),
        ["České Budějovice"] = new("České Budějovice", ["Budweis", "Ческе-Будейовіце"]),
        ["Karlovy Vary"] = new("Karlovy Vary", ["Karlsbad", "Карлові Вари"]),
        ["Ústí nad Labem"] = new("Ústí nad Labem", ["Aussig", "Усті-над-Лабем"]),

        ["Bratislava"] = new("Bratislava", ["Pressburg", "Братислава"]),
        ["Košice"] = new("Košice", ["Kaschau", "Кошиці"]),

        ["Berlin"] = new("Berlín", ["Берлін"]),
        ["Munich"] = new("Mnichov", ["München", "Мюнхен"]),
        ["Hamburg"] = new("Hamburk", ["Гамбург"]),
        ["Frankfurt am Main"] = new("Frankfurt nad Mohanem", ["Frankfurt", "Франкфурт-на-Майні"]),
        ["Cologne"] = new("Kolín nad Rýnem", ["Köln", "Кельн"]),
        ["Düsseldorf"] = new("Düsseldorf", ["Дюссельдорф"]),
        ["Stuttgart"] = new("Stuttgart", ["Штутгарт"]),
        ["Karlsruhe"] = new("Karlsruhe", ["Карлсруе"]),
        ["Aachen"] = new("Cáchy", ["Аахен"]),
        ["Hanover"] = new("Hannover", ["Ганновер"]),
        ["Nuremberg"] = new("Norimberk", ["Nürnberg", "Нюрнберг"]),
        ["Freiburg im Breisgau"] = new("Freiburg im Breisgau", ["Freiburg", "Фрайбург"]),
        ["Bremen"] = new("Brémy", ["Бремен"]),
        ["Leipzig"] = new("Lipsko", ["Лейпциг"]),
        ["Mainz"] = new("Mohuč", ["Майнц"]),
        ["Augsburg"] = new("Augsburg", ["Augšpurk", "Аугсбург"]),
        ["Dresden"] = new("Drážďany", ["Дрезден"]),
        ["Regensburg"] = new("Řezno", ["Регенсбург"]),

        ["Vienna"] = new("Vídeň", ["Wien", "Відень"]),
        ["Graz"] = new("Graz", ["Štýrský Hradec", "Грац"]),

        ["Warsaw"] = new("Varšava", ["Warszawa", "Варшава"]),
        ["Krakow"] = new("Krakov", ["Kraków", "Cracow", "Краків"]),
        ["Wrocław"] = new("Vratislav", ["Wroclaw", "Breslau", "Вроцлав"]),
        ["Poznań"] = new("Poznaň", ["Posen", "Познань"]),
        ["Gdańsk"] = new("Gdaňsk", ["Danzig", "Гданськ"]),
        ["Łódź"] = new("Lodž", ["Lodz", "Лодзь"]),
        ["Szczecin"] = new("Štětín", ["Stettin", "Щецин"]),
        ["Gdynia"] = new("Gdyně", ["Гдиня"]),
        ["Katowice"] = new("Katovice", ["Катовиці"]),

        ["Zurich"] = new("Curych", ["Zürich", "Цюрих"]),
        ["London"] = new("Londýn", ["Лондон"]),
        ["Paris"] = new("Paříž", ["Париж"]),
    };

    public static readonly Dictionary<string, string> ByAnyName = NormalizedCity(ByCanonical);

    public static Dictionary<string, string> NormalizedCity(Dictionary<string, CityName> dictionary)
    {
        var normalized = new Dictionary<string, string>();

        foreach (var (key, name) in dictionary)
        {
            normalized[TextNormalizer.Normalize(key)] = key;
            normalized[TextNormalizer.Normalize(name.Cs)] = key;
            foreach (var alias in name.Aliases)
            {
                normalized[TextNormalizer.Normalize(alias)] = key;
            }
        }
        return normalized;
    }

    public static string[] ToCanonical(string[] cities) =>
    [
        .. cities
            .Select(c => DistrictPattern.Replace(c, string.Empty).Trim())
            .Where(c => c.Length > 0)
            .Select(c => ByAnyName.TryGetValue(TextNormalizer.Normalize(c), out var canonical) ? canonical : c)
            .Distinct()
    ];
}

public record CityName(string Cs, string[] Aliases);
