using Application.Dtos.Comment;
using Application.Dtos.Ingredient;
using Application.Dtos.Recipe;
using Application.Helpers;
using AutoMapper;
using Domain.Entities;

namespace Application.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Recipe, RecipeResponseDto>()
                .ForMember(
                    des => des.Rating,
                    opt =>
                        opt.MapFrom(src =>
                            src.ratings.DefaultIfEmpty().Average(r => r == null ? 0 : r.Rate)
                        )
                );
            CreateMap<RecipeRequestDto, Recipe>()
                .ForMember(des => des.Created_at, opt => opt.MapFrom(src => DateTime.UtcNow));
            CreateMap<Ingredient, IngredientResponseDto>();
            CreateMap<RecipeIngredientDto, RecipeIngerdient>();
            CreateMap(typeof(PaginatedList<>), typeof(PaginatedList<>));
            CreateMap<RatingRequestDto, Rating>()
                .ForMember(des => des.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow));
            CreateMap<CommentRequestDto, Comment>();
        }
    }
}
