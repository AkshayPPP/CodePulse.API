using System.Security.Cryptography.Xml;

namespace CodePulse.API.Models.DTO
{
    public class BlogPostDto
    {
        public Guid ID { get; set; }
        public String Title { get; set; }
        public String ShortDescription { get; set; }
        public String Content { get; set; }
        public String FeaturedImageurl { get; set; }
        public String UrlHandle { get; set; }
        public DateTime PublishedDate { get; set; }
        public String Author { get; set; }
        public bool IsVisible { get; set; }
        public List<CategoryDto> Categories { get; set; } = new List<CategoryDto>(); 
    }
}
