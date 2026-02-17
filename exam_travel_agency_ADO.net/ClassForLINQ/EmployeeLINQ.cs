using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

using System.Linq;
using System.Data.Linq.Mapping;
using System.Text;
using System.Threading.Tasks;
using exam_travel_agency_ADO_net.Models;

namespace exam_travel_agency_ADO.net.ClassForLINQ
{
    [Table(Name = "Employees")]
    public class EmployeeLINQ
    {
        [Column(IsPrimaryKey = true, IsDbGenerated = true)]
        public int Id { get; set; }
        [Column]
        public string Name_ { get; set; }
        [Column]
        public string Patronymic { get; set; }
        [Column]
        public string Surname { get; set; }
        [Column]
        public string Position { get; set; }
        [Column]
        public string NumberPhone { get; set; }
        [Column]
        public string Email { get; set; }
        [Column]
        public DateTime DateEmployment { get; set; }
    }
        
        
}
