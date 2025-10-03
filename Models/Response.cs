namespace CombinationApi.Models
{
    public class Response
    {
        public int Id { get; set; }
        public string InputItemsJson { get; set; } = "[]";
        public int CombinationLength { get; set; }
    }
}
