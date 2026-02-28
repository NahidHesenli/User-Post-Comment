using Api.Data;
using Api.Dtos.CategoryDtos;
using Api.Mappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly AppDBContext _context;
        public CategoryController(AppDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _context.Categories.Include(x=>x.Posts).Select(x => x.toCategoryResponse()).ToListAsync();
            return Ok(categories);
        }
        [HttpGet("{id;guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var category = await _context.Categories.Include(x=>x.Posts).FirstOrDefaultAsync(x=>x.Id==id);
            if (category == null)
            {
                return NotFound("Category Not Found");
            }
            else
            {
                return Ok(category.toCategoryResponse());
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateCategory(CategoryRequest request)
        {
            var adding = request.toCategoryRequest();
            var categorycheck=await _context.Categories.FindAsync(request.Name);
            if (categorycheck == null)
            {
                return NotFound("Category Not Found");
            }
            else
            {
                await _context.Categories.AddAsync(adding);
                await _context.SaveChangesAsync();
                return Ok(adding.toCategoryResponse());
            }
        }
    }
}
