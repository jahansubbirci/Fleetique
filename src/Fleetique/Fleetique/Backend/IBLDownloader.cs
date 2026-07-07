using Fleetique.Models;
using Fleetique.Utilities;
using Refit;
using SharedServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.Backend
{
    public interface IBLDownloader
    {
        Task<Refit.ApiResponse<SearchResponse>> Search(string blNumber,AccessInfo accessInfo);
        Task<List<DocumentDownloadResponse>> Download(
            IEnumerable<DownloadApiRequestDto> blNumbers,
            DocumentType documentType, 
            AccessInfo accessInfo);
    }
}
