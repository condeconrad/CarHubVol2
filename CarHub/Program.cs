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

            if (!context.VehicleListings.Any())
            {
                var sampleListings = new List<VehicleListing>
                {
                    new VehicleListing {
                        Brand = "Ferrari", Model = "F40", Price = 2500000, Year = 1992,
                        BodyType = BodyType.Coupe, EngineCapacity = 2.9M, FuelType = FuelType.Petrol,
                        Description = "Legendarny supersamochód Ferrari F40. Stan kolekcjonerski.",
                        Status = ListingStatus.Active, OwnerId = user.Id,
                        ImageUrl = "https://cdn.pixabay.com/photo/2015/01/19/13/51/car-604019_640.jpg"
                    },
                    new VehicleListing {
                        Brand = "Ford", Model = "Mustang", Price = 180000, Year = 2021,
                        BodyType = BodyType.Coupe, EngineCapacity = 5.0M, FuelType = FuelType.Petrol,
                        Description = "Ford Mustang GT 5.0 V8. Pełna opcja.",
                        Status = ListingStatus.Active, OwnerId = user.Id,
                        ImageUrl = "https://cdn.pixabay.com/photo/2016/02/13/13/11/oldtimer-1197800_640.jpg"
                    },
                    new VehicleListing {
                        Brand = "BMW", Model = "M3", Price = 320000, Year = 2023,
                        BodyType = BodyType.Sedan, EngineCapacity = 3.0M, FuelType = FuelType.Petrol,
                        Description = "BMW M3 Competition. Pakiet M Carbon. Pierwszy właściciel.",
                        Status = ListingStatus.Active, OwnerId = user.Id,
                        ImageUrl = "https://cdn.pixabay.com/photo/2016/11/18/13/03/automobile-1834273_640.jpg"
                    },
                    new VehicleListing {
                        Brand = "Tesla", Model = "Model S", Price = 450000, Year = 2024,
                        BodyType = BodyType.Sedan, EngineCapacity = 0, FuelType = FuelType.Electric,
                        Description = "Tesla Model S Plaid. Autopilot, Full Self-Driving.",
                        Status = ListingStatus.Active, OwnerId = user.Id,
                        ImageUrl = "https://cdn.pixabay.com/photo/2021/01/15/16/49/tesla-5919764_640.jpg"
                    },
                    new VehicleListing {
                        Brand = "Porsche", Model = "911", Price = 780000, Year = 2023,
                        BodyType = BodyType.Coupe, EngineCapacity = 3.0M, FuelType = FuelType.Petrol,
                        Description = "Porsche 911 Carrera S. Ceramiczne hamulce.",
                        Status = ListingStatus.Active, OwnerId = user.Id,
                        ImageUrl = "https://cdn.pixabay.com/photo/2017/03/05/00/34/panorama-2117310_640.jpg"
                    },
                    new VehicleListing {
                        Brand = "Mercedes", Model = "AMG GT", Price = 650000, Year = 2022,
                        BodyType = BodyType.Coupe, EngineCapacity = 4.0M, FuelType = FuelType.Petrol,
                        Description = "Mercedes-AMG GT 63 S. Pakiet Night, Burmester.",
                        Status = ListingStatus.Sold, OwnerId = user.Id,
                        ImageUrl = "https://cdn.pixabay.com/photo/2016/11/22/23/44/porsche-1851246_640.jpg"
                    }
                };

                context.VehicleListings.AddRange(sampleListings);
                await context.SaveChangesAsync();
            }
        }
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