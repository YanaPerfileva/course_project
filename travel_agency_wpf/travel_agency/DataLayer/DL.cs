using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Linq;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using exam_travel_agency_ADO.net.ClassForLINQ;
using exam_travel_agency_ADO.net.ClassForStoredProcedure;
using exam_travel_agency_ADO_net.Models;
using static travel_agency.DataLayer.DL;

namespace travel_agency.DataLayer
{
    public class DL
    {

        public static string ConnectionString { get; set; } =
               ConfigurationManager.ConnectionStrings["exam_travel_agency_db"].ConnectionString;
        static SqlConnection conn;


       


        public static void ArchiveCompletedTours()
        {
            using (var conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("sp_ArchiveCompletedTours", conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static int AddPotentialTourist(PotentialTourist tourist)
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            SqlCommand cmd = new SqlCommand("stp_AddPotentialTourist", conn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Name_", tourist.Name ?? "");
            cmd.Parameters.AddWithValue("@Patronymic", tourist.Patronymic ?? "");
            cmd.Parameters.AddWithValue("@Surname", tourist.Surname ?? "");
            cmd.Parameters.AddWithValue("@NumberPhone", tourist.NumberPhone ?? "");
            cmd.Parameters.AddWithValue("@Email", tourist.Email ?? "");
            cmd.Parameters.AddWithValue("@TourId", tourist.TourId);

            SqlParameter idParam = new SqlParameter("@NewId", SqlDbType.Int);
            idParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(idParam);

            try
            {
                conn.Open();
                cmd.ExecuteNonQuery();
                return (int)idParam.Value;
            }
            finally
            {
                if (conn.State == ConnectionState.Open) conn.Close();
                conn.Dispose();
                cmd.Dispose();
            }
        }

        public static class Tours
        {
            //Не было в экзамене добавить тур (присоединенный режим, доступен для директора и менеджеров)
            public static int AddTour(ToursModel tmp)
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    string cust_add = "dbo.stp_AddTour";
                    SqlCommand cmd = new SqlCommand(cust_add, conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlCommandBuilder.DeriveParameters(cmd);
                    cmd.Parameters["@TourId"].Value = DBNull.Value;
                    cmd.Parameters["@NameTour"].Value = tmp.NameTour;
                    cmd.Parameters["@CostTour"].Value = tmp.CostTour;
                    cmd.Parameters["@StartDate"].Value = tmp.StartDate;
                    cmd.Parameters["@EndDate"].Value = tmp.StartDate;
                    cmd.Parameters["@MaxValueTourist"].Value = tmp.MaxValueTourist;
                    cmd.ExecuteNonQuery();
                    int new_id = (int)(cmd.Parameters["@TourId"].Value);
                    return new_id;
                }
            }
            //1.Предоставьте информацию о всех актуальных турах (отсоединенный режим, доступен для туристов)
            public static List<ToursModel> All_detached_mode()
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter actual_tour_adapter = new SqlDataAdapter();
                    actual_tour_adapter.InsertCommand = new SqlCommand("dbo.stp_ActualTour", conn);
                    actual_tour_adapter.InsertCommand.CommandType = CommandType.StoredProcedure;
                    actual_tour_adapter.SelectCommand = actual_tour_adapter.InsertCommand;
                    SqlCommandBuilder cm_builder = new SqlCommandBuilder(actual_tour_adapter);
                    DataSet ds = new DataSet();
                    actual_tour_adapter.Fill(ds, "Tours");
                    DataTable dt = ds.Tables["Tours"];
                    List<ToursModel> list_tours = new List<ToursModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        list_tours.Add(new ToursModel
                           (
                           (int)item["Id"],
                           item["NameTour"].ToString(),
                           (decimal)item["CostTour"],
                           (DateTime)item["StartDate"],
                           (DateTime)item["EndDate"],
                           (int)item["MaxValueTourist"]
                           ));
                    }
                    return list_tours;
                }
            }

            //2.Отобразите информацию о всех турах, которые стартуют
            //в указанном диапазоне дат. Диапазон дат передаётся в качестве параметра (отсоединенный режим, доступен для туристов)

            public static List<ToursModel> Certains_Dates_detached_mode(DateTime start, DateTime end)
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter certins_dates_adapter = new SqlDataAdapter();
                    certins_dates_adapter.SelectCommand = new SqlCommand("stp_StartOnCertainDates", conn);
                    certins_dates_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    certins_dates_adapter.SelectCommand.Parameters.AddWithValue("@starddate", start);
                    certins_dates_adapter.SelectCommand.Parameters.AddWithValue("@enddate", end);
                    SqlCommandBuilder cb = new SqlCommandBuilder(certins_dates_adapter);
                    DataSet ds = new DataSet();
                    certins_dates_adapter.Fill(ds, "Tours");
                    DataTable dt = ds.Tables["Tours"];
                    List<ToursModel> list_tours = new List<ToursModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        {
                            list_tours.Add(new ToursModel
                               (
                               (int)item["Id"],
                               item["NameTour"].ToString(),
                               (decimal)item["CostTour"],
                               (DateTime)item["StartDate"],
                               (DateTime)item["EndDate"],
                               (int)item["MaxValueTourist"]
                               ));
                        }
                    }
                    return list_tours;
                }
            }

            //3.Отобразите информацию о всех турах, которые посетят
            //указанную страну. Страна передаётся в качестве параметра (отсоединенный режим, доступен для туристов)

            public static List<ToursModel> Tour_country_detached_mode(string country)
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter country_adapter = new SqlDataAdapter();
                    country_adapter.SelectCommand = new SqlCommand("dbo.stp_TourCountry", conn);
                    country_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    country_adapter.SelectCommand.Parameters.AddWithValue("@country", country);
                    SqlCommandBuilder cb = new SqlCommandBuilder(country_adapter);
                    DataSet ds = new DataSet();
                    country_adapter.Fill(ds, "Country");
                    DataTable dt = ds.Tables["Country"];
                    List<ToursModel> list_tours = new List<ToursModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        {
                            list_tours.Add(new ToursModel
                               (
                               (int)item["Id"],
                               item["NameTour"].ToString(),
                               (decimal)item["CostTour"],
                               (DateTime)item["StartDate"],
                               (DateTime)item["EndDate"],
                               (int)item["MaxValueTourist"]

                               ));
                        }
                    }
                    return list_tours;
                }
            }

            //12.Отобразить информацию о всех турах указанного способа передвижения.
            //Способ передвижения передаётся в качестве параметра (отсоединенный режим, доступен для туристов)

            public static List<ToursModel> Tour_transport_detached_mode(string transport)
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    SqlDataAdapter transport_adapter = new SqlDataAdapter();
                    transport_adapter.SelectCommand = new SqlCommand("stp_Tour_Transport", conn);
                    transport_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    transport_adapter.SelectCommand.Parameters.AddWithValue("@NameTransport", transport);
                    SqlCommandBuilder cb = new SqlCommandBuilder(transport_adapter);
                    DataSet ds = new DataSet();
                    transport_adapter.Fill(ds, "Transport");
                    DataTable dt = ds.Tables["Transport"];
                    List<ToursModel> list_tours = new List<ToursModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        list_tours.Add(new ToursModel
                            (
                            (int)item["Id"],
                            item["NameTour"].ToString(),
                            (decimal)item["CostTour"],
                            (DateTime)item["StartDate"],
                            (DateTime)item["EndDate"],
                            (int)item["MaxValueTourist"]
                            ));
                    }

                    return list_tours;

                }
            }


            //Запрос LINQ Sql не было в списке вопросов
            //Показать у каждого сотрудника туры за которые он ответственен (доступен для менеджеррв и директоров)
            public static List<ToursModel> EmployeeTour(int employeeId)
            {
                string connect = ConfigurationManager.ConnectionStrings["exam_travel_agency_db"].ConnectionString;
                using (DataContext dc = new DataContext(connect))
                {
                    {
                        Table<ToursForLINQ> all_tours = dc.GetTable<ToursForLINQ>();
                        Table<ResponsibleForTourLINQ> all_responsible_tour = dc.GetTable<ResponsibleForTourLINQ>();


                        var tourId = all_responsible_tour.Where(r => r.EmployeeId == employeeId).Select(r => r.TourId).ToList();

                        var employeeTours = all_tours.Where(t => tourId.Contains(t.Id)).Select(t => new ToursModel
                        {
                            Id = t.Id,
                            NameTour = t.NameTour,
                            CostTour = t.CostTour,
                            StartDate = t.StartDate,
                            EndDate = t.EndDate,
                            MaxValueTourist = t.MaxValueTourist
                        }).ToList();
                        return employeeTours;
                    }
                }
            }

            //для того что бы видеть всех емплоеров в конце

            //Запрос LINQ Sql не было в списке вопросов
            //Показать информацию о сотруднике по номеру айди в конце


            //5.Показать самый популярный актуальный тур (по макси-
            //мальному количеству купленных туристических путевок) (отсоединенный режим, доступен для туристов)

            public static List<PopularTourModel> Popular_Tour_detached_mode()
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    SqlDataAdapter tour_adapter = new SqlDataAdapter();
                    tour_adapter.SelectCommand = new SqlCommand("stp_PopularTour", conn);
                    tour_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SqlCommandBuilder cb = new SqlCommandBuilder(tour_adapter);
                    DataSet ds = new DataSet();
                    tour_adapter.Fill(ds, "PopularTour");
                    DataTable dt = ds.Tables["PopularTour"];
                    List<PopularTourModel> list_tours = new List<PopularTourModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        list_tours.Add(new PopularTourModel
                   (
                       item["NameTour"].ToString(),
                       (int)item["CountPaidTour"]
                   ));
                    }
                    return list_tours;
                }
            }

            //6. Показать самый популярный архивный тур(по макси -
            //мальному количеству купленных туристических путевок) (отсоединенный режим, доступен для туристов)

            public static List<PopularArchiveTourModel> Popular_Archive_Tour_detached_mode()
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = new SqlCommand("stp_PopularArchiveTour", conn);
                    adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "ArchiveTour");
                    DataTable dt = ds.Tables["ArchiveTour"];
                    List<PopularArchiveTourModel> list_tours = new List<PopularArchiveTourModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        list_tours.Add(new PopularArchiveTourModel
                                (
                                item["NameTour"].ToString(),
                                (int)item["CountPaidTour"]
                                ));
                    }

                    return list_tours;
                }
            }

            //7.Показать самый непопулярный актуальный тур (по мини-
            //мальному количеству купленных туристических путевок) (отсоединенный режим, доступен для туристов)
            public static List<PopularTourModel> Anti_Popular_Tour_detached_mode()
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = new SqlCommand("stp_AntiPopularTour", conn);
                    adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "AntiPopularTour");
                    DataTable dt = ds.Tables["AntiPopularTour"];
                    List<PopularTourModel> list_tours = new List<PopularTourModel>();
                    foreach (DataRow item in dt.Rows)
                    {

                        list_tours.Add(new PopularTourModel
                            (

                            item["NameTour"].ToString(),
                            (int)item["CountPaidTour"]
                            ));
                    }
                    return list_tours;

                }
            }

            //8.Показать для конкретного туриста по ФИО список всех
            //его туров.ФИО туриста передаётся в качестве параметра (отсоединенный режим, доступен для менеджеров и деректора)

            public static List<ListToursModel> GetListTours_detached_mode(string FirstName, string Patronymic, string LastName)
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    SqlDataAdapter GetListTourist_adapter = new SqlDataAdapter();
                    GetListTourist_adapter.SelectCommand = new SqlCommand("stp_GetTouristTours", con);
                    GetListTourist_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    GetListTourist_adapter.SelectCommand.Parameters.AddWithValue("@firstname", FirstName);
                    GetListTourist_adapter.SelectCommand.Parameters.AddWithValue("@patronymic", Patronymic);
                    GetListTourist_adapter.SelectCommand.Parameters.AddWithValue("@surname", LastName);
                    SqlCommandBuilder cb = new SqlCommandBuilder(GetListTourist_adapter);
                    DataSet ds = new DataSet();
                    GetListTourist_adapter.Fill(ds, "GetListTours");
                    DataTable dt = ds.Tables["GetListTours"];
                    List<ListToursModel> list_tours = new List<ListToursModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        list_tours.Add(new ListToursModel
                            (
                            item["NameTour"].ToString(),
                            (DateTime)item["StartDate"],
                            (DateTime)item["EndDate"],
                            (float)(decimal)item["CostTour"]));
                    }
                    return list_tours;
                }

            }

            //9. и 10. Проверить для конкретного туриста по ФИО находится
            //ли он сейчас в туре. ФИО туриста передаётся в качестве
            //параметра (отсоединенный режим, доступен для менеджеров и деректора)

            public static List<ListToursModel> IsOnTour_detached_mode(string FirstName, string Patronymic, string LastName)
            {
                using (SqlConnection con = new SqlConnection(ConnectionString))
                {
                    con.Open();
                    SqlDataAdapter IsOnTour_adapter = new SqlDataAdapter();
                    IsOnTour_adapter.SelectCommand = new SqlCommand("stp_IsOnTour", con);
                    IsOnTour_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    IsOnTour_adapter.SelectCommand.Parameters.AddWithValue("@firstname", FirstName);
                    IsOnTour_adapter.SelectCommand.Parameters.AddWithValue("@patronymic", Patronymic);
                    IsOnTour_adapter.SelectCommand.Parameters.AddWithValue("@surname", LastName);
                    var res = new SqlParameter("@res", System.Data.SqlDbType.Bit);
                    res.Direction = ParameterDirection.Output;
                    IsOnTour_adapter.SelectCommand.Parameters.Add(res);
                    SqlCommandBuilder cb = new SqlCommandBuilder(IsOnTour_adapter);
                    DataSet ds = new DataSet();
                    IsOnTour_adapter.Fill(ds, "IsOnTour");
                    DataTable dt = ds.Tables["IsOnTour"];
                    if (dt == null)
                    {
                        dt = new DataTable();
                    }
                    List<ListToursModel> list_tours = new List<ListToursModel>();

                    foreach (DataRow item in dt.Rows)
                    {
                        list_tours.Add(new ListToursModel
                            (
                            item["NameTour"].ToString(),
                            (DateTime)item["StartDate"],
                            (DateTime)item["EndDate"],
                            (float)(decimal)item["CostTour"]));
                    }

                    if ((bool)res.Value == false)
                    {
                        Console.WriteLine("Клиент не в туре");
                    }

                    return list_tours;

                }
            }

        }

        //4.Отобразите самую популярную туристическую страну(по
        //самому большому количеству туров с учетом архивных) (отсоединенный режим, доступен для туристов)
        public static class Country
        {

            public static List<CountryMiniModel> PopularCountry_detached_mode()
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter();
                    adapter.SelectCommand = new SqlCommand("dbo.stp_PopulistCountry", conn);
                    adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                    DataSet ds = new DataSet();
                    adapter.Fill(ds, "PopularCountry");
                    DataTable dt = ds.Tables["PopularCountry"];
                    List<CountryMiniModel> list_country = new List<CountryMiniModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        list_country.Add(new CountryMiniModel
                        (
                            item["nc"].ToString()
                        ));

                    }

                    return list_country;
                }
            }

        }
        public static class AgencyClients
        {
            // 11.Отобразить информацию о самом активном туристе (по
            //количеству приобретённых туров) (отсоединенный режим, доступный для директоров и менеджеров)

            public static List<AgencyClientsModel> ActiveTourist_detached_mode()
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter activetourist_adapter = new SqlDataAdapter();
                    activetourist_adapter.SelectCommand = new SqlCommand("ActiveTourist", conn);
                    activetourist_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SqlCommandBuilder builder = new SqlCommandBuilder(activetourist_adapter);
                    DataSet ds = new DataSet();
                    activetourist_adapter.Fill(ds, "ActiveTourist");
                    DataTable dt = ds.Tables["ActiveTourist"];
                    List<AgencyClientsModel> list_ac = new List<AgencyClientsModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        list_ac.Add(new AgencyClientsModel
                            (

                        item["nt"].ToString(),
                        item["pt"].ToString(),
                        item["st"].ToString(),
                        (int)item["count_tourist"]
                        ));
                    }
                    return list_ac;
                }
            }

            public static List<AgencyClientsAll> All_Tourist()
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter activetourist_adapter = new SqlDataAdapter();
                    activetourist_adapter.SelectCommand = new SqlCommand("stp_AgencyClients", conn);
                    activetourist_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SqlCommandBuilder builder = new SqlCommandBuilder(activetourist_adapter);
                    DataSet ds = new DataSet();
                    activetourist_adapter.Fill(ds, "AgencyClients");
                    DataTable dt = ds.Tables["AgencyClients"];
                    List<AgencyClientsAll> list_ac = new List<AgencyClientsAll>();
                    foreach (DataRow item in dt.Rows)
                    {
                        int id = (int)item["Id"];
                        string name = item["Name_"].ToString();
                        string pa = item["Patronymic"].ToString();
                        string la = item["Surname"].ToString();
                        string nf = item["NumberPhone"].ToString();
                        string e = item["Email"].ToString();
                        int t = (int)item["TourId"];
                        int at;
                        if (item["ArchiveTourId"] != DBNull.Value)
                        {
                            at = (int)item["ArchiveTourId"];
                        }
                        else
                        {
                            at = 0;
                        }

                        list_ac.Add(new AgencyClientsAll(id, name, pa, la, nf, e, t, at)
                        );
                    }
                    return list_ac;

                }
            }

        }

        //15.Отобразить информацию о самой популярной гостинице
        //среди туристов(по количеству туристов) (отсоединенный режим, доступен для туристов)

        public class Hotel
        {
            public static List<HotelModel> PopularHotel_detached_mode()
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    SqlDataAdapter popularhotel_adapter = new SqlDataAdapter();
                    popularhotel_adapter.SelectCommand = new SqlCommand("stp_PopulistHotel", conn);
                    popularhotel_adapter.SelectCommand.CommandType = CommandType.StoredProcedure;
                    SqlCommandBuilder builder = new SqlCommandBuilder(popularhotel_adapter);
                    DataSet ds = new DataSet();
                    popularhotel_adapter.Fill(ds, "ActiveTourist");
                    DataTable dt = ds.Tables["ActiveTourist"];
                    List<HotelModel> list_hotel = new List<HotelModel>();
                    foreach (DataRow item in dt.Rows)
                    {
                        int id = (int)item["id"];
                        string nameHotel = item["nh"].ToString();
                        string location = item["lh"].ToString();
                        string information = item["ih"].ToString();
                        int countTourists = Convert.ToInt32(item["count_tourists"]);
                        list_hotel.Add(new HotelModel(id, nameHotel, location,
                                   information, countTourists));
                    }
                    return list_hotel;
                }
            }
        }
        //Оплата тура у потенциального клиента(присоединенный режим, доступен для директора и бухгалтера)
        public static void Update_Paid_Tour(int Id)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {

                conn.Open();
                string custId = "stp_PaidTour";
                SqlCommand cmd = new SqlCommand(custId, conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@clientId", SqlDbType.Int).Value = Id;
                cmd.ExecuteNonQuery();
            }
        }
        //для того что бы бухгалтер видел потенциальных клиентов
        public static List<PotentialTourists> All_Potential_tourists_detached_mode()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                SqlDataAdapter actual_tour_adapter = new SqlDataAdapter();
                actual_tour_adapter.InsertCommand = new SqlCommand("dbo.stp_AllPotentialTourists", conn);
                actual_tour_adapter.InsertCommand.CommandType = CommandType.StoredProcedure;
                actual_tour_adapter.SelectCommand = actual_tour_adapter.InsertCommand;
                SqlCommandBuilder cm_builder = new SqlCommandBuilder(actual_tour_adapter);
                DataSet ds = new DataSet();
                actual_tour_adapter.Fill(ds, "AllPotentialTourists");
                DataTable dt = ds.Tables["AllPotentialTourists"];
                List<PotentialTourists> list_tourist = new List<PotentialTourists>();
                foreach (DataRow item in dt.Rows)
                {
                    list_tourist.Add(new PotentialTourists
                       (
                       (int)item["Id"],
                       item["Name_"].ToString(),
                       item["Patronymic"].ToString(),
                       item["Surname"].ToString(),
                       item["NumberPhone"].ToString(),
                       item["Email"].ToString(),
                       (bool)item["IsPaidTour"],
                       (int)item["TourId"]
                       ));
                }
                return list_tourist;
            }
        }

        public static List<EmployeeModel> All_Employee()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();
                SqlDataAdapter actual_tour_adapter = new SqlDataAdapter();
                actual_tour_adapter.InsertCommand = new SqlCommand("dbo.stp_Employee", conn);
                actual_tour_adapter.InsertCommand.CommandType = CommandType.StoredProcedure;
                actual_tour_adapter.SelectCommand = actual_tour_adapter.InsertCommand;
                SqlCommandBuilder cm_builder = new SqlCommandBuilder(actual_tour_adapter);
                DataSet ds = new DataSet();
                actual_tour_adapter.Fill(ds, "Employees");
                DataTable dt = ds.Tables["Employees"];
                List<EmployeeModel> list_employee = new List<EmployeeModel>();
                foreach (DataRow item in dt.Rows)
                {
                    list_employee.Add(new EmployeeModel
                       (
                       (int)item["Id"],
                       item["Name_"].ToString(),
                       item["Patronymic"].ToString(),
                       item["Surname"].ToString(),
                       item["Position"].ToString(),
                       item["NumberPhone"].ToString(),
                       item["Email"].ToString(),
                       (DateTime)item["DateEmployment"]

                       ));
                }
                return list_employee;
            }
        }

        //Запрос LINQ Sql не было в списке вопросов
        //Показать информацию о сотруднике по номеру айди
        public static List<EmployeeModel> InfoEmployee(int employeeId)
        {
            string connect = ConfigurationManager.ConnectionStrings["exam_travel_agency_db"].ConnectionString;
            using (DataContext dc = new DataContext(connect))
            {
                {
                    Table<EmployeeLINQ> all_employee = dc.GetTable<EmployeeLINQ>();

                 
                    var res = all_employee.Where(c => c.Id == employeeId).Select(c => new EmployeeModel

                    {
                        Id = c.Id,
                        Name_= c.Name_,
                        Patronymic = c.Patronymic,
                        Surname = c.Surname,
                        Position = c.Position,
                        NumberPhone = c.NumberPhone,
                        Email = c.Email,
                        DateEmployment = c.DateEmployment
                    }).ToList();

                    return res;

                }
            }
        }
    }
    

}

