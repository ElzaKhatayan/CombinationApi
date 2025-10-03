namespace CombinationApi.Services
{
    public class CombinationService: ICombinationService
    {
        /// <summary>
        /// Expands counts of item types into actual item names (e.g., [2,1] -> A1, A2, B1).
        /// </summary>
        public List<string> ExpandItems(List<int> digits)
        {
            var result = new List<string>();
            char prefix = 'A';

            foreach (var digit in digits)
            {
                for (int i = 1; i <= digit; i++)
                {
                    result.Add($"{prefix}{i}");
                }

                prefix++;
            }

            return result;
        }

        /// <summary>
        /// Generates all valid combinations of the given items with the given length,
        /// ensuring no two items share the same prefix.
        /// </summary>
        public List<List<string>> GetCombinations(List<string> items, int length)
        {
            var result = new List<List<string>>();
            if (items == null || length <= 0)
            {
                return result;
            }

            GenerateCombinations(items, length, 0, [], [], result);
            return result;
        }

        private static void GenerateCombinations(List<string> items, int length, int startIndex,
            List<string> currentCombination, HashSet<char> usedPrefixes, List<List<string>> result)
        {
            if (currentCombination.Count == length)
            {
                result.Add([.. currentCombination]);
                return;
            }

            for (int i = startIndex; i < items.Count; i++)
            {
                char prefix = items[i][0];
                if (usedPrefixes.Contains(prefix))
                {
                    continue;
                }

                currentCombination.Add(items[i]);
                usedPrefixes.Add(prefix);

                GenerateCombinations(items, length, i + 1, currentCombination, usedPrefixes, result);

                currentCombination.RemoveAt(currentCombination.Count - 1);
                usedPrefixes.Remove(prefix);
            }
        }
    }
}
