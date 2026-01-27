using CrudApi.Helpers;
using CrudApi.Interfaces.Services;
using CrudApi.Model.Dto;
using Microsoft.AspNetCore.Mvc;

namespace CrudApi.Controller;

[ApiController]
[Route("api/[controller]")]
public class StoreController : ControllerBase
{
    private readonly IStoreService _storeService;
    private readonly ILogger<StoreController> _logger;

    public StoreController(IStoreService storeService, ILogger<StoreController> logger)
    {
        _storeService = storeService;
        _logger = logger;
    }

    // GET: api/Store
    [HttpGet]
    public async Task<ActionResult<BaseResponse<PaginatedResponse<StoreResponseDto>>>> GetAllStores(
        [FromQuery] int page = 1, 
        [FromQuery] int pageSize = 10, 
        [FromQuery] string search = "")
    {
        try
        {
            var stores = await _storeService.GetAllStoresAsync(page, pageSize, search);
            return Ok(BaseResponse<PaginatedResponse<StoreResponseDto>>.SuccessResponse(stores, "Stores retrieved successfully", 200));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving stores");
            return StatusCode(500, BaseResponse<PaginatedResponse<StoreResponseDto>>.ErrorResponse("An error occurred while retrieving stores.", 500, ex.Message));
        }
    }

    // GET: api/Store/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<BaseResponse<StoreResponseDto>>> GetStoreById(Guid id)
    {
        try
        {
            var store = await _storeService.GetStoreByIdAsync(id);
            if (store == null)
            {
                return NotFound(BaseResponse<StoreResponseDto>.ErrorResponse("Store not found."));
            }
            return Ok(BaseResponse<StoreResponseDto>.SuccessResponse(store, "Store retrieved successfully", 200));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving store with ID {Id}", id);
            return StatusCode(500, BaseResponse<StoreResponseDto>.ErrorResponse("An error occurred while retrieving the store.", 500, ex.Message));
        }
    }

    // POST: api/Store
    [HttpPost]
    public async Task<ActionResult<BaseResponse<StoreResponseDto>>> CreateStore([FromBody] CreateStoreDto dto)
    {
        try
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var createdStore = await _storeService.CreateStoreAsync(dto);
            return CreatedAtAction(nameof(GetStoreById), new { id = createdStore.Id }, 
                BaseResponse<StoreResponseDto>.SuccessResponse(createdStore, "Store created successfully", 201));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating store");
            return StatusCode(500, BaseResponse<StoreResponseDto>.ErrorResponse("An error occurred while creating the store.", 500, ex.Message));
        }
    }

    // PATCH: api/Store/{id}
    [HttpPatch("{id}")]
    public async Task<ActionResult<BaseResponse<StoreResponseDto>>> UpdateStore(Guid id, [FromBody] CreateStoreDto dto)
    {
        try
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            
            var updatedStore = await _storeService.UpdateStoreAsync(id, dto);
            if (updatedStore == null)
            {
                return NotFound(BaseResponse<StoreResponseDto>.ErrorResponse("Store not found."));
            }
            
            return Ok(BaseResponse<StoreResponseDto>.SuccessResponse(updatedStore, "Store updated successfully", 200));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating store");
            return StatusCode(500, BaseResponse<StoreResponseDto>.ErrorResponse("An error occurred while updating the store.", 500, ex.Message));
        }
    }

    // DELETE: api/Store/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult<BaseResponse<bool>>> DeleteStore(Guid id)
    {
        try
        {
            var deleted = await _storeService.DeleteStoreAsync(id);
            if (!deleted)
            {
                return NotFound(BaseResponse<bool>.ErrorResponse("Store not found."));
            }
            return Ok(BaseResponse<bool>.SuccessResponse(true, "Store deleted successfully", 200));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting store");
            return StatusCode(500, BaseResponse<bool>.ErrorResponse("An error occurred while deleting the store.", 500, ex.Message));
        }
    }
}