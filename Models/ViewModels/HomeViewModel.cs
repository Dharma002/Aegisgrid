using StXavier.Models.Entities;

namespace StXavier.Models.ViewModels
{
    public class HomeViewModel
    {
        public SiteSetting? Settings { get; set; }
        public List<HeroSlide> HeroSlides { get; set; } = new();
    }
}