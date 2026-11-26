using AutoMapper;
using DEPI_Session4_WebApi.Dtos.Borrower;
using DEPI_Session4_WebApi.Domain;

namespace DEPI_Session4_WebApi.Helper
{
    public class BorrowerProfile : Profile
    {
        public BorrowerProfile()
        {
            CreateMap<Borrower, BorrowerResponse>()
                .ForMember(dest => dest.ActiveLoansCount,
                    opt => opt.MapFrom(src => src.Loans.Count(l => l.ReturnDate == null)));

            CreateMap<CreateBorrowerRequest, Borrower>()
                .ForMember(dest => dest.MembershipDate,
                    opt => opt.MapFrom(src => src.MembershipDate ?? DateTime.Today));

            CreateMap<UpdateBorrowerRequest, Borrower>();
        }
    }
}
