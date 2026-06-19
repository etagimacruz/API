using System.Text.Json.Serialization;

namespace AEI.IntuitiveAPI.Models.Item
{
    public class ItemApprovedVendor
    {
        [JsonPropertyName("vendorId")]
        public string VendorId { get; set; }
        public string VendorName { get; set; }
        public decimal DefaultVendorItemPrice { get; set; }
        public int LeadTime { get; set; }

        public string ItemId { get; set; }
        public string VenRecordId { get; set; }

        public decimal UofMPrice { get; set; }
        public bool Default { get; set; }

        public decimal PoConvFactor { get; set; }
        public string PoConvUnitMeasure { get; set; }

        public string UnitMeasureDesc { get; set; }

        public decimal SplitPercent { get; set; }

        public string Id { get; set; }  // vendor item id
        public string MfgName { get; set; }
        public string ManufactureName { get; set; }

        public string comments { get; set; }

    }
}

