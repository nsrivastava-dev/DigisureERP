
using Syncfusion.XlsIO.Implementation;

namespace DigisureERP.UI.Services
{
    public partial class DefinationHelper
    {
        private readonly string _clientName;
        public DefinationHelper(IConfiguration configuration)
        {
            _clientName = configuration["CustomerName"] ?? string.Empty;
        }
    }
}
