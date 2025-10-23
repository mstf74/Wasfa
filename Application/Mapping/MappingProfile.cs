using Application.Dtos.Comment;
using Application.Dtos.Ingredient;
using Application.Dtos.Recipe;
using Application.Dtos.Subscription;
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
            CreateMap<RecipeIngredientDto, RecipeIngerdient>()
                .ReverseMap()
                .ForMember(des => des.Name, opt => opt.MapFrom(src => src.Ingredient.Name));
            CreateMap(typeof(PaginatedList<>), typeof(PaginatedList<>));
            CreateMap<RatingDto, Rating>()
                .ForMember(des => des.CreatedAt, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ReverseMap();
            CreateMap<CommentRequestDto, Comment>();
            CreateMap<Comment,CommentResponseDto>()
                .ForMember(des => des.UserName, opt => opt.MapFrom(src => src.User.UserName));
            CreateMap<SubscriptionRequestDto, Subscrption>();
        }
    }
}
