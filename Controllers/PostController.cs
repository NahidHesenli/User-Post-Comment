using Api.Data;
using Api.Dtos.PostDtos;
using Api.Mappers;
using Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly AppDBContext _context;
        public PostController(AppDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllPosts()
        {
            var posts = await _context.Posts.Include(x=>x.Comments).Select(x => x.toPostResponse()).ToListAsync();
            return Ok(posts);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var post = await _context.Posts.Include(x=>x.Comments).FirstOrDefaultAsync(x=>x.Id==id);

            if (post == null)
            {
                return NotFound("Post Not Found");
            }
            else
            {
                return Ok(post.toPostResponse());
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreatePost(PostRequest post)
        {
            var addingpost = post.toPostRequest();
            var usercheck = await _context.Users.FindAsync(post.UserId);
            var categorycheck = await _context.Categories.FirstOrDefaultAsync(x=>x.Name.Trim().ToLower()==post.CategoryName.Trim().ToLower());
            if (usercheck == null)
            {
                return NotFound("User Not Found");
            }
            else if (categorycheck == null)
            {
                return NotFound("Category Not Found");
            }
            else
            {
                await _context.Posts.AddAsync(addingpost);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = addingpost.Id }, addingpost.toPostResponse());
            }
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdatePost([FromBody] PostUpdate update, [FromRoute] Guid id)
        {
            var changed = await _context.Posts.FindAsync(id);
            var categorycheck = await _context.Categories.FirstOrDefaultAsync(x => x.Name.Trim().ToLower() == update.CategoryName.Trim().ToLower());
            if (changed == null)
            {
                return NotFound("Post Doesn't Exist");
            }
            else if (categorycheck == null)
            {
                return NotFound("Category not Found");
            }
            else
            {
                changed.PostTitle = update.PostTitle;
                changed.PostText = update.PostText;
                await _context.SaveChangesAsync();
                return Ok(changed.toPostResponse());
            }
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeletePost(Guid id)
        {
            var deleted = await _context.Posts.FindAsync(id);
            if (deleted == null)
            {
                return NotFound("Post Not Found");
            }
            else
            {
                _context.Posts.Remove(deleted);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }
    }
}
