using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SecResearch.Application.Interfaces;
using SecResearch.Domain.Enums;
using SecResearch.Infrastructure.Data;
using System.Diagnostics;

namespace SecResearch.Infrastructure.Workers;

public class FilingDownloadWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<FilingDownloadWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("Filing Download Worker is starting.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = scopeFactory.CreateScope())
                {
                    var filingRepository = scope.ServiceProvider.GetRequiredService<IFilingRepository>();
                    var edgarClient = scope.ServiceProvider.GetRequiredService<IEdgarClient>();
                    var reportRepository = scope.ServiceProvider.GetRequiredService<IReportRepository>();
                    var pdfService = scope.ServiceProvider.GetRequiredService<IPdfService>();

                    var pendingFilings = await filingRepository.GetPendingFilingsAsync(stoppingToken);

                    foreach (var filing in pendingFilings)
                    {
                        logger.LogInformation("Processing filing: {AccessionNumber}", filing.SecAccessionNumber);

                        await filingRepository.UpdateStatusAsync(filing.Id, FilingStatus.Downloading, stoppingToken);

                        var sw = Stopwatch.StartNew();
                        try
                        {
                            var content = await edgarClient.FetchFilingContentAsync(filing.SecAccessionNumber, stoppingToken);
                            var downloadTime = sw.ElapsedMilliseconds;
                            logger.LogInformation("Downloaded {AccessionNumber} in {Elapsed}ms", filing.SecAccessionNumber, downloadTime);

                            sw.Restart();
                            var extractedText = await pdfService.ExtractTextAsync(content, stoppingToken);
                            var extractionTime = sw.ElapsedMilliseconds;
                            logger.LogInformation("Extracted text for {AccessionNumber} in {Elapsed}ms", filing.SecAccessionNumber, extractionTime);

                            await reportRepository.AddAsync(new SecResearch.Domain.Entities.Report
                            {
                                Id = Guid.NewGuid(),
                                FilingId = filing.Id,
                                RawContent = content,
                                ExtractedText = extractedText,
                                Metadata = System.Text.Json.JsonDocument.Parse("{}")
                            }, stoppingToken);

                            await filingRepository.UpdateStatusAsync(filing.Id, FilingStatus.Completed, stoppingToken);
                            logger.LogInformation("Successfully processed filing: {AccessionNumber} in {Total}ms", filing.SecAccessionNumber, sw.ElapsedMilliseconds);
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, "Failed to process filing: {AccessionNumber}", filing.SecAccessionNumber);
                            await filingRepository.UpdateStatusAsync(filing.Id, FilingStatus.Failed, stoppingToken);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred in the Filing Download Worker loop.");
            }

            // Wait for 30 seconds before checking for new filings again.
            await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
        }

        logger.LogInformation("Filing Download Worker is stopping.");
    }
}
