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
    public class AgencyClientsAll
    {
        public int Id { get; set; }
        
        public string Name_ { get; set; }
       
        public string Patronymic { get; set; }
      
        public string Surname { get; set; }

      
        public string NumberPhone { get; set; }

        public string Email { get; set; }
      
        public int TourId { get; set; }

        public int ArchiveTourId { get; set; }

        public AgencyClientsAll(int id, string n, string p, string sn, string nf, string e, int t, int at)
        {
            Id = id;
            Name_ = n;
            Patronymic = p;
            Surname = sn;
            NumberPhone = nf;
            Email = e;
            TourId = t;
            ArchiveTourId = at;
        }





        
    }
}
