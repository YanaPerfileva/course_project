using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Linq;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using exam_travel_agency_ADO.net.ClassForLINQ;
using exam_travel_agency_ADO.net.ClassForStoredProcedure;
using exam_travel_agency_ADO.net.DataLayer;
using exam_travel_agency_ADO_net.Models;
using static System.Console;


namespace exam_travel_agency_ADO.net
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //using (var db = new travel_agency_DBContext())
            // {
            //    Employee employee1 = new Employee { Name = "Дмитрий", Patronymic = "Дмитриевич", Surname = "Директоров", Position = "Директор", NumberPhone = "+7-900-900-00-00", Email = "Directopov@travel.ru", DateEmployment = new DateTime(2010, 01, 02) };
            //    db.Employees.Add(employee1);
            //    db.SaveChanges();
            //    WriteLine($"Employee add id = {employee1.Id}");


            //}
            //List<ToursModel> list = DL.Tours.All_detached_mode();
            //foreach (ToursModel item in list)
            //{
            //    WriteLine(item);
            //}
            //2.Отобразите информацию о всех турах, которые стартуют
            //в указанном диапазоне дат. Диапазон дат передаётся в качестве параметра
            //List<ToursModel> list = DL.Tours.Certains_Dates(new DateTime(2025, 12, 30), new DateTime(2026, 01, 06));
            //foreach (ToursModel t in list)
            //{
            //    WriteLine(t);
            //}

            //отсоединенный режим

            //List<ToursModel> list = DL.Tours.Certains_Dates_detached_mode(new DateTime(2025, 12, 30), new DateTime(2026, 01, 06));
            //foreach (ToursModel t in list)
            //{
            //    WriteLine(t);
            //}

            //3.Отобразите информацию о всех турах, которые посетят
            //указанную страну. Страна передаётся в качестве параметра 
            //List<ToursModel> list = DL.Tours.Tour_country("Россия");
            //foreach (ToursModel t in list)
            //{
            //    WriteLine(t);
            //}

            //отсоединенный режим

            //List<ToursModel> list = DL.Tours.Tour_country_detached_mode("Турция");
            //foreach (ToursModel t in list)
            //{
            //    WriteLine(t);
            //}

            //4.Отобразите самую популярную туристическую страну(по
            //самому большому количеству туров с учетом архивных)
            //CountryMiniModel country = DL.Country.PopularCountry();
            //WriteLine(country);

            //отсоединенный режим


            //List<CountryMiniModel> list = DL.Country.PopularCountry_detached_mode();
            //foreach (CountryMiniModel t in list)
            //{
            //    WriteLine(t);
            //}

            //5.Показать самый популярный актуальный тур (по макси-
            //мальному количеству купленных туристических путевок)
            //List<PopularTourModel> list = DL.Tours.Popular_Tour();
            //foreach (PopularTourModel t in list)
            //{
            //    WriteLine(t);
            //}

            //отсоединенный режим

            //List<PopularTourModel> list = DL.Tours.Popular_Tour_detached_mode()


            //foreach (PopularTourModel t in list)
            //{
            //    WriteLine(t);
            //}

            //6. Показать самый популярный архивный тур(по макси -
            //мальному количеству купленных туристических путевок)
            //List<PopularArchiveTourModel> list = DL.Tours.Popular_Archive_Tour();
            //foreach (PopularArchiveTourModel t in list)
            //{
            //    WriteLine(t);
            //}

            //отсоединенный режим

            //List<PopularArchiveTourModel> list = DL.Tours.Popular_Archive_Tour_detached_mode();
            //foreach (PopularArchiveTourModel t in list)
            //{
            //    WriteLine(t);
            //}

            //7.Показать самый непопулярный актуальный тур (по мини-
            //мальному количеству купленных туристических путевок)
            //List<PopularTourModel> list = DL.Tours.Anti_Popular_Tour();
            //foreach (PopularTourModel t in list)
            //{
            //    WriteLine(t);
            //}

            //отсоединенный режим

            //List<PopularTourModel> list = DL.Tours.Anti_Popular_Tour_detached_mode();
            //foreach (PopularTourModel t in list)
            //{
            //    WriteLine(t);
            //}

            //8.Показать для конкретного туриста по ФИО список всех
            //его туров.ФИО туриста передаётся в качестве параметра
            //List<ListToursModel> list = DL.Tours.GetListTours("Глеб", "Глебович", "Голубичкин");
            //foreach (var item in list)
            //{
            //    WriteLine(item);
            //}

            //отсоединенный режим

            //List<ListToursModel> list = DL.Tours.GetListTours_detached_mode("Глеб", "Глебович", "Грибов");
            //foreach (var item in list)
            //{
            //    WriteLine(item);
            //}

            //9. и 10. Проверить для конкретного туриста по ФИО находится
            //ли он сейчас в туре. ФИО туриста передаётся в качестве
            //параметра
            //List<ListToursModel> list = DL.Tours.IsOnTour("Глеб", "Глебович", "Голубичкин");
            //foreach (var item in list)
            //{
            //    WriteLine(item);
            //}

            //отсоединенный режим

            //List<ListToursModel> list = DL.Tours.IsOnTour_detached_mode("Глеб", "Глебович", "Голубичкин");
            //foreach (var item in list)
            //{
            //    WriteLine(item);
            //}

            // 11.Отобразить информацию о самом активном туристе (по
            //количеству приобретённых туров)
            //List<AgencyClientsModel> list = DL.AgencyClients.ActiveTourist();
            //foreach (var item in list)
            //{
            //    WriteLine(item);
            //}

            //отсоединенный режим
            //List<AgencyClientsModel> list = DL.AgencyClients.ActiveTourist_detached_mode();
            //foreach (var item in list)
            //{
            //    WriteLine(item);
            //}

            //12.Отобразить информацию о всех турах указанного способа передвижения.
            //Способ передвижения передаётся в качестве параметра
            //List<ToursModel> list = DL.Tours.Tour_transport("Автобус");
            //foreach (ToursModel t in list)
            //{
            //    WriteLine(t);
            //}

            //отсоединенный режим

            //List<ToursModel> list = DL.Tours.Tour_transport_detached_mode("Автобус");
            //foreach (ToursModel t in list)
            //{
            //    WriteLine(t);
            //}

            //15.Отобразить информацию о самой популярной гостинице
            //среди туристов(по количеству туристов)
            //List<HotelMiniModel> hotels = DL.HotelMini.PopularHotel();
            //foreach (var item in hotels)
            //{
            //    WriteLine(item);
            //}

            //отсоединенный режим

            //List<HotelModel> hotels = DL.PopularHotel_detached_mode();

            //foreach (var item in hotels)
            //{
            //    WriteLine(item);
            //}


            //List<ToursModel> list = DL.Tours.EmployeeTour(19);
            //foreach (var item in list)
            //{
            //    WriteLine(item);
            //}
        }
    }
}


    

        
    

