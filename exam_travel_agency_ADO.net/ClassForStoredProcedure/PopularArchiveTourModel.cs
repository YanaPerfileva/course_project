using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO.net.ClassForStoredProcedure
{
    public class PopularArchiveTourModel
    {
        public string NameTour { get; set; }
        public int CountPaidTour { get; set; }

        public PopularArchiveTourModel(string nameTour, int countPaidTour)
        {
            NameTour = nameTour;
            CountPaidTour = countPaidTour;
        }

        public override string ToString()
        {
            return $"{NameTour,50}  {CountPaidTour,5} проданных тура";
        }
    }
}
