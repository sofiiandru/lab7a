using lab5a.Interfaces;
using lab5a.Models;
using lab5a.Models.RBAC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// guest - переглядає свої броні, бронює,  Receptionist - бронює та скасовує, Manager - все + дивитись звіт по всім guest
namespace lab5a.Services
{
    internal class SecureBookingServiceDecorator : IBookingService
    {
        private readonly IBookingService bookingService;
        private readonly AuthorizationService authService;
        private readonly User currentUser;
        public SecureBookingServiceDecorator(IBookingService service, AuthorizationService authService, User currentUser)
        {
            this.bookingService = service;
            this.authService = authService;
            this.currentUser = currentUser;
        }
        public List<Booking> GetAllBookings()
        {
            if (authService.CheckPermission(currentUser, "VIEW_REPORTS"))
            {
                return bookingService.GetAllBookings();
            }
            else if (authService.CheckPermission(currentUser, "VIEW_BOOKINGS"))
            {
                return bookingService.GetAllBookings()
                                     .Where(b => b.UserId == currentUser.Id)
                                     .ToList();
            }
            throw new UnauthorizedAccessException("У Вас немає прав переглядати бронювання.");
        }
        public int BookRoom(User user, Room room, DateOnly startDate, DateOnly endDate, GuestInfo guestInfo)
        {
            if (!authService.CheckPermission(currentUser, "BOOK_ROOM"))
                throw new UnauthorizedAccessException("У Вас немає прав бронювати кімнати.");

            return bookingService.BookRoom(currentUser, room, startDate, endDate, guestInfo);
        }
        public int BookHall(User user, ConferenceHall hall, DateTime startDateTime, int hours, GuestInfo guestInfo)
        {
            if (!authService.CheckPermission(currentUser, "BOOK_ROOM"))
                throw new UnauthorizedAccessException("У Вас немає прав бронювати конференц-зали.");

            return bookingService.BookHall(currentUser, hall, startDateTime, hours, guestInfo);
        }
        public void CancelBooking(int bookingId)
        {
            if (!authService.CheckPermission(currentUser, "CANCEL_BOOKING"))
                throw new UnauthorizedAccessException("У Вас немає прав скасовувати бронювання.");

            bookingService.CancelBooking(bookingId);
        }
    }
}
