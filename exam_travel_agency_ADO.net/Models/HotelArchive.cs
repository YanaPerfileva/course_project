using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO_net.Models
{
    public class HotelArchive
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string Name { get; set; }
        [Required, MaxLength(200)]
        public string Location { get; set; }
        [Required]
        public string Information { get; set; }
        public byte[] ImageHotel { get; set; }
        [Required]
        public int ArchiveTourId { get; set; }
        [Required]
        [ForeignKey(nameof(ArchiveTourId))]
        public ArchiveTour ArchiveTour { get; set; }
    }
}
