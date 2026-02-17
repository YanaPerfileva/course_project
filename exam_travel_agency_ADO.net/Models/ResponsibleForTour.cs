using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using exam_travel_agency_ADO_net.Models;

namespace exam_travel_agency_ADO.net.Models
{
    public class ResponsibleForTour
    {
        public int Id { get; set; }
        [Required]
        public int TourId { get; set; }
        [Required, ForeignKey(nameof(TourId))]
        public Tour Tour { get; set; }
        public int EmployeeId { get; set; }

        [Required, ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }
    }
}
