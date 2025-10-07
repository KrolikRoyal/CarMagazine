using Magazin_41.Data.Interfaces;
using Magazin_41.Data.Models;

namespace Magazin_41.Data.Mocks
{
    public class MockCategory : ICarsCategory
    {
        public IEnumerable<Category> AllCategories => new List<Category>
        {
            new Category
            {
                CategoryId = 1,
                CategoryName = "Электромобили",
                Description = "Современный вид транспорта"
            },

            new Category
            {
                CategoryId = 2,
                CategoryName = "Классика2",
                Description = "Автомобили с ДВС"
            },

            new Category
            {
                CategoryId = 3,
                CategoryName = "Классика",
                Description = "Автомобили KGM"
            }
        };

        public IEnumerable<Category> GetCategories()
        {
            throw new NotImplementedException();
        }
    }
}
