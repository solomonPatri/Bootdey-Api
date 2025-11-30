using AutoMapper;
using FluentMigrator.Builder.Create.Index;
using bootdey_api.Categories.Model;
using bootdey_api.Categories.Dtos;


namespace bootdey_api.Categories.Mappers
{
    public class CategoryMappingProfile:Profile
    {


        public CategoryMappingProfile()
        {

            CreateMap<CategoryRequest, Category>();
            CreateMap<Category, CategoryResponse>();
            CreateMap<List<Category>, GetAllCategoriesDtos>();

            CreateMap<Category, CategoryResponse>()
                .ForMember(dest => dest.Notes, opt => opt.MapFrom(src => src.Notes));





        }









    }
}
