using MyApp.Models;

namespace MyApi.Interfaces
{
    public interface ICommentRepository 

{
    Task<List<Comment>> GetAllCommentsAsync();
    Task<Comment?> GetByIdAsync(int id);
    Task CreateAsync(Comment comment);
    Task UpdateAsync(Comment comment);
    Task DeleteAsync(Comment comment);

        Task<List<Comment>> GetCommentsByStockIdAsync(int stockId);
}
}