using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMDBImport
{
    public class Title_Model
    {
        public string TConst { get; set; }
        public string Title_Type_Id { get; set; }
        public string Primary_Title { get; set; }
        public string Original_Title { get; set; }
        public bool Is_Adult { get; set; }
        public int? Start_Year { get; set; }
        public int? End_Year { get; set; }
        public int? Runtime_Minutes { get; set; }
        public string[] Genres { get; set; }  // Kolonne 8 i title.basics.tsv

        public Title_Model(string[] titlesInfo)
        {
            TConst = (titlesInfo[0].Substring(2));
            Title_Type_Id = titlesInfo[1];
            Primary_Title = titlesInfo[2];
            Original_Title = titlesInfo[3];
            Is_Adult = titlesInfo[4] == "1";
            Start_Year = ParseNullableInt(titlesInfo[5]);
            End_Year = ParseNullableInt(titlesInfo[6]);
            Runtime_Minutes = ParseNullableInt(titlesInfo[7]);

            // Genres er kommasepareret i kolonne 8, f.eks. "Action,Comedy,Drama"
            if (titlesInfo.Length > 8 && titlesInfo[8] != "\\N")
                Genres = titlesInfo[8].Split(',');
            else
                Genres = Array.Empty<string>();
        }

        private int? ParseNullableInt(string value)
        {
            if (int.TryParse(value, out int result))
                return result;
            return null;
        }

        public override string ToString()
        {
            return TConst + " - " + Primary_Title;
        }
    }
}