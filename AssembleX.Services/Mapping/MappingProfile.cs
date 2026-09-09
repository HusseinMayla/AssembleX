using AutoMapper;
using AssembleX.Core.DTOs;
using AssembleX.Core.Entities;

namespace AssembleX.Services.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Category mappings
            CreateMap<Category, CategoryDto>()
                .ForMember(dest => dest.ComponentCount, opt => opt.MapFrom(src => src.Components.Count));
            CreateMap<CategoryCreateDto, Category>();
            CreateMap<CategoryUpdateDto, Category>();

            // Manufacturer mappings
            CreateMap<Manufacturer, ManufacturerDto>()
                .ForMember(dest => dest.ComponentCount, opt => opt.MapFrom(src => src.Components.Count));
            CreateMap<ManufacturerCreateDto, Manufacturer>();
            CreateMap<ManufacturerUpdateDto, Manufacturer>();

            // RetailerListing mappings
            CreateMap<RetailerListing, RetailerListingDto>()
                .ForMember(dest => dest.ComponentName, opt => opt.MapFrom(src => src.Component != null ? src.Component.ModelName : string.Empty));
            CreateMap<RetailerListingCreateDto, RetailerListing>();
            CreateMap<RetailerListingUpdateDto, RetailerListing>();

            // Component mappings
            CreateMap<Component, ComponentSummaryDto>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category != null ? src.Category.Name : string.Empty))
                .ForMember(dest => dest.CategorySlug, opt => opt.MapFrom(src => src.Category != null ? src.Category.Slug : string.Empty))
                .ForMember(dest => dest.ManufacturerName, opt => opt.MapFrom(src => src.Manufacturer != null ? src.Manufacturer.Name : string.Empty))
                .ForMember(dest => dest.BestRetailerPrice, opt => opt.MapFrom(src => src.RetailerListings.Any(r => r.IsInStock) ? (decimal?)src.RetailerListings.Where(r => r.IsInStock).Min(r => r.CurrentPrice) : src.BasePrice))
                .ForMember(dest => dest.AverageRating, opt => opt.MapFrom(src => src.Reviews.Any() ? Math.Round(src.Reviews.Average(r => r.Rating), 1) : 0))
                .ForMember(dest => dest.ReviewCount, opt => opt.MapFrom(src => src.Reviews.Count));

            CreateMap<Component, ComponentDto>()
                .IncludeBase<Component, ComponentSummaryDto>();

            CreateMap<Component, ComponentDetailsDto>()
                .IncludeBase<Component, ComponentDto>()
                .ForMember(dest => dest.RetailerListings, opt => opt.MapFrom(src => src.RetailerListings))
                .ForMember(dest => dest.Reviews, opt => opt.MapFrom(src => src.Reviews.OrderByDescending(r => r.CreatedAtUtc)));

            CreateMap<ComponentCreateDto, Component>()
                .ForMember(dest => dest.CreatedAtUtc, opt => opt.MapFrom(_ => DateTime.UtcNow));
            CreateMap<ComponentUpdateDto, Component>();

            // Build mappings
            CreateMap<BuildItem, BuildItemDto>()
                .ForMember(dest => dest.ComponentModelName, opt => opt.MapFrom(src => src.Component != null ? src.Component.ModelName : string.Empty))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Component != null && src.Component.Category != null ? src.Component.Category.Name : string.Empty))
                .ForMember(dest => dest.CategorySlug, opt => opt.MapFrom(src => src.Component != null && src.Component.Category != null ? src.Component.Category.Slug : string.Empty))
                .ForMember(dest => dest.CategoryIconClass, opt => opt.MapFrom(src => src.Component != null && src.Component.Category != null ? src.Component.Category.IconClass : "bi-gear"))
                .ForMember(dest => dest.ManufacturerName, opt => opt.MapFrom(src => src.Component != null && src.Component.Manufacturer != null ? src.Component.Manufacturer.Name : string.Empty))
                .ForMember(dest => dest.EstimatedWattage, opt => opt.MapFrom(src => src.Component != null ? src.Component.EstimatedWattage : 0))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.Component != null ? src.Component.ImageUrl : null))
                .ForMember(dest => dest.Socket, opt => opt.MapFrom(src => src.Component != null ? src.Component.Socket : null))
                .ForMember(dest => dest.FormFactor, opt => opt.MapFrom(src => src.Component != null ? src.Component.FormFactor : null));

            CreateMap<PcBuild, PcBuildSummaryDto>()
                .ForMember(dest => dest.ItemCount, opt => opt.MapFrom(src => src.BuildItems.Count));

            CreateMap<PcBuild, PcBuildDto>()
                .IncludeBase<PcBuild, PcBuildSummaryDto>()
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.BuildItems));

            // Review mappings
            CreateMap<ComponentReview, ComponentReviewDto>()
                .ForMember(dest => dest.ComponentName, opt => opt.MapFrom(src => src.Component != null ? src.Component.ModelName : string.Empty))
                .ForMember(dest => dest.ComponentImageUrl, opt => opt.MapFrom(src => src.Component != null ? src.Component.ImageUrl : null))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Component != null && src.Component.Category != null ? src.Component.Category.Name : null))
                .ForMember(dest => dest.CategorySlug, opt => opt.MapFrom(src => src.Component != null && src.Component.Category != null ? src.Component.Category.Slug : null));
            CreateMap<ComponentReviewCreateDto, ComponentReview>()
                .ForMember(dest => dest.CreatedAtUtc, opt => opt.MapFrom(_ => DateTime.UtcNow));
        }
    }
}
