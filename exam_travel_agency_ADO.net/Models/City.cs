using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO_net.Models
{
    public class City
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(40)]
        public string Name { get; set; }
        [Required]
        public DateTime DateVisit { get; set; }
        [Required]
        public int TourId { get; set; }

        [Required, ForeignKey(nameof(TourId))]
        public Tour Tour { get; set; }
    }
}
