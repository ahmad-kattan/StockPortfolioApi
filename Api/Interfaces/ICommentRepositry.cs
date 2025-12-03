using Api.Models;

namespace Api.Interfaces
{
    public interface ICommentRepositry
    {
        public Task<ICollection<Comment>> GeTAllAsync();
        public Task<Comment> GetByIdAsync(int id);
        public Task<bool> CommentExists(int id);
        public Task<bool> CreateComment(Comment comment);
        public Task<bool> Save();
        public Task<bool> UpdateComment(Comment comment);
        public Task<bool> DeleteComment(Comment comment);

    }
}
