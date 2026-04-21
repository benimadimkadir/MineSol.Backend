using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MineSol.Backend.Context;
using MineSol.Backend.Dtos;
using MineSol.Backend.Interfaces;
using MineSol.Backend.Interfaces.BackgroundServices;
using MineSol.Backend.Services;
using MineSol.Backend.Services.BackgroundServices;
using MineSol.Backend.Uow;
using System;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddScoped<ISolanaRpcService,SolanaRpcService>();
builder.Services.AddHttpClient<ISolanaRpcService, SolanaRpcService>();
builder.Services.AddScoped<ISolanaGameReadService,SolanaGameReadService>();
builder.Services.AddScoped<IUow, Uow>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IGameService, GameService>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<IExpeditionSyncService, ExpeditionSyncService>();
builder.Services.AddScoped<ICurrentExpeditionCacheService, CurrentExpeditionCacheService>();
builder.Services.AddScoped<IReferralService, ReferralService>();

builder.Services.AddSingleton<ISolPriceCacheService, SolPriceCacheService>();

builder.Services.AddHttpClient<IBinancePriceService, BinancePriceService>(client =>
{
    client.BaseAddress = new Uri("https://api.binance.com");
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddHostedService<SolPriceWorker>();

builder.Services.Configure<SolanaOptions>(
    builder.Configuration.GetSection("Solana"));

builder.Services.AddScoped<IRewardWithdrawService, RewardWithdrawService>();
builder.Services.AddHostedService<WithdrawConfirmationWorker>();
builder.Services.AddHostedService<UpgradeToolConfirmationWorker>();
//builder.Services.AddScoped<IMiningRewardRepository, MiningRewardRepository>();
builder.Services.AddHostedService<ExpeditionWatcherService>();
//builder.Services.AddDbContext<MineSolContext>(opt => { opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")); });
builder.Services.AddDbContext<MineSolContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnectionPg")));
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:5174")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});
builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
app.UseCors("AllowFrontend");

app.UseAuthorization();

app.MapControllers();

app.Run();
