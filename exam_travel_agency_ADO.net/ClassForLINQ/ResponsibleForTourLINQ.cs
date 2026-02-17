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
    [Table (Name = "ResponsibleForTours")]
    public class ResponsibleForTourLINQ
    {
        [Column(IsPrimaryKey = true, IsDbGenerated = true)]
        public int Id { get; set; }
        [Column]
        public int TourId { get; set; }
        [Column]
        public int EmployeeId { get; set; }
    }
}
