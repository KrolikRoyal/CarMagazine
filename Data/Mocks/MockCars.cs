using Magazin_41.Data.Interfaces;
using Magazin_41.Data.Models;

namespace Magazin_41.Data.Mocks
{
    public class MockCars : IAllCars
    {
        public IEnumerable<Car> Cars => new List<Car>
        {
            new Car
            {
                Img = @"\img\slider\1.jpg",
                CarName = "Audi",
                ShortDescription = "Супер тачка",
                LongDescription = "Полное описание",
                Price = 100000,
                IsFavourite = true,
                Available = true,
                CategoryId = 1
            },

            new Car
            {
                Img = @"\img\slider\2.jpg",
                CarName = "BMW",
                ShortDescription = "Пупер тачка",
                LongDescription = "Полное описание",
                Price = 13000,
                IsFavourite = true,
                Available = true,
                CategoryId = 2
            },
            new Car
            {
                Img = @"\img\slider\3.jpg",
                CarName = "Oka",
                ShortDescription = "СуперПупер тачка",
                LongDescription = "Полное описание",
                Price = 5000, IsFavourite = true,
                Available = true,
                CategoryId = 3
            },
            new Car
            {
                Img = @"\img\slider\4.jpg",
                CarName = "Mercedes",
                ShortDescription = "Люкс класс",
                LongDescription = "Полное описание",
                Price = 200000,
                IsFavourite = false,
                Available = true,
                CategoryId = 1
            },
            new Car 
            { 
                Img = @"\img\slider\5.jpg", 
                CarName = "Lada", 
                ShortDescription = "Доступная",
                LongDescription = "Полное описание",
                Price = 3000, 
                IsFavourite = false,
                Available = true, 
                CategoryId = 3 
            },
            new Car 
            { 
                Img = @"\img\slider\6.jpg", 
                CarName = "Tesla", 
                ShortDescription = "Электромобиль", 
                LongDescription = "Полное описание",
                Price = 80000, 
                IsFavourite = true,
                Available = true,
                CategoryId = 2 
            }
        };
            


        public IEnumerable<Car> GetFavCars => Cars.Where(c => c.IsFavourite == true);

        public Car GetOneCar(int carId) => Cars.FirstOrDefault(c => c.CarId == carId);
    }
}
