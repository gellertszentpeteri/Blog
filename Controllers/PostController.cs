using BlogAPI.Models;
using BlogAPI.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.X509Certificates;

namespace BlogAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly BlogContext _context;
        public PostController(BlogContext context)
        {
            _context=context;
        }
        [HttpPost]
        public async Task<ActionResult> AddNewPost(AddPostDto addPostDto)
        {
            var post = new Post
            {
                Title = addPostDto.Title,
                Post1 = addPostDto.Post1,
                Blogger =addPostDto.Bloggerid,
                RegTime = DateTime.Now,

            };

            await _context.Posts.AddAsync(post);
            await _context.SaveChangesAsync();
            
            return StatusCode(201, post);
        }
        [HttpGet]
        public async Task<ActionResult> GetAllPost()
        {
            return Ok(await _context.Posts.ToListAsync());
        }

        [HttpDelete]
        public async Task<ActionResult> DeletePost(int id)
        {
            var post = await _context.Posts.FirstOrDefaultAsync(x => x.Id == id);

            if (post != null)
            {
                _context.Posts.Remove(post);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Sikeres törlés!!", result = post });
            }
            return NotFound(new { message = "Sikertelen törlés!", result = post });
        }
        [HttpPut]
        public async Task<ActionResult> UpdatePost(int id, UpdatePostDto updatePostDto)
        {
            var post = await _context.Posts.FirstOrDefaultAsync(x => x.Id == id);

            if (post != null)
            {
                post.Title = updatePostDto.Title;
                post.Post1 = updatePostDto.Post1;
                post.ModTime = DateTime.Now;

                _context.Posts.Update(post);
                await _context.SaveChangesAsync();
                return Ok(new { message = "Sikeres módosítás!", result =  post});
            }
            return NotFound(new {message = "Sikertelen módosítás!", result = post});
        }


    }
}
