

using System.ComponentModel.DataAnnotations;

namespace CrudApi.Model.Dto;

public class CreateStoreDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 charaters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "OrganizationId is required")]
    public Guid OrganizationId { get; set; }
}


public class StoreResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public Guid OrganizationId { get; set; }
    public OrganizationResponseDto Organization { get; set; } = new();
}