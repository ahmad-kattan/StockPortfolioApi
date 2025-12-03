using Api.Data;
using Api.Interfaces;
using Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Api.Repositry
{
    public class CommentRepositry : ICommentRepositry
    {
        protected readonly ApplicationDBContext _context;

        public CommentRepositry(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<bool> CommentExists(int id)
        {
            return await _context.Comments.AnyAsync(x=>x.Id == id);
        }

        public async Task<bool> CreateComment(Comment comment)
        {
            await _context.Comments.AddAsync(comment);
            return await Save();
        }

        public async Task<bool> DeleteComment(Comment comment)
        {
            _context.Comments.Remove(comment);
            return await Save();
        }

        public async Task<ICollection<Comment>> GeTAllAsync()
        {
           return await _context.Comments.Include(x=>x.AppUser).ToListAsync();
        }

        public async Task<Comment> GetByIdAsync(int id)
        {
            return await _context.Comments.Include(x=>x.AppUser).
                FirstOrDefaultAsync(x=>x.Id==id);
        }

        public async Task<bool> Save()
        {
            var Saved= await _context.SaveChangesAsync();
            return  Saved > 0 ? true : false;
        }

        public async Task<bool> UpdateComment(Comment comment)
        {
            _context.Comments.Update(comment);
            return await Save();
        }
    }
}
