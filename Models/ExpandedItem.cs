using System.ComponentModel.DataAnnotations;

namespace CombinationApi.Models
{
    public class ExpandedItem
    {
        [Key]
        public int Id { get; set; }

        public int ResponseId { get; set; }

        public string Name { get; set; } = string.Empty;
    }
}
