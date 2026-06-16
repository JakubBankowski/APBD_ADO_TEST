using System.ComponentModel.DataAnnotations;

namespace APBD_ADO_TEST.DTOs;

public class AddStoreRequestDto
{
    [Required]
    [MaxLength(10)]
    public string code { get; set; }
    
    [Required]
    [MaxLength(100)]
    public string name { get; set; }

    public List<AddStoreBookRequestDto>? books { get; set; } = new();
}