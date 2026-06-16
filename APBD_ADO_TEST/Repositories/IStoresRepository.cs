using APBD_ADO_TEST.DTOs;

namespace APBD_ADO_TEST.Repositories;

public interface IStoresRepository
{
    Task<List<GetStoresResponseDto>> GetAllAsync(string? name);
    Task AddStoreAsync(AddStoreRequestDto dto);
}