-- исправление ошибок, допущенных при написании базы данных на codefirst
exec sp_rename 'dbo.Employees.Name', 'Name_', 'column';
exec sp_rename 'dbo.AgencyClients.Name', 'Name_', 'column';
exec sp_rename 'dbo.Cities.Name', 'Name_', 'column';
exec sp_rename 'dbo.CityArchives.Name', 'Name_', 'column';
exec sp_rename 'dbo.Countries.Name', 'Name_', 'column';
exec sp_rename 'dbo.CountryArchives.Name', 'Name_', 'column';
exec sp_rename 'dbo.Hotels.Name', 'Name_', 'column';
exec sp_rename 'dbo.HotelArchives.Name', 'Name_', 'column';
exec sp_rename 'dbo.Hotels.Location', 'Location_', 'column';
exec sp_rename 'dbo.HotelArchives.Location', 'Location_', 'column';
exec sp_rename 'dbo.Hotels.Information', 'Information_', 'column';
exec sp_rename 'dbo.HotelArchives.Information', 'Information_', 'column';
exec sp_rename 'dbo.LandmarkTours.Name', 'Name_', 'column';
exec sp_rename 'dbo.LandmarkArchives.Name', 'Name_', 'column';
exec sp_rename 'dbo.PotentialTouristArchives.Name', 'Name_', 'column';
exec sp_rename 'dbo.PotentialTourists.Name', 'Name_', 'column';
exec sp_rename 'dbo.Transports.Name', 'Name_', 'column';
exec sp_rename 'dbo.TransportArchives.Name', 'Name_', 'column';

alter table AgencyClients
alter column TourId int null

alter table AgencyClients
alter column ArchiveTourId int null

--2. Заполнение базы данных
insert Employees(Name_, Patronymic, Surname, Position, NumberPhone, Email, DateEmployment)
values
(N'Серафимов','Серафим','Серафимович','Бухгалтер','+7-900-900-00-10','Serafimov@travel.ru','2010-01-02 00:00:00'),
(N'Пётр','Петрович','Петров','Старший менеджер','+7-900-900-00-01','Petrov@travel.ru','2010-01-02 00:00:00'),
(N'Иван','Иванович','Иванов','Менеджер','+7-900-900-00-02','Ivanov@travel.ru', '2011-01-10 00:00:00'),
(N'Спиридон','Спиридонович','Спиридонов','Менеджер','+7-900-900-00-03','Spiridonov@travel.ru','2012-01-10 00:00:00')


insert Tours (NameTour, CostTour, StartDate, EndDate, MaxValueTourist)
values
(N'Зимний тур на Байкал', 72000, '2025-31-12', '2026-06-01', 12),
(N'Зарядись энергией в Мексике под парусами', 157000, '2026-01-02', '2026-14-02', 7),
(N'Три дня волшебной Каппадокии', 43000, '2025-10-12', '2025-12-12', 5),
(N'Цветение Маральника. Тур на Алтай 3 дня', 34000, '2026-27-04', '2026-29-04', 10)

insert Transports(Name_, TourId)
values
(N'Поезд', 1),
(N'Самолет', 2),
(N'Самолет', 3),
(N'Автобус', 4)


insert Countries(TourId, Name_)
values
(1, N'Россия'),(2,N'Мексика'),(3,N'Турция'), (4,N'Россия')

insert Cities(Name_, DateVisit, TourId)
values
(N'Иркутск', '2025-31-12',1),(N'Листвянка', '2026-02-01', 1),(N'Ла Пас', '2026-01-02',2),(N'Лос Исолтес','2026-02-02',2),(N'Невхешир','2025-10-12',3),(N'Северная Каппадокия','2025-11-12',3),(N'Южная Каппадокия','2025-12-12',3), (N'Горно-Алтайск', '2026-27-04',4)

insert LandmarkTours (Name_, IncludedPriceTour, TourId)
values
(N'Добро пожаловать в Сибирь! Прогулка по Иркутску', 1, 1), (N'Открываем Байкал! Поход в Байкальский музей', 1, 1),(N'В живописном царстве льда! Ольхонские ворота', 0, 1),
(N'Сан Хосе! Каякинг через мангровые заросли', 0, 2),(N'Los Islotes! Плаванье с морскими львами.',1, 2),
(N'Полет на воздушном шаре!', 1, 3),(N'Деринкуя — подземный город из нескольких этажей!', 0, 3),
(N'Смотровая площадка на долину реки Чуя.', 1, 4), (N'Алтайский Марс!', 0, 4)


insert Hotels (Name_, Location_, Information_, TourId)
values
(N'Пушкин', N'г. Иркутск, ул. Сухэ-Батора, 18', N'Пространство, где классика встречается с современными технологиями, а вдохновение — с безупречным комфортом.',  1),
(N'Яхта Lagoon 42', N'Бухта Энсенада-Гранде', N'Популярная бухта, окруженная бирюзовыми водами, высокими скалистыми утесами и пляжами с белым песком', 2),
(N'Garden Suites Hotel Cappadocia', N'?sali Gaferli Avc?lar Mah. Fatih Sk. No:45 G?reme/Nev?ehir NO:45, Гёреме', N'Oтель, расположенный в городе Гёреме. К услугам гостей сад, общий лаундж, терраса и бар', 3),
(N'База отдыха Start', N'Алтай, Улаганский р-н, с. Чибит, ул. Садовая, д. 10', N'База отдыха, где каждый момент превращается в незабываемое приключение среди природных красот и гармонии', 4)


insert PotentialTourists(Name_, Patronymic, Surname, NumberPhone, Email, TourId, IsPaidTour)
values
(N'Михаил', N'Михаилович', N'Малинкин', '+7-920-000-90-20', 'Malinkin@turist.ru', 1, 0),
(N'Глеб', N'Глебович', N'Голубичкин', '+7-930-000-90-30', 'Golybichkin@turist.ru', 2, 0),
(N'Николай', N'Николаевич', N'Клюковкин', '+7-940-000-90-40', 'Klyckovkin@turist.ru', 3, 0),
(N'Евгейний', N'Евгеньевич', N'Ежевичкин', '+7-950-000-90-50', 'Ezhevichkin@turist.ru', 4, 0),
('Станислав','Станиславович','Станиславов','+7900-800-91-91','Stanislavov@tourist.ru',1,0)


insert AgencyClients(Name_, Patronymic, Surname, NumberPhone, Email, TourId, ArchiveTourId)
values
(N'Глеб', N'Глебович', N'Грибов', '+7-930-000-90-80', 'Gribov@turist.ru', 2, null),
(N'Николай', N'Николаевич', N'Лисисчкин', '+7-930-000-91-00', 'Lisichkin@turist.ru', 1, null),
(N'Анастасия', N'Николаевна', N'Карамазова', '+7-930-000-92-00', 'Karamazova@turist.ru', 1, null)

insert ResponsibleForTours (EmployeeId, TourId)
values
(12,2), (12,1), (19,3), (20,4)




