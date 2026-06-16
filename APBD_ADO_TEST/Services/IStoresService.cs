using APBD_ADO_TEST.DTOs;

namespace APBD_ADO_TEST.Services;

public interface IStoresService
{
    Task<List<GetStoresResponseDto>> GetAllAsync(string? name);
    Task AddStoreAsync(AddStoreRequestDto dto);
}