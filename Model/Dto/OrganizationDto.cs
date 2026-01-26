

using System.ComponentModel.DataAnnotations;
using CrudApi.Model.Enum;

namespace CrudApi.Model.Dto;

public class CreateOrganizationDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 charaters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Type is required")]
    [EnumDataType(typeof(OrganizationType), ErrorMessage = "Invalid organization type")]
    public OrganizationType Type { get; set; }
}


public class UpdateOrganizationDto
{
    [Required(ErrorMessage = "Name is required")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 100 charaters")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Type is required")]
    [EnumDataType(typeof(OrganizationType), ErrorMessage = "Invalid organization type")]
    public OrganizationType Type { get; set; }

    public bool IsActive { get; set; } = true;
}


public class OrganizationResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public OrganizationType Type { get; set; }
    public bool IsActive { get; set; } = true;
}