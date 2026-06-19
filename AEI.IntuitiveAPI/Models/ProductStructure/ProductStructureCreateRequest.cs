using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AEI.IntuitiveAPI.Models.ProductStructure
{
    public class ProductStructureCreateRequest
    {
        public ProductStructureHeaderMembers Members { get; set; }
    }

    public class ProductStructureHeaderMembers
    {
        public string ItemId { get; set; }
        public string ImaRecordId { get; set; }
        public string ImaRevLevel { get; set; }
        public object IsImport { get; set; }
        public string RouteType { get; set; }
        public DateTime? LastModifiedDate { get; set; }
        public string BomType { get; set; }
        public bool QuoteItemFlag { get; set; }
        public string Description { get; set; }
        public string Comment { get; set; }
        public DateTime? ArchiveDate { get; set; }

        public List<ProductStructureDetailRequest> ProductStructures { get; set; }
    }

    public class ProductStructureDetailRequest
    {
        public ProductStructureDetailMembers Members { get; set; }
    }

    public class ProductStructureDetailMembers
    {
        public string ItemId { get; set; }
        public string CompItemId { get; set; }
        public string ImaRecordId { get; set; }

        public DateTime EffStartDate { get; set; }
        public decimal QtyPerAssy { get; set; }

        public DateTime? EffStopDate { get; set; }

        public string RoutSeqId { get; set; }
        public decimal ScrapQty { get; set; }
        public decimal ScrapPercent { get; set; }

        public string Comments { get; set; }
        public string FindId { get; set; }

        [JsonPropertyName("engChangeOrderId")]
        public string EngChangeOrderId { get; set; }

        public int DisplayOrder { get; set; }
        public int LeadTimeOffsetDays { get; set; }

        public string PlanType { get; set; }

        public bool IgnoreCostFlag { get; set; }
        public bool PurchPowo { get; set; }
        public bool UseAbsQtyFlag { get; set; }
        public bool OnPicklist { get; set; }

        public string RefDes { get; set; }
        public string BomType { get; set; }
        

        public List<ProductStructureRefDesRequest> ProductStructureRefDes { get; set; }
    }
}
