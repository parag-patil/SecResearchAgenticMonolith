using Microsoft.EntityFrameworkCore;
using SecResearch.Application.Interfaces;
using SecResearch.Infrastructure.Data;
using SecResearch.Infrastructure.Extensions;
using SecResearch.Infrastructure.Repositories;
using SecResearch.Infrastructure.Clients;
using MediatR;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// 1. Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Application (MediatR)
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(SecResearch.Application.Interfaces.ICompanyRepository).Assembly));

// 3. Infrastructure (Repositories & Services)
builder.Services.AddScoped<ICompanyRepository, CompanyRepository>();
builder.Services.AddScoped<IFilingRepository, FilingRepository>();
builder.Services.AddScoped<IReportRepository, ReportRepository>();
builder.Services.AddEdgarClient();
builder.Services.AddScoped<IPdfService, PdfService>();
builder.Services.AddEmbeddingServices(builder.Configuration);
builder.Services.AddRagServices();
builder.Services.AddResearchAgent();
builder.Services.AddRagServices();

// 4. Background Workers
builder.Host.AddFilingBackgroundWorker();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// API Endpoints
app.MapGet("/api/companies", async (IMediator mediator) =>
    await mediator.Send(new SecResearch.Application.Features.Companies.Queries.GetCompaniesQuery()));

app.MapGet("/api/companies/{ticker}/filings", async (string ticker, ICompanyRepository companyRepo, IMediator mediator) =>
{
    var company = await companyRepo.GetByTickerAsync(ticker);
    if (company == null) return Results.NotFound();
    return Results.Ok(await mediator.Send(new SecResearch.Application.Features.Filings.Queries.GetFilingsByCompanyQuery(company.Id)));
});

app.MapGet("/api/reports/{filingId}", async (Guid filingId, IMediator mediator) =>
    await mediator.Send(new SecResearch.Application.Features.Reports.Queries.GetReportByFilingIdQuery(filingId)));

app.MapPost("/api/research/query", async (string prompt, IResearchAgent agent) =>
{
    var response = await agent.AskAsync(prompt);
    return Results.Ok(new { response });
});

app.Run();
