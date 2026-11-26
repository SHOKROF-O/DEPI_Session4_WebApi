using DEPI_Session4_WebApi.Dtos.Borrower;
using DEPI_Session4_WebApi.Results;

namespace DEPI_Session4_WebApi.Services
{
    public interface IBorrowerService
    {
        Task<GenericResult<PaginatedList<BorrowerResponse>>> GetAllAsync(int pageNumber, int pageSize, string? search, DateTime? memberSince);
        Task<GenericResult<BorrowerResponse>> GetByIdAsync(int id);
        Task<GenericResult<BorrowerResponse>> CreateAsync(CreateBorrowerRequest request);
        Task<GenericResult<BorrowerResponse>> UpdateAsync(UpdateBorrowerRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
