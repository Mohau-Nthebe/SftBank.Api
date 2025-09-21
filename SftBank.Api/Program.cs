using Microsoft.EntityFrameworkCore;
using SftBank.Api.Data;
using SftBank.Api.Services;
using SftBank.Api.Messaging;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<SftBankDbContext>(opt =>
    opt.UseInMemoryDatabase("SftBankDb"));

builder.Services.Configure<AppMessagingOptions>(builder.Configuration.GetSection("Messaging"));
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IWithdrawalService, WithdrawalService>();
builder.Services.AddScoped<IEventPublisher, SnsEventPublisher>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();