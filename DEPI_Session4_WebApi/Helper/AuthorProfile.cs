using AutoMapper;
using DEPI_Session4_WebApi.Dtos.Author;
using DEPI_Session4_WebApi.Domain;

namespace DEPI_Session4_WebApi.Helper
{
    public class AuthorProfile : Profile
    {
        public AuthorProfile()
        {
            CreateMap<Author, AuthorResponse>()
                .ForMember(dest => dest.BooksCount, opt => opt.MapFrom(src => src.Books.Count))
                .ForMember(dest => dest.BookTitles, opt => opt.MapFrom(src => src.Books.Select(b => b.Title)));

            CreateMap<CreateAuthorRequest, Author>();
            CreateMap<UpdateAuthorRequest, Author>();
        }
    }
}
