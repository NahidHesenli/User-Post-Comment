using Api.Data;
using Api.Dtos.UserDtos;
using Api.Mappers;
using Api.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly AppDBContext _context;
        public UserController(AppDBContext context)
        {
            _context= context;
        }
        [HttpGet]
        public async Task<IActionResult> GetAllUsers()
        {
            var users =await _context.Users.Include(x => x.Posts).Include(x=>x.UserComments).Select(x => x.toUserResponse()).ToListAsync();
            return Ok(users);
        }
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var user = await _context.Users.Include(x => x.Posts).Include(x=>x.UserComments).FirstOrDefaultAsync(x => x.Id == id);
            if(user == null)
            {
                return NotFound("User Not Found");
            }
            else
            {
                return Ok(user.toUserResponse());
            }
        }
        [HttpPost]
        public async Task<IActionResult> CreateUser(UserRequest created)
        {
            var addinguser = created.toUserRequest();
            var emailcheck = await _context.Users.FirstOrDefaultAsync(x=>x.Email==created.Email);
            if (emailcheck != null)
            {
                return BadRequest("This email already exist");
            }
            else
            {
                await _context.Users.AddAsync(addinguser);
                await _context.SaveChangesAsync();
                return CreatedAtAction(nameof(GetById), new { id = addinguser.Id }, addinguser.toUserResponse());
            }
        }
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateUser([FromBody]UserUpdate user, [FromRoute] Guid id)
        {
            var updated = await _context.Users.FindAsync(id);
            var emailcheck = await _context.Users.FirstOrDefaultAsync(x => x.Email == user.Email);
            if(updated == null)
            {
                return NotFound("user not found");
            }
            else if (emailcheck != null && emailcheck.Id!=id)
            {
                return BadRequest("Email already exist");
            }
            else
            {
                updated.Name = user.Name;
                updated.Email = user.Email;
                updated.Password = user.Password;
                await _context.SaveChangesAsync();
                return Ok(updated.toUserResponse());
            }

        }
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteUser(Guid id)
        {
            var deleted = await _context.Users.FindAsync(id);
            if(deleted == null)
            {
                return NotFound("User doesn't exist");
            }
            else
            {
                _context.Users.Remove(deleted);
                await _context.SaveChangesAsync();
                return NoContent();
            }
        }
    }
}
