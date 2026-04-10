using IMDBImport;
using IMDBImport.IMDBImport;
using Microsoft.Data.SqlClient;
using System.Diagnostics;

Console.WriteLine("IMDB Import");

// ============================================================
// VIGTIGT – rækkefølge for import pga. foreign keys:
//   1. title_types   (allerede i DB / manuelt)
//   2. genres        (allerede i DB / manuelt)
//   3. professions   (allerede i DB / manuelt)
//   4. titles        (title.basics.tsv)
//   5. title_genres  (title.basics.tsv – samme fil, kald efter titles)
//   6. names         (name.basics.tsv)
//   7. name_professions (name.basics.tsv – samme fil, kald efter names)
//   8. name_known_for   (name.basics.tsv – samme fil, kald efter names + titles)
//   9. title_directors + title_writers (title.crew.tsv)
// ============================================================

SqlConnection sqlConn = new SqlConnection(
    "Server=localhost;Database=IMDB;Integrated security=True;" +
    "Trusted_Connection=True;TrustServerCertificate=True;");
sqlConn.Open();

IInserter inserter = new BulkInserter();
Stopwatch stopwatch = Stopwatch.StartNew();


// skift fil sti
string titlesFilePath = @"C:\Users\olive\Desktop\skole\filer\title.basics.tsv";
//string namesFilePath = @"C:\Users\olive\Desktop\skole\filer\name.basics.tsv";
//string crewFilePath = @"C:\Users\olive\Desktop\skole\filer\title.crew.tsv";

// du skriver inden i take() hvor mange linjer den skal læse, min gamer pc tager 10_000_000, 
// når den er kørt så skifter du skip(1) til at være det antal du har i take plus den ene vi har i forvejen, 
// første gang er skip(1) take(1_000_000) 
// næste er skip(1_000_001) take(1_000_000)
// næste er skip(2_000_001) take(1_000_000)
// når den har læst hele filen så udkommenter hele denne bid kode plus din path oven over
// skift over til næste path oven over, og gå videre til name.basics.tsv neden under koden. 

//============================================================
// title.basics.tsv  →  titles + title_genres
// Skift Skip(...) for at importere næste 1.000.000 rækker
//============================================================

List<Title_Model> movies = new List<Title_Model>();
foreach (string line in File.ReadLines(titlesFilePath).Skip(1).Take(1_000_000))
{
    string[] parts = line.Split('\t');
    if (parts.Length >= 9)
        movies.Add(new Title_Model(parts));
    else
        Console.WriteLine("Ugyldig linje: " + line);
}
stopwatch.Stop();
Console.WriteLine("Læst fra fil: " + stopwatch.ElapsedMilliseconds + " ms");
stopwatch.Restart();

inserter.InsertTitles(movies, sqlConn);
Console.WriteLine("Inserted titles: " + stopwatch.ElapsedMilliseconds + " ms");
stopwatch.Restart();

inserter.InsertTitleGenres(movies, sqlConn);
Console.WriteLine("Inserted title_genres: " + stopwatch.ElapsedMilliseconds + " ms");
stopwatch.Restart();

// ============================================================
//  name.basics.tsv  →  names + name_professions + name_known_for
//  Skift Skip(...) for at importere næste 1.000.000 rækker
// ============================================================


//List<Name_Model> names = new List<Name_Model>();
//foreach (string line in File.ReadLines(namesFilePath).Skip(1).Take(1_000_000))
//{
//    string[] parts = line.Split('\t');
//    if (parts.Length >= 6)
//        names.Add(new Name_Model(parts));
//    else
//        Console.WriteLine("Ugyldig linje: " + line);
//}
//stopwatch.Stop();
//Console.WriteLine("Læst fra fil: " + stopwatch.ElapsedMilliseconds + " ms");
//stopwatch.Restart();

//inserter.InsertNames(names, sqlConn);
//Console.WriteLine("Inserted names: " + stopwatch.ElapsedMilliseconds + " ms");
//stopwatch.Restart();

//inserter.InsertNameProfessions(names, sqlConn);
//Console.WriteLine("Inserted name_professions: " + stopwatch.ElapsedMilliseconds + " ms");
//stopwatch.Restart();

//inserter.InsertNameKnownFor(names, sqlConn);
//Console.WriteLine("Inserted name_known_for: " + stopwatch.ElapsedMilliseconds + " ms");
//stopwatch.Restart();

// ============================================================
//  title.crew.tsv  →  title_directors + title_writers
//  Skift Skip(...) for at importere næste 1.000.000 rækker
// ============================================================


//Console.WriteLine("Antal linjer: " + File.ReadLines(crewFilePath).Count());

//List<Crew_Model> crew = new List<Crew_Model>();
//foreach (string line in File.ReadLines(crewFilePath).Skip(1).Take(1_000_000))
//{
//    string[] parts = line.Split('\t');
//    if (parts.Length >= 3)
//        crew.Add(new Crew_Model(parts));
//    else
//        Console.WriteLine("Ugyldig linje: " + line);
//}
//stopwatch.Stop();
//Console.WriteLine("Læst fra fil: " + stopwatch.ElapsedMilliseconds + " ms");
//stopwatch.Restart();

//inserter.InsertCrew(crew, sqlConn);
//Console.WriteLine("Inserted crew: " + stopwatch.ElapsedMilliseconds + " ms");

sqlConn.Close();