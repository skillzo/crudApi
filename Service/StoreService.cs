using CrudApi.Data;
using CrudApi.Helpers;
using CrudApi.Interfaces.Services;
using CrudApi.Model.Dto;
using CrudApi.Service;
using Microsoft.EntityFrameworkCore;

namespace CrudApi.Service;


public class StoreService : IStoreService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<StoreService> _logger;

    public StoreService(ApplicationDbContext context, ILogger<StoreService> logger)
    {
        _context = context;
        _logger = logger;
    }


    public async Task<PaginatedResponse<StoreResponseDto>> GetAllStoresAsync(int page = 1, int pageSize = 10, string search = "")
    {
        try
        {
            var query = _context.Stores.Where(s => s.DeletedAt == null);
            if (!string.IsNullOrWhiteSpace(search)) 
                query = query.Where(s => s.Name.ToLower().Contains(search.ToLower()));
            
            var total = await query.CountAsync();
            var skip = (page - 1) * pageSize;
            var stores = await query.Skip(skip).Take(pageSize)
                .Select(s => new StoreResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    OrganizationId = s.OrganizationId,
                }).ToListAsync();

            return PaginatedResponse<StoreResponseDto>.Create(stores, total, skip, pageSize);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving stores.");
            throw;
        }
    }


    public async Task<StoreResponseDto?> GetStoreByIdAsync(Guid id)
    {
        try
        {
            var store = await _context.Stores
                .Where(s => s.Id == id && s.DeletedAt == null)
                .Select(s => new StoreResponseDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    OrganizationId = s.OrganizationId,
                })
                .FirstOrDefaultAsync();

            return store;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while retrieving store.");
            throw;
        }
    }


    public async Task<StoreResponseDto> CreateStoreAsync(CreateStoreDto dto)
    {
        try
        {
            // Validate OrganizationId exists
            var organizationExists = await _context.Organizations
                .AnyAsync(o => o.Id == dto.OrganizationId && o.DeletedAt == null);
            
            if (!organizationExists)
            {
                throw new Exception("Organization not found.");
            }

            // Check for duplicate name within the same organization
            var nameExists = await _context.Stores
                .AnyAsync(s => s.Name.ToLower() == dto.Name.ToLower() 
                    && s.OrganizationId == dto.OrganizationId 
                    && s.DeletedAt == null);
            
            if (nameExists)
            {
                throw new Exception("A store with the same name already exists in this organization.");
            }

            var store = new Model.Entity.Store
            {
                Name = dto.Name,
                OrganizationId = dto.OrganizationId,
            };

            _context.Stores.Add(store);
            await _context.SaveChangesAsync();

            return new StoreResponseDto
            {
                Id = store.Id,
                Name = store.Name,
                OrganizationId = store.OrganizationId,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while creating store.");
            throw;
        }
    }

    public async Task<StoreResponseDto?> UpdateStoreAsync(Guid id, CreateStoreDto dto)
    {
        try
        {
            var store = await _context.Stores
                .FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);

            if (store == null)
            {
                return null;
            }

            // Validate OrganizationId exists
            var organizationExists = await _context.Organizations
                .AnyAsync(o => o.Id == dto.OrganizationId && o.DeletedAt == null);
            
            if (!organizationExists)
            {
                throw new Exception("Organization not found.");
            }

            // Check for duplicate name within the same organization (excluding current store)
            var nameExists = await _context.Stores
                .AnyAsync(s => s.Id != id 
                    && s.Name.ToLower() == dto.Name.ToLower() 
                    && s.OrganizationId == dto.OrganizationId 
                    && s.DeletedAt == null);
            
            if (nameExists)
            {
                throw new Exception("A store with the same name already exists in this organization.");
            }

            store.Name = dto.Name;
            store.OrganizationId = dto.OrganizationId;
            store.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new StoreResponseDto
            {
                Id = store.Id,
                Name = store.Name,
                OrganizationId = store.OrganizationId,
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while updating store.");
            throw;
        }
    }

    public async Task<bool> DeleteStoreAsync(Guid id)
    {
        try
        {
            var store = await _context.Stores
                .FirstOrDefaultAsync(s => s.Id == id && s.DeletedAt == null);

            if (store == null)
            {
                return false;
            }

            store.DeletedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while deleting store.");
            throw;
        }
    }


}

