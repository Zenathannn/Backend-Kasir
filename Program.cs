using Backend_Kasir.Database;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers().AddJsonOptions(option =>
{
    option.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<KasirContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// add authentication jwt
builder.Services.AddAuthentication().AddJwtBearer(option =>
{
    option.TokenValidationParameters = new TokenValidationParameters
    {
        ClockSkew = TimeSpan.Zero,
        ValidateIssuer = false,
        ValidateAudience = false,
        RequireExpirationTime = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Secret"]!))
    };
});

// add swagger jwt
builder.Services.AddSwaggerGen(swagger =>
{
    swagger.AddSecurityDefinition("Authentication Header", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
    });

    swagger.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Authentication Header",
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, "wwwroot")),
    RequestPath = ""
});

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<KasirContext>();

        Console.WriteLine("Checking if database exists...");
        context.Database.EnsureCreated();
        Console.WriteLine("Database exists or successfully created.");

        if (context.Database.GetPendingMigrations().Any())
        {
            Console.WriteLine("Detecting pending migrations...");

            // Terapkan hanya jika ada migrasi yang tertunda
            context.Database.Migrate();
            Console.WriteLine("Migrations applied successfully.");
        }
        else
        {
            Console.WriteLine("No pending migrations to apply.");
        }

        if (!context.Kategories.Any())
        {
            Console.WriteLine("Seeding default roles...");
            context.Kategories.AddRange(new Kategory[]
            {
                new Kategory { NamaKategori = "Makanan" },
                new Kategory { NamaKategori = "Minuman" },
                new Kategory { NamaKategori = "Kesehatan" },
            });
            context.SaveChanges();
            Console.WriteLine("Default roles seeded successfully.");
        }

        if (!context.Roles.Any())
        {
            Console.WriteLine("Seeding default roles...");
            context.Roles.AddRange(new Role[]
            {
                new Role { NamaRole = "Admin" },
                new Role { NamaRole = "Petugas" }
            });
            context.SaveChanges();
            Console.WriteLine("Default roles seeded successfully.");
        }

        if (!context.Users.Any(u => u.Email == "admin@gmail.com"))
        {
            Console.WriteLine("Seeding default admin user...");
            var adminRole = context.Roles.FirstOrDefault(r => r.NamaRole == "Admin");
            if (adminRole != null)
            {
                context.Users.Add(new User
                {
                    Username = "admin",
                    Email = "admin@gmail.com",
                    Password = "1234",
                    NamaLengkap = "Admin Kasir",
                    NoHp = "086638982647",
                    RoleId = adminRole.RoleId
                });
                context.SaveChanges();
                Console.WriteLine("Default admin user seeded successfully.");
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while initializing the database: {ex.Message}");
        throw;
    }
}

if (app.Environment.IsDevelopment())
{
}
app.UseSwagger();
app.UseSwaggerUI();

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();


app.MapControllers();

app.Run();