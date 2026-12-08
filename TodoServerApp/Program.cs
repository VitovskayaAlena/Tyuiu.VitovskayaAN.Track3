using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TodoServerApp.Components;
using TodoServerApp.Components.Account;
using TodoServerApp.Data;
using TodoServerApp.Data.Interfaces;
using TodoServerApp.Data.Services;

namespace TodoServerApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            builder.Services.AddCascadingAuthenticationState();
            builder.Services.AddScoped<IdentityUserAccessor>();
            builder.Services.AddScoped<IdentityRedirectManager>();
            builder.Services.AddScoped<AuthenticationStateProvider, IdentityRevalidatingAuthenticationStateProvider>();

            builder.Services.AddAuthentication(options =>
                {
                    options.DefaultScheme = IdentityConstants.ApplicationScheme;
                    options.DefaultSignInScheme = IdentityConstants.ExternalScheme;
                })
                .AddIdentityCookies();

            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddIdentityCore<ApplicationUser>(options => options.SignIn.RequireConfirmedAccount = false)
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddSignInManager()
                .AddDefaultTokenProviders();

            builder.Services.AddSingleton<IEmailSender<ApplicationUser>, IdentityNoOpEmailSender>();

            builder.Services.AddScoped<IDataService, MSSQLDataService>();
            builder.Services.AddScoped<FinanceService>();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.Database.ExecuteSqlRaw(@"
IF OBJECT_ID(N'[Categories]', N'U') IS NULL
BEGIN
    CREATE TABLE [Categories] (
        [Id] int NOT NULL CONSTRAINT [PK_Categories] PRIMARY KEY,
        [Name] nvarchar(100) NOT NULL,
        [Color] nvarchar(20) NOT NULL
    );
END
IF OBJECT_ID(N'[FinancialTransactions]', N'U') IS NULL
BEGIN
    CREATE TABLE [FinancialTransactions] (
        [Id] int NOT NULL IDENTITY(1,1) CONSTRAINT [PK_FinancialTransactions] PRIMARY KEY,
        [Title] nvarchar(200) NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [Type] nvarchar(20) NOT NULL,
        [Category] nvarchar(100) NOT NULL,
        [Date] datetime2 NOT NULL
    );
END
IF NOT EXISTS (SELECT 1 FROM [Categories])
BEGIN
    INSERT INTO [Categories] ([Id], [Name], [Color]) VALUES
    (1, N'Зарплата', N'#16a34a'), (2, N'Продукты', N'#f59e0b'),
    (3, N'Транспорт', N'#3b82f6'), (4, N'Развлечения', N'#ec4899'),
    (5, N'Другое', N'#8b5cf6');
END
IF NOT EXISTS (SELECT 1 FROM [FinancialTransactions])
BEGIN
    SET IDENTITY_INSERT [FinancialTransactions] ON;
    INSERT INTO [FinancialTransactions] ([Id], [Title], [Amount], [Type], [Category], [Date]) VALUES
    (1, N'Зарплата', 65000, N'Доход', N'Зарплата', '2025-01-01'),
    (2, N'Покупка продуктов', 3500, N'Расход', N'Продукты', '2025-01-02'),
    (3, N'Проезд', 800, N'Расход', N'Транспорт', '2025-01-03');
    SET IDENTITY_INSERT [FinancialTransactions] OFF;
END");
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();
            app.UseAntiforgery();

            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            // Add additional endpoints required by the Identity /Account Razor components.
            app.MapAdditionalIdentityEndpoints();

            app.Run();
        }
    }
}
