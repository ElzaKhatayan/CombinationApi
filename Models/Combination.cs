using System.ComponentModel.DataAnnotations;

namespace CombinationApi.Models
{
    public class Combination
    {
        [Key]
        public int Id { get; set; }

        public int ResponseId { get; set; }

        public string ItemsJson { get; set; } = "[]";
    }
}
