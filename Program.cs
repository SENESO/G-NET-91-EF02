using EF02.Data;
using EF02.Models;
using Microsoft.EntityFrameworkCore;

namespace EF02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using (var context = new EventHubContext())
            {
                bool created = context.Database.EnsureCreated();
                if (created)
                    Console.WriteLine("Database 'EventHub' was created successfully.");
                else
                    Console.WriteLine("Database 'EventHub' already exists.");

                if (!context.Organizers.Any())
                {
                    var organizer1 = new Organizer
                    {
                        Name = "Ahmed Samy",
                        CompanyName = "Nile Events Co.",
                        IsVerified = true,
                        Profile = new OrganizerProfile
                        {
                            Bio = "We organize tech conferences and summits across Egypt.",
                            WebsiteUrl = "https://nileevents.example.com",
                            LogoUrl = "https://nileevents.example.com/logo.png"
                        }
                    };
                    var organizer2 = new Organizer
                    {
                        Name = "Sara Adel",
                        CompanyName = null,
                        IsVerified = false,
                        Profile = new OrganizerProfile
                        {
                            Bio = "Independent organizer of community and cultural events.",
                            WebsiteUrl = "https://saraadel.example.com",
                            LogoUrl = "https://saraadel.example.com/logo.png"
                        }
                    };

                    var event1 = new Event
                    {
                        Title = "Cairo Tech Summit 2026",
                        Description = "A two-day summit about software, cloud and AI.",
                        StartDate = new DateTime(2026, 3, 15, 9, 0, 0),
                        EndDate = new DateTime(2026, 3, 16, 17, 0, 0),
                        MaxAttendees = 500,
                        Organizer = organizer1
                    };
                    var event2 = new Event
                    {
                        Title = "Startup Pitch Night",
                        Description = "Early-stage startups pitch to local investors.",
                        StartDate = new DateTime(2026, 4, 2, 18, 0, 0),
                        EndDate = null,
                        MaxAttendees = 120,
                        Organizer = organizer1
                    };
                    var event3 = new Event
                    {
                        Title = "Community Book Fair",
                        Description = "A weekend fair for local authors and readers.",
                        StartDate = new DateTime(2026, 5, 10, 10, 0, 0),
                        EndDate = new DateTime(2026, 5, 12, 20, 0, 0),
                        MaxAttendees = 300,
                        Organizer = organizer2
                    };

                    var attendee1 = new Attendee
                    {
                        FullName = "Omar Khalil",
                        Email = "omar.khalil@example.com",
                        Street = "12 Tahrir Street",
                        City = "Cairo",
                        Country = "Egypt",
                        PostalCode = "11511",
                        Badge = new Badge
                        {
                            BadgeNumber = "EH-2026-0001",
                            IssuedDate = new DateTime(2026, 1, 20),
                            Tier = BadgeTier.VIP
                        }
                    };
                    var attendee2 = new Attendee
                    {
                        FullName = "Mona Fathy",
                        Email = "mona.fathy@example.com",
                        Street = "8 Nile Corniche",
                        City = "Giza",
                        Country = "Egypt",
                        PostalCode = "12611",
                        Badge = new Badge
                        {
                            BadgeNumber = "EH-2026-0002",
                            IssuedDate = new DateTime(2026, 2, 5),
                            Tier = BadgeTier.Standard
                        }
                    };
                    var attendee3 = new Attendee
                    {
                        FullName = "Karim Nasser",
                        Email = "karim.nasser@example.com",
                        Street = "25 Mahmoud Bassiouny Street",
                        City = "Cairo",
                        Country = "Egypt",
                        PostalCode = "11511"
                    };

                    context.Organizers.AddRange(organizer1, organizer2);
                    context.Events.AddRange(event1, event2, event3);
                    context.Attendees.AddRange(attendee1, attendee2, attendee3);
                    context.SaveChanges();
                    Console.WriteLine("Sample data was added.");
                }

                Console.WriteLine();
                Console.WriteLine("Organizers in the platform:");
                var organizers = context.Organizers
                    .Include(o => o.Profile)
                    .Include(o => o.Events);
                foreach (var organizer in organizers)
                {
                    string company = organizer.CompanyName ?? "Individual";
                    Console.WriteLine($"{organizer.Name} - {company} - Verified: {organizer.IsVerified} - Events: {organizer.Events.Count}");
                    Console.WriteLine($"  Bio: {organizer.Profile.Bio}");
                }

                Console.WriteLine();
                Console.WriteLine("Events in the platform:");
                var events = context.Events
                    .Include(e => e.Organizer);
                foreach (var ev in events)
                {
                    string end = ev.EndDate.HasValue ? ev.EndDate.Value.ToString("yyyy-MM-dd") : "Not set";
                    Console.WriteLine($"{ev.Title} - Organizer: {ev.Organizer.Name} - Starts: {ev.StartDate:yyyy-MM-dd} - Ends: {end} - Max Attendees: {ev.MaxAttendees}");
                }

                Console.WriteLine();
                Console.WriteLine("Attendees in the platform:");
                var attendees = context.Attendees
                    .Include(a => a.Badge);
                foreach (var attendee in attendees)
                {
                    string badge = attendee.Badge != null
                        ? $"{attendee.Badge.BadgeNumber} ({attendee.Badge.Tier})"
                        : "No badge";
                    Console.WriteLine($"{attendee.FullName} - {attendee.Email} - {attendee.FullAddress} - Badge: {badge}");
                }

                Console.WriteLine();
                Console.WriteLine("Tables created in the database:");
                var connection = context.Database.GetDbConnection();
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE' ORDER BY TABLE_NAME";
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                        Console.WriteLine("- " + reader.GetString(0));
                }
                connection.Close();
            }
        }
    }
}
