using System.Collections.Concurrent;

namespace DigisureERP.ReportRenderer;

public class ReportProgressInfo
{
    public int    Percentage    { get; set; }
    public string Message       { get; set; } = "";
    public bool   IsCompleted   { get; set; }
    public bool   IsFailed      { get; set; }
    public string ErrorMessage  { get; set; } = "";
    public byte[] FileBytes     { get; set; } = [];
    public string FileName      { get; set; } = "";
    public string ContentType   { get; set; } = "";
    public DateTime CreatedAt   { get; init; }
}

public static class ReportProgressStore
{
    private static readonly ConcurrentDictionary<string, ReportProgressInfo> _jobs = new();

    public static string CreateJob()
    {
        var jobId = Guid.NewGuid().ToString("N");
        _jobs[jobId] = new ReportProgressInfo
        {
            Percentage = 0,
            Message    = "Starting...",
            CreatedAt  = DateTime.UtcNow
        };
        return jobId;
    }

    public static ReportProgressInfo? Get(string jobId)
        => _jobs.TryGetValue(jobId, out var job) ? job : null;

    public static void Update(string jobId, int percentage, string message)
    {
        if (_jobs.TryGetValue(jobId, out var job))
        {
            job.Percentage = percentage;
            job.Message    = message;
        }
    }

    public static void Complete(string jobId, byte[] fileBytes, string fileName, string contentType)
    {
        if (_jobs.TryGetValue(jobId, out var job))
        {
            job.Percentage   = 100;
            job.Message      = "Completed";
            job.IsCompleted  = true;
            job.FileBytes    = fileBytes;
            job.FileName     = fileName;
            job.ContentType  = contentType;
        }
    }

    public static void Fail(string jobId, string error)
    {
        if (_jobs.TryGetValue(jobId, out var job))
        {
            job.IsFailed     = true;
            job.ErrorMessage = error;
            job.Message      = "Failed";
        }
    }

    /// <summary>
    /// Removes a single job once the client has downloaded its result.
    /// </summary>
    public static void Remove(string jobId) => _jobs.TryRemove(jobId, out _);

    /// <summary>
    /// Removes all jobs (completed, failed, or abandoned) older than <paramref name="maxAge"/>.
    /// Called periodically by <see cref="ReportProgressCleanupService"/>.
    /// </summary>
    public static void Cleanup(TimeSpan maxAge)
    {
        var cutoff = DateTime.UtcNow - maxAge;

        foreach (var (jobId, job) in _jobs)
        {
            if (job.CreatedAt < cutoff)
                _jobs.TryRemove(jobId, out _);
        }
    }

    // Exposed for diagnostics / health checks only.
    public static int ActiveJobCount => _jobs.Count;
}
