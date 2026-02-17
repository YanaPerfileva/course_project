using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO.net.ClassForStoredProcedure
{
    public class ListToursModel
    {
        public string NameTour { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public float CostTour { get; set; }

        public ListToursModel(string _nt, DateTime _sd, DateTime _ed, float _ct)
        {
            NameTour = _nt;
            StartDate = _sd;
            EndDate = _ed;
            CostTour = _ct;
        }

        public override string ToString()
        {
            return $"{NameTour,20} {StartDate,10} {EndDate,10} {CostTour,8}";
        }
    }
}
