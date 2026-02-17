using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO.net.ClassForStoredProcedure
{
    public class CountryMiniModel
    {
        public string NameCountry { get; set; }
        public CountryMiniModel(string _nc)
        {
            NameCountry = _nc;
        }
        public override string ToString()
        {
            return NameCountry;
        }
    }
}
