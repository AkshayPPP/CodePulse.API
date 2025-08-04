using CodePulse.API.Data;
using CodePulse.API.Models.Domain;
using CodePulse.API.Models.DTO;
using CodePulse.API.Repositories.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CodePulse.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly ICategoryRepository categoryRepository;
        public CategoriesController(ICategoryRepository categoryRepository)
        {
            this.categoryRepository = categoryRepository;
        }

        [HttpPost]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryRequestDto request)
        {
            //Map DTO to Domain Model
            var category = new Category()
            {
                Name = request.Name,
                Urlhandle = request.Urlhandle
            };

           await categoryRepository.CreteAsync(category);//by doing repository pattern controller will never come to know how it is dealing with data save i.e EF Core or ADO.Net or sql or mongo

            //Map Domain to DTO Model
            var response = new CategoryDto()
            {
                Id = category.Id,
                Name = category.Name,
                Urlhandle = category.Urlhandle

            };

            return Ok(response);
        }

        //Get : https://localhost:7085/api/categories?query=html&sortBy=name&sortdirection=desc  
        [HttpGet]
        public async Task<IActionResult> GetAllCategories([FromQuery] string? query, [FromQuery] string? sortBy, [FromQuery] string? sortDirection,
            [FromQuery] int? pageNumber, [FromQuery] int? pageSize)
        {
            var categories = await categoryRepository.GetAllAsync(query, sortBy, sortDirection, pageNumber, pageSize);

            //Map Domain to DTO Model
            var response = new List<CategoryDto>();
            foreach (var categoryDomain in categories)
            {
                response.Add(new CategoryDto
                {
                    Id = categoryDomain.Id,
                    Name = categoryDomain.Name,
                    Urlhandle = categoryDomain.Urlhandle
                });
            }
            return Ok(response);
        }

        //Get : https://localhost:7085/api/categories/{id}
        [HttpGet]
        [Route("{id:guid}")]
        public async Task<IActionResult> GetCategoryById([FromRoute] Guid id)
        {
            var existingCategory = await categoryRepository.GetByIdAsync(id);

            if (existingCategory == null) { 
                return NotFound();
            }

            var response = new CategoryDto()
            {
                Id = existingCategory.Id,
                Name = existingCategory.Name,
                Urlhandle = existingCategory.Urlhandle
            };

            return Ok(response);
        }

        //Put :  https://localhost:7085/api/categories/{id}
        [HttpPut]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> UpdateCategoryById([FromRoute] Guid id, UpdateCategoryRequestDto request)
        {
            //convert DTO to Domain
            var category = new Category()
            {
                Id = id,
                Name = request.Name,
                Urlhandle = request.UrlHandle
            };

            category = await categoryRepository.UpdateAsync(category);

            if (category == null)
            {
                return NotFound();
            }
            //convert Domain to DTO 
            var response = new CategoryDto()
            {
                Id = category.Id,
                Name = category.Name,
                Urlhandle = category.Urlhandle
            };
            return Ok(response);
        }
        //Delete :  https://localhost:7085/api/categories/{id}
        [HttpDelete]
        [Route("{id:guid}")]
        [Authorize(Roles = "Writer")]
        public async Task<IActionResult> DeleteCategoryById([FromRoute] Guid id)
        {
            var category = await categoryRepository.DeleteAsync(id);
            if (category == null)
            {
                return NotFound();
            }
            //convet Domain to DTO
            var response = new CategoryDto
            {
                Id = category.Id,
                Name = category.Name,
                Urlhandle = category.Urlhandle
            };

            return Ok(response);
        }

        //Get : https://localhost:7085/api/categories/count
        [HttpGet]
        [Route("count")]
        public async Task<IActionResult> GetCategoriesCount()
        {
            var count = await categoryRepository.GetCount();
            return Ok(count);
        }
    }
}   
