using Fleetique.Models;
using Refit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.APIs
{
    public interface ISearchBLApi
    {
        [Get("/shipment-details/gcss/tpDocs/{blNumber}/billOfLading")]
        Task<ApiResponse<SearchResponse>> SearchAsync(
            string blNumber,
            [AliasAs("carrier")] string carrier,
            [AliasAs("customerCode")] string customerCode
        );
    }
    // Download API
    public interface IDownloadBLApi
    {
        [Post("/shipment-details/documents/download")]
        Task<ApiResponse<List<DocumentDownloadResponse>>> DownloadAsync(
            [Body] DocumentDownloadRequest request
        );


    }

    public interface IDownloadBLApiEndpoint
    {
        [Get("/hsm/document/{documentId}/retrieve-document")]
        Task<ApiResponse<RetrieveDocumentResponse>> RetrieveDocumentAsync(
            [AliasAs("documentId")] string documentId,

            [AliasAs("documentType")] string documentType,

            [AliasAs("customerName")] string customerName,

            [AliasAs("shipmentNumber")] string shipmentNumber
        );
    }

}
