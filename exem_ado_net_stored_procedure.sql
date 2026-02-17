--Все запросы по экзамену переделанные в хранимые процедуры

--1.Предоставьте информацию о всех актуальных турах
create proc stp_ActualTour
as
begin
select *
from Tours t
where t.StartDate > getdate()
end

exec stp_ActualTour

--2.Отобразите информацию о всех турах, которые стартуют
--в указанном диапазоне дат. Диапазон дат передаётся в качестве параметра 

create proc stp_StartOnCertainDates
@starddate date,
@enddate date
as 
select *
from Tours t
where t.StartDate between @starddate and @enddate

exec stp_StartOnCertainDates '2025-12-30', '2026-01-06'

--3.Отобразите информацию о всех турах, которые посетят
--указанную страну. Страна передаётся в качестве параметра 
create proc stp_TourCountry
@country nvarchar(20)
as
select t.Id, t.NameTour, t.CostTour, t.StartDate, t.EndDate, t.MaxValueTourist
from Tours t, Countries c
where t.Id = c.TourId and c.Name_ in (select Name_
                        from Countries
                        where Name_ = @country)

exec stp_TourCountry N'Россия';

--4.Отобразите самую популярную туристическую страну (по
--самому большому количеству туров с учетом архивных)
create proc stp_PopulistCountry

as
begin
    declare @tmp_country table (nc nvarchar(50), count_tours int);

    insert @tmp_country (nc, count_tours)
    select Name_, count(*) AS count_tours
    from (
        (
        select c.Name_
        from Tours t, Countries c
        where t.Id = c.TourId
        )
       union all
       (
        select ca.Name_
        from ArchiveTours a, CountryArchives ca
        where a.Id = ca.ArchiveTourId
        )
    ) as AllTours
    group by Name_;

    
    select tc.nc, tc.count_tours
    from @tmp_country tc
    where tc.count_tours = 
    (
        select max(count_tours)
        from @tmp_country
    )
end;

exec stp_PopulistCountry


--5.Показать самый популярный актуальный тур (по макси-
--мальному количеству купленных туристических путевок)

create proc stp_PopularTour 
as
select NameTour, CountPaidTour
from (
    select t.NameTour, 
           (select count(*) 
            from AgencyClients a 
            where a.TourId = t.Id) as CountPaidTour
    from Tours t
) as Tour
where CountPaidTour = (
    select max(CountPaidTour)
    from (
        select (select count(*) 
                from AgencyClients a 
                where a.TourId = t.Id) as CountPaidTour
        from Tours t
    ) as Tour
);

exec stp_PopularTour


--6. Показать самый популярный архивный тур (по макси-
--мальному количеству купленных туристических путевок)

create proc stp_PopularArchiveTour 
as
select NameTour, CountPaidTour
from (
    select t.NameTour, 
           (select count(*) 
            from AgencyClients a 
            where a.ArchiveTourId = t.id) as CountPaidTour
    from ArchiveTours t
) as tour
where CountPaidTour = (
    select max(CountPaidTour)
    from (
        select (select count(*) 
                from AgencyClients a 
                where a.ArchiveTourId = t.Id) as CountPaidTour
        from ArchiveTours t
    ) as tour
);

exec stp_PopularArchiveTour

--7.Показать самый непопулярный актуальный тур (по мини-
--мальному количеству купленных туристических путевок)

create proc stp_AntiPopularTour 
as
select NameTour, CountPaidTour
from (
    select t.NameTour, 
           (select count(*) 
            from AgencyClients a 
            where a.TourId = t.Id) as CountPaidTour
    from Tours t
) as tour
where CountPaidTour = (
    select min(CountPaidTour)
    from (
        select (select count(*) 
                from AgencyClients a 
                where a.TourId = t.Id) as CountPaidTour
        from Tours t
    ) as tour
);

exec stp_AntiPopularTour


--8.Показать для конкретного туриста по ФИО список всех
--его туров. ФИО туриста передаётся в качестве параметра

create procedure stp_GetTouristTours
    @firstname nvarchar(20),
    @patronymic nvarchar(20),
    @surname nvarchar(25)
as
begin
    select t.NameTour, t.StartDate, t.EndDate, t.CostTour, 'active tour' as TourType
    from AgencyClients a, Tours t
    where a.TourId = t.Id
      and a.Name_ = @firstname 
      and a.Patronymic =  @patronymic
      and a.Surname = @surname
    
    union all
    
    select at_.NameTour, at_.StartDate, at_.EndDate, at_.CostTour, 'archive tour' as TourType
    from AgencyClients a, ArchiveTours at_
    where a.ArchiveTourId = at_.Id
      and a.Name_ = @firstname 
      and a.Patronymic =  @patronymic
      and a.Surname = @surname
end;

exec stp_GetTouristTours N'Глеб', N'Глебович', N'Грибов'

--9. Проверить для конкретного туриста по ФИО находится
--ли он сейчас в туре. ФИО туриста передаётся в качестве
--параметра
 create procedure stp_IsOnTour
    @firstname nvarchar(20),
    @patronymic nvarchar(20),
    @surname nvarchar(25),
    @res bit output
as
begin
if exists(select*
 from AgencyClients a, Tours t
    where a.TourId = t.Id
      and a.Name_ = @firstname 
      and a.Patronymic =  @patronymic
      and a.Surname = @surname and t.StartDate <= getdate() and t.EndDate >= getdate())
      begin
set @res = 1
    select a.Name_, a.Patronymic, a.Surname, t.NameTour, t.StartDate, t.EndDate, 'is on tour' as IsOnTour
    from AgencyClients a, Tours t
    where a.TourId = t.Id
      and a.Name_ = @firstname 
      and a.Patronymic =  @patronymic
      and a.Surname = @surname and t.StartDate <= getdate() and t.EndDate >= getdate()
      end
else
begin
set @res = 0;
Print N'Клиент не находится в туре'
end
end

 exec stp_IsOnTour N'Глеб', N'Глебович', N'Грибов', 0

 --10.Отобразить информацию о том, где находится конкрет-
--ный турист по ФИО. Если турист не в туре сгенерировать
--ошибку с описанием возникшей проблемы. ФИО туриста
--передаётся в качестве параметра

create procedure stp_GetLocation
    @firstname nvarchar(20),
    @patronymic nvarchar(20),
    @surname nvarchar(25),
    @res bit output
as
begin
if (
    select count(*)
    from AgencyClients a
     where a.Name_ = @firstname
     and a.Patronymic = @patronymic
     and a.Surname = @surname
     and a.TourId in (
              Select t.Id
              From Tours t
              Where t.StartDate <= getdate()
                and t.EndDate >= getdate()
          )
    ) > 0

    begin
select a.Name_, a.Patronymic, a.Surname, t.NameTour, t.StartDate, t.EndDate, 'is on tour' as IsOnTour
    from AgencyClients a, Tours t
    where a.TourId = t.Id
      and a.Name_ = @firstname 
      and a.Patronymic =  @patronymic
      and a.Surname = @surname and t.StartDate <= getdate() and t.EndDate >= getdate()
          set @res = 1
    end
    else
    begin
    set @res = 0
        Print N'Турист не находится в туре';
    end
end

 exec stp_GetLocation N'Глеб', N'Глебович', N'Грибов', 0

  --11.Отобразить информацию о самом активном туристе (по
--количеству приобретённых туров)

create proc ActiveTourist
as
begin
    declare @tmp_tourist table (nt nvarchar(20), pt nvarchar(20), st nvarchar(25), count_tourist int);

    insert @tmp_tourist(nt, pt, st, count_tourist)
    select Name_, Patronymic, Surname, count(*) as count_tourist
    from (
        ( 
        select a.Name_, a.Patronymic, a.Surname
        from Tours t, AgencyClients a
        where t.Id = a.TourId
        )
       union all
       (
        select a.Name_, a.Patronymic, a.Surname
        from ArchiveTours arch, AgencyClients a
        where arch.Id = a.ArchiveTourId
        )
    ) as AllTours
    group by Name_, Patronymic, Surname


    select tt.nt, tt.pt, tt.st, tt.count_tourist
    from @tmp_tourist tt
    where tt.count_tourist = 
    (
        select max(count_tourist)
        from @tmp_tourist
    )
end;

exec ActiveTourist

--12.Отобразить информацию о всех турах указанного способа передвижения.
--Способ передвижения передаётся в качестве параметра

create proc stp_Tour_Transport
@NameTransport nvarchar(20)
as
begin
select t.Id, t.NameTour, t.CostTour, t.StartDate, t.EndDate, t.MaxValueTourist
from Transports tt, Tours t
where tt.TourId = t.Id and tt.Name_= @NameTransport
group by t.Id, t.NameTour, t.CostTour, t.StartDate, t.EndDate, t.MaxValueTourist

union all

select t.Id, t.NameTour, t.CostTour, t.StartDate, t.EndDate, t.MaxValueTourist
from TransportArchives tt, ArchiveTours t
where tt.ArchiveTourId = t.Id and tt.Name_= @NameTransport
group by t.Id,  t.NameTour, t.CostTour, t.StartDate, t.EndDate, t.MaxValueTourist
end 

exec stp_Tour_Transport N'Автобус'

--15.Отобразить информацию о самой популярной гостинице
--среди туристов (по количеству туристов)

create proc stp_PopulistHotel
as
begin
    declare @tmp_hotel table (id int, nh nvarchar(50), lh nvarchar(200), ih nvarchar(max), imh nvarchar(max), count_tourists int);

    insert @tmp_hotel (id, nh, lh, ih, imh, count_tourists)
    select Id, Name_, Location_, Information_, ImageHotel, count(*) as count_tourists
    from (
        select h.Id, h.Name_, h.Location_, h.Information_, h.ImageHotel
        from Hotels h, Tours t, AgencyClients ac
        where h.TourId = t.Id AND ac.TourId = t.Id
        
        union all 
        
        select ha.Id, ha.Name_, ha.Location_, ha.Information_, ha.ImageHotel 
        from HotelArchives ha, ArchiveTours at_, AgencyClients ac
        where ha.ArchiveTourId = at_.Id AND ac.ArchiveTourId = at_.Id
    ) as AllTourists
    group by Id, Name_, Location_, Information_, ImageHotel;
    select th.id, th.nh, th.lh, th.ih, th.imh, th.count_tourists
    from  @tmp_hotel th
    where th.count_tourists = (
        select max(count_tourists)
        from @tmp_hotel
    )
end;

exec stp_populistHotel


 --Запросы, которых не было в экзамене


 --Запросы, которых не было в экзамене

 --4--Хранимая процедура на изменение значения в поле (update)-------------------------------------------------------------
--изменить поле оплата тура в таблице ListPotentialTourists(не было в экзамене)
--при изменении поля с 0 на 1 (поле битовое) потенциальный клиент становится клиентом турагенства, срабатывает триггер
create proc stp_PaidTour
@clientId int
as
begin
begin transaction
if exists (select* 
           from PotentialTourists
           where Id = @clientId)
begin
update PotentialTourists
set IsPaidTour = 1
where Id = @clientId
commit
end
else 
begin 
Print N'Клиента с таким Id не существует'
rollback
end
end;

exec stp_PaidTour '44'

--Показать всех потенциальных клиентов турагенства
create proc stp_AllPotentialTourists
as
begin
	select * From PotentialTourists
end;

exec stp_AllPotentialTourists

--5--Хранимая процедура на добавление тура (insert через параметр output)-------------------------------------------------
--Добавить актуальный тур (не было в экзамене)
create proc stp_AddTour

@NameTour nvarchar(100),
@CostTour money,
@StartDate date,
@EndDate date,
@MaxValueTourist int,
@TourId int output
as
begin
insert Tours(NameTour, CostTour, StartDate, EndDate, MaxValueTourist)
values (@NameTour, @CostTour, @StartDate, @EndDate, @MaxValueTourist)
set @TourId = scope_identity();
end

--показать всеx сотрудников
create proc stp_Employee
as
begin
	select * From Employees
end;

exec stp_Employee

--показать всех клиентов
create proc stp_AgencyClients
as
begin
	select * From AgencyClients
end;

exec stp_AgencyClients