using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using exam_travel_agency_ADO.net.Models;


namespace exam_travel_agency_ADO_net.Models
{
    public class travel_agency_DBContext : DbContext
    {
        public DbSet <TransportArchive> TransportArchives { get; set; }
        public DbSet <Transport> Transports { get; set; }
        public DbSet <Tour> Tours { get; set; }
        public DbSet <PotentialTouristArchive> PotentialTouristArchives { get; set; }
        public DbSet <PotentialTourist> PotentialToursist { get; set; }
        public DbSet <LandmarkArchive> LandmarksArchives { get; set; }
        public DbSet <LandmarkTour> landmarkTours { get; set; }
        public DbSet <HotelArchive> HotelArchives { get; set; }
        public DbSet<Hotel> Hotel { get; set; }
        public DbSet <Employee> Employees { get; set; }
        public DbSet <CountryArchive> CountryArchives { get; set; }
        public DbSet <Country> Country { get; set; }
        public DbSet <CityArchive> CityArchives { get; set; }
        public DbSet <City> City { get; set; }
        public DbSet <ArchiveTour> ArchiveTours { get; set; }
        public DbSet <AgencyClients> AgencyClients { get; set; }
        public DbSet <ResponsibleForTour> ResponsibleForTours { get; set; }

        public travel_agency_DBContext() : base("exam_travel_agency_db") { }

       
        

    }
}
