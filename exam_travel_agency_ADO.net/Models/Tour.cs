using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using exam_travel_agency_ADO.net.Models;

namespace exam_travel_agency_ADO_net.Models
{
    public class Tour
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(200)]
        public string NameTour { get; set; }
        [Required]
        public decimal CostTour { get; set; }
         
        private DateTime _startDate;

        [Required]
        public DateTime StartDate
        {
            get
            {
                return _startDate;
            }
            set
            {
                if (value < new DateTime(2010, 01, 01))
                {
                    throw new ArgumentException("Дата должна быть не ранее 2010-01-01");
                }
                _startDate = value;
            }
        }
        private DateTime _endDate;
        [Required]
        public DateTime EndDate

        {
            get
            {
                return _endDate;
            }
            set
            {
                if (value < StartDate)
                {
                    throw new ArgumentException("Дата окончания поездки не должна быть меньше даты начала поездки");
                }
                _endDate = value;
            }
        }
        [Required]
        public int MaxValueTourist { get; set; }
        public ICollection<City> city { get; set; }
        public ICollection<Country> country { get; set; }
        public ICollection<Hotel> hotel { get; set; }
        public ICollection<LandmarkTour> landmarkTour { get; set; }
        public ICollection<PotentialTourist> potentialTourist { get; set; }
        public ICollection<Transport> transport { get; set; }
        public ICollection<AgencyClients>  agencyClient { get; set; }
        public ICollection<ResponsibleForTour> responsibleForTours { get; set; }
    }
}
