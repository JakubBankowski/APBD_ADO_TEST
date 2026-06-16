namespace APBD_ADO_TEST.DTOs;

public class GetStoresResponseDto
{
    public string code { get; set; }
    public string name { get; set; }
    public List<GetBookResponseDto> books { get; set; } = new();
}