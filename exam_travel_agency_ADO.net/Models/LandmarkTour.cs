using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO_net.Models
{
    public class LandmarkTour
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(200)]
        public string Name { get; set; }
        public byte[] ImageLandmarkTour { get; set; }
        public bool IncludedPriceTour { get; set; } = false;
        [Required]
        public int TourId { get; set; }

        [Required, ForeignKey(nameof(TourId))]
        public Tour Tour { get; set; }
    }
}
