using TestCase.Server.Data.Models;

namespace TestCase.Server.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            // If already seeded, skip
            if (!context.Stations.Any())
            {
                var stations = new[]
                {
                    new Station { Id = 1, City = "İstanbul", Name = "Esenler" },
                    new Station { Id = 2, City = "Ankara", Name = "Aşti" },
                    new Station { Id = 3, City = "İzmir", Name = "Otogar" },
                };
                context.Stations.AddRange(stations);
                context.SaveChanges();
            }


            if (!context.Journeys.Any())
            {
                var journeys = new[]
                {
                    new Journey
                    {
                        Id = 1,
                        From = 1,
                        To = 2,
                        Date = DateTime.Today.AddDays(1),
                        Departure = new TimeSpan(9, 0, 0),
                        Provider = "ProviderA",
                        BasePrice = 350
                    },
                    new Journey
                    {
                        Id = 2,
                        From = 2,
                        To = 3,
                        Date = DateTime.Today.AddDays(-1),
                        Departure = new TimeSpan(8, 30, 0),
                        Provider = "ProviderB",
                        BasePrice = 400
                    }
                };
                context.Journeys.AddRange(journeys);
                context.SaveChanges();
            }

            if (!context.SeatCells.Any())
            {
                var seats = new[]
                {
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 1, Col = 1, No = "1A", GenderLock = "Male", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 1, Col = 2, No = "1B", GenderLock = "Female", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 1, Col = 3, No = "1C", GenderLock = "Male", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 1, Col = 4, No = "1D", GenderLock = "Female", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 1, Row = 2, Col = 1, No = "2A", GenderLock = "Female", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 2, Col = 2, No = "2B", GenderLock = "Male", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 2, Col = 3, No = "2C", GenderLock = "Female", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 2, Col = 4, No = "2D", GenderLock = "Male", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 1, Row = 3, Col = 1, No = "3A", GenderLock = "Male", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 3, Col = 2, No = "3B", GenderLock = "Female", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 3, Col = 3, No = "3C", GenderLock = "Male", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 3, Col = 4, No = "3D", GenderLock = "Female", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 1, Row = 4, Col = 1, No = "4A", GenderLock = "Female", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 4, Col = 2, No = "4B", GenderLock = "Male", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 4, Col = 3, No = "4C", GenderLock = "Female", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 4, Col = 4, No = "4D", GenderLock = "Male", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 1, Row = 5, Col = 1, No = "5A", GenderLock = "Male", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 5, Col = 2, No = "5B", GenderLock = "Female", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 5, Col = 3, No = "5C", GenderLock = "Male", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 5, Col = 4, No = "5D", GenderLock = "Female", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 1, Row = 6, Col = 1, No = "6A", GenderLock = "Female", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 6, Col = 2, No = "6B", GenderLock = "Male", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 6, Col = 3, No = "6C", GenderLock = "Female", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 6, Col = 4, No = "6D", GenderLock = "Male", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 1, Row = 7, Col = 1, No = "7A", GenderLock = "Male", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 7, Col = 2, No = "7B", GenderLock = "Female", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 7, Col = 3, No = "7C", GenderLock = "Male", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 7, Col = 4, No = "7D", GenderLock = "Female", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 1, Row = 8, Col = 1, No = "8A", GenderLock = "Female", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 8, Col = 2, No = "8B", GenderLock = "Male", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 8, Col = 3, No = "8C", GenderLock = "Female", Type = "Aisle", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 1, Row = 8, Col = 4, No = "8D", GenderLock = "Male", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 1,  Col = 1, No = "9A",  GenderLock = "Male",   Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 1,  Col = 2, No = "9B",  GenderLock = "Female", Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 1,  Col = 3, No = "9C",  GenderLock = "Male",   Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 1,  Col = 4, No = "9D",  GenderLock = "Female", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 2, Row = 2, Col = 1, No = "10A", GenderLock = "Female", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 2, Col = 2, No = "10B", GenderLock = "Male",   Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 2, Col = 3, No = "10C", GenderLock = "Female", Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 2, Col = 4, No = "10D", GenderLock = "Male",   Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 2, Row = 3, Col = 1, No = "11A", GenderLock = "Male",   Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 3, Col = 2, No = "11B", GenderLock = "Female", Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 3, Col = 3, No = "11C", GenderLock = "Male",   Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 3, Col = 4, No = "11D", GenderLock = "Female", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 2, Row = 4, Col = 1, No = "12A", GenderLock = "Female", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 4, Col = 2, No = "12B", GenderLock = "Male",   Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 4, Col = 3, No = "12C", GenderLock = "Female", Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 4, Col = 4, No = "12D", GenderLock = "Male",   Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 2, Row = 5, Col = 1, No = "13A", GenderLock = "Male",   Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 5, Col = 2, No = "13B", GenderLock = "Female", Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 5, Col = 3, No = "13C", GenderLock = "Male",   Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 5, Col = 4, No = "13D", GenderLock = "Female", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 2, Row = 6, Col = 1, No = "14A", GenderLock = "Female", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 6, Col = 2, No = "14B", GenderLock = "Male",   Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 6, Col = 3, No = "14C", GenderLock = "Female", Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 6, Col = 4, No = "14D", GenderLock = "Male",   Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 2, Row = 7, Col = 1, No = "15A", GenderLock = "Male",   Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 7, Col = 2, No = "15B", GenderLock = "Female", Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 7, Col = 3, No = "15C", GenderLock = "Male",   Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 7, Col = 4, No = "15D", GenderLock = "Female", Type = "Window", IsSold = false },

                        new SeatCell { JourneyId = 1, Floor = 2, Row = 8, Col = 1, No = "16A", GenderLock = "Female", Type = "Window", IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 8, Col = 2, No = "16B", GenderLock = "Male",   Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 8, Col = 3, No = "16C", GenderLock = "Female", Type = "Aisle",  IsSold = false },
                        new SeatCell { JourneyId = 1, Floor = 2, Row = 8, Col = 4, No = "16D", GenderLock = "Male",   Type = "Window", IsSold = false },
                    new SeatCell { JourneyId = 2, Floor = 1, Row = 1, Col = 1, No = "2A",GenderLock="Male", Type = "Window", IsSold = false }
                };
                context.SeatCells.AddRange(seats);
                context.SaveChanges();
            }
                

            // --- Tickets ---
            /*var tickets = new[]
            {
                new Ticket
                {
                    Id = 1,
                    Pnr = "ABC123",
                    JourneyId = 1,
                    SeatNo = "1B",
                    PassengerName = "Ali Veli",
                    Gender = "M",
                    CreatedAt = DateTime.Now
                }
            };
            context.Tickets.AddRange(tickets);
            context.SaveChanges();*/
        }
    }
}
