using DigisureERP.ReportRenderer;
using Microsoft.AspNetCore.Mvc;

namespace DigisureERP.UI.Services
{
    [Route("ReportDownload/[action]")]
    public class ReportDownloadController : Controller
    {
        [HttpGet]
        public IActionResult GetProgress(string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
            {
                return Json(new
                {
                    percentage = 0,
                    message = "Job id missing",
                    isCompleted = false,
                    isFailed = true,
                    errorMessage = "Invalid job id"
                });
            }

            var job = ReportProgressStore.Get(jobId);

            if (job == null)
            {
                return Json(new
                {
                    percentage = 0,
                    message = "Job not found",
                    isCompleted = false,
                    isFailed = true,
                    errorMessage = "Invalid job id"
                });
            }

            return Json(new
            {
                percentage = job.Percentage,
                message = job.Message,
                isCompleted = job.IsCompleted,
                isFailed = job.IsFailed,
                errorMessage = job.ErrorMessage
            });
        }

        [HttpGet]
        public IActionResult DownloadGeneratedFile(string jobId)
        {
            if (string.IsNullOrWhiteSpace(jobId))
                return BadRequest("Job id missing");

            var job = ReportProgressStore.Get(jobId);

            if (job == null)
                return NotFound("Job not found");

            if (!job.IsCompleted || job.FileBytes == null)
                return BadRequest("File not ready");

            var fileBytes = job.FileBytes;
            var contentType = job.ContentType;
            var fileName = job.FileName;

            // Remove immediately after successful retrieval
            ReportProgressStore.Remove(jobId);

            return File(
                fileBytes,
                contentType,
                fileName);
        }
    }
}