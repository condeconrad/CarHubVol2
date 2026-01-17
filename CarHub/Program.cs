using CarHub.Data;
using CarHub.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=carhub.db"));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => {
    options.Password.RequireDigit = false;
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    context.Database.EnsureCreated();

    string[] roles = new[] { "User", "Admin" };
    foreach (var role in roles)
    {
        if (!await roleManager.RoleExistsAsync(role))
        {
            await roleManager.CreateAsync(new IdentityRole(role));
        }
    }

    var adminEmail = "admin@carhub.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            FirstName = "Admin",
            LastName = "CarHub",
            Address = "Warszawa, Polska"
        };

        var result = await userManager.CreateAsync(admin, "Admin123!");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }
    }

    var testUserEmail = "user@carhub.com";
    var testUser = await userManager.FindByEmailAsync(testUserEmail);

    if (testUser == null)
    {
        var user = new ApplicationUser
        {
            UserName = testUserEmail,
            Email = testUserEmail,
            EmailConfirmed = true,
            FirstName = "Jan",
            LastName = "Kowalski",
            Address = "Kraków, Polska"
        };

        var result = await userManager.CreateAsync(user, "User123!");

        if (result.Succeeded)
        {
            await userManager.AddToRoleAsync(user, "User");
        }
    }

    // Seed kategorii
    if (!context.Categories.Any())
    {
        var categories = new List<Category>
        {
            new Category { Name = "Samochody osobowe", Description = "Pojazdy osobowe do codziennego użytku" },
            new Category { Name = "Samochody sportowe", Description = "Wysokowydajne pojazdy sportowe" },
            new Category { Name = "SUV / Crossover", Description = "Pojazdy terenowe i crossovery" },
            new Category { Name = "Motocykle", Description = "Jednoślady - motocykle i skutery" },
            new Category { Name = "Dostawcze", Description = "Pojazdy dostawcze i użytkowe" },
            new Category { Name = "Elektryczne", Description = "Pojazdy elektryczne i hybrydowe" },
            new Category { Name = "Klasyki", Description = "Pojazdy zabytkowe i kolekcjonerskie" }
        };
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();
    }

    // Seed ogłoszeń
    var userForListings = await userManager.FindByEmailAsync("user@carhub.com");
    var adminForListings = await userManager.FindByEmailAsync("admin@carhub.com");

    if (!context.VehicleListings.Any() && userForListings != null && adminForListings != null)
    {
        var sportowa = context.Categories.FirstOrDefault(c => c.Name == "Samochody sportowe");
        var osobowa = context.Categories.FirstOrDefault(c => c.Name == "Samochody osobowe");
        var suv = context.Categories.FirstOrDefault(c => c.Name == "SUV / Crossover");
        var motocykl = context.Categories.FirstOrDefault(c => c.Name == "Motocykle");
        var dostawcze = context.Categories.FirstOrDefault(c => c.Name == "Dostawcze");
        var elektryczne = context.Categories.FirstOrDefault(c => c.Name == "Elektryczne");
        var klasyki = context.Categories.FirstOrDefault(c => c.Name == "Klasyki");

        var sampleListings = new List<VehicleListing>
        {
            // Samochody sportowe
            new VehicleListing {
                Brand = "Ferrari", Model = "F40", Price = 2500000, Year = 1992,
                BodyType = BodyType.Coupe, EngineCapacity = 2.9M, FuelType = FuelType.Petrol,
                Description = "Legendarny supersamochód Ferrari F40. Stan kolekcjonerski, tylko 12000 km przebiegu.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = klasyki?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/c/cb/Ferrari_F40_IMG_0468.jpg/1280px-Ferrari_F40_IMG_0468.jpg"
            },
            new VehicleListing {
                Brand = "Porsche", Model = "911 Carrera S", Price = 780000, Year = 2023,
                BodyType = BodyType.Coupe, EngineCapacity = 3.0M, FuelType = FuelType.Petrol,
                Description = "Porsche 911 Carrera S (992). Ceramiczne hamulce, pakiet Sport Chrono.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = sportowa?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5c/Porsche_992_Carrera_4S_Genf_2019_1Y7A5565.jpg/1280px-Porsche_992_Carrera_4S_Genf_2019_1Y7A5565.jpg"
            },
            new VehicleListing {
                Brand = "Mercedes-Benz", Model = "AMG GT", Price = 650000, Year = 2022,
                BodyType = BodyType.Coupe, EngineCapacity = 4.0M, FuelType = FuelType.Petrol,
                Description = "Mercedes-AMG GT 63 S. Pakiet Night, Burmester 3D sound.",
                Status = ListingStatus.Active, OwnerId = adminForListings.Id,
                CategoryId = sportowa?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/40/2019_Mercedes-AMG_GT_63_S_4MATIC%2B_4.0.jpg/1280px-2019_Mercedes-AMG_GT_63_S_4MATIC%2B_4.0.jpg"
            },
            // Samochody osobowe
            new VehicleListing {
                Brand = "BMW", Model = "M3 Competition", Price = 320000, Year = 2023,
                BodyType = BodyType.Sedan, EngineCapacity = 3.0M, FuelType = FuelType.Petrol,
                Description = "BMW M3 Competition G80. Pakiet M Carbon, pierwszy właściciel.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = osobowa?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/2d/2021_BMW_M3_Competition_%28G80%29_front_5.27.21.jpg/1280px-2021_BMW_M3_Competition_%28G80%29_front_5.27.21.jpg"
            },
            new VehicleListing {
                Brand = "Ford", Model = "Mustang GT", Price = 180000, Year = 2021,
                BodyType = BodyType.Coupe, EngineCapacity = 5.0M, FuelType = FuelType.Petrol,
                Description = "Ford Mustang GT 5.0 V8. Pełna opcja, BREMBO, aktywny wydech.",
                Status = ListingStatus.Active, OwnerId = adminForListings.Id,
                CategoryId = sportowa?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1c/Ford_Mustang_GT_5.0_Facelift_front.jpg/1280px-Ford_Mustang_GT_5.0_Facelift_front.jpg"
            },
            new VehicleListing {
                Brand = "Audi", Model = "RS6 Avant", Price = 520000, Year = 2023,
                BodyType = BodyType.Kombi, EngineCapacity = 4.0M, FuelType = FuelType.Petrol,
                Description = "Audi RS6 Avant C8. 600 KM, ceramika, head-up display.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = osobowa?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/00/Audi_RS6_Avant_C8_IMG_3194.jpg/1280px-Audi_RS6_Avant_C8_IMG_3194.jpg"
            },
            // Elektryczne
            new VehicleListing {
                Brand = "Tesla", Model = "Model S Plaid", Price = 450000, Year = 2024,
                BodyType = BodyType.Sedan, EngineCapacity = 0, FuelType = FuelType.Electric,
                Description = "Tesla Model S Plaid. 1020 KM, Autopilot, Full Self-Driving.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = elektryczne?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1f/2021_Tesla_Model_S_Plaid_%28facelift%29%2C_front_8.28.21.jpg/1280px-2021_Tesla_Model_S_Plaid_%28facelift%29%2C_front_8.28.21.jpg"
            },
            new VehicleListing {
                Brand = "Porsche", Model = "Taycan Turbo S", Price = 890000, Year = 2023,
                BodyType = BodyType.Sedan, EngineCapacity = 0, FuelType = FuelType.Electric,
                Description = "Porsche Taycan Turbo S. 761 KM, Performance Battery Plus.",
                Status = ListingStatus.Active, OwnerId = adminForListings.Id,
                CategoryId = elektryczne?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/14/Porsche_Taycan_at_IAA_2019_IMG_0318.jpg/1280px-Porsche_Taycan_at_IAA_2019_IMG_0318.jpg"
            },
            // SUV
            new VehicleListing {
                Brand = "Range Rover", Model = "Sport SVR", Price = 680000, Year = 2023,
                BodyType = BodyType.SUV, EngineCapacity = 5.0M, FuelType = FuelType.Petrol,
                Description = "Range Rover Sport SVR. 575 KM, panorama, audio Meridian.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = suv?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a6/Range_Rover_Sport_SVR_IAA_2017_IMG_0378.jpg/1280px-Range_Rover_Sport_SVR_IAA_2017_IMG_0378.jpg"
            },
            new VehicleListing {
                Brand = "BMW", Model = "X5 M Competition", Price = 560000, Year = 2023,
                BodyType = BodyType.SUV, EngineCapacity = 4.4M, FuelType = FuelType.Petrol,
                Description = "BMW X5 M Competition. 625 KM, M Driver's Package.",
                Status = ListingStatus.Active, OwnerId = adminForListings.Id,
                CategoryId = suv?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/1/19/2020_BMW_X5_M_Competition%2C_front_10.18.20.jpg/1280px-2020_BMW_X5_M_Competition%2C_front_10.18.20.jpg"
            },
            // Motocykle
            new VehicleListing {
                Brand = "Ducati", Model = "Panigale V4S", Price = 145000, Year = 2023,
                BodyType = BodyType.Motorcycle, EngineCapacity = 1.1M, FuelType = FuelType.Petrol,
                Description = "Ducati Panigale V4S. 214 KM, Ohlins elektroniczny, quickshifter.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = motocykl?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/2/2e/Ducati_1199_Panigale_S_-_EICMA_2011_%281%29.jpg/1280px-Ducati_1199_Panigale_S_-_EICMA_2011_%281%29.jpg"
            },
            new VehicleListing {
                Brand = "BMW", Model = "S1000RR", Price = 98000, Year = 2023,
                BodyType = BodyType.Motorcycle, EngineCapacity = 1.0M, FuelType = FuelType.Petrol,
                Description = "BMW S1000RR M Package. 210 KM, DDC, M Carbon.",
                Status = ListingStatus.Active, OwnerId = adminForListings.Id,
                CategoryId = motocykl?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f0/2015_BMW_S1000RR.jpg/1280px-2015_BMW_S1000RR.jpg"
            },
            new VehicleListing {
                Brand = "Harley-Davidson", Model = "Street Glide", Price = 135000, Year = 2022,
                BodyType = BodyType.Motorcycle, EngineCapacity = 1.9M, FuelType = FuelType.Petrol,
                Description = "Harley-Davidson Street Glide Special. Milwaukee-Eight 114, audio Boom.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = motocykl?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/0/07/Harley-Davidson_Street_Glide_Special%2C_2019.jpg/1280px-Harley-Davidson_Street_Glide_Special%2C_2019.jpg"
            },
            // Dostawcze
            new VehicleListing {
                Brand = "Iveco", Model = "Daily 35S18", Price = 185000, Year = 2022,
                BodyType = BodyType.Van, EngineCapacity = 3.0M, FuelType = FuelType.Diesel,
                Description = "Iveco Daily 35S18 furgon. Klimatyzacja, kamera cofania, hak.",
                Status = ListingStatus.Active, OwnerId = adminForListings.Id,
                CategoryId = dostawcze?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/82/Iveco_Daily_Vi%2C_2014%2C_pic1.JPG/1280px-Iveco_Daily_Vi%2C_2014%2C_pic1.JPG"
            },
            new VehicleListing {
                Brand = "Mercedes-Benz", Model = "Sprinter 316 CDI", Price = 165000, Year = 2023,
                BodyType = BodyType.Van, EngineCapacity = 2.1M, FuelType = FuelType.Diesel,
                Description = "Mercedes Sprinter 316 CDI. L2H2, MBUX, LED.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = dostawcze?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4c/2019_Mercedes-Benz_Sprinter_%28W907%29_311_panel_van_%2822730854899%29.jpg/1280px-2019_Mercedes-Benz_Sprinter_%28W907%29_311_panel_van_%2822730854899%29.jpg"
            },
            // Klasyki
            new VehicleListing {
                Brand = "Jaguar", Model = "E-Type", Price = 450000, Year = 1967,
                BodyType = BodyType.Cabrio, EngineCapacity = 4.2M, FuelType = FuelType.Petrol,
                Description = "Jaguar E-Type Series 1 Roadster. Pełna restauracja, dokumentacja.",
                Status = ListingStatus.Active, OwnerId = userForListings.Id,
                CategoryId = klasyki?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/8/8e/1961_Jaguar_E-Type_3.8_Litre_%28Series_1%29%2C_front_6.26.19.jpg/1280px-1961_Jaguar_E-Type_3.8_Litre_%28Series_1%29%2C_front_6.26.19.jpg"
            },
            new VehicleListing {
                Brand = "Chevrolet", Model = "Corvette C2 Stingray", Price = 380000, Year = 1965,
                BodyType = BodyType.Coupe, EngineCapacity = 5.4M, FuelType = FuelType.Petrol,
                Description = "Corvette Stingray C2. Oryginalny silnik 327, matching numbers.",
                Status = ListingStatus.Sold, OwnerId = adminForListings.Id,
                CategoryId = klasyki?.Id,
                ImageUrl = "https://upload.wikimedia.org/wikipedia/commons/thumb/5/57/Chevrolet_Corvette_C2_Sting_Ray_Coup%C3%A9_1967_%2814089046557%29.jpg/1280px-Chevrolet_Corvette_C2_Sting_Ray_Coup%C3%A9_1967_%2814089046557%29.jpg"
            }
        };

        context.VehicleListings.AddRange(sampleListings);
        await context.SaveChangesAsync();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();