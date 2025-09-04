using Google.Cloud.Firestore;
using VyndTracker.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddOpenApi();

// Configure CORS for frontend access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "https://localhost:4200", "http://localhost:4300", "https://localhost:4300")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Configure Firestore
var projectId = builder.Configuration["FirestoreSettings:ProjectId"];
if (string.IsNullOrEmpty(projectId))
{
    throw new InvalidOperationException("Firestore ProjectId is not configured. Please set FirestoreSettings:ProjectId in configuration.");
}

builder.Services.AddSingleton(provider =>
{
    var credentialsPath = builder.Configuration["FirestoreSettings:CredentialsPath"];
    
    if (!string.IsNullOrEmpty(credentialsPath))
    {
        Environment.SetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS", credentialsPath);
    }
    
    return FirestoreDb.Create(projectId);
});

// Register application services
// Now using real Firestore TrackerService
builder.Services.AddScoped<ITrackerService, TrackerService>();
builder.Services.AddScoped<VyndTracker.Api.SeedData.FirestoreSeeder>();

// Add logging
builder.Services.AddLogging();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseRouting();
app.MapControllers();

app.Run();
