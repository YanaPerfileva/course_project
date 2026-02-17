using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace exam_travel_agency_ADO_net.Models
{
    public class AgencyClients
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(20)]
        public string Name { get; set; }
        [Required, StringLength(20)]
        public string Patronymic { get; set; }
        [Required, StringLength(30)]
        public string Surname { get; set; }
        
        [StringLength(20), Index(IsUnique = true)]
        public string NumberPhone { get; set; }

        [StringLength(30), Index(IsUnique = true)]
        [RegularExpression(@".*@.*", ErrorMessage = "Email должен содержать @")]
        public string Email { get; set; }
        [Required]
        public int TourId { get; set; }

        [ForeignKey(nameof(TourId))]
        public Tour Tour { get; set; }
        public int ArchiveTourId { get; set; }

        [ForeignKey(nameof(ArchiveTourId))]
        public ArchiveTour ArchiveTour { get; set; }

    }
}
