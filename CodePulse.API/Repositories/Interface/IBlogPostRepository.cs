using CodePulse.API.Models.Domain;

namespace CodePulse.API.Repositories.Interface
{
    public interface IBlogPostRepository
    {
        public Task<BlogPost> CreateAsync(BlogPost blogPost);
        public Task<IEnumerable<BlogPost>> GetAllBlogPosts();
        public Task<BlogPost?> GetByIDAsync(Guid id);
        public Task<BlogPost?> GetByUrlAsync(string urlHandle);
        public Task<BlogPost?> UpateAsync(BlogPost blogPost);
        public Task<BlogPost?> DeleteAsync(Guid id);
    }
}
