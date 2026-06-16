namespace APBD_ADO_TEST.DTOs;

public class GetBookResponseDto
{
    public int id { get; set; }
    public string title { get; set; }
    public string? synopsis { get; set; }
    public decimal basePrice {get;set;}
    public string genre { get; set; }
    public string author { get; set; }
    public int stock { get; set; }
    public decimal sellingPrice { get; set; }
}