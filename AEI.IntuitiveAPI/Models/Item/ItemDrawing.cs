using System;

namespace AEI.IntuitiveAPI.Models.Item
{
    public class ItemDrawing
    {
        public string DrawSheet { get; set; }
        public string DrawSize { get; set; }
        public string ItemId { get; set; }
        public string DrawType { get; set; }
        public DateTime? ApprovalDate { get; set; }
        public string DrawRev { get; set; }
        public string Comments { get; set; }
        public string DrawNbr { get; set; }
        public string Engineer { get; set; }
    }
}

