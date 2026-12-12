using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DigisureERP.ReportRenderer;

/// <summary>
/// Background service that evicts stale report jobs from <see cref="ReportProgressStore"/>.
/// Runs every <see cref="ScanInterval"/> and removes jobs older than <see cref="MaxJobAge"/>.
/// </summary>
public sealed class ReportProgressCleanupService : BackgroundService
{
    private static readonly TimeSpan ScanInterval = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan MaxJobAge    = TimeSpan.FromMinutes(10);

    private readonly ILogger<ReportProgressCleanupService> _logger;

    public ReportProgressCleanupService(ILogger<ReportProgressCleanupService> logger)
        => _logger = logger;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Report progress cleanup service started. " +
            "Scan interval: {Interval}s, Max job age: {MaxAge}min.",
            ScanInterval.TotalSeconds, MaxJobAge.TotalMinutes);

        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(ScanInterval, stoppingToken);

            try
            {
                var before = ReportProgressStore.ActiveJobCount;
                ReportProgressStore.Cleanup(MaxJobAge);
                var evicted = before - ReportProgressStore.ActiveJobCount;

                if (evicted > 0)
                    _logger.LogInformation("Report job cleanup: evicted {Count} stale job(s). " +
                        "Active jobs remaining: {Active}.", evicted, ReportProgressStore.ActiveJobCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during report progress cleanup.");
            }
        }
    }
}
