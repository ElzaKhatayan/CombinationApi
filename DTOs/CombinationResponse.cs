namespace CombinationApi.DTOs
{
    public class CombinationResponse
    {
        public int Id { get; set; }
        public List<List<string>> Combinations { get; set; } = [];
    }
}
