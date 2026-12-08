using System.Collections.Generic;

namespace DigitalInformationPortal.Models.DTOs
{
    public class HomeViewModel
    {
        public List<SliderImage> Slides { get; set; }
        public List<LatestUpdate> Updates { get; set; }
    }
}