using System;
using System.Collections.Generic;

namespace AEI.IntuitiveAPI.Models.Item
{
    public class Item
    {
        public string ItemId { get; set; }
        public string ItemName { get; set; }
        public string RecordId { get; set; }
        public string RevLevel { get; set; }
        public string CustItemId { get; set; }
        public string Classification { get; set; }
        public string PrimaryLocation { get; set; }

        public string ItemStatusCode { get; set; }
        public string ItemTypeCode { get; set; }
        public string ProdFam { get; set; }

        public string LeadTimeCode { get; set; }
        public string UnitMeasure { get; set; }
        public string PurConvUnitMeasure { get; set; }

        public decimal SalesConvFactor { get; set; }

        public string glInvAcctNbr { get; set; }
        public string EmployeeId { get; set; }

        public bool SalesTaxFlag { get; set; }
        public bool PurchaseTaxFlag { get; set; }

        public int PurLeadTime { get; set; }
        public int MfgLeadTime { get; set; }

        public string CountFrequency { get; set; }

        public bool PoInspFlag { get; set; }
        public bool MakeOnAssyFlag { get; set; }

        public string DefaultVendorId { get; set; }
        public string DefaultMfgItemId { get; set; }

        // ✅ Collections (we’ll fill models later step-by-step)

        public List<ItemAttribute> ItemAttributes { get; set; }
        public List<ItemDrawing> ItemDrawings { get; set; }
        public List<ItemApprovedManufacturer> ApprovedManufacturers { get; set; }
        public List<ItemSubstitute> ItemSubstitutes { get; set; }
        public List<ItemApprovedVendor> ApprovedVendors { get; set; }
    }
}

