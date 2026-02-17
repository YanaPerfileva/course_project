using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Data.Linq.Mapping;
using System.Text;
using System.Threading.Tasks;


namespace exam_travel_agency_ADO.net.ClassForLINQ
{
    [Table(Name = "Tours")]
    public class ToursForLINQ
    {
        [Column(IsPrimaryKey = true, IsDbGenerated = true)]
        public int Id { get; set; }
        [Column]
        public string NameTour { get; set; }
        [Column]
        public decimal CostTour { get; set; }

        [Column]
        public DateTime StartDate { get; set; }
        [Column]
        public DateTime EndDate { get; set; }

        [Column]
        public int MaxValueTourist { get; set; }
    }
}
