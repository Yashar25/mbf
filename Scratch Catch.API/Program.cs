using FluentValidation;
using Scratch_Catch.API.Configuration;
using Scratch_Catch.Application.Behaviors;
using Scratch_Catch.Infrastructure.VehicleService;
using Scrutor;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.ConfigureDbContexts();
builder.Services.ConfigureIdentity();
builder.Services.ConfigureJWT();
builder.Services.ConfigureSwagger();
builder.Services.ConfigurePolicies();
builder.Services.AddCORS();
builder.Services.ConfigureVersioning();
builder.Services.ConfigureLogging();
builder.Services.ConfigureRateLimiter();
builder.Services.AddHttpClient<IVehicleService, VehicleService>();

builder.Services.Scan(
    selector => selector
        .FromAssemblies(
            Scratch_Catch.Infrastructure.AssemblyReference.Assembly,
            Scratch_Catch.Persistence.AssemblyReference.Assembly)
        .AddClasses(c =>
            c.NotInNamespaces("Scratch_Catch.Persistence.Specifications")
        )
        .UsingRegistrationStrategy(RegistrationStrategy.Skip)
        .AsImplementedInterfaces()
        .WithScopedLifetime());

builder.Services.AddMediatR(cfg => cfg
    .RegisterServicesFromAssemblyContaining(typeof(Scratch_Catch.Application.AssemblyReference)));

builder.Services.AddScoped(typeof(IPipelineBehavior<,>), typeof(ValidationPipelineBehavior<,>));

builder.Services.AddValidatorsFromAssembly(Scratch_Catch.Application.AssemblyReference.Assembly);

builder.Services
    .AddControllers(options => {
        options.Conventions.Add(new ApiVersionPrefixConvention());
        options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
    })
    .AddApplicationPart(Scratch_Catch.Persistence.AssemblyReference.Assembly)
    .AddJsonOptions(options => {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

using (var scope = app.Services.CreateScope()) {
    var services = scope.ServiceProvider;
    var applicationDbContext = services.GetRequiredService<ApplicationDbContext>();
    var roleManager = services.GetRequiredService<RoleManager<Role>>();

    await applicationDbContext.Database.MigrateAsync();
    await ApplicationDbContext.SeedAdminDefaultPermissionsAsync(roleManager);
}

string uploads = Path.Combine(builder.Environment.ContentRootPath, "uploads/");

if (!Directory.Exists(uploads)) {
    Directory.CreateDirectory(uploads);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.AddUseStaticFiles();
//app.UseHttpsRedirection();

app.UseAuthorization();
app.UseCors("CorsPolicy");
app.AddMiddlewares();
app.MapControllers();
app.UseRateLimiter();

app.Run();
