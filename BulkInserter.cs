using IMDBImport.IMDBImport;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace IMDBImport
{
    public class BulkInserter : IInserter
    {
        // -------------------------------------------------------------------------
        // Mapping-ordbøger – skal matche ID'erne i databasen.
        // Genres og professions er auto-increment, så kør SELECT * FROM genres og
        // SELECT * FROM professions i SSMS for at verificere at ID'erne passer.
        // -------------------------------------------------------------------------

        private static readonly Dictionary<string, int> GenreMapping =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "Action",      1 },
            { "Adult",       2 },
            { "Adventure",   3 },
            { "Animation",   4 },
            { "Biography",   5 },
            { "Comedy",      6 },
            { "Crime",       7 },
            { "Documentary", 8 },
            { "Drama",       9 },
            { "Family",      10 },
            { "Fantasy",     11 },
            { "Film-Noir",   12 },
            { "Game-Show",   13 },
            { "History",     14 },
            { "Horror",      15 },
            { "Music",       16 },
            { "Musical",     17 },
            { "Mystery",     18 },
            { "News",        19 },
            { "Reality-TV",  20 },
            { "Romance",     21 },
            { "Sci-Fi",      22 },
            { "Short",       23 },
            { "Sport",       24 },
            { "Talk-Show",   25 },
            { "Thriller",    26 },
            { "War",         27 },
            { "Western",     28 }
        };

        private static readonly Dictionary<string, int> ProfessionMapping =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "actor",                  1 },
            { "actress",                2 },
            { "animation_department",   3 },
            { "art_department",         4 },
            { "art_director",           5 },
            { "camera_department",      6 },
            { "casting_department",     7 },
            { "casting_director",       8 },
            { "cinematographer",        9 },
            { "composer",               10 },
            { "costume_department",     11 },
            { "costume_designer",       12 },
            { "director",               13 },
            { "editor",                 14 },
            { "editorial_department",   15 },
            { "electrical_department",  16 },
            { "executive",              17 },
            { "legal",                  18 },
            { "location_management",    19 },
            { "make_up_department",     20 },
            { "manager",                21 },
            { "miscellaneous",          22 },
            { "music_department",       23 },
            { "producer",               24 },
            { "production_department",  25 },
            { "production_designer",    26 },
            { "production_manager",     27 },
            { "publicist",              28 },
            { "script_department",      29 },
            { "set_decorator",          30 },
            { "sound_department",       31 },
            { "soundtrack",             32 },
            { "special_effects",        33 },
            { "stunts",                 34 },
            { "talent_agent",           35 },
            { "transportation_department", 36 },
            { "visual_effects",         37 },
            { "writer",                 38 },
            {"assistant_director", 39 },
                {"archive_footage", 40 },
                { "assistant", 41}
        };

        private static readonly Dictionary<string, int> TypeMapping =
            new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
        {
            { "short",          1 },
            { "movie",          2 },
            { "tvSeries",       3 },
            { "tvMovie",        4 },
            { "tvEpisode",      5 },
            { "tvShort",        6 },
            { "tvMiniSeries",   7 },
            { "tvSpecial",      8 },
            { "video",          9 },
            { "videoGame",      10 }
        };

        // -------------------------------------------------------------------------
        // titles
        // -------------------------------------------------------------------------

        public void InsertTitles(List<Title_Model> titles, SqlConnection sqlConn)
        {
            DataTable titleTable = new DataTable();
            titleTable.Columns.Add("tconst", typeof(string));
            titleTable.Columns.Add("title_type_id", typeof(int));
            titleTable.Columns.Add("primary_title", typeof(string));
            titleTable.Columns.Add("original_title", typeof(string));
            titleTable.Columns.Add("is_adult", typeof(bool));
            titleTable.Columns.Add("start_year", typeof(int));
            titleTable.Columns.Add("end_year", typeof(int));
            titleTable.Columns.Add("runtime_minutes", typeof(int));

            foreach (Title_Model movie in titles)
            {
                if (!TypeMapping.TryGetValue(movie.Title_Type_Id, out int typeId))
                    typeId = 1;

                titleTable.Rows.Add(
                    movie.TConst,
                    typeId,
                    movie.Primary_Title,
                    movie.Original_Title,
                    movie.Is_Adult,
                    movie.Start_Year ?? (object)DBNull.Value,
                    movie.End_Year ?? (object)DBNull.Value,
                    movie.Runtime_Minutes ?? (object)DBNull.Value);
            }

            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn))
            {
                bulkCopy.DestinationTableName = "titles";
                bulkCopy.BulkCopyTimeout = 0;
                bulkCopy.WriteToServer(titleTable);
            }
        }

        // -------------------------------------------------------------------------
        // title_genres  –  læses fra title.basics.tsv (samme fil som titles)
        // Kald EFTER InsertTitles, da der er FK til titles.
        // -------------------------------------------------------------------------

        public void InsertTitleGenres(List<Title_Model> titles, SqlConnection sqlConn)
        {
            DataTable genreTable = new DataTable();
            genreTable.Columns.Add("tconst", typeof(string));
            genreTable.Columns.Add("genre_id", typeof(int));

            foreach (Title_Model movie in titles)
            {
                foreach (string genre in movie.Genres)
                {
                    string genreTrimmed = genre.Trim();
                    if (GenreMapping.TryGetValue(genreTrimmed, out int genreId))
                    {
                        genreTable.Rows.Add(movie.TConst, genreId);
                    }
                    else
                    {
                        Console.WriteLine($"Ukendt genre – skipped: '{genreTrimmed}'");
                    }
                }
            }

            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn))
            {
                bulkCopy.DestinationTableName = "title_genres";
                bulkCopy.BulkCopyTimeout = 0;
                bulkCopy.ColumnMappings.Add("tconst", "tconst");
                bulkCopy.ColumnMappings.Add("genre_id", "genre_id");
                bulkCopy.WriteToServer(genreTable);
            }
        }

        // -------------------------------------------------------------------------
        // names  –  kun selve names-tabellen (nconst, primary_name, birth, death)
        // -------------------------------------------------------------------------

        public void InsertNames(List<Name_Model> names, SqlConnection sqlConn)
        {
            DataTable nameTable = new DataTable();
            nameTable.Columns.Add("nconst", typeof(string));
            nameTable.Columns.Add("primary_name", typeof(string));
            nameTable.Columns.Add("birth_year", typeof(int));
            nameTable.Columns.Add("death_year", typeof(int));

            foreach (Name_Model person in names)
            {
                nameTable.Rows.Add(
                    person.NConst,
                    person.Primary_Name,
                    person.Birth_Year ?? (object)DBNull.Value,
                    person.Death_Year ?? (object)DBNull.Value);
            }

            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn))
            {
                bulkCopy.DestinationTableName = "names";
                bulkCopy.BulkCopyTimeout = 0;
                bulkCopy.WriteToServer(nameTable);
            }
        }

        // -------------------------------------------------------------------------
        // name_professions  –  læses fra name.basics.tsv kolonne 4 (kommasepareret)
        // Kald EFTER InsertNames, da der er FK til names og professions.
        // -------------------------------------------------------------------------

        public void InsertNameProfessions(List<Name_Model> names, SqlConnection sqlConn)
        {
            DataTable profTable = new DataTable();
            profTable.Columns.Add("nconst", typeof(string));
            profTable.Columns.Add("profession_id", typeof(int));

            foreach (Name_Model person in names)
            {
                if (string.IsNullOrEmpty(person.Primary_Profession))
                    continue;

                foreach (string profession in person.Primary_Profession.Split(','))
                {
                    string profTrimmed = profession.Trim();
                    if (ProfessionMapping.TryGetValue(profTrimmed, out int profId))
                    {
                        profTable.Rows.Add(person.NConst, profId);
                    }
                    else
                    {
                        Console.WriteLine($"Ukendt profession – skipped: '{profTrimmed}'");
                    }
                }
            }

            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn))
            {
                bulkCopy.DestinationTableName = "name_professions";
                bulkCopy.BulkCopyTimeout = 0;
                bulkCopy.ColumnMappings.Add("nconst", "nconst");
                bulkCopy.ColumnMappings.Add("profession_id", "profession_id");
                bulkCopy.WriteToServer(profTable);
            }
        }

        // -------------------------------------------------------------------------
        // name_known_for  –  læses fra name.basics.tsv kolonne 5 (kommasepareret)
        // Kald EFTER InsertNames OG InsertTitles, da der er FK til begge.
        // -------------------------------------------------------------------------

        public void InsertNameKnownFor(List<Name_Model> names, SqlConnection sqlConn)
        {
            DataTable knownTable = new DataTable();
            knownTable.Columns.Add("nconst", typeof(string));
            knownTable.Columns.Add("tconst", typeof(string));

            foreach (Name_Model person in names)
            {
                if (string.IsNullOrEmpty(person.Known_For_Titles))
                    continue;

                foreach (string tconst in person.Known_For_Titles.Split(','))
                {
                    string tconstTrimmed = tconst.Trim();
                    if (!string.IsNullOrEmpty(tconstTrimmed))
                        knownTable.Rows.Add(person.NConst, tconstTrimmed);
                }
            }

            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(sqlConn))
            {
                bulkCopy.DestinationTableName = "name_known_for";
                bulkCopy.BulkCopyTimeout = 0;
                bulkCopy.ColumnMappings.Add("nconst", "nconst");
                bulkCopy.ColumnMappings.Add("tconst", "tconst");
                bulkCopy.WriteToServer(knownTable);
            }
        }

        // -------------------------------------------------------------------------
        // title_directors + title_writers  –  læses fra title.crew.tsv
        // -------------------------------------------------------------------------

        public void InsertCrew(List<Crew_Model> crewList, SqlConnection sqlConn)
        {
            DataTable directorTable = new DataTable();
            directorTable.Columns.Add("tconst", typeof(string));
            directorTable.Columns.Add("nconst", typeof(string));

            DataTable writerTable = new DataTable();
            writerTable.Columns.Add("tconst", typeof(string));
            writerTable.Columns.Add("nconst", typeof(string));

            foreach (var crew in crewList)
            {
                if (!string.IsNullOrEmpty(crew.Directors))
                {
                    foreach (string id in crew.Directors.Split(','))
                        directorTable.Rows.Add(crew.TConst, id.Trim());
                }

                if (!string.IsNullOrEmpty(crew.Writers))
                {
                    foreach (string id in crew.Writers.Split(','))
                        writerTable.Rows.Add(crew.TConst, id.Trim());
                }
            }

            using (SqlBulkCopy bulk = new SqlBulkCopy(sqlConn))
            {
                bulk.DestinationTableName = "title_directors";
                bulk.BulkCopyTimeout = 0;
                bulk.ColumnMappings.Add("tconst", "tconst");
                bulk.ColumnMappings.Add("nconst", "nconst");
                bulk.WriteToServer(directorTable);
            }

            using (SqlBulkCopy bulk = new SqlBulkCopy(sqlConn))
            {
                bulk.DestinationTableName = "title_writers";
                bulk.BulkCopyTimeout = 0;
                bulk.WriteToServer(writerTable);
            }
        }
    }
}