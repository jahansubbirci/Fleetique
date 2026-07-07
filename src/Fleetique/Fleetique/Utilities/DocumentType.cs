using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.Utilities
{
    public enum DocumentType
    {
        BILL_OF_LADING,
        VERIFY_COPY,
        WAY_BILL
    }
    public static class DocumentTypeExtensions
    {
        public static string ToApiString(this DocumentType type)
        {
            switch (type)
            {
                case DocumentType.BILL_OF_LADING:
                    return "BILL_OF_LADING";
                case DocumentType.VERIFY_COPY: 
                    return "VERIFY_COPY";
                case DocumentType.WAY_BILL: 
                    return "WAYBILL";
                default: throw new ArgumentOutOfRangeException(nameof(type));
            }
            //{
            //    DocumentType.BillOfLading => "billOfLading",
            //    DocumentType.VerifyCopy => "verifyCopy",
            //    DocumentType.Waybill => "waybill",
            //    _ => throw new ArgumentOutOfRangeException(nameof(type))
            //};
        }
    }
}
