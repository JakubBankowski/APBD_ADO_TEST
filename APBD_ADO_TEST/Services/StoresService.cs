using APBD_ADO_TEST.DTOs;
using APBD_ADO_TEST.Repositories;

namespace APBD_ADO_TEST.Services;

public class StoresService : IStoresService
{
    private readonly IStoresRepository _repository;

    public StoresService(IStoresRepository repository)
    {
        _repository = repository;
    }
    
    public async Task<List<GetStoresResponseDto>> GetAllAsync(string? name)
    {
        return await _repository.GetAllAsync(name);
    }

    public async Task AddStoreAsync(AddStoreRequestDto dto)
    {
        await _repository.AddStoreAsync(dto);
    }
}