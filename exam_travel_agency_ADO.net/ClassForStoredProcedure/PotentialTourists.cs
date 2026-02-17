using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using exam_travel_agency_ADO_net.Models;

namespace exam_travel_agency_ADO.net.ClassForStoredProcedure
{
    public class PotentialTourists
    {
        public int Id { get; set; }
        public string Name { get; set; }    
        public string Patronymic { get; set; }
        public string Surname { get; set; }
        public string NumberPhone { get; set; }
        public string Email { get; set; }
        public bool IsPaidTour { get; set; } 
        public int TourId { get; set; }

        public PotentialTourists(int id, string name, string patronymic, string surname, string numberPhone, string email, bool isPaidTour, int tourId)
        {
            Id = id;
            Name = name;
            Patronymic = patronymic;
            Surname = surname;
            NumberPhone = numberPhone;
            Email = email;
            IsPaidTour = isPaidTour;
            TourId = tourId;
        }

        public override string ToString()
        {
            return $"{Id} {Name} {Patronymic} {Surname} {NumberPhone} {Email} {IsPaidTour} {TourId}";
        }
    }
}
