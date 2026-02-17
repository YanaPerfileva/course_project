using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO.net.ClassForStoredProcedure
{
    public class AgencyClientsModel
    {
        public string FirstName { get; set; }
        public string Patronymic { get; set; }
        public string Surname { get; set; }
        public int CountTours { get; set; }

        public AgencyClientsModel(string _fn, string _p, string _sn, int ct)
        {
            FirstName = _fn;
            Patronymic = _p;
            Surname = _sn;
            CountTours = ct;

        }
        public override string ToString()
        {
            return $"{FirstName,10} {Patronymic,15} {Surname,20} {CountTours,4}";
        }
    }
}
