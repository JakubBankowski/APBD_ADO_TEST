using System.ComponentModel.DataAnnotations;

namespace APBD_ADO_TEST.DTOs;

public class AddStoreBookRequestDto
{
    [Required]
    public int id { get; set; }
    
    [Required]
    public int stock{get; set;}
    
    [Required]
    public decimal sellingPrice {get; set;}
}