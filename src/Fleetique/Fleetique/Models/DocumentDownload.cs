using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.Models
{
    public class DocumentDownloadRequest
    {
        public List<DocumentItem> Documents { get; set; } = new List<DocumentItem>();
    }

    public class DocumentItem
    {
        public string DocumentType { get; set; } = "billOfLading";
        public string BolNumber { get; set; }
        public string OrganizationName { get; set; }
        public bool GcssDocument { get; set; } = false;
    }

    public class DocumentDownloadResponse
    {
        public string BolNumber { get; set; }
        public string DocumentType { get; set; }
        public string OrganizationName { get; set; }
        public string PdfContent { get; set; }    // Base64 PDF
        public string ErrorMessage { get; set; }
        public string DocumentName { get; set; }
        public bool GcssDocument { get; set; }
    }

    public class RetrieveDocumentResponse
    {
        public string PdfContent { get; set; }
    }

}
