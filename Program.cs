using System.Text.Json.Serialization;
using ClaimsAPITest.API.Auth;
using ClaimsAPITest.API.ExceptionHandler;
using ClaimsAPITest.API.GraphQL;
using ClaimsAPITest.Application.Abstractions;
using ClaimsAPITest.Application.Claims.ApproveClaim;
using ClaimsAPITest.Application.Claims.PayClaim;
using ClaimsAPITest.Application.Claims.RejectClaim;
using ClaimsAPITest.Application.Claims.SubmitClaim;
using ClaimsAPITest.Application.Claims.UnderReviewClaim;
using ClaimsAPITest.Domain.Abstractions;
using ClaimsAPITest.Infrastructure.Persistence;
using MassTransit;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

var connectionString = builder.Configuration.GetConnectionString("ClaimsDb");

builder.Services.AddDbContextFactory<ClaimsDbContext>(options =>
    options.UseSqlServer(connectionString),
     ServiceLifetime.Scoped);

builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ClaimsDbContext>());
builder.Services.AddScoped<IClaimQueries, ClaimQueries>();
builder.Services.AddScoped<IClaimRepository, ClaimRepository>();

builder.Services.AddScoped<IApproveClaimHandler, ApproveClaimHandler>();
builder.Services.AddScoped<IRejectClaimHandler, RejectClaimHandler>();
builder.Services.AddScoped<IUnderReviewClaimHandler, UnderReviewClaimHandler>();
builder.Services.AddScoped<ISubmitClaimHandler, SubmitClaimHandler>();
builder.Services.AddScoped<IPayClaimHandler, PayClaimHandler>();

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ICurrentUser, CurrentUser>();

builder.Services
    .AddGraphQLServer()
    .ModifyRequestOptions(o => o.IncludeExceptionDetails = builder.Environment.IsDevelopment())
    .AddAuthorization()
    .AddQueryType<Query>()
    .AddDataLoader<PaymentByClaimIdDataLoader>()
    .AddMutationType<Mutation>()
    .AddFiltering()
    .AddSorting()
    .AddErrorFilter<DomainErrorFilter>();

builder.Services.AddMassTransit(x =>
{
    x.SetKebabCaseEndpointNameFormatter();          // очередь будет называться claim-approved
    x.AddConsumer<ClaimApprovedConsumer>();

    x.AddEntityFrameworkOutbox<ClaimsDbContext>(o =>
    {
        o.UseSqlServer();
        o.UseBusOutbox();                            // Publish пишет в OutboxMessage, а не сразу в Rabbit
        o.QueryDelay = TimeSpan.FromSeconds(3);      // как часто фоновый процесс проверяет outbox
    });

    x.AddConfigureEndpointsCallback((context, name, cfg) =>
    {
        cfg.UseMessageRetry(r =>
        {
            r.Intervals(100, 500, 1000);
            r.Ignore<ArgumentException>();          // постоянные ошибки — без ретраев
        });
        cfg.UseEntityFrameworkOutbox<ClaimsDbContext>(context);   // Inbox + Outbox консьюмера
    });

    x.UsingRabbitMq((ctx, cfg) =>
    {
        cfg.Host("localhost", "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });
        cfg.ConfigureEndpoints(ctx);
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.Authority = "http://localhost:8081/realms/claims";  // отсюда скачаются публичные ключи (JWKS)
        o.Audience = "claims-api";                            // проверка aud
        o.RequireHttpsMetadata = false;                       // ТОЛЬКО для локальной разработки
        o.MapInboundClaims = false;                           // оставить "sub", "roles" как есть
        o.TokenValidationParameters.RoleClaimType = "roles";
        o.TokenValidationParameters.NameClaimType = "preferred_username";
    });

builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("Employee", p => p.RequireRole("employee"));
    o.AddPolicy("Adjuster", p => p.RequireRole("adjuster"));
});

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthentication();   // перед UseAuthorization!
app.UseAuthorization();

app.MapControllers();
app.MapGraphQL();

app.Run();
