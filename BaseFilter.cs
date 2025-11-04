using System.ComponentModel.DataAnnotations;

namespace EventEaseSystem.Models.Filters
{
    public class BaseFilter
    {
        [Range(0, int.MaxValue)]
        public int Page { get; set; } = 1;
        [Range(1, 100)]
        public int PageSize { get; set; } = 10;
        public string SortBy { get; set; } = "CreatedAt";
        public bool SortDescending { get; set; } = true;
        public string SearchTerm { get; set; }
        public string[] SearchFields { get; set; }
    }
}




