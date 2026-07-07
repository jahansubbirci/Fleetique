using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Fleetique.Models
{

    public class SearchResponse
    {
        public Responsedata ResponseData { get; set; }
    }

    public class Responsedata
    {
        public Properties properties { get; set; }
        public Party[] parties { get; set; }
        public Cargosummary cargoSummary { get; set; }
        public Document[] documents { get; set; }
        public Charge[] charges { get; set; }
        public Importhaulage importHaulage { get; set; }
        public Activityplan[] activityPlan { get; set; }
        public Transportplan[] transportPlan { get; set; }
        public Reference[] references { get; set; }
        public Shipmentproperties shipmentProperties { get; set; }
        public Importandinterimhaulagetpdoc[] importAndInterimHaulageTpdoc { get; set; }
    }

    public class Properties
    {
        public string tpDocCreateTime { get; set; }
        public string shipmentRecievedDate { get; set; }
        public string tpdInsChannel { get; set; }
        public int numOfOriginals { get; set; }
        public string isMasterTPDOc { get; set; }
        public string ladenOnBoardName { get; set; }
        public string placeOfIssueName { get; set; }
        public string placeOfIssueGeoId { get; set; }
        public string issueAgentName { get; set; }
        public string tpDocUpdateTime { get; set; }
        public string issueAgentCode { get; set; }
        public string issueDate { get; set; }
        public string documentClassId { get; set; }
        public string manualIssueOrigTPDoc { get; set; }
        public string documentGroup { get; set; }
        public string tpDocNo { get; set; }
        public string documentType { get; set; }
        public string tpDocStatus { get; set; }
        public string billOfLadingDocumentMedium { get; set; }
        public string documentGroupId { get; set; }
        public string ladenOnBoardSiteID { get; set; }
        public string documentTypeId { get; set; }
        public string ladenOnBoard { get; set; }
    }

    public class Cargosummary
    {
        public Shipment[] shipments { get; set; }
    }

    public class Shipment
    {
        public Equipmentsstuffing[] equipmentsStuffings { get; set; }
        public Equipment[] equipments { get; set; }
        public Cargoline[] cargoLines { get; set; }
        public string isReefer { get; set; }
        public string shipmentVersionId { get; set; }
        public string shipmentId { get; set; }
        public string shipmentNumber { get; set; }
    }

    public class Equipmentsstuffing
    {
        public int stuffingQuantity { get; set; }
        public string stuffingVolume { get; set; }
        public string stuffingVolumeUnits { get; set; }
        public string stuffingWeight { get; set; }
        public string cargoId { get; set; }
        public string stuffingWeightUnits { get; set; }
        public string equipmentAssignmentId { get; set; }
        public string equipmentStuffingId { get; set; }
    }

    public class Equipment
    {
        public string isOOG { get; set; }
        public string verifiedGrossMassSource { get; set; }
        public string verifiedGrossMassUnits { get; set; }
        public string height { get; set; }
        public string size { get; set; }
        public string isDangerous { get; set; }
        public string payLoadWeight { get; set; }
        public string shipmentVersionId { get; set; }
        public string equipmentAssignmentId { get; set; }
        public string containerNumber { get; set; }
        public string totalCargoWeight { get; set; }
        public string totalCargoWeightUnit { get; set; }
        public string totalCargoVolume { get; set; }
        public string verifiedGrossMass { get; set; }
        public int totalQuantity { get; set; }
        public string totalCargoVolumeUnit { get; set; }
        public string payLoadWeightUnits { get; set; }
        public string isShipperOwned { get; set; }
        public string type { get; set; }
    }

    public class Cargoline
    {
        public string cargoId { get; set; }
        public string commodityCode { get; set; }
        public string commodityDescription { get; set; }
        public string description { get; set; }
        public string packagingKind { get; set; }
        public string customerSpecifiedHSCode { get; set; }
        public string cargoVolume { get; set; }
        public int quantity { get; set; }
        public string cargoWeightUnits { get; set; }
        public string cargoWeight { get; set; }
        public string cargoVolumeUnits { get; set; }
    }

    public class Importhaulage
    {
        public object[] haulageArrangement { get; set; }
    }

    public class Shipmentproperties
    {
        public Tpdoc[] tpdocs { get; set; }
        public string isShipmentOnceConfirmed { get; set; }
        public string shipmentNumber { get; set; }
        public string shipmentVersionId { get; set; }
        public string bookingDate { get; set; }
        public string bookingConfirmationPrinterDomainId { get; set; }
        public string isReefer { get; set; }
        public string bookingUser { get; set; }
        public string lastBookingConfirmedDate { get; set; }
        public string bookingSalesChannel { get; set; }
        public string priceCalculationDate { get; set; }
        public string serviceContractNumber { get; set; }
        public string productDeliveryType { get; set; }
        public DateTime lastETDLocalCommunicatedToCustomer { get; set; }
    }

    public class Tpdoc
    {
        public string transportDocumentnumber { get; set; }
    }

    public class Party
    {
        public string customerStreetNo { get; set; }
        public string partyLevel { get; set; }
        public string customerAddressLine3 { get; set; }
        public string customerName { get; set; }
        public string contactOwnEmail { get; set; }
        public string partyRoleTypeName { get; set; }
        public string customerTaxReference { get; set; }
        public string customerPhone { get; set; }
        public string customerCity { get; set; }
        public bool isCustomerActive { get; set; }
        public string partyRoleTypeId { get; set; }
        public string contactOwnPhone { get; set; }
        public string customerState { get; set; }
        public string customerZipCode { get; set; }
        public string customerCountry { get; set; }
        public string customerCountryCode { get; set; }
        public string customerPOBox { get; set; }
        public string customerAddressLine1 { get; set; }
        public string customerEmail { get; set; }
        public string customerNumber { get; set; }
        public string shipmentPartyId { get; set; }
        public string contactLastName { get; set; }
        public string docAddress { get; set; }
        public string customerAddressLine2 { get; set; }
        public string customerOBLWebBLStatus { get; set; }
        public Customerreference[] customerReferences { get; set; }
    }

    public class Customerreference
    {
        public string transportDocumentReferenceText { get; set; }
    }

    public class Document
    {
        public int fk_operatorOwner { get; set; }
        public string doc_broker_framework_name { get; set; }
        public string createUser { get; set; }
        public string fk_shipVersion { get; set; }
        public string instanceId { get; set; }
        public string fk_documentType { get; set; }
        public string documentGroup { get; set; }
        public string createTime { get; set; }
        public string booking_no { get; set; }
        public string documentType { get; set; }
        public string docbroker_unique_id { get; set; }
        public string updateTime { get; set; }
        public string updateUser { get; set; }
        public string tpdoc_no { get; set; }
        public string fk_transport_doc_version { get; set; }
        public string fk_scv_custno_recipient { get; set; }
        public string is_original_tpdoc { get; set; }
        public string is_certified_true_copy { get; set; }
        public string is_verify_copy { get; set; }
    }

    public class Charge
    {
        public string paymentAmount { get; set; }
        public string paymentTerm { get; set; }
        public string chargeGroup { get; set; }
        public string contractLineItem { get; set; }
        public string chargeTypeName { get; set; }
        public string unit { get; set; }
        public string chargeCode { get; set; }
        public string paymentCurrencyCode { get; set; }
        public string invoiceDetailsInstanceId { get; set; }
        public string freightLineId { get; set; }
    }

    public class Activityplan
    {
        public string transportStage { get; set; }
        public string responsibleUser { get; set; }
        public string description { get; set; }
        public string taskName { get; set; }
        public string responsibleTeam { get; set; }
        public string isOnceClosed { get; set; }
        public string statusId { get; set; }
        public string tpDocNumber { get; set; }
        public string taskId { get; set; }
        public string taskCode { get; set; }
        public string status { get; set; }
        public string statusTime { get; set; }
        public string responsibleUnit { get; set; }
        public string responsible { get; set; }
        public string shipmentNumber { get; set; }
    }

    public class Transportplan
    {
        public Latestrollingreason latestRollingReason { get; set; }
        public bool NAP { get; set; }
        public string productType { get; set; }
        public string carrier { get; set; }
        public string importServiceMode { get; set; }
        public string exportServiceMode { get; set; }
        public string motherShipmentId { get; set; }
        public Shipmentroute shipmentRoute { get; set; }
        public string motherShipmentNumber { get; set; }
    }

    public class Latestrollingreason
    {
        public string originalETD { get; set; }
        public string reasonDetailsCustomerView { get; set; }
        public string description { get; set; }
        public string originalETA { get; set; }
        public string name { get; set; }
        public string reasonCode { get; set; }
        public string reasonCustomerView { get; set; }
        public string routeUpdateTime { get; set; }
    }

    public class Shipmentroute
    {
        public Transportplan1[] transportPlan { get; set; }
        public Deliverylocation deliveryLocation { get; set; }
        public Receiptlocation receiptLocation { get; set; }
    }

    public class Deliverylocation
    {
        public bool cYTerminalFlag { get; set; }
        public string geoArea { get; set; }
        public string geoAreaId { get; set; }
        public string countryId { get; set; }
        public string countryCode { get; set; }
        public string siteId { get; set; }
        public string country { get; set; }
        public string routePointId { get; set; }
        public string stateId { get; set; }
        public string site { get; set; }
        public string state { get; set; }
    }

    public class Receiptlocation
    {
        public bool cYTerminalFlag { get; set; }
        public string geoArea { get; set; }
        public string geoAreaId { get; set; }
        public string countryId { get; set; }
        public string countryCode { get; set; }
        public string siteId { get; set; }
        public string country { get; set; }
        public string routePointId { get; set; }
        public string stateId { get; set; }
        public string site { get; set; }
        public string state { get; set; }
    }

    public class Transportplan1
    {
        public Start start { get; set; }
        public Vessel vessel { get; set; }
        public string etd { get; set; }
        public string freightMode { get; set; }
        public string eta { get; set; }
        public End end { get; set; }
        public DateTime etdLocal { get; set; }
        public string carrierCode { get; set; }
        public DateTime etaLocal { get; set; }
        public string modeCode { get; set; }
        public string service { get; set; }
        public string modeDescription { get; set; }
    }

    public class Start
    {
        public Location location { get; set; }
    }

    public class Location
    {
        public bool cYTerminalFlag { get; set; }
        public string geoArea { get; set; }
        public string geoAreaId { get; set; }
        public string countryId { get; set; }
        public string countryCode { get; set; }
        public string siteId { get; set; }
        public string country { get; set; }
        public string routePointIdentifier { get; set; }
        public string stateId { get; set; }
        public string site { get; set; }
        public string state { get; set; }
    }

    public class Vessel
    {
        public string exportVoyage { get; set; }
        public string importVoyage { get; set; }
        public string vesselName { get; set; }
        public string vesselFlag { get; set; }
        public string vesselCode { get; set; }
    }

    public class End
    {
        public Location1 location { get; set; }
    }

    public class Location1
    {
        public bool cYTerminalFlag { get; set; }
        public string geoArea { get; set; }
        public string geoAreaId { get; set; }
        public string countryId { get; set; }
        public string countryCode { get; set; }
        public string siteId { get; set; }
        public string country { get; set; }
        public string routePointIdentifier { get; set; }
        public string stateId { get; set; }
        public string site { get; set; }
        public string state { get; set; }
    }

    public class Reference
    {
        public string typeId { get; set; }
        public string propTypeObject { get; set; }
        public string rootInst { get; set; }
        public string shipmentProperty { get; set; }
        public string propObjIdentifier { get; set; }
        public string level { get; set; }
        public string category { get; set; }
        public string propertyInstance { get; set; }
        public string value { get; set; }
        public string shipmentTpDoc { get; set; }
    }

    public class Importandinterimhaulagetpdoc
    {
        public string containerNumber { get; set; }
        public string equipmentAssignmentId { get; set; }
    }

}
