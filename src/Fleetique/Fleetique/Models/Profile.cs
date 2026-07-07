using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.Models
{

  

    public class Profile
    {
        public Customercodes customerCodes { get; set; }
        public string tradingName { get; set; }
        public string beCode { get; set; }
        public string customerStatusCode { get; set; }
        public string customerTypes { get; set; }
        public string customerGroupType { get; set; }
        public Customeraddressdetails customerAddressDetails { get; set; }
    }

    public class Customercodes
    {
        public string customerCode { get; set; }
        public string scvCode { get; set; }
    }

    public class Customeraddressdetails
    {
        public string city { get; set; }
        public Countryidentifier countryIdentifier { get; set; }
        public string streetName { get; set; }
        public string houseNo { get; set; }
        public string buildingNo { get; set; }
        public string suburb { get; set; }
        public string district { get; set; }
        public string mailBox { get; set; }
        public string postalCode { get; set; }
        public string region { get; set; }
        public string regionName { get; set; }
    }

    public class Countryidentifier
    {
        public string isoCountryFullName { get; set; }
        public string isoCountryCode { get; set; }
    }

}
