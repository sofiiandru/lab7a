using lab5a.Models;
using lab5a.Models.RBAC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab5a.Interfaces
{
    internal interface IBookingService
    {
        int BookRoom(User user, Room room, DateOnly startDate, DateOnly endDate, GuestInfo guestInfo);
        int BookHall(User user, ConferenceHall hall, DateTime startDateTime, int hours, GuestInfo guestInfo);
        void CancelBooking(int bookingId);
        List<Booking> GetAllBookings();
    }
}
