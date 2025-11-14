//Варіант 2: Система бронювання в готелі 
using lab5a.Exceptions;
using lab5a.Interfaces;
using lab5a.Models;
using lab5a.Models.RBAC;
using lab5a.Services;
using lab5a.Strategies;
using System;

namespace lab5a
{
    internal class Program
    {
        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            var guestUser = new User("Іван", RoleType.Guest, 1);
            var receptionistUser = new User("Олена", RoleType.Receptionist, 2);
            var managerUser = new User("Марія", RoleType.Manager, 3);

            var authService = new AuthorizationService();
            var bookingService = new BookingService();

            var room1 = new StandardRoom(1, 2, 500);
            var room2 = new SuiteRoom(2, 4, 1000);
            var rooms = new List<Room> { room1, room2 };

            var hall1 = new ConferenceHall(3, "Grand Hall", 50, 300);
            var halls = new List<ConferenceHall> { hall1 };

            bool running = true;
            User currentUser = null;
            SecureBookingServiceDecorator secureBookingService = null;

            Console.WriteLine("\nВітаємо у системі бронювання готелю!");

            while (running)
            {
                if (currentUser == null)
                {
                    Console.WriteLine("\nВиберіть користувача для входу:");
                    Console.WriteLine("1 — Гість");
                    Console.WriteLine("2 — Адміністратор");
                    Console.WriteLine("3 — Менеджер");
                    Console.Write("Введіть номер: ");
                    string choice = Console.ReadLine()?.Trim();

                    currentUser = choice switch
                    {
                        "1" => guestUser,
                        "2" => receptionistUser,
                        "3" => managerUser,
                        _ => guestUser
                    };

                    secureBookingService = new SecureBookingServiceDecorator(bookingService, authService, currentUser);
                }
                    Console.WriteLine("\nЩо ви хочете зробити?");
                    Console.WriteLine("1 — Переглянути бронювання");
                    Console.WriteLine("2 — Бронювати номер");
                    Console.WriteLine("3 — Бронювати конференц-зал");
                    Console.WriteLine("4 — Скасувати бронювання");
                    Console.Write("Введіть ваш вибір: ");
                    string option = Console.ReadLine()?.Trim();

                try
                {
                    switch (option)
                    {
                        case "1":
                            var bookings = secureBookingService.GetAllBookings();
                            if (!bookings.Any())
                            {
                                Console.WriteLine("Немає доступних бронювань.");
                            }
                            else
                            {
                                foreach (var b in bookings)
                                {
                                    if (b.Mode == BookingMode.ByNight)
                                        Console.WriteLine($"{b.Asset.GetType().Name} #{b.Asset.Id}: {b.StartDate:yyyy-MM-dd} — {b.EndDate:yyyy-MM-dd}");
                                    else
                                        Console.WriteLine($"{b.Asset.Name} #{b.Asset.Id}: {b.StartDateTime:yyyy-MM-dd HH:mm} — {b.EndDateTime:HH:mm}");
                                }
                            }
                            break;

                        case "2":
                            if (!rooms.Any())
                            {
                                Console.WriteLine("Немає доступних кімнат.");
                                break;
                            }
                            Console.WriteLine("Доступні кімнати:");
                            foreach (var room in rooms)
                                Console.WriteLine($"{room.Id} — {room.GetType().Name} на {room.Capacity} осіб, {room.PricePerNight} грн/ніч");

                            Console.Write("Введіть Id кімнати для бронювання: ");
                            if (!int.TryParse(Console.ReadLine(), out int roomId) || rooms.All(r => r.Id != roomId))
                            {
                                Console.WriteLine("Невірний Id кімнати.");
                                break;
                            }
                            Room selectedRoom = rooms.Find(r => r.Id == roomId);

                            Console.Write("Введіть дату заселення (рррр-мм-дд): ");
                            DateOnly startDate = DateOnly.Parse(Console.ReadLine()!);

                            Console.Write("Введіть дату виїзду (рррр-мм-дд): ");
                            DateOnly endDate = DateOnly.Parse(Console.ReadLine()!);

                            Console.Write("Ім'я гостя: ");
                            string guestName = Console.ReadLine()!;
                            Console.Write("Контакт (телефон або email): ");
                            string guestPhone = Console.ReadLine()!;
                            Console.Write("Вік: ");
                            int guestAge = int.Parse(Console.ReadLine()!);
                            Console.Write("Стать (M/F): ");
                            string guestGender = Console.ReadLine()!;

                            var guestInfo = new GuestInfo(guestName, guestPhone, guestAge, guestGender);
                            secureBookingService.BookRoom(currentUser, selectedRoom, startDate, endDate, guestInfo);
                            Console.WriteLine("Бронювання успішне!");
                            break;

                        case "3":
                            if (!halls.Any())
                            {
                                Console.WriteLine("Немає доступних конференц-залів.");
                                break;
                            }
                            Console.WriteLine("Доступні конференц-зали:");
                            foreach (var hall in halls)
                                Console.WriteLine($"{hall.Id} — {hall.Name}, {hall.Capacity} місць, {hall.HourlyRate} грн/год");

                            Console.Write("Введіть Id залу для бронювання: ");
                            if (!int.TryParse(Console.ReadLine(), out int hallId) || halls.All(h => h.Id != hallId))
                            {
                                Console.WriteLine("Невірний Id залу.");
                                break;
                            }
                            ConferenceHall selectedHall = halls.Find(h => h.Id == hallId);

                            Console.Write("Введіть дату та час початку бронювання (рррр-мм-дд ГГ:хх): ");
                            DateTime startDateTime = DateTime.Parse(Console.ReadLine()!);

                            Console.Write("Введіть кількість годин: ");
                            int hours = int.Parse(Console.ReadLine()!);

                            Console.Write("Ім'я гостя: ");
                            guestName = Console.ReadLine()!;
                            Console.Write("Контакт (телефон або email): ");
                            guestPhone = Console.ReadLine()!;
                            Console.Write("Вік: ");
                            guestAge = int.Parse(Console.ReadLine()!);
                            Console.Write("Стать (M/F): ");
                            guestGender = Console.ReadLine()!;

                            guestInfo = new GuestInfo(guestName, guestPhone, guestAge, guestGender);
                            secureBookingService.BookHall(currentUser, selectedHall, startDateTime, hours, guestInfo);
                            Console.WriteLine("Бронювання успішне!");
                            break;

                        case "4":
                            Console.Write("Введіть Id бронювання для скасування: ");
                            int bookingId = int.Parse(Console.ReadLine()!);
                            secureBookingService.CancelBooking(bookingId);
                            Console.WriteLine("Бронювання скасовано.");
                            break;

                        default:
                            Console.WriteLine("Невірна опція.");
                            break;
                    
                        }
                    }
                    catch (System.UnauthorizedAccessException ex
                    )
                    {
                        Console.WriteLine($"Помилка: {ex.Message}");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Помилка: {ex.Message}");
                    }

                    Console.WriteLine("Бажаєте продовжити ?");
                    Console.WriteLine("1 — Продовжити як цей користувач");
                    Console.WriteLine("2 — Змінити користувача");
                    Console.WriteLine("3 — Вийти");
                    string postChoice = Console.ReadLine()?.Trim() ?? "1";

                    switch (postChoice)
                    {
                        case "1":
                            continue;
                        case "2":
                            currentUser = null;
                            break;
                        case "3":
                            running = false;
                            break;
                        default:
                            Console.WriteLine("Невірна опція, продовжуємо як цей користувач.");
                            break;
                    }
                }

                Console.WriteLine("\nДякуємо за користування системою. Натисніть будь-яку клавішу для виходу...");
                Console.ReadKey();
            }
        }
    }
