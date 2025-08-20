using CoreSystem.BL.Interfaces;
using CoreSystem.BL.Mapper;
using CoreSystem.BL.MarketPlacesStrategeyPattern;
using CoreSystem.BL.Repositories;
using CoreSystem.BL.Services;
using CoreSystem.BL.Services.MediaMarktService;
using CoreSystem.BL.Services.Odoo;
using CoreSystem.DAL.Context;
using CoreSystem.DAL.Context.Context;
using CoreSystem.Identity.Models;
using CoreSystem.Shared.Config;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OdooIntegrationMiddleware.Api;
using OdooMiddleware.Services;
using System;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddDbContext<IdentityOnlyDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));


// JWT config
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];

builder.Services.AddHttpClient<OttoApiClient>(client =>
{
    var baseUrl = builder.Configuration["OttoConfiguration:BaseUrl"];

    if (string.IsNullOrWhiteSpace(baseUrl))
    {
        throw new InvalidOperationException("Missing OttoConfiguration:BaseUrl in appsettings.json");
    }

    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
});

builder.Services.AddIdentity<Users, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false; // <-- allow no symbols
})
    .AddEntityFrameworkStores<IdentityOnlyDbContext>()
    .AddDefaultTokenProviders();

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.SaveToken = true;
    options.RequireHttpsMetadata = false;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ClockSkew = TimeSpan.FromMinutes(5),
    };

    options.Events = new JwtBearerEvents
    {
        OnAuthenticationFailed = context =>
        {
            Console.WriteLine("JWT Error: " + context.Exception.Message);
            return Task.CompletedTask;
        },
        OnTokenValidated = context =>
        {
            Console.WriteLine("? JWT Token is valid");
            return Task.CompletedTask;
        },
        OnChallenge = context =>
        {
            Console.WriteLine("? JWT Challenge Triggered (token may be invalid/missing)");
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<CategoryRepository>();
builder.Services.AddScoped<SupplierRepository>();
builder.Services.AddScoped<StockRepository>();
builder.Services.AddScoped<ProductImageRepository>();
builder.Services.AddScoped<LogLevelRepository>();
builder.Services.AddScoped<LogEntryRepository>();
builder.Services.AddScoped<LogTypeRepository>();
builder.Services.AddScoped<AttributeGroupRepository>();
builder.Services.AddScoped<AttributeRepository>();
builder.Services.AddScoped<AttributeValueRepository>();
builder.Services.AddScoped<CustomerAddressRepository>();
builder.Services.AddScoped<CustomerGroupRepository>();
builder.Services.AddScoped<OrderRepository>();
builder.Services.AddScoped<OrderPositionRepository>();
builder.Services.AddScoped<ProductDescriptionRepository>();
builder.Services.AddScoped<ConditionRepository>();
builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<ManufacturerRepository>();
builder.Services.AddScoped<PaymentMethodRepository>();
builder.Services.AddScoped<ResponsiblePersonGPSRRepository>();
builder.Services.AddScoped<SalesChannelProductMappingRepository>();
builder.Services.AddScoped<LanguageRepository>();
builder.Services.AddScoped<ProductAttributeMappingRepository>();
builder.Services.AddScoped<ProductStockRepository>();
builder.Services.AddScoped<ProductImageMappingRepository>();
builder.Services.AddScoped<ProductRepository>();
builder.Services.AddScoped<MarketplaceTypeRepository>();
builder.Services.AddScoped<ShopifyAccountRepository>();
builder.Services.AddScoped<KauflandAccountRepository>();
builder.Services.AddScoped<MarketplacesServices>();
builder.Services.AddScoped<OdooAccountsRepository>();
builder.Services.AddScoped<MediaMarktService>();

builder.Services.AddScoped<AurebusSFTPClient>();

//var shopifyStoreDomain = MarketplaceAuthSettings.Shopify.StoreName;
//var shopifyAccessToken = MarketplaceAuthSettings.Shopify.ApiToken;
builder.Services.AddHttpClient();
builder.Services.AddLogging();

// Dependency Injection
builder.Services.AddScoped<OdooJsonRpcConnector>();
builder.Services.AddScoped<OdooMiddlewareService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<SupplierServices>();
builder.Services.AddScoped<StockService>();
builder.Services.AddScoped<ProductImageService>(); 
builder.Services.AddScoped<LogLevelService>();
builder.Services.AddScoped<LogEntryService>();
builder.Services.AddScoped<LogTypeService>();
builder.Services.AddScoped<AttributeGroupService>();
builder.Services.AddScoped<ProductImageMappingService>();
builder.Services.AddScoped<AttributeService>();
builder.Services.AddScoped<AttributeValueService>();
builder.Services.AddScoped<CustomerAddressService>();
builder.Services.AddScoped<CustomerGroupService>();
builder.Services.AddScoped<OrderService>();
builder.Services.AddScoped<OrderPositionService>();
builder.Services.AddScoped<ProductDescriptionService>();
builder.Services.AddScoped<ConditionService>();
builder.Services.AddScoped<CustomerService>();
builder.Services.AddScoped<ProductStockService>();
builder.Services.AddScoped<ManufacturerService>();
builder.Services.AddScoped<PaymentMethodService>();
builder.Services.AddScoped<ResponsiblePersonGPSRService>();
builder.Services.AddScoped<OttoServices>();
builder.Services.AddScoped<SalesChannelProductMappingService>();
builder.Services.AddScoped<LanguageService>();
builder.Services.AddScoped<InvoicesServices>(provider =>
{
    return new InvoicesServices(new HttpClient(), "https://whlvm13324.wawihost.de/", "CoreSystemDatabase", "test@tecsee.de", "mZVHMqSRJmRh2l");
}); 
builder.Services.AddScoped<MarketplaceTypeService>();
builder.Services.AddScoped<ShopifyAccountService>();
builder.Services.AddScoped<KauflandAccountService>();
builder.Services.AddScoped<ProductAndCategoriesServices>();
builder.Services.AddScoped<OrdersServices>();
builder.Services.AddScoped<SuppliersAndCustomersServices>();

//Strategy pattern for MarketPlaces
builder.Services.AddScoped<ShopifyAccountStrategy>();
builder.Services.AddScoped<KauflandAccountStrategy>();
builder.Services.AddScoped<OdooAccountStrategy>();
builder.Services.AddScoped<OttoAccountStrategy>();

builder.Services.AddScoped<IMarketplaceAccountStrategyFactory, MarketplaceAccountStrategyFactory>();

//builder.Services.AddScoped<ShopifyService>(provider =>
//{
//    var supplierService = provider.GetRequiredService<SupplierServices>();
//    var categoryService = provider.GetRequiredService<CategoryService>();

//    return new ShopifyService(
//        shopifyStoreDomain,
//        shopifyAccessToken,
//        supplierService,
//        categoryService
//    );
//});
builder.Services.AddHttpClient<ShopifyService>();
builder.Services.AddScoped<ShopifyService>();
builder.Services.AddScoped<ShopifyCoordinator>();
builder.Services.AddScoped<KauflandCoordinator>();
builder.Services.AddHttpClient<OdooService>();
builder.Services.AddScoped<IOdooService, OdooService>();


builder.Services.AddSingleton<KauflandApiCaller>(provider =>
        new KauflandApiCaller(MarketplaceAuthSettings.Kaufland.ClientId, MarketplaceAuthSettings.Kaufland.ClientSecret));
builder.Services.AddScoped<ProductAttributeMappingService>();
builder.Services.AddSingleton<OdooShopifyService>(sp =>
{
    return new OdooShopifyService(
       //"http://localhost:8081/", "db_test1", "admin", "admin"
       "https://whlvm13324.wawihost.de/", "CoreSystemDatabase", "test@tecsee.de", "mZVHMqSRJmRh2l"
    //"http://localhost:8085/", "db_test3","admin", "admin"
    );
});

builder.Services.AddSingleton<ShopifyApiClient>();

//builder.Services.AddSingleton<KauflandService>(ks =>
//{
//    return new KauflandService(MarketplaceAuthSettings.Kaufland.ClientId,MarketplaceAuthSettings.Kaufland.ClientSecret);
//});

builder.Services.AddHttpClient<KauflandService>();


//builder.Services.AddHostedService<OdooImportScheduler>();

// Swagger
builder.Services.AddEndpointsApiExplorer(); // REQUIRED
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "CoreSystem.API", Version = "v1" });

    // ?? Add JWT Authentication to Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Enter JWT token with **Bearer** prefix (e.g. `Bearer abc123`)",
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});







var hangfireConn = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddHangfire(config =>
{
    config.SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    // Use the PostgreSql storage provider and configure options:
    .UsePostgreSqlStorage(options =>
    {
        // easiest: use Npgsql connection string
        options.UseNpgsqlConnection(hangfireConn);
    });
});


builder.Services.AddHangfireServer();













//var invoices = new InvoicesServices(new HttpClient(), "admin", "admin", "db_test1", "http://localhost:8075");
//await invoices.GetInvoiceAsync(1);

// REQUIRED

// DbContext, Identity, Services...
// [Your existing service registrations here]

var app = builder.Build();

// Enable Swagger middleware BEFORE routing endpoints

    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "My API V1");
        c.RoutePrefix = string.Empty; // Swagger at root (http://localhost:5000/)
    });

app.UseHangfireDashboard("/hangfire");

app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// ? Enable Swagger at root (http://localhost:5000/)
//app.UseSwagger();
//app.UseSwaggerUI(c =>
//{
//    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Odoo Middleware API v1");
//    c.RoutePrefix = string.Empty;
//});

//app.Lifetime.ApplicationStarted.Register(() =>
//{
//    using var scope = app.Services.CreateScope();
//    var jobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

//    jobManager.AddOrUpdate<ProductAndCategoriesServices>(
//    "reports:generate",
//    service => service.OdooProductsAndCategories(),
//    Cron.MinuteInterval(3),
//    new RecurringJobOptions
//    {
//        TimeZone = TimeZoneInfo.Local,
//        //QueueName = "DEAFULT"
//    });
//});


app.Lifetime.ApplicationStarted.Register(() =>
{
    using var scope = app.Services.CreateScope();
    var backgroundJobs = scope.ServiceProvider.GetRequiredService<IBackgroundJobClient>();
    var recurringJobs = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    // 1. Run immediately on startup
    backgroundJobs.Enqueue<ProductAndCategoriesServices>(
        service => service.OdooProductsAndCategories()
    );

    // 2. Set recurring job (every 24 hours)
    recurringJobs.AddOrUpdate<ProductAndCategoriesServices>(
        "reports:generate-daily",  // unique ID
        service => service.OdooProductsAndCategories(),
        "0 0 * * *" // runs once a day at midnight
    );
});



 

app.Lifetime.ApplicationStarted.Register(() =>
{
    using var scope = app.Services.CreateScope();
    var jobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    jobManager.AddOrUpdate<ProductAndCategoriesServices>(
    "reports:send-db-to-odoo-5min",
    service => service.SendDataToOdooFromDatabaseAsync(),
    Cron.MinuteInterval(4),
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.Local,
        //QueueName = "DEAFULT"
    });
    //jobManager.AddOrUpdate<OrdersServices>(
    //"reports:send-db-orders-odoo-5min",
    //service => service.SyncDatabaseOrdersToOdooAsync(),
    //Cron.MinuteInterval(5),
    //new RecurringJobOptions
    //{
    //    TimeZone = TimeZoneInfo.Local,
    //    //QueueName = "DEAFULT"
    //});
});


app.Lifetime.ApplicationStarted.Register(() =>
{
    using var scope = app.Services.CreateScope();
    var jobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();

    jobManager.AddOrUpdate<MediaMarktService>(
    "reports:Process-ORDERS",
    service => service.ProcessOrdersAsync(),
    Cron.HourInterval(1),
    new RecurringJobOptions
    {
        TimeZone = TimeZoneInfo.Local,
        //QueueName = "DEAFULT"
    });

    //jobManager.AddOrUpdate<MediaMarktService>(
    //"reports:Process-ORDRSP",
    //service => service.ProcessOrderResponsesAsync(),
    //Cron.MinuteInterval(5),
    //new RecurringJobOptions
    //{
    //    TimeZone = TimeZoneInfo.Local,
    //    //QueueName = "DEAFULT"
    //});

    //jobManager.AddOrUpdate<MediaMarktService>(
    //"reports:Process-INVOIC",
    //service => service.ProcessInvoiceAsync(),
    //Cron.MinuteInterval(5),
    //new RecurringJobOptions
    //{
    //    TimeZone = TimeZoneInfo.Local,
    //    //QueueName = "DEAFULT"
    //});

    //jobManager.AddOrUpdate<MediaMarktService>(
    //"reports:Process-DESADV",
    //service => service.ProcessDisadvAsync(),
    //Cron.MinuteInterval(5),
    //new RecurringJobOptions
    //{
    //    TimeZone = TimeZoneInfo.Local,
    //    //QueueName = "DEAFULT"
    //});
});


app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();


