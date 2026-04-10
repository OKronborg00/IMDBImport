using IMDBImport.IMDBImport;
using Microsoft.Data.SqlClient;

namespace IMDBImport
{
    public interface IInserter
    {
        void InsertTitles(List<Title_Model> titles, SqlConnection sqlConn);
        void InsertNames(List<Name_Model> names, SqlConnection sqlConn);
        void InsertCrew(List<Crew_Model> crew, SqlConnection sqlConn);

        // Indsætter title_genres ud fra genres-feltet på Title_Model
        void InsertTitleGenres(List<Title_Model> titles, SqlConnection sqlConn);

        // Indsætter name_professions ud fra Primary_Profession-feltet på Name_Model
        void InsertNameProfessions(List<Name_Model> names, SqlConnection sqlConn);

        // Indsætter name_known_for ud fra Known_For_Titles-feltet på Name_Model
        void InsertNameKnownFor(List<Name_Model> names, SqlConnection sqlConn);
    }
}