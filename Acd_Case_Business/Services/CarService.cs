using Acd_Case_Business.Dtos.CarDtos;
using Acd_Case_Business.Interfaces;
using Acd_Case_Data.Repositories.Interfaces;
using Adc_Case_Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Acd_Case_Business.Services
{
    public class CarService : ICarServices
    {
        private readonly ICarRepositories _carRepository;
        private const decimal TotalTime = 7 * 24; // 168 saat

        public CarService(ICarRepositories carRepository)
        {
            _carRepository = carRepository;
        }

        public async Task<List<ReadCarDto>> GetAllAsync()
        {
            var cars = await _carRepository.GetAllAsync();

            return cars.Select(c => new ReadCarDto
            {
                LicensePlate = c.LicensePlate,
                ActiveWorkingTime = c.ActiveWorkingTime,
                MaintananceTime = c.MaintananceTime,
                IdleTime = c.IdleTime,
                Id = c.Id,
                CarName = c.CarName
            }).ToList();
        }

        public async Task<ReadCarDto> GetByIdAsync(int id)
        {
            var car = await _carRepository.GetByIdAsync(id);
            if (car == null) return null;

            return new ReadCarDto
            {
                LicensePlate = car.LicensePlate,
                ActiveWorkingTime = car.ActiveWorkingTime,
                MaintananceTime = car.MaintananceTime,
                IdleTime = car.IdleTime
            };
        }

        public async Task AddBasicAsync(AddBasicCarDto addBasicCarDto)
        {
            var car = new Car
            {
                LicensePlate = addBasicCarDto.LicensePlate,
                CarName = addBasicCarDto.CarName
            };

            await _carRepository.AddCarBasicAsync(car);
        }

        public async Task AddDetailsAsync(AddDetailCarDto addDetailCarDto)
        {
            var idleTime = TotalTime - (addDetailCarDto.ActiveWorkingTime + addDetailCarDto.MaintananceTime);

            if (idleTime < 0)
                throw new InvalidOperationException("Aktif çalışma süresi ve bakım süresi toplamı 168 saati geçemez.");

            var car = new Car
            {
                Id = addDetailCarDto.Id,
                ActiveWorkingTime = addDetailCarDto.ActiveWorkingTime,
                MaintananceTime = addDetailCarDto.MaintananceTime,
                IdleTime = idleTime
            };

            await _carRepository.AddCarDetailsAsync(car);
        }

        public async Task UpdateAsync(UpdateCarDto updateCarDto)
        {
            var idleTime = TotalTime - (updateCarDto.ActiveWorkingTime + updateCarDto.MaintananceTime);

            if (idleTime < 0)
                throw new InvalidOperationException("Aktif çalışma süresi ve bakım süresi toplamı 168 saati geçemez.");

            var car = new Car
            {
                Id = updateCarDto.Id,
                LicensePlate = updateCarDto.LicensePlate,
                ActiveWorkingTime = updateCarDto.ActiveWorkingTime,
                MaintananceTime = updateCarDto.MaintananceTime,
                IdleTime = idleTime,
                CarName = updateCarDto.CarName 
            };

            await _carRepository.UpdateAsync(car);
        }

        public async Task DeleteAsync(int id)
        {
            await _carRepository.DeleteAsync(id);
        }

        public async Task<List<CarActivePercentDto>> GetActiveTimePercentAsync()
        {
            var cars = await _carRepository.GetActiveTimePercentRawAsync();

            return cars.Select(c =>
            {
                var totalTime = c.ActiveWorkingTime + c.MaintananceTime + c.IdleTime;
                return new CarActivePercentDto
                {
                    LicensePlate = c.LicensePlate,
                    CarName = c.CarName,
                    ActivePercent = TotalTime == 0 ? 0 : Math.Round((c.ActiveWorkingTime / TotalTime) * 100, 2)
                };
            }).ToList();
        }


        public async Task<List<CarIdlePercentDto>> GetIdleTimePercentAsync()
        {
            var cars = await _carRepository.GetIdleTimePercentRawAsync();

            return cars.Select(c =>
            {
                var totalTime = c.ActiveWorkingTime + c.MaintananceTime + c.IdleTime;
                return new CarIdlePercentDto
                {
                    LicensePlate = c.LicensePlate,
                    CarName = c.CarName,
                    IdlePercent = TotalTime == 0 ? 0 : Math.Round((c.IdleTime / TotalTime) * 100, 2)

                };
            }).ToList();
        }

    }
}
