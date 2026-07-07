using Caliburn.Micro;
using Fleetique.APIs;
using Fleetique.Models;
using Fleetique.Utilities;
using LoggerService;
using Newtonsoft.Json;
using Refit;
using SharedServices;
using SharedServices.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.Backend
{

    internal class MaerskBLDownloader : IBLDownloader
    {
        private readonly SimpleContainer container;
        private readonly BrowserBase browser;
        private readonly ILogger log;

        public MaerskBLDownloader(SimpleContainer container, BrowserBase browser, ILogger log)
        {
            this.container = container;
            this.browser = browser;
            this.log = log;
        }

        public async Task<Refit.ApiResponse<SearchResponse>> Search(string blNumber, AccessInfo accessInfo)
        {
            try
            {
                var api = MaerskApiFactory.CreateSearchApi(accessInfo);

                return await api.SearchAsync(
                    blNumber,
                    carrier: "MAEU",
                    customerCode: accessInfo.SelectedCustomerCode
                );
            }
            catch (Exception ex)
            {
                log.Error(ex.ToString());
                throw;
            }
        }

        public async Task<List<DocumentDownloadResponse>> Download(IEnumerable<DownloadApiRequestDto> inputs, DocumentType documentType, AccessInfo accessInfo)
        {
            List<DocumentDownloadResponse> responses = new List<DocumentDownloadResponse>();
            try
            {
                //var api = MaerskApiFactory.CreateDownloadApi(accessInfo);
                var api = MaerskApiFactory.CreateDownloadApiEndpoint(accessInfo);

                foreach (var input in inputs)
                {
                    log.Info($"Initiating download for BL: {input.BlNo}, Shipment: {input.ShipmentNo}");
                    var apiResponse = await api.RetrieveDocumentAsync(input.BlNo,
                          documentType.ToApiString(),
                          "APM+GLOBAL+LOGISTICS+BD+LTD+-+DAMCO",
                          input.ShipmentNo);
                    DocumentDownloadResponse response = new DocumentDownloadResponse();
                    response.BolNumber = input.BlNo;
                    response.DocumentType = documentType.ToString();
                    if (apiResponse.IsSuccessStatusCode)
                    {
                        var contents = apiResponse.Content;
                        response.PdfContent = contents.PdfContent;
                       
                    }
                    else
                    {
                        response.PdfContent= null;
                    }
                    responses.Add(response);
                }

                return responses;
                // return await api.RetrieveDocumentAsync(bl;
            }
            catch (Exception ex)
            {
                log.Error(ex.ToString());
                throw;
            }
        }
    }

}
