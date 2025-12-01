using System;
using System.Linq;
using RealEstate.DataAccess.Models;
using RealEstate.DataAccess.Repositories;
using RealEstate.BusinessLogic.Services;

namespace RealEstate.Presentation
{
    class Program
    {
        static void Main()
        {
            // Initialize in-memory database and repositories
            var db = new RealEstateDatabase();
            var userRepo = new Repository<User>(db.Users);
            var propRepo = new Repository<Property>(db.Properties);
            var dealRepo = new Repository<Deal>(db.Deals);

            // Set up services
            var userSvc = new UserService(userRepo);
            var propSvc = new PropertyService(propRepo);
            var dealSvc = new DealService(dealRepo, propRepo);

            // Subscribe to deal-completed event
            dealSvc.DealCompleted += d =>
                Console.WriteLine($"[Notification] Deal #{d.Id} completed for Property #{d.PropertyId}");

            // Create initial admin account
            Console.WriteLine("=== Create Main Admin Account ===");
            Console.Write("Username: ");
            var admin = userSvc.Register(
                Console.ReadLine()!,
                Prompt("Password: "),
                UserRole.Admin);
            Console.Clear();
            Console.WriteLine("Admin account created successfully.\n");

            // Main loop
            while (true)
            {
                var currentUser = LoginFlow(userSvc);
                if (currentUser == null)
                {
                    Console.WriteLine("Login failed. Try again.\n");
                    continue;
                }

                switch (currentUser.Role)
                {
                    case UserRole.Admin:
                        AdminMenu(currentUser, userSvc, propSvc, dealSvc);
                        break;
                    case UserRole.Employee:
                        EmployeeMenu(currentUser, userSvc, propSvc, dealSvc);
                        break;
                    case UserRole.Client:
                        ClientMenu(currentUser, propSvc, dealSvc);
                        break;
                }
            }
        }

        static User? LoginFlow(IUserService svc)
        {
            Console.WriteLine("1) Login   2) Register as Client");
            var choice = Console.ReadLine();
            if (choice == "2")
            {
                Console.Write("New Username: ");
                var u = Console.ReadLine()!;
                var p = Prompt("New Password: ");
                svc.Register(u, p, UserRole.Client);
                Console.WriteLine("Client account created.\n");
            }

            Console.Write("Username: ");
            var username = Console.ReadLine()!;
            var password = Prompt("Password: ");
            return svc.Login(username, password);
        }

        #region Menus

        static void AdminMenu(User admin,
                              IUserService userSvc,
                              IPropertyService propSvc,
                              IDealService dealSvc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"[Admin: {admin.Username}] Choose an action:");
                Console.WriteLine("1) Show Statistics   2) Manage Employees   0) Logout");
                switch (Console.ReadLine())
                {
                    case "1":
                        ShowStatistics(propSvc, dealSvc);
                        Pause();
                        break;
                    case "2":
                        ManageEmployees(userSvc);
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void EmployeeMenu(User emp,
                                 IUserService userSvc,
                                 IPropertyService propSvc,
                                 IDealService dealSvc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"[Employee: {emp.Username}] Choose an action:");
                Console.WriteLine("1) Manage Properties   2) Manage Clients   3) Register Deal   0) Logout");
                switch (Console.ReadLine())
                {
                    case "1":
                        ManageProperties(propSvc);
                        break;
                    case "2":
                        ManageClients(userSvc);
                        break;
                    case "3":
                        RecordDeal(dealSvc);
                        Pause();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void ClientMenu(User client,
                               IPropertyService propSvc,
                               IDealService dealSvc)
        {
            const int MAX_OPEN = 3;
            while (true)
            {
                Console.Clear();
                Console.WriteLine($"[Client: {client.Username}] Choose an action:");
                Console.WriteLine("1) Browse Properties   2) Place Deal Request   3) Track My Deals   0) Logout");
                switch (Console.ReadLine())
                {
                    case "1":
                        BrowseProperties(propSvc);
                        Pause();
                        break;
                    case "2":
                        var openCount = dealSvc.GetByClient(client.Id).Count(d => d.IsOpen);
                        if (openCount >= MAX_OPEN)
                        {
                            Console.WriteLine($"You may not have more than {MAX_OPEN} open deals.");
                            Pause();
                        }
                        else
                        {
                            RecordDeal(dealSvc, client.Id);
                            Pause();
                        }
                        break;
                    case "3":
                        TrackDeals(dealSvc, client.Id);
                        Pause();
                        break;
                    case "0":
                        return;
                }
            }
        }

        #endregion

        #region Admin Helpers

        static void ShowStatistics(IPropertyService propSvc,
                                   IDealService dealSvc)
        {
            var allProps = propSvc.GetAll().ToList();
            var available = allProps.Count(p => p.IsAvailable);
            var sold = allProps.Count - available;
            var totalDeals = dealSvc.GetAll().Count();

            Console.WriteLine($"Total Properties: {allProps.Count}");
            Console.WriteLine($"Available:       {available}");
            Console.WriteLine($"Sold/Rented:     {sold}");
            Console.WriteLine($"Total Deals:     {totalDeals}");
        }

        static void ManageEmployees(IUserService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1) Add Employee   2) Delete Employee   0) Back");
                switch (Console.ReadLine())
                {
                    case "1":
                        Console.Write("Employee Username: ");
                        var u = Console.ReadLine()!;
                        var p = Prompt("Password: ");
                        svc.Register(u, p, UserRole.Employee);
                        Console.WriteLine("Employee added.");
                        Pause();
                        break;
                    case "2":
                        Console.Write("Employee ID to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int id))
                            svc.DeleteEmployee(id);
                        Console.WriteLine("Employee deleted.");
                        Pause();
                        break;
                    case "0":
                        return;
                }
            }
        }

        #endregion

        #region Employee Helpers

        static void ManageProperties(IPropertyService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1) Add   2) Edit   3) Delete   0) Back");
                var cmd = Console.ReadLine();
                switch (cmd)
                {
                    case "1":
                        var p = new Property
                        {
                            Title = Prompt("Title: "),
                            Description = Prompt("Description: "),
                            Type = Enum.Parse<PropertyType>(Prompt("Type (Apartment, Villa, Office, Shop, Land): ")),
                            Price = double.Parse(Prompt("Price: ")),
                            IsForRent = Prompt("For Rent? (y/n): ").ToLower() == "y"
                        };
                        svc.Add(p);
                        Console.WriteLine("Property added.");
                        Pause();
                        break;
                    case "2":
                        Console.Write("Property ID to edit: ");
                        if (int.TryParse(Console.ReadLine(), out int eid))
                        {
                            var existing = svc.Filter(x => x.Id == eid).FirstOrDefault();
                            if (existing != null)
                            {
                                existing.Title = Prompt("New Title: ");
                                existing.Price = double.Parse(Prompt("New Price: "));
                                svc.Update(existing);
                                Console.WriteLine("Property updated.");
                            }
                        }
                        Pause();
                        break;
                    case "3":
                        Console.Write("Property ID to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int did))
                        {
                            svc.Delete(did);
                            Console.WriteLine("Property deleted.");
                        }
                        Pause();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void ManageClients(IUserService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("1) List Clients   2) Add Client   3) Delete Client   0) Back");
                switch (Console.ReadLine())
                {
                    case "1":
                        foreach (var c in svc.GetAllClients())
                            Console.WriteLine($"{c.Id}: {c.Username}");
                        Pause();
                        break;
                    case "2":
                        Console.Write("Client Username: ");
                        var u = Console.ReadLine()!;
                        var p = Prompt("Password: ");
                        svc.Register(u, p, UserRole.Client);
                        Console.WriteLine("Client added.");
                        Pause();
                        break;
                    case "3":
                        Console.Write("Client ID to delete: ");
                        if (int.TryParse(Console.ReadLine(), out int cid))
                            svc.DeleteClient(cid);
                        Console.WriteLine("Client deleted.");
                        Pause();
                        break;
                    case "0":
                        return;
                }
            }
        }

        static void RecordDeal(IDealService svc, int clientId = 0)
        {
            Console.Write("Property ID: ");
            var pid = int.Parse(Console.ReadLine()!);
            Console.Write("Deal Type (Purchase, Rent): ");
            var type = Enum.Parse<DealType>(Console.ReadLine()!);
            Console.Write("Final Amount: ");
            var amt = double.Parse(Console.ReadLine()!);

            try
            {
                var deal = new Deal
                {
                    PropertyId = pid,
                    ClientId = clientId,
                    Type = type,
                    Amount = amt
                };
                svc.Register(deal);
                Console.WriteLine("Deal registered successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        #endregion

        #region Client Helpers

        static void BrowseProperties(IPropertyService svc)
        {
            Console.Write("Filter by Type (leave empty for all): ");
            var filterType = Console.ReadLine();
            Console.Write("Max Price (0 for no limit): ");
            var maxPrice = double.Parse(Console.ReadLine()!);

            var list = svc.GetAll();
            if (!string.IsNullOrWhiteSpace(filterType))
                list = svc.Filter(p => p.Type.ToString().Equals(filterType, StringComparison.OrdinalIgnoreCase));
            if (maxPrice > 0)
                list = svc.Filter(p => p.Price <= maxPrice);

            foreach (var p in list)
                Console.WriteLine($"{p.Id}: {p.Title} - {p.Price:C} - Available? {p.IsAvailable}");
        }

        static void TrackDeals(IDealService svc, int clientId)
        {
            foreach (var d in svc.GetByClient(clientId))
                Console.WriteLine($"{d.Id}: Property #{d.PropertyId} - {d.Type} - Open? {d.IsOpen}");
        }

        #endregion

        #region Utilities

        static string Prompt(string message)
        {
            Console.Write(message);
            return Console.ReadLine()!;
        }

        static void Pause()
        {
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        #endregion
    }
}