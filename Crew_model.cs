using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IMDBImport
{

	public class Crew_Model
	{
		public string TConst { get; set; }
		public string Directors { get; set; } // Gemmes som rå tekst med kommaer
		public string Writers { get; set; }   // Gemmes som rå tekst med kommaer

		public Crew_Model(string[] crewInfo)
		{
			TConst = crewInfo[0];
			Directors = crewInfo[1] == "\\N" ? null : crewInfo[1];
			Writers = crewInfo[2] == "\\N" ? null : crewInfo[2];
		}

		public override string ToString()
		{
			return $"Title: {TConst} | Directors: {Directors ?? "None"}";
		}
	}
	
}
