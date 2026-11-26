using DEPI_Session4_WebApi.Dtos.Loan;
using DEPI_Session4_WebApi.Results;

namespace DEPI_Session4_WebApi.Services
{
    public interface ILoanService
    {
        Task<GenericResult<PaginatedList<LoanResponse>>> GetAllAsync(int pageNumber, int pageSize, int? bookId, int? borrowerId, bool? isReturned);
        Task<GenericResult<LoanResponse>> GetByIdAsync(int id);
        Task<GenericResult<LoanResponse>> CreateAsync(CreateLoanRequest request);
        Task<GenericResult<LoanResponse>> UpdateAsync(UpdateLoanRequest request);
        Task<GenericResult<LoanResponse>> ReturnBookAsync(int id);
        Task<Result> DeleteAsync(int id);
    }
}
