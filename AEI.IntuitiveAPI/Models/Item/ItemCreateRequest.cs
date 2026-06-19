using System;
using System.Collections.Generic;

namespace AEI.IntuitiveAPI.Models.Item
{
    public class ItemCreateRequest
    {
        public ItemCreateMembers Members { get; set; }
    }

    public class ItemCreateMembers
    {
        public string ItemName { get; set; }
        public string ItemId { get; set; }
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
        public string OrderPolicy { get; set; }
        public decimal MinOrderQty { get; set; }
        public decimal MultipleOrderQty { get; set; }
        public decimal MaxOrderQty { get; set; }
        public string noRevisionItemId { get; set; }
        public string EcoId { get; set; }



        public List<ItemAttributeRequest> ItemAttributes { get; set; }
        public List<ItemDrawingRequest> ItemDrawings { get; set; }
        public List<ApprovedManufacturerRequest> ApprovedManufacturers { get; set; }
        public List<ItemSubstituteRequest> ItemSubstitutes { get; set; }
        public List<ApprovedVendorRequest> ApprovedVendors { get; set; }
    }

    public class ItemAttributeRequest
    {
        public ItemAttributeMembers Members { get; set; }
    }

    public class ItemAttributeMembers
    {
        public string Value { get; set; }
        public string Lvalue3 { get; set; }
    }

    public class ItemDrawingRequest
    {
        public ItemDrawingMembers Members { get; set; }
    }

    public class ItemDrawingMembers
    {
        public string DrawSheet { get; set; }
        public string DrawSize { get; set; }
        public string ItemId { get; set; }
        public string DrawType { get; set; }
        public DateTime ApprovalDate { get; set; }
        public string DrawRev { get; set; }
        public string Comments { get; set; }
        public string DrawNbr { get; set; }
        public string Engineer { get; set; }
    }

    public class ApprovedManufacturerRequest
    {
        public ApprovedManufacturerMembers Members { get; set; }
    }

    public class ApprovedManufacturerMembers
    {
        public string PartNumber { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public bool ActiveFlag { get; set; }
        public int Priority { get; set; }
        public DateTime ApprovedDate { get; set; }
    }

    public class ItemSubstituteRequest
    {
        public ItemSubstituteMembers Members { get; set; }
    }

    public class ItemSubstituteMembers
    {
        public string SubstituteNoRevisionItemId { get; set; }
        public int Order { get; set; }
        public string Comments { get; set; }
        public string SubstituteRevLevel { get; set; }
        public string SubstituteRecordId { get; set; }
        public string ImaItemId { get; set; }
        public string SubstituteItem { get; set; }
    }

    public class ApprovedVendorRequest
    {
        public ApprovedVendorMembers Members { get; set; }
    }

    public class ApprovedVendorMembers
    {
        public string VendorName { get; set; }
        public decimal DefaultVendorItemPrice { get; set; }
        public string ItemId { get; set; }
        public int LeadTime { get; set; }
        public string VenRecordId { get; set; }
        public decimal UofMPrice { get; set; }
        public bool Default { get; set; }
        public decimal PoConvFactor { get; set; }
        public string VendorId { get; set; }
        public string ManufactureName { get; set; }
        public string PoConvUnitMeasure { get; set; }
        public string UnitMeasureDesc { get; set; }
        public decimal SplitPercent { get; set; }
        public string Id { get; set; }
        //public string ManufactureName { get; set; }
        public string MfgItemId { get; set; }
    }
}
