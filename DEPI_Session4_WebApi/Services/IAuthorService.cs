using DEPI_Session4_WebApi.Dtos.Author;
using DEPI_Session4_WebApi.Results;

namespace DEPI_Session4_WebApi.Services
{
    public interface IAuthorService
    {
        Task<GenericResult<PaginatedList<AuthorResponse>>> GetAllAsync(int pageNumber, int pageSize, string? search, DateTime? bornFrom, DateTime? bornTo);
        Task<GenericResult<AuthorResponse>> GetByIdAsync(int id);
        Task<GenericResult<AuthorResponse>> CreateAsync(CreateAuthorRequest request);
        Task<GenericResult<AuthorResponse>> UpdateAsync(UpdateAuthorRequest request);
        Task<Result> DeleteAsync(int id);
    }
}
