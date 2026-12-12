using System.Diagnostics;
using System.Text;

namespace DigisureERP.UI.Services.Print_Helpers
{
    public static class PdfHelper
    {
        private static string ExePath => Path.Combine(AppContext.BaseDirectory, "wkhtmltopdf.exe");

        public static async Task<byte[]> HtmlToPdfAsync(string html)
        {
            if (!File.Exists(ExePath))
                throw new FileNotFoundException("wkhtmltopdf.exe not found", ExePath);

            var psi = new ProcessStartInfo
            {
                FileName = ExePath,
                Arguments = "--quiet --encoding utf-8 --page-size A4 " +
                            "--disable-local-file-access --disable-javascript " +
                            "--margin-top 0 --margin-bottom 0 --margin-left 0 --margin-right 0 " +
                            "--dpi 300 --background --disable-smart-shrinking - -",
                RedirectStandardInput = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using var p = Process.Start(psi) ?? throw new InvalidOperationException("Cannot start wkhtmltopdf.");

            var errTask = p.StandardError.ReadToEndAsync();
            using var ms = new MemoryStream();
            var outTask = p.StandardOutput.BaseStream.CopyToAsync(ms);

            var bytes = new UTF8Encoding(false).GetBytes(html);
            await p.StandardInput.BaseStream.WriteAsync(bytes);
            p.StandardInput.Close();

            await outTask;
            await p.WaitForExitAsync();
            var err = await errTask;

            if (ms.Length == 0)
                throw new InvalidOperationException("PDF generation failed: " + err);

            return ms.ToArray();
        }
    }
}