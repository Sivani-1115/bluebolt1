using AutoMapper;
using SDGESGPlatform.API.DTOs;
using SDGESGPlatform.API.Models;

namespace SDGESGPlatform.API.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User
            CreateMap<User, UserDto>().ReverseMap();

            // Project
            CreateMap<ProjectDto, Project>();
            CreateMap<Project, ProjectDetailsDto>();

            // ESG Score
            CreateMap<ESGScore, ESGScoreDto>().ReverseMap();

            // Investment
            CreateMap<Investment, InvestmentDto>().ReverseMap();
            CreateMap<CreateInvestmentDto, Investment>();

            // Refund
            CreateMap<RefundRequest, RefundRequestDto>().ReverseMap();

            // Review
            CreateMap<Review, ReviewDto>().ReverseMap();

            // Dashboard
            CreateMap<Project, ProjectDetailsDto>();
        }
    }
}
