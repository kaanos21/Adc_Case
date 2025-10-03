using System.Collections.Generic;
using System.Threading.Tasks;
using Acd_Case_Business.Dtos.CarDtos;

namespace Acd_Case_Business.Interfaces
{
    public interface ICarServices
    {
        Task<List<ReadCarDto>> GetAllAsync();
        Task<ReadCarDto> GetByIdAsync(int id);

        Task AddBasicAsync(AddBasicCarDto addBasicCarDto);
        Task AddDetailsAsync(AddDetailCarDto addDetailCarDto);

        Task UpdateAsync(UpdateCarDto updateCarDto);
        Task DeleteAsync(int id);
        Task<List<CarActivePercentDto>> GetActiveTimePercentAsync();
        Task<List<CarIdlePercentDto>> GetIdleTimePercentAsync();

    }
}
