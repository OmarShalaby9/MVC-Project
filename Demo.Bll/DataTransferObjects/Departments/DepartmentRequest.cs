using System;
using System.ComponentModel.DataAnnotations;

namespace Demo.Bll.DataTransferObjects;

public class DepartmentRequest
{
    [Required(ErrorMessage ="Name Is Required!!!")]
    [StringLength(maximumLength:50,MinimumLength =5)]
    public string Name {get; set;} = null!;
    public string Code {get; set;} = null!;
    public string? Description {get; set;}
    public DateTime CreatedOn {get; set;}

}
