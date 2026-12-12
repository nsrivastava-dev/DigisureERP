using DigisureERP.UI.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections.Concurrent;
using System.Diagnostics;

namespace DigisureERP.UI.Controllers.HRMS.Process
{
    public class SalaryDaysCalculationController : Controller
    {
        private readonly IConfiguration _configuration;
        public SalaryDaysCalculationController( IConfiguration configuration)
        {
            _configuration = configuration;
        }

        [Route("HRMS/Processes/SalaryDaysCalculation/[action]")]
        public IActionResult Index()
        {
            ViewData["Title"] = "Salary Days Calculation";
            return View("~/Views/hrms/Processes/SalaryDaysCalculation/Index.cshtml");
        }


        [HttpPost]
        [Route("HRMS/Processes/SalaryDaysCalculation/StartProcess")]
        public IActionResult StartProcess(int year, int month, int? sheetNo = 1, int? type = 0)
        {
            string executionId = Guid.NewGuid().ToString();
            var result = new ExecutionResult();
            ExecutionStore.Results[executionId] = result;
            string exePath = _configuration["ServicePath"];
            if (string.IsNullOrWhiteSpace(exePath) || !System.IO.File.Exists(exePath))
            {
                return BadRequest("Executable path is invalid or not found.");
            }

            var psi = new ProcessStartInfo
            {
                FileName = exePath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };

            psi.ArgumentList.Add("1");
            psi.ArgumentList.Add($"year={year}");
            psi.ArgumentList.Add($"month={month}");
            psi.ArgumentList.Add($"sheetNo={sheetNo}");
            psi.ArgumentList.Add($"type={type}");

            var process = new System.Diagnostics.Process
            {
                StartInfo = psi,
                EnableRaisingEvents = true
            };

            process.OutputDataReceived += (s, e) =>
            {
                if (e.Data != null)
                {
                    if (e.Data.StartsWith("PROGRESS:"))
                    {
                        if (double.TryParse(
                            e.Data.Substring("PROGRESS:".Length),
                            System.Globalization.NumberStyles.Any,
                            System.Globalization.CultureInfo.InvariantCulture,
                            out double progress))
                        {
                            result.Progress = progress;
                        }
                    }
                    else
                    {
                        result.Output += e.Data + Environment.NewLine;
                    }
                }
            };

            process.ErrorDataReceived += (s, e) =>
            {
                if (e.Data != null)
                {
                    result.Error += e.Data + Environment.NewLine;
                }
            };

            process.Exited += async (s, e) =>
            {
                await Task.Delay(100);
                result.IsCompleted = true;
                process.Dispose();
            };

            process.Start();

            process.BeginOutputReadLine();
            process.BeginErrorReadLine();

            return Json(new
            {
                executionId
            });
        }



        [HttpGet]
        [Route("HRMS/Processes/SalaryDaysCalculation/GetProcessStatus")]
        public IActionResult GetProcessStatus(string id)
        {
            if (!ExecutionStore.Results.TryGetValue(id, out var result))
                return NotFound();

            return Json(new
            {
                output = result.Output,
                error = result.Error,
                progress = result.Progress,
                isCompleted = result.IsCompleted
            });
        }


      
        public class ExecutionResult
        {
            public string Output { get; set; } = "";
            public string Error { get; set; } = "";
            public double Progress { get; set; } = 0;
            public bool IsCompleted { get; set; }
        }

        public static class ExecutionStore
        {
            public static ConcurrentDictionary<string, ExecutionResult> Results
                = new ConcurrentDictionary<string, ExecutionResult>();
        }



    }
}
