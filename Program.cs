using Microsoft.AspNetCore.Mvc;
using PersonalFinanceBudgeting.Services;
using PersonalFinanceBudgeting.Models;
using PersonalFinanceBudgeting.API.Data;



var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddScoped<AccountService>();
builder.Services.AddSingleton<AccountStore>();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

