using dwp_ai.Entities;
using dwp_ai.Services;
using dwp_ai.Services.Interfaces;
using dwp_ai.Shared;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Application Config
builder.Services.Configure<AppSettings>(builder.Configuration);
builder.Services.AddDbContext<ApplicationDbContext>(options => 
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Utility Config
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddHttpClient();

// Service Dependencies
builder.Services.AddScoped<IChatAgentService, ChatAgentService>();
builder.Services.AddScoped<IDocumentService, DocumentService>();

// Repository Dependencies

// Cors
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.UseHttpsRedirection();
app.UseCors("AllowAll");

app.Run();
