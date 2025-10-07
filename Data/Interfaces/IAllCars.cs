using Magazin_41.Data.Models;

namespace Magazin_41.Data.Interfaces
{
    public interface IAllCars
    {
        /// <summary>
        /// Геннерирует список всех автомобилей
        /// </summary>
        IEnumerable<Car> Cars { get;}
        /// <summary>
        /// выводит авто по его индетификатору
        /// </summary>
         IEnumerable<Car> GetFavCars { get; }

        Car GetOneCar (int carId);

    }
}
