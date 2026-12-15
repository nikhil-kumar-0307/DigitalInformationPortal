using System.Collections.Generic;

namespace DigitalInformationPortal.Models.DTOs
{
    public class SectionSummaryDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Icon { get; set; }
        public string Color { get; set; }
        public bool IsActive { get; set; }
        public int Total { get; set; }
        public int Visible { get; set; }
    }

    public class DashboardViewModel
    {
        public string AdminName { get; set; }

        // users
        public int TotalUsers { get; set; }
        public int AdminCount { get; set; }
        public int EmployeeCount { get; set; }

        // latest updates
        public int TotalUpdates { get; set; }
        public int ActiveUpdates { get; set; }

        // slider
        public int TotalSlides { get; set; }
        public int ActiveSlides { get; set; }

        // sections and items
        public int TotalSections { get; set; }
        public int ActiveSections { get; set; }
        public int TotalItems { get; set; }
        public int ActiveItems { get; set; }
        public int DocumentCount { get; set; }
        public int LinkCount { get; set; }

        // dashboard summary helpers
        public int EmptySectionCount { get; set; }

        // lists
        public List<LatestUpdate> RecentUpdates { get; set; }
        public List<CategoryItem> RecentItems { get; set; }
        public List<SectionSummaryDto> Sections { get; set; }
        public List<Employee> Users { get; set; }
    }
}