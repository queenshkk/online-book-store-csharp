using Serilog;
using Microsoft.EntityFrameworkCore;
using OnlineBookStore.Infrastructure;
using OnlineBookStore.Infrastructure.Repositories;
using Scalar.AspNetCore;
using OnlineBookStore.Application.Mappers;
using OnlineBookStore.Application.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((services, lc) => lc.ReadFrom.Configuration(builder.Configuration));

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("BazaarConnection");

builder.Services.AddDbContext<TodoContext>(options => options.UseSqlServer(connectionString));

builder.Services.AddSingleton<AuthorMapper>();
builder.Services.AddScoped<AuthorService>();
builder.Services.AddScoped<AuthorRepository>();

builder.Services.AddSingleton<SubjectMapper>();
builder.Services.AddScoped<SubjectRepository>();
builder.Services.AddScoped<SubjectService>();

builder.Services.AddSingleton<BookMapper>();
builder.Services.AddScoped<BookRepository>();
builder.Services.AddScoped<BookService>();

builder.Services.AddSingleton<ClientMapper>();
builder.Services.AddScoped<ClientRepository>();
builder.Services.AddScoped<ClientService>();

builder.Services.AddSingleton<SellerMapper>();
builder.Services.AddScoped<SellerRepository>();
builder.Services.AddScoped<SellerService>();

builder.Services.AddSingleton<CaddyMapper>();
builder.Services.AddScoped<CaddyRepository>();
builder.Services.AddScoped<CaddyService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<TodoContext>();
    SeedData.Initialize(db);
}

app.UseSerilogRequestLogging();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
