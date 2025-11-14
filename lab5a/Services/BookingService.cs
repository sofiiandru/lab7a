using lab5a.Exceptions;
using lab5a.Interfaces;
using lab5a.Models;
using lab5a.Models.RBAC;
using lab5a.Strategies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Services
{
    internal class BookingService : IBookingService
    {
        private readonly List<Booking> _bookings = new List<Booking>();
        private int bookingCounter = 1;
        private bool DateCheck(DateOnly startA, DateOnly endA, DateOnly startB, DateOnly endB)
            => startA <= endB && startB <= endA;

        private bool TimeCheck(DateTime startA, DateTime endA, DateTime startB, DateTime endB)
            => startA < endB && startB < endA;
        private IPricingStrategy SelectStrategy(HotelAsset asset, DateOnly date)
        {
            if (asset is IResidential) 
            {
                return (date.Month >= 6 && date.Month <= 8 || date.DayOfWeek == DayOfWeek.Friday || date.DayOfWeek == DayOfWeek.Saturday)
                    ? new SeasonalPricing()
                    : new StandardPricing();
            }
            else if (asset is IRentableByHour) 
            {
                return (date.DayOfWeek == DayOfWeek.Saturday || date.DayOfWeek == DayOfWeek.Sunday)
                    ? new SeasonalPricing()
                    : new StandardPricing();
            }
            else
            {
                throw new IncompatibleStrategyException("Цей актив не можна використовувати для розрахунку ціни.");
            }
        }

        public int BookRoom(User user, Room room, DateOnly startDate, DateOnly endDate, GuestInfo guestInfo)
        {
            if (endDate < startDate)
                throw new Exception("Дата завершення не може бути раніше дати початку.");
            foreach (var existing in _bookings.Where(b => b.Mode == BookingMode.ByNight && b.Asset.Id == room.Id))
            {
                if (DateCheck(startDate, endDate, existing.StartDate, existing.EndDate))
                {
                    throw new AssetAlreadyBookedException(
                        $"Обрана кімната вже зайнята на період {existing.StartDate:yyyy-MM-dd} — {existing.EndDate:yyyy-MM-dd}.");
                }
            }
            var booking = new Booking(room, startDate, endDate)
            {
                Guest = guestInfo,
                Id = bookingCounter++,
                UserId = user.Id
            };
            _bookings.Add(booking);
            
            IPricingStrategy strategy = SelectStrategy(room, startDate);

            double price;
            try
            {
                price = strategy.CalculatePrice(room, booking.Nights, startDate);
            }
            catch (Exception ex)
            {
                throw new IncompatibleStrategyException(
                    $"Не вдалося розрахувати ціну для активу '{room.Name}': {ex.Message}");
            }
            Console.WriteLine($"Ім'я гостя: {guestInfo.Name}, Контакт: {guestInfo.Phone}");
            Console.WriteLine($"Кімнату {room.Name} #{room.Id} заброньовано з {startDate:yyyy-MM-dd} по {endDate:yyyy-MM-dd}. Вартість: {price:0.00} грн.");
            return booking.Id;
        }
        public int BookHall(User user, ConferenceHall hall, DateTime startDateTime, int hours, GuestInfo guestInfo)
        {
            if (hours < 1) throw new ArgumentException("Кількість годин має бути не менше 1.");
            DateTime endDateTime = startDateTime.AddHours(hours);
            foreach (var existing in _bookings.Where(b => b.Mode == BookingMode.ByHour && b.Asset.Id == hall.Id))
            {
                if (TimeCheck(startDateTime, endDateTime, existing.StartDateTime, existing.EndDateTime))
                {
                    throw new AssetAlreadyBookedException(
                        $"Обраний зал вже зайнятий у проміжок {existing.StartDateTime:yyyy-MM-dd HH:mm} — {existing.EndDateTime:yyyy-MM-dd HH:mm}.");
                }
            }
            var booking = new Booking(hall, startDateTime, hours)
            {
                Guest = guestInfo,
                Id = bookingCounter++,
                UserId = user.Id
            };
            _bookings.Add(booking);
            DateOnly startDate = DateOnly.FromDateTime(startDateTime);
            IPricingStrategy strategy = SelectStrategy(hall, startDate);
            double price;
            try
            {
                price = strategy.CalculatePrice(hall, hours, startDate);
            }
            catch (Exception ex)
            {
                throw new IncompatibleStrategyException(
                    $"Не вдалося розрахувати ціну для активу '{hall.Name}': {ex.Message}");
            }
            Console.WriteLine($"Ім'я гостя: {guestInfo.Name}, Контакт: {guestInfo.Phone}");
            Console.WriteLine($"Зал {hall.Name} #{hall.Id} заброньовано {startDateTime:yyyy-MM-dd HH:mm} — {endDateTime:HH:mm}. Вартість: {price:0.00} грн.");
            return booking.Id;
        }
        public void CancelBooking(int bookingId)
        {
            var booking = _bookings.FirstOrDefault(b => b.Id == bookingId);
            if (booking != null)
            {
                _bookings.Remove(booking);
                Console.WriteLine($"Бронювання #{bookingId} скасовано.");
            }
            else
            {
                Console.WriteLine($"Бронювання #{bookingId} не знайдено.");
            }
        }
        public List<Booking> ViewReports()
        {
            return new List<Booking>(_bookings);
        }
        public List<Booking> GetAllBookings()
        {
            return new List<Booking>(_bookings);
        }
    }
}
