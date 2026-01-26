using CrudApi.Data;
using CrudApi.Helpers;
using CrudApi.Model.Dto;
using CrudApi.Model.Entity;
using CrudApi.Model.Enum;
using Microsoft.EntityFrameworkCore;


namespace CrudApi.Service;



public class OrganizationService : IOrganizationService
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<OrganizationService> _logger;




    public OrganizationService(ApplicationDbContext context, ILogger<OrganizationService> logger)
    {
        _context = context;
        _logger = logger;
    }



    public async Task<PaginatedResponse<OrganizationResponseDto>> GetAllOrganizationsAsync(
        int page = 1,
        int pageSize = 10,
        string search = "",
        OrganizationType? type = null
    )
    {
        try
        {
            var query = _context.Organizations
            .Where(o => o.DeletedAt == null);

            if (!string.IsNullOrWhiteSpace(search)) query = query.Where(o => o.Name.ToLower().Contains(search.ToLower()));

            if (type.HasValue) query = query.Where(o => o.Type == type.Value);

            var organizations = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
            var total = await query.CountAsync();
            var skip = (page - 1) * pageSize;

            var orgs = await query.Skip(skip).Take(pageSize)
                 .Select(o => new OrganizationResponseDto
                 {
                     Id = o.Id,
                     Name = o.Name,
                     Type = o.Type,
                     IsActive = o.IsActive,
                 }).ToListAsync();

            return PaginatedResponse<OrganizationResponseDto>.Create(orgs, total, skip, pageSize);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organizations");
            throw new Exception("Error retrieving organizations");
        }
    }


    public async Task<OrganizationResponseDto?> GetOrganizationByIdAsync(Guid id)
    {
        var organization = await _context.Organizations
            .Where(o => o.Id == id && o.DeletedAt == null)
            .Select(o => new OrganizationResponseDto
            {
                Id = o.Id,
                Name = o.Name,
                Type = o.Type,
                IsActive = o.IsActive,
            }).FirstOrDefaultAsync();


        return organization;
    }

    public async Task<OrganizationResponseDto> CreateOrganizationAsync(CreateOrganizationDto dto)
    {
        // check for deplication 
        var nameExist = await _context.Organizations
                    .AnyAsync(o => o.Name.ToLower() == dto.Name.ToLower() && o.DeletedAt == null);

        if (nameExist)
        {
            throw new Exception("An organization with the same name already exists.");
        }



        var organization = new Organization
        {
            Name = dto.Name,
            Type = dto.Type,
            IsActive = true
        };

        _context.Organizations.Add(organization);
        await _context.SaveChangesAsync();

        return new OrganizationResponseDto
        {
            Id = organization.Id,
            Name = organization.Name,
            Type = organization.Type,
            IsActive = organization.IsActive,
        };
    }



    public async Task<OrganizationResponseDto?> UpdateOrganizationAsync(Guid id, UpdateOrganizationDto dto)
    {
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == id && o.DeletedAt == null);

        if (organization == null)
        {
            return null;
        }

        // check for deplication 
        var nameExist = await _context.Organizations
                    .AnyAsync(o => o.Id != id && o.Name.ToLower() == dto.Name.ToLower() && o.DeletedAt == null);

        if (nameExist)
        {
            throw new Exception("An organization with the same name already exists.");
        }

        organization.Name = dto.Name;
        organization.Type = dto.Type;
        organization.IsActive = dto.IsActive;
        organization.UpdatedAt = DateTime.UtcNow;


        await _context.SaveChangesAsync();

        return new OrganizationResponseDto
        {
            Id = organization.Id,
            Name = organization.Name,
            Type = organization.Type,
            IsActive = organization.IsActive,
        };

    }



    public async Task<bool> DeleteOrganizationAsync(Guid id)
    {
        var organization = await _context.Organizations
            .FirstOrDefaultAsync(o => o.Id == id && o.DeletedAt == null);

        if (organization == null)
        {
            return false;
        }

        organization.DeletedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }
}
