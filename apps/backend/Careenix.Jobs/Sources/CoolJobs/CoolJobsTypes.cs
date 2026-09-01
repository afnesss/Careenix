namespace Careenix.Jobs.Sources.CoolJobs;

public record CoolJobsPage(
  string Html,
  string? NextData
);

public record CoolJobsOffer(
  string Id,
  string Title,
  string Salary,
  string Location,
  string? HomeOfficeProcents,
  string StartDate
);
/* 
1. zjistit jak parsovat vice lokaci najednou, jestli predelat sloupec na seznam (pole), nebo to nechat na AI, nebo napsat vlastni parser
2. kolik procent budeme ukladat u home office - nebo mozna realne psat procenta home office, 
a jen pro hodnoty 0 a 100 psat "onsite"/"remote", pro 40-60 psat "hybrid" avse ostatni jako procenta
3. jestli pridat novy sloupec pro start (datum zacatku), nebo to jen zapsat do popisu (myslim ze popis staci, nebo treba rovnou pridat info do typu kontraktu)
4. nejdriv ziskat cely seznam vakanci - a pak projit cely seznam a ke kazde polozce dotahnout detail? nebo je lepsi nejdriv ziskat jen id vsech vakanci a pak projit vsechna id?
5. jak ukladat kategorii a jestli je potreba do kategorie pridat i nazev (!! tohle je dulezite i pro ostatni zdroje vakanci)
6. zkontrolovat kolik je tam celkem vakanci a jestli na hlavni strance jsou opravdu vsechny, ktere vidim
7. mozna ukladat i data z cerveneho odznaku (badge)
8. podivat se, jestli nekde neni datum publikace
*/