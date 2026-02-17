using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam_travel_agency_ADO.net.ClassForStoredProcedure
{
    public class HotelModel
    {
        public int Id { get; set; }
        public string NameHotel { get; set; }
        public string Location { get; set; }
        public string Information { get; set; }
        public byte[] ImageHotel { get; set; }
        public int count { get; set; }

        public HotelModel(int _id, string _nh, string _l, string _i, int count)
        {
            Id = _id;
            NameHotel = _nh;
            Location = _l;
            Information = _i;

            this.count = count;
        }
        public HotelModel(int _id, string _nh, string _l, string _i, byte[] _ih, int count)
        {
            Id = _id;
            NameHotel = _nh;
            Location = _l;
            Information = _i;
            ImageHotel = _ih;
            this.count = count;
        }

        public override string ToString()
        {
            return $"{Id,4} {NameHotel,20} {Location,100} {Information,200} {ImageHotel}";
        }
    }
}
