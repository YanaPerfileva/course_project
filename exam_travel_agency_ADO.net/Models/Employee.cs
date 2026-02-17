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
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(20)]
        public string Name { get; set; }
        [Required, StringLength(20)]
        public string Patronymic { get; set; }
        [Required, StringLength(30)]
        public string Surname { get; set; }
        [Required, StringLength(100)]
        public string Position { get; set; }

        [StringLength(20), Index(IsUnique = true)]
        public string NumberPhone { get; set; }

        [StringLength(30), Index(IsUnique = true)]
        [RegularExpression(@".*@.*", ErrorMessage = "Email должен содержать @")]
        public string Email { get; set; }
        private DateTime _dateEmployment;

        [Required]
        public DateTime DateEmployment
        {
            get { return _dateEmployment; }
            set
            {
                if (value < new DateTime(2010, 01, 01))
                {
                    throw new ArgumentException("Дата должна быть не ранее 2010-01-01");
                }
                    _dateEmployment = value;
            }
        }
        public ICollection <ResponsibleForTour> responsibleForTours { get; set; }


    }
}
