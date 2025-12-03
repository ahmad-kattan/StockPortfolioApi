using Api.DTOs.Comment;
using Api.DTOs.Stock;
using Api.Models;
using AutoMapper;

namespace Api.Mapper
{
    public class Mappers : Profile
    {
        public Mappers()
        {
            CreateMap<Stock, StockDto>();
            CreateMap<StockDto, Stock>();
            CreateMap<CreateStockDto, Stock>();
            CreateMap<Comment, CommentDto>();
            CreateMap<CommentDto, Comment>();
            CreateMap<CreateCommentDto, Comment>();
            CreateMap<Comment,CreateCommentDto>();




        }
    }
}
