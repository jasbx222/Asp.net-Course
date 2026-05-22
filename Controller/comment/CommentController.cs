using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using MyApi.Interfaces;

namespace MyApi.Controller.comment
{
    [Authorize]
    [ApiController]
    [Route("api/comments")]
    public class CommentController:ControllerBase
    {

     private readonly ICommentRepository _commentRepository;

    public CommentController(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }


        


        [HttpGet]
        // [Authorize(Roles = "Admin,User")]

        public async Task<IActionResult> Get()
        {


            var commentResult = await _commentRepository.GetAllCommentsAsync();
            return new OkObjectResult(commentResult);


        }


        [HttpGet("{id}")]
        public async Task<IActionResult> Get([FromRoute] int id)
        {
            var commentResult = await _commentRepository.GetByIdAsync(id);
            if (commentResult == null)
            {
                return new NotFoundResult();
            }
            return new OkObjectResult(commentResult);
        }


        [HttpPost]


        public async Task<IActionResult> Post([FromBody] MyApp.Models.Comment comment)
        {
            await _commentRepository.CreateAsync(comment);
            return new OkObjectResult("Comment created successfully");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Put([FromRoute] int id, [FromBody] MyApp.Models.Comment comment)
        {
            var commentResult = await _commentRepository.GetByIdAsync(id);
            if (commentResult == null)
            {
                return new NotFoundResult();
            }
            comment.Id = id;
            await _commentRepository.UpdateAsync(comment);
            return new OkObjectResult("Comment updated successfully");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var commentResult = await _commentRepository.GetByIdAsync(id);
            if (commentResult == null)
            {
                return new NotFoundResult();
            }
            await _commentRepository.DeleteAsync(commentResult);
            return new OkObjectResult("Comment deleted successfully");
        }




        [HttpGet("comments/{stockId}/stock")]
        public async Task<IActionResult> GetCommentsByStockId([FromRoute] int stockId)
        {
            var comments = await _commentRepository.GetCommentsByStockIdAsync(stockId);
            return new OkObjectResult(comments);
        }

    }

}