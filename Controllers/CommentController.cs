using Api.Data;
using Api.Dtos.CommentDtos;
using Api.Mappers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Runtime.InteropServices;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly AppDBContext _context;
        public CommentController(AppDBContext context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllComments()
        {
            var comments = await _context.Comments.Select(x => x.toCommentResponse()).ToListAsync();
            return Ok(comments);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetbyId(Guid id)
        {
            var comment=await _context.Comments.FindAsync(id);
            if(comment == null)
            {
                return NotFound("Comment Doesn't Exist");
            }
            else
            {
                return Ok(comment.toCommentResponse());
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateComment(CommentRequest created)
        {
            var adding = created.toCommentRequest();
            var postcheck = await _context.Posts.FindAsync(created.PostId);
            var usercheck = await _context.Users.FindAsync(created.UserId);
            if(usercheck == null || postcheck==null)
            {
                return NotFound("User Or Post Not Found");
            }
            await _context.Comments.AddAsync(adding);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetbyId), new { id = adding.Id }, adding.toCommentResponse());
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> CommentUpdate([FromBody]CommentUpdate updated, [FromRoute] Guid id)
        {
            var changed = await _context.Comments.FindAsync(id);
            if(changed == null)
            {
                return NotFound("Comment Doesn't Exist");
            }
            else
            {
                changed.comment=updated.comment;
                await _context.SaveChangesAsync();
                return Ok(changed.toCommentResponse());
            }
        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteComment(Guid id)
        {
            var deleted=await _context.Comments.FindAsync(id);
            if(deleted == null)
            {
                return NotFound("Comment Doesn't Exist");
            }
            else
            {
                _context.Comments.Remove(deleted);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }
    }
}
