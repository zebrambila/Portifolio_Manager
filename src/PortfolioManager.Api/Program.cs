using Microsoft.EntityFrameworkCore;
using PortfolioManager.Domain.Handlers;
using PortfolioManager.Domain.Repositories;
using PortfolioManager.Infra.Persistence.Contexts;
using PortfolioManager.Infra.Persistence.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Add database context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<PortfolioManagerDbContext>(options =>
    options.UseNpgsql(connectionString));

// Add repository and unit of work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Add command handlers
builder.Services.AddScoped<CreateAssetTransactionHandler>();
builder.Services.AddScoped<CreateDividendHandler>();
builder.Services.AddScoped<CreateDailyPriceHandler>();

// Add API services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
