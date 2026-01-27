using CrudApi.Helpers;
using CrudApi.Model.Dto;

namespace CrudApi.Interfaces.Services;

public interface IStoreService
{
    Task<PaginatedResponse<StoreResponseDto>> GetAllStoresAsync(int page = 1, int pageSize = 10, string search = "");
    Task<StoreResponseDto?> GetStoreByIdAsync(Guid id);
    Task<StoreResponseDto> CreateStoreAsync(CreateStoreDto dto);
    Task<StoreResponseDto?> UpdateStoreAsync(Guid id, CreateStoreDto dto);
    Task<bool> DeleteStoreAsync(Guid id);
}