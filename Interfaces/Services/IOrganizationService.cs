
using CrudApi.Helpers;
using CrudApi.Model.Dto;
using CrudApi.Model.Enum;

namespace CrudApi.Interfaces.Services;

public interface IOrganizationService
{
    Task<PaginatedResponse<OrganizationResponseDto>> GetAllOrganizationsAsync(int page = 1, int pageSize = 10, string search = "", OrganizationType? type = null);
    Task<OrganizationResponseDto?> GetOrganizationByIdAsync(Guid id);
    Task<OrganizationResponseDto> CreateOrganizationAsync(CreateOrganizationDto dto);
    Task<OrganizationResponseDto?> UpdateOrganizationAsync(Guid id, UpdateOrganizationDto dto);
    Task<bool> DeleteOrganizationAsync(Guid id);
}



