using System.Collections.Generic;
using WpfApp1.Models;

namespace WpfApp1.Classes
{
    public interface IDataProvider
    {
        IEnumerable<User> GetUsers();
        IEnumerable<User> GetUserByLogin(string login);
        void UpdateUser(User user);
        void SaveUser(User user);
        void DeleteUser(int id);

        IEnumerable<Product> GetProducts();
        IEnumerable<string> GetCategories();
        void SaveProduct(Product product);
        void DeleteProduct(int id);

        IEnumerable<Role> GetRoles();
        IEnumerable<Category> GetCategoriesList();
        IEnumerable<Manufacturer> GetManufacturers();
        IEnumerable<Supplier> GetSuppliers();
        IEnumerable<Unit> GetUnits();
        IEnumerable<OrderStatus> GetOrderStatuses();

        IEnumerable<Order> GetOrders();
        IEnumerable<Order> GetOrdersByUser(int userId);
        IEnumerable<OrderItem> GetOrderItems(int orderId);
        int CreateOrder(int userId, IEnumerable<OrderItem> items);
        void UpdateOrderStatus(int orderId, int statusId);
    }
}
