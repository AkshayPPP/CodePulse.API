using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Identity.Client;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogPostsController : ControllerBase
    {
        private readonly IBlogPostRepository blogPostRepository;
        private readonly ICategoryRepository categoryRepository;
        public BlogPostsController(IBlogPostRepository blogPostRepository, ICategoryRepository categoryRepository)
        {
            this.blogPostRepository = blogPostRepository;
            this.categoryRepository = categoryRepository;
        }

        //Post : {apibaeurl}/api/blogposts
        [HttpPost]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> CreateBlogPost([FromBody] CreateBlogPostRequestDto request)
        {
            //convert DTO to Domain
            var blogPost = new BlogPost
            {
                Title = request.Title,
                ShortDescription = request.ShortDescription,
                Content = request.Content,
                FeaturedImageurl = request.FeaturedImageurl,
                PublishedDate = request.PublishedDate,
                Author = request.Author,
                UrlHandle = request.UrlHandle,
                IsVisible = request.IsVisible,
                Categories = new List<Category>()
            };

            foreach (var categoryGuid in request.Categories)
            {
                var existingCategory = await categoryRepository.GetByIdAsync(categoryGuid);
                if (existingCategory != null)
                {
                    blogPost.Categories.Add(existingCategory);
                }

            }

            blogPost = await blogPostRepository.CreateAsync(blogPost);

            //convert Domain to DTO
            var respone = new BlogPostDto
            {
                Title = blogPost.Title,
                ShortDescription = blogPost.ShortDescription,
                Content = blogPost.Content,
                FeaturedImageurl = blogPost.FeaturedImageurl,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Author,
                UrlHandle = blogPost.UrlHandle,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Urlhandle = x.Urlhandle
                }).ToList()

            };
            return Ok(respone);
        }
        //Get : {apibaeurl}/api/blogposts
        [HttpGet]
        public async Task<IActionResult> GetAllBlogPost()
        {
            var blogposts = await blogPostRepository.GetAllBlogPosts();

            //convert Domain to DTO
            var respone = new List<BlogPostDto>();
            foreach (var blogPost in blogposts)
            {
                respone.Add(new BlogPostDto
                {
                    ID = blogPost.ID,
                    Title = blogPost.Title,
                    ShortDescription = blogPost.ShortDescription,
                    Content = blogPost.Content,
                    FeaturedImageurl = blogPost.FeaturedImageurl,
                    PublishedDate = blogPost.PublishedDate,
                    Author = blogPost.Author,
                    UrlHandle = blogPost.UrlHandle,
                    IsVisible = blogPost.IsVisible,
                    Categories = blogPost.Categories.Select(x => new CategoryDto
                    {
                        Id = x.Id,
                        Name = x.Name,
                        Urlhandle = x.Urlhandle
                    }).ToList()
                });
            }
            return Ok(respone);

        }
        //Get : {apibaeurl}/api/blogposts/{id}
        [HttpGet]
        [Route("{id:Guid}")]
        public async Task<IActionResult> GetBlogPostById([FromRoute] Guid id)
        {
            //Get blogpost from repository
            var blogPost = await blogPostRepository.GetByIDAsync(id);
            if (blogPost == null)
            {
                return NotFound();
            }

            //convert Domain to DTO
            var response = new BlogPostDto
            {
                ID = blogPost.ID,
                Title = blogPost.Title,
                ShortDescription = blogPost.ShortDescription,
                Content = blogPost.Content,
                FeaturedImageurl = blogPost.FeaturedImageurl,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Author,
                UrlHandle = blogPost.UrlHandle,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Urlhandle = x.Urlhandle
                }).ToList()

            };
            return Ok(response);

        }
        //Get : {apibaeurl}/api/blogposts/{urlhandle}
        [HttpGet]
        [Route("{urlHandle}")]
        public async Task<IActionResult> GetBlogPostByUrl([FromRoute] string urlHandle)
        {
            var blogPost = await blogPostRepository.GetByUrlAsync(urlHandle);
            if (blogPost == null)
            {
                return NotFound();
            }

            //convert Domain to DTO
            var response = new BlogPostDto
            {
                ID = blogPost.ID,
                Title = blogPost.Title,
                ShortDescription = blogPost.ShortDescription,
                Content = blogPost.Content,
                FeaturedImageurl = blogPost.FeaturedImageurl,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Author,
                UrlHandle = blogPost.UrlHandle,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Urlhandle = x.Urlhandle
                }).ToList()

            };
            return Ok(response);
        }
        //HttpPut : {apibaeurl}/api/blogposts/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> UpdateBlogpostById([FromRoute] Guid id, [FromBody] UpdateBlogPostRequestDto request)
        {
            //DTO to Domain
            var blogPost = new BlogPost
            {
                ID = id,
                Title = request.Title,
                ShortDescription = request.ShortDescription,
                Content = request.Content,
                FeaturedImageurl = request.FeaturedImageurl,
                PublishedDate = request.PublishedDate,
                Author = request.Author,
                UrlHandle = request.UrlHandle,
                IsVisible = request.IsVisible,
                Categories = new List<Category>()
            };

            foreach (var categoryGuid in request.Categories)
            {
                var existingCategory = await categoryRepository.GetByIdAsync(categoryGuid);
                if (existingCategory != null)
                {
                    blogPost.Categories.Add(existingCategory);
                }
            }

            //call repository to Update BlogPost Domian Model 
            var updatedBlogPost = await blogPostRepository.UpateAsync(blogPost);
            if (updatedBlogPost == null)
            {
                return NotFound();
            }

            //convert Damain to DTO
            var response = new BlogPostDto
            {
                ID = blogPost.ID,
                Title = blogPost.Title,
                ShortDescription = blogPost.ShortDescription,
                Content = blogPost.Content,
                FeaturedImageurl = blogPost.FeaturedImageurl,
                PublishedDate = blogPost.PublishedDate,
                Author = blogPost.Author,
                UrlHandle = blogPost.UrlHandle,
                IsVisible = blogPost.IsVisible,
                Categories = blogPost.Categories.Select(x => new CategoryDto
                {
                    Id = x.Id,
                    Name = x.Name,
                    Urlhandle = x.Urlhandle
                }).ToList()

            };

            return Ok(response);
        }

        //HttpDelete : {apibaeurl}/api/blogposts/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteBlogpostById([FromRoute] Guid id)
        {
            var deletedBlogPost = await blogPostRepository.DeleteAsync(id);
            if (deletedBlogPost == null)
            {
                return NotFound();
            }
            //convert Damain to DTO
            var response = new BlogPostDto
            {
                ID = deletedBlogPost.ID,
                Title = deletedBlogPost.Title,
                ShortDescription = deletedBlogPost.ShortDescription,
                Content = deletedBlogPost.Content,
                FeaturedImageurl = deletedBlogPost.FeaturedImageurl,
                PublishedDate = deletedBlogPost.PublishedDate,
                Author = deletedBlogPost.Author,
                UrlHandle = deletedBlogPost.UrlHandle,
                IsVisible = deletedBlogPost.IsVisible,
            };

            return Ok(response);

        }
    }
}
