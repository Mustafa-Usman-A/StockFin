using backendapi.Data;
using backendapi.Dtos.Stock;
using backendapi.Helpers;
using backendapi.Models;

namespace backendapi.Repository.Interface;
public interface IStockRepository
{
    Task<List<Stock>> GetAllAsync(QueryObject query);
    Task<Stock?> FindByIdAsync(int id);
    Task<Stock> CreateAsync(Stock stockModel);
    Task<Stock?> UpdateAsync(int id, UpdateStockRequestDto stockDto);
    Task<Stock?> DeleteAsync(int id);
    Task<bool> ExistingStock(int id);
}