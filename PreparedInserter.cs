using IMDBImport.IMDBImport;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace IMDBImport
{
    public class PreparedInserter : IInserter
    {
        // -------------------------------------------------------------------------
        // titles
        // -------------------------------------------------------------------------

        public void InsertTitles(List<Title_Model> titles, SqlConnection sqlConn)
        {
            string query = @"INSERT INTO titles (tconst, title_type_id, primary_title, original_title, is_adult, start_year, end_year, runtime_minutes)
                             VALUES (@TConst, @TitleType, @PrimaryTitle, @OriginalTitle, @IsAdult, @StartYear, @EndYear, @RuntimeMinutes)";

            Dictionary<string, int> typeMapping = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "short",        1 }, { "movie",       2 }, { "tvSeries",    3 },
                { "tvMovie",      4 }, { "tvEpisode",   5 }, { "tvShort",     6 },
                { "tvMiniSeries", 7 }, { "tvSpecial",   8 }, { "video",       9 },
                { "videoGame",   10 }
            };

            using (SqlCommand sqlComm = new SqlCommand(query, sqlConn))
            {
                sqlComm.Parameters.Add("@TConst", SqlDbType.VarChar, 10);
                sqlComm.Parameters.Add("@TitleType", SqlDbType.Int);
                sqlComm.Parameters.Add("@PrimaryTitle", SqlDbType.NVarChar, 500);
                sqlComm.Parameters.Add("@OriginalTitle", SqlDbType.NVarChar, -1);
                sqlComm.Parameters.Add("@IsAdult", SqlDbType.Bit);
                sqlComm.Parameters.Add("@StartYear", SqlDbType.Int);
                sqlComm.Parameters.Add("@EndYear", SqlDbType.Int);
                sqlComm.Parameters.Add("@RuntimeMinutes", SqlDbType.Int);
                sqlComm.Prepare();

                foreach (Title_Model movie in titles)
                {
                    if (!typeMapping.TryGetValue(movie.Title_Type_Id, out int typeId)) typeId = 1;

                    sqlComm.Parameters["@TConst"].Value = movie.TConst;
                    sqlComm.Parameters["@TitleType"].Value = typeId;
                    sqlComm.Parameters["@PrimaryTitle"].Value = movie.Primary_Title;
                    sqlComm.Parameters["@OriginalTitle"].Value = movie.Original_Title;
                    sqlComm.Parameters["@IsAdult"].Value = movie.Is_Adult;
                    sqlComm.Parameters["@StartYear"].Value = (object)movie.Start_Year ?? DBNull.Value;
                    sqlComm.Parameters["@EndYear"].Value = (object)movie.End_Year ?? DBNull.Value;
                    sqlComm.Parameters["@RuntimeMinutes"].Value = (object)movie.Runtime_Minutes ?? DBNull.Value;

                    try { sqlComm.ExecuteNonQuery(); }
                    catch (SqlException sqlex) { Console.WriteLine("Fejl ved titel: " + movie.TConst + " - " + sqlex.Message); }
                }
            }
        }

        // -------------------------------------------------------------------------
        // title_genres
        // -------------------------------------------------------------------------

        public void InsertTitleGenres(List<Title_Model> titles, SqlConnection sqlConn)
        {
            Dictionary<string, int> genreMapping = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "Action",      1 }, { "Adult",       2 }, { "Adventure",   3 },
                { "Animation",   4 }, { "Biography",   5 }, { "Comedy",      6 },
                { "Crime",       7 }, { "Documentary", 8 }, { "Drama",       9 },
                { "Family",     10 }, { "Fantasy",    11 }, { "Film-Noir",  12 },
                { "Game-Show",  13 }, { "History",    14 }, { "Horror",     15 },
                { "Music",      16 }, { "Musical",    17 }, { "Mystery",    18 },
                { "News",       19 }, { "Reality-TV", 20 }, { "Romance",    21 },
                { "Sci-Fi",     22 }, { "Short",      23 }, { "Sport",      24 },
                { "Talk-Show",  25 }, { "Thriller",   26 }, { "War",        27 },
                { "Western",    28 }
            };

            string query = "INSERT INTO title_genres (tconst, genre_id) VALUES (@TConst, @GenreId)";

            using (SqlCommand sqlComm = new SqlCommand(query, sqlConn))
            {
                sqlComm.Parameters.Add("@TConst", SqlDbType.VarChar, 10);
                sqlComm.Parameters.Add("@GenreId", SqlDbType.Int);
                sqlComm.Prepare();

                foreach (Title_Model movie in titles)
                {
                    foreach (string genre in movie.Genres)
                    {
                        string genreTrimmed = genre.Trim();
                        if (!genreMapping.TryGetValue(genreTrimmed, out int genreId))
                        {
                            Console.WriteLine($"Ukendt genre – skipped: '{genreTrimmed}'");
                            continue;
                        }

                        sqlComm.Parameters["@TConst"].Value = movie.TConst;
                        sqlComm.Parameters["@GenreId"].Value = genreId;

                        try { sqlComm.ExecuteNonQuery(); }
                        catch (SqlException sqlex) { Console.WriteLine("Fejl ved title_genre: " + movie.TConst + " - " + sqlex.Message); }
                    }
                }
            }
        }

        // -------------------------------------------------------------------------
        // names
        // -------------------------------------------------------------------------

        public void InsertNames(List<Name_Model> names, SqlConnection sqlConn)
        {
            string query = @"INSERT INTO names (nconst, primary_name, birth_year, death_year)
                             VALUES (@NConst, @PrimaryName, @BirthYear, @DeathYear)";

            using (SqlCommand sqlComm = new SqlCommand(query, sqlConn))
            {
                sqlComm.Parameters.Add("@NConst", SqlDbType.VarChar, 10);
                sqlComm.Parameters.Add("@PrimaryName", SqlDbType.NVarChar, 255);
                sqlComm.Parameters.Add("@BirthYear", SqlDbType.Int);
                sqlComm.Parameters.Add("@DeathYear", SqlDbType.Int);
                sqlComm.Prepare();

                foreach (Name_Model person in names)
                {
                    sqlComm.Parameters["@NConst"].Value = person.NConst;
                    sqlComm.Parameters["@PrimaryName"].Value = person.Primary_Name;
                    sqlComm.Parameters["@BirthYear"].Value = (object)person.Birth_Year ?? DBNull.Value;
                    sqlComm.Parameters["@DeathYear"].Value = (object)person.Death_Year ?? DBNull.Value;

                    try { sqlComm.ExecuteNonQuery(); }
                    catch (SqlException sqlex) { Console.WriteLine("Fejl ved navn: " + person.NConst + " - " + sqlex.Message); }
                }
            }
        }

        // -------------------------------------------------------------------------
        // name_professions
        // -------------------------------------------------------------------------

        public void InsertNameProfessions(List<Name_Model> names, SqlConnection sqlConn)
        {
            Dictionary<string, int> professionMapping = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase)
            {
                { "actor",                     1 }, { "actress",                2 },
                { "animation_department",      3 }, { "art_department",         4 },
                { "art_director",              5 }, { "camera_department",      6 },
                { "casting_department",        7 }, { "casting_director",       8 },
                { "cinematographer",           9 }, { "composer",              10 },
                { "costume_department",       11 }, { "costume_designer",      12 },
                { "director",                 13 }, { "editor",                14 },
                { "editorial_department",     15 }, { "electrical_department", 16 },
                { "executive",               17 }, { "legal",                 18 },
                { "location_management",      19 }, { "make_up_department",    20 },
                { "manager",                 21 }, { "miscellaneous",         22 },
                { "music_department",         23 }, { "producer",             24 },
                { "production_department",    25 }, { "production_designer",  26 },
                { "production_manager",       27 }, { "publicist",            28 },
                { "script_department",        29 }, { "set_decorator",        30 },
                { "sound_department",         31 }, { "soundtrack",           32 },
                { "special_effects",          33 }, { "stunts",               34 },
                { "talent_agent",             35 }, { "transportation_department", 36 },
                { "visual_effects",           37 }, { "writer",               38 },
                {"assistant_director",       39 },  {"archive_footage", 40 },
                { "assistant", 41}
            };

            string query = "INSERT INTO name_professions (nconst, profession_id) VALUES (@NConst, @ProfessionId)";

            using (SqlCommand sqlComm = new SqlCommand(query, sqlConn))
            {
                sqlComm.Parameters.Add("@NConst", SqlDbType.VarChar, 10);
                sqlComm.Parameters.Add("@ProfessionId", SqlDbType.Int);
                sqlComm.Prepare();

                foreach (Name_Model person in names)
                {
                    if (string.IsNullOrEmpty(person.Primary_Profession))
                        continue;

                    foreach (string profession in person.Primary_Profession.Split(','))
                    {
                        string profTrimmed = profession.Trim();
                        if (!professionMapping.TryGetValue(profTrimmed, out int profId))
                        {
                            Console.WriteLine($"Ukendt profession – skipped: '{profTrimmed}'");
                            continue;
                        }

                        sqlComm.Parameters["@NConst"].Value = person.NConst;
                        sqlComm.Parameters["@ProfessionId"].Value = profId;

                        try { sqlComm.ExecuteNonQuery(); }
                        catch (SqlException sqlex) { Console.WriteLine("Fejl ved profession: " + person.NConst + " - " + sqlex.Message); }
                    }
                }
            }
        }

        // -------------------------------------------------------------------------
        // name_known_for
        // -------------------------------------------------------------------------

        public void InsertNameKnownFor(List<Name_Model> names, SqlConnection sqlConn)
        {
            string query = "INSERT INTO name_known_for (nconst, tconst) VALUES (@NConst, @TConst)";

            using (SqlCommand sqlComm = new SqlCommand(query, sqlConn))
            {
                sqlComm.Parameters.Add("@NConst", SqlDbType.VarChar, 10);
                sqlComm.Parameters.Add("@TConst", SqlDbType.VarChar, 10);
                sqlComm.Prepare();

                foreach (Name_Model person in names)
                {
                    if (string.IsNullOrEmpty(person.Known_For_Titles))
                        continue;

                    foreach (string tconst in person.Known_For_Titles.Split(','))
                    {
                        string tconstTrimmed = tconst.Trim();
                        if (string.IsNullOrEmpty(tconstTrimmed))
                            continue;

                        sqlComm.Parameters["@NConst"].Value = person.NConst;
                        sqlComm.Parameters["@TConst"].Value = tconstTrimmed;

                        try { sqlComm.ExecuteNonQuery(); }
                        catch (SqlException sqlex) { Console.WriteLine("Fejl ved known_for: " + person.NConst + " - " + sqlex.Message); }
                    }
                }
            }
        }

        // -------------------------------------------------------------------------
        // title_directors + title_writers
        // -------------------------------------------------------------------------

        public void InsertCrew(List<Crew_Model> crewList, SqlConnection sqlConn)
        {
            string directorQuery = "INSERT INTO title_directors (tconst, nconst) VALUES (@TConst, @NConst)";
            string writerQuery = "INSERT INTO title_writers   (tconst, nconst) VALUES (@TConst, @NConst)";

            using (SqlCommand dirComm = new SqlCommand(directorQuery, sqlConn))
            using (SqlCommand writComm = new SqlCommand(writerQuery, sqlConn))
            {
                dirComm.Parameters.Add("@TConst", SqlDbType.VarChar, 10);
                dirComm.Parameters.Add("@NConst", SqlDbType.VarChar, 10);
                dirComm.Prepare();

                writComm.Parameters.Add("@TConst", SqlDbType.VarChar, 10);
                writComm.Parameters.Add("@NConst", SqlDbType.VarChar, 10);
                writComm.Prepare();

                foreach (var crew in crewList)
                {
                    if (!string.IsNullOrEmpty(crew.Directors))
                    {
                        foreach (string id in crew.Directors.Split(','))
                        {
                            dirComm.Parameters["@TConst"].Value = crew.TConst;
                            dirComm.Parameters["@NConst"].Value = id.Trim();
                            try { dirComm.ExecuteNonQuery(); }
                            catch (SqlException) { }
                        }
                    }

                    if (!string.IsNullOrEmpty(crew.Writers))
                    {
                        foreach (string id in crew.Writers.Split(','))
                        {
                            writComm.Parameters["@TConst"].Value = crew.TConst;
                            writComm.Parameters["@NConst"].Value = id.Trim();
                            try { writComm.ExecuteNonQuery(); }
                            catch (SqlException) { }
                        }
                    }
                }
            }
        }
    }
}
