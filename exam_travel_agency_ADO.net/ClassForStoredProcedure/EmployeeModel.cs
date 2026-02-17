using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Linq.Mapping;

namespace exam_travel_agency_ADO.net.ClassForStoredProcedure
{
    
    public class EmployeeModel
    {
        [Column(IsPrimaryKey = true)]
        public int Id { get; set; }

        public string Name_ { get; set; }

        public string Patronymic { get; set; }

        public string Surname { get; set; }

        public string Position { get; set; }

        public string NumberPhone { get; set; }

        public string Email { get; set; }

        public DateTime DateEmployment { get; set; }

        public EmployeeModel() { }
        public EmployeeModel(int _id, string _n, string _p, string _s, string _pos, string _nf, string _e, DateTime _de)
        {
            Id = _id;
            Name_ = _n;
            Patronymic = _p;
            Surname = _s;
            Position = _pos;
            NumberPhone = _nf;
            Email = _e;
            DateEmployment = _de;

        }

        public override string ToString()
        {
            return $"{Name_}, {Patronymic}, {Surname}, {Position}, {NumberPhone}, {Email}, {DateEmployment}";
        }
    }
}
