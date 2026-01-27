using CrudApi.Helpers;
using CrudApi.Interfaces.Services;
using CrudApi.Model.Dto;
using CrudApi.Model.Enum;
using Microsoft.AspNetCore.Mvc;

namespace CrudApi.Controller;




[ApiController]
[Route("api/[controller]")]
public class OrganizationController : ControllerBase
{
    private readonly IOrganizationService _organizationService;
    private readonly ILogger<OrganizationController> _logger;

    public OrganizationController(
        IOrganizationService organizationService,
        ILogger<OrganizationController> logger)
    {
        _organizationService = organizationService;
        _logger = logger;
    }


    // GET: api/Organization
    [HttpGet]
    public async Task<ActionResult<BaseResponse<PaginatedResponse<OrganizationResponseDto>>>> GetAllOrganizations(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string search = "",
        [FromQuery] OrganizationType? type = null
    )
    {

        try
        {
            var organizations = await _organizationService.GetAllOrganizationsAsync(page, pageSize, search, type);
            return Ok(BaseResponse<PaginatedResponse<OrganizationResponseDto>>.SuccessResponse(organizations, "Organizations retrieved successfully", 200));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organizations");
            return StatusCode(500, BaseResponse<PaginatedResponse<OrganizationResponseDto>>.ErrorResponse("An error occurred while retrieving organizations.", 500, ex.Message));
        }
    }



    // GET: api/Organization/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult <BaseResponse<OrganizationResponseDto>>> GetOrganizationById(Guid id)
    {
        try
        {
            var organization = await _organizationService.GetOrganizationByIdAsync(id);
            if (organization == null)
            {
                return NotFound(BaseResponse<OrganizationResponseDto>.ErrorResponse("Organization not found."));
            }
            return Ok(BaseResponse<OrganizationResponseDto>.SuccessResponse(organization, "Organization retrieved successfully", 200));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving organization with ID {Id}", id);
            return StatusCode(500, BaseResponse<OrganizationResponseDto>.ErrorResponse("An error occurred while retrieving the organization.", 500, ex.Message));
        }
    }

    // POST: api/Organization
    [HttpPost]
    public async Task<ActionResult<BaseResponse<OrganizationResponseDto>>> CreateOrganization([FromBody] CreateOrganizationDto dto)
    {
        try
        {
            var createdOrganization = await _organizationService.CreateOrganizationAsync(dto);
            return CreatedAtAction(nameof(GetOrganizationById), new { id = createdOrganization.Id }, BaseResponse<OrganizationResponseDto>.SuccessResponse(createdOrganization, "Organization created successfully", 201));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating organization");
            return StatusCode(500, BaseResponse<OrganizationResponseDto>.ErrorResponse("An error occurred while creating the organization.", 500, ex.Message));
        }
    }



    // PUT: api/Organization/{id}
    [HttpPatch("{id}")]
    public async Task<ActionResult<BaseResponse<OrganizationResponseDto>>> UpdateOrganizationAsync(Guid id, [FromBody] UpdateOrganizationDto dto)
    {
        try
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var org = await _organizationService.GetOrganizationByIdAsync(id);
            if (org == null) return NotFound(BaseResponse<OrganizationResponseDto>.ErrorResponse("Organization not found."));

            var updatedOrg = await _organizationService.UpdateOrganizationAsync(id, dto);
            return Ok(BaseResponse<OrganizationResponseDto>.SuccessResponse(updatedOrg, "Organization updated successfully", 200));

        }
        catch (InvalidOperationException ex)
        {
            return Conflict(BaseResponse<OrganizationResponseDto>.ErrorResponse("An error occurred while updating the organization.", 409, ex.Message));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating organization");
            return StatusCode(500, BaseResponse<OrganizationResponseDto>.ErrorResponse("An error occured while updating the organization.", 500, ex.Message));

        }
    }
}