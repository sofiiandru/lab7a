using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Models
{
    internal enum BookingMode
    {
        ByNight,
        ByHour
    }
    internal class Booking

    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public GuestInfo Guest { get; set; }
        public HotelAsset Asset { get; }
        public BookingMode Mode { get; }
        public DateOnly StartDate { get; }
        public DateOnly EndDate { get; }
        public int Nights => EndDate.DayNumber - StartDate.DayNumber;
        public DateTime StartDateTime { get; }
        public DateTime EndDateTime { get; }
        public Booking(Room room, DateOnly startDate, DateOnly endDate)
        {
            Asset = room;
            Mode = BookingMode.ByNight;
            StartDate = startDate;
            EndDate = endDate;
        }
        public Booking(ConferenceHall hall, DateTime startDateTime, int hours)
        {
            Asset = hall;
            Mode = BookingMode.ByHour;
            StartDateTime = startDateTime;
            EndDateTime = startDateTime.AddHours(hours);
        }
    }
}
