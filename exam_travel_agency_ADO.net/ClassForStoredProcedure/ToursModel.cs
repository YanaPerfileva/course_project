using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO.net.ClassForStoredProcedure
{
    public class ToursModel
    {
        public int Id { get; set; }
        public string NameTour { get; set; }
        public decimal CostTour { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int MaxValueTourist { get; set; }
        


        public ToursModel(int _id, string _nt, decimal _ct, DateTime _sd, DateTime _ed, int _mvt)
        {
            Id = _id;
            NameTour = _nt;
            CostTour = _ct;
            StartDate = _sd;
            EndDate = _ed;
            MaxValueTourist = _mvt;
        
        }
        public ToursModel() { }

        public override string ToString()
        {
            return $"{Id,4} {NameTour,20} {CostTour,10} {StartDate.ToShortDateString(),15} {EndDate.ToShortDateString(),15} {MaxValueTourist,4}";
        }

    }
}
