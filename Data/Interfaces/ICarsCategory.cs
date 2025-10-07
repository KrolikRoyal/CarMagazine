using Magazin_41.Data.Models;
using System.Collections.Generic;

namespace Magazin_41.Data.Interfaces
{
    public interface ICarsCategory
    {
        IEnumerable<Category> GetCategories();
    }
}