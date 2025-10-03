using Adc_Case_Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Acd_Case_Data.Repositories.Interfaces
{
    public interface ICarRepositories
    {
        Task<List<Car>> GetAllAsync();
        Task<Car> GetByIdAsync(int id);
        Task AddCarBasicAsync(Car car);
        Task AddCarDetailsAsync(Car car);
        Task UpdateAsync(Car car);
        Task DeleteAsync(int id);
        Task<List<Car>> GetActiveTimePercentRawAsync();
        Task<List<Car>> GetIdleTimePercentRawAsync();
    }
}
