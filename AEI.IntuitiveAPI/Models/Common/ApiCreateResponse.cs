namespace AEI.IntuitiveAPI.Models.Common
{
    public class ApiCreateResponse
    {
        public string Oid { get; set; }
        public Link LinkToFullObject { get; set; }
    }

    public class Link
    {
        public string Href { get; set; }
    }
}
