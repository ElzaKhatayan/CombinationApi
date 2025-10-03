namespace CombinationApi.Services
{
    public interface ICombinationService
    {
        List<string> ExpandItems(List<int> digits);
        List<List<string>> GetCombinations(List<string> items, int length);
    }
}
