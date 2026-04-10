using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMDBImport
{
	using System;
	using System.Collections.Generic;
	using System.Linq;
	using System.Text;
	using System.Threading.Tasks;

	namespace IMDBImport
	{
		public class Name_Model
		{
			public string NConst { get; set; }
			public string Primary_Name { get; set; }
			public int? Birth_Year { get; set; }
			public int? Death_Year { get; set; }
			public string Primary_Profession { get; set; }
			public string Known_For_Titles { get; set; }

			public Name_Model(string[] namesInfo)
			{
				// Vi beholder "nm" i starten, så vi bruger ikke Substring(2) her
				NConst = namesInfo[0];
				Primary_Name = namesInfo[1];
				Birth_Year = ParseNullableInt(namesInfo[2]);
				Death_Year = ParseNullableInt(namesInfo[3]);
				Primary_Profession = namesInfo[4];
				Known_For_Titles = namesInfo[5];
			}

			private int? ParseNullableInt(string value)
			{
				// IMDB bruger ofte "\N" for null værdier
				if (value == "\\N") return null;

				if (int.TryParse(value, out int result))
				{
					return result;
				}
				return null;
			}

			public override string ToString()
			{
				return NConst + " - " + Primary_Name;
			}
		}
	}
}
