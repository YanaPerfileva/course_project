using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using exam_travel_agency_ADO.net.ClassForStoredProcedure;
using exam_travel_agency_ADO_net.Models;

namespace exam_travel_agency_ADO.net
{
    public class Serialization
    {
        public class ToursCollection
        {
            public List<ToursModel> Tours { get; set; }
          
            public ToursCollection()
            {
                Tours = new List<ToursModel>();
            }
        }
    }
}
