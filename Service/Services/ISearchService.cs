using System.Collections.Generic;
using Service.Models;

namespace Service.Services
{
    // Інтерфейс сервісу пошуку
    public interface ISearchService
    {
        // Пошук замовлень за ключовим словом
        List<Order> SearchOrders(string keyword);

        // Пошук категорій за ключовим словом
        List<Category> SearchCategories(string keyword);
    }
}