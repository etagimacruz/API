using System;

namespace AEI.IntuitiveAPI.Models.Item
{
    public class ItemApprovedManufacturer
    {
        public string PartNumber { get; set; }
        public string Name { get; set; }
        public string Comment { get; set; }
        public bool ActiveFlag { get; set; }
        public int Priority { get; set; }
        public DateTime? ApprovedDate { get; set; }
    }
}

