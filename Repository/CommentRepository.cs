using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.Interfaces;
using MyApp.Models;

namespace MyApi.Repository
{
    public class CommentRepository  : ICommentRepository
    {

        private readonly ApplicationContextDB applicationContextDB;
        public CommentRepository(ApplicationContextDB applicationContextDB)
        {
            this.applicationContextDB = applicationContextDB;
        }
            public Task<List<Comment>> GetAllCommentsAsync()
            {
                
               return applicationContextDB.Comments.ToListAsync();
            }

        public Task<Comment?> GetByIdAsync(int id)
        {
            return applicationContextDB.Comments.FirstOrDefaultAsync(c => c.Id == id);
        }



        public async Task CreateAsync(Comment comment)
        {
            applicationContextDB.Comments.Add(comment);
            await applicationContextDB.SaveChangesAsync();
        }



        public async Task UpdateAsync(Comment comment)
        {
            applicationContextDB.Comments.Update(comment);
            await applicationContextDB.SaveChangesAsync();
        }


        public async Task DeleteAsync(Comment comment   )
        {
            
            applicationContextDB.Comments.Remove(comment);
            await applicationContextDB.SaveChangesAsync();
        }



        public Task<List<Comment>> GetCommentsByStockIdAsync(int stockId)
        {
            return applicationContextDB.Comments.Where(c => c.StockId == stockId).ToListAsync();
        }
        
    }
}