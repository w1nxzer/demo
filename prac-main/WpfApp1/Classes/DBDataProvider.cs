using System.Collections.Generic;
using System.Linq;
using Dapper;
using MySqlConnector;
using WpfApp1.Models;

namespace WpfApp1.Classes
{
    public class DBDataProvider : IDataProvider
    {
        private static string ConnectionString = "Server=kolei.ru; User ID=azinnatullin; Password=120407; Database=azinnatullin_prac;";

        private MySqlConnection Open() => new MySqlConnection(ConnectionString);

        // -------- Users --------
        public IEnumerable<User> GetUserByLogin(string login)
        {
            using (var db = Open())
                return db.Query<User>(
                    @"SELECT Id, Login, PasswordHash, FullName, RoleID FROM Users WHERE Login = @loginParameter",
                    new { loginParameter = login });
        }

        public IEnumerable<User> GetUsers()
        {
            using (var db = Open())
                return db.Query<User>(@"SELECT u.Id, u.Login, u.PasswordHash, u.FullName, u.RoleID,
                                               r.RoleName
                                        FROM Users u
                                        LEFT JOIN Roles r ON r.Id = u.RoleID").ToList();
        }

        public void UpdateUser(User user)
        {
            using (var db = Open())
                db.Execute(@"UPDATE Users SET Login=@Login, PasswordHash=@PasswordHash,
                             FullName=@FullName, RoleID=@RoleID WHERE Id=@Id", user);
        }

        public void SaveUser(User user)
        {
            using (var db = Open())
            {
                if (user.Id == 0)
                    db.Execute(@"INSERT INTO Users (Login, PasswordHash, FullName, RoleID)
                                 VALUES (@Login, @PasswordHash, @FullName, @RoleID)", user);
                else
                    db.Execute(@"UPDATE Users SET Login=@Login, PasswordHash=@PasswordHash,
                                 FullName=@FullName, RoleID=@RoleID WHERE Id=@Id", user);
            }
        }

        public void DeleteUser(int id)
        {
            using (var db = Open())
                db.Execute("DELETE FROM Users WHERE Id=@id", new { id });
        }

        // -------- Products --------
        public IEnumerable<Product> GetProducts()
        {
            using (var db = Open())
            {
                string sql = @"SELECT p.Id, p.ProductName, p.Description, p.Price, p.Discount, p.PhotoPath,
                                      p.CategoryID, p.ManufacturerID, p.SupplierID, p.UnitID,
                                      c.CategoryName, m.ManufacturerName, s.SupplierName, u.UnitName,
                                      COALESCE(SUM(st.Quantity), 0) AS Quantity
                               FROM Products p
                               LEFT JOIN Categories c ON c.Id = p.CategoryID
                               LEFT JOIN Manufacturers m ON m.Id = p.ManufacturerID
                               LEFT JOIN Suppliers s ON s.Id = p.SupplierID
                               LEFT JOIN Units u ON u.Id = p.UnitID
                               LEFT JOIN Stock st ON st.ProductID = p.Id
                               GROUP BY p.Id";
                return db.Query<Product>(sql).ToList();
            }
        }

        public IEnumerable<string> GetCategories()
        {
            using (var db = Open())
                return db.Query<string>("SELECT CategoryName FROM Categories ORDER BY CategoryName").ToList();
        }

        public void SaveProduct(Product p)
        {
            using (var db = Open())
            {
                if (p.Id == 0)
                    db.Execute(@"INSERT INTO Products (ProductName, Description, Price, Discount, PhotoPath,
                                 CategoryID, ManufacturerID, SupplierID, UnitID)
                                 VALUES (@ProductName, @Description, @Price, @Discount, @PhotoPath,
                                 @CategoryID, @ManufacturerID, @SupplierID, @UnitID)", p);
                else
                    db.Execute(@"UPDATE Products SET ProductName=@ProductName, Description=@Description,
                                 Price=@Price, Discount=@Discount, PhotoPath=@PhotoPath,
                                 CategoryID=@CategoryID, ManufacturerID=@ManufacturerID,
                                 SupplierID=@SupplierID, UnitID=@UnitID WHERE Id=@Id", p);
            }
        }

        public void DeleteProduct(int id)
        {
            using (var db = Open())
                db.Execute("DELETE FROM Products WHERE Id=@id", new { id });
        }

        // -------- Dictionaries --------
        public IEnumerable<Role> GetRoles()
        {
            using (var db = Open())
                return db.Query<Role>("SELECT Id, RoleName FROM Roles ORDER BY Id").ToList();
        }

        public IEnumerable<Category> GetCategoriesList()
        {
            using (var db = Open())
                return db.Query<Category>("SELECT Id, CategoryName FROM Categories ORDER BY CategoryName").ToList();
        }

        public IEnumerable<Manufacturer> GetManufacturers()
        {
            using (var db = Open())
                return db.Query<Manufacturer>("SELECT Id, ManufacturerName FROM Manufacturers ORDER BY ManufacturerName").ToList();
        }

        public IEnumerable<Supplier> GetSuppliers()
        {
            using (var db = Open())
                return db.Query<Supplier>("SELECT Id, SupplierName, ContactInfo FROM Suppliers ORDER BY SupplierName").ToList();
        }

        public IEnumerable<Unit> GetUnits()
        {
            using (var db = Open())
                return db.Query<Unit>("SELECT Id, UnitName FROM Units ORDER BY UnitName").ToList();
        }

        public IEnumerable<OrderStatus> GetOrderStatuses()
        {
            using (var db = Open())
                return db.Query<OrderStatus>("SELECT Id, StatusName FROM OrderStatuses ORDER BY Id").ToList();
        }

        // -------- Orders --------
        public IEnumerable<Order> GetOrders()
        {
            using (var db = Open())
            {
                string sql = @"SELECT o.Id, o.OrderDate, o.UserID, o.StatusID, o.TotalAmount,
                                      s.StatusName, u.FullName AS UserFullName
                               FROM Orders o
                               JOIN OrderStatuses s ON s.Id = o.StatusID
                               JOIN Users u ON u.Id = o.UserID
                               ORDER BY o.OrderDate DESC";
                return db.Query<Order>(sql).ToList();
            }
        }

        public IEnumerable<Order> GetOrdersByUser(int userId)
        {
            using (var db = Open())
            {
                string sql = @"SELECT o.Id, o.OrderDate, o.UserID, o.StatusID, o.TotalAmount,
                                      s.StatusName, u.FullName AS UserFullName
                               FROM Orders o
                               JOIN OrderStatuses s ON s.Id = o.StatusID
                               JOIN Users u ON u.Id = o.UserID
                               WHERE o.UserID = @userId
                               ORDER BY o.OrderDate DESC";
                return db.Query<Order>(sql, new { userId }).ToList();
            }
        }

        public IEnumerable<OrderItem> GetOrderItems(int orderId)
        {
            using (var db = Open())
            {
                string sql = @"SELECT oi.Id, oi.OrderID, oi.ProductID, oi.Quantity, oi.UnitPrice,
                                      p.ProductName
                               FROM OrderItems oi
                               JOIN Products p ON p.Id = oi.ProductID
                               WHERE oi.OrderID = @orderId";
                return db.Query<OrderItem>(sql, new { orderId }).ToList();
            }
        }

        public int CreateOrder(int userId, IEnumerable<OrderItem> items)
        {
            var list = items.ToList();
            decimal total = list.Sum(i => i.Quantity * i.UnitPrice);

            using (var db = Open())
            {
                db.Open();
                using (var tx = db.BeginTransaction())
                {
                    int orderId = db.ExecuteScalar<int>(
                        @"INSERT INTO Orders (OrderDate, UserID, StatusID, TotalAmount)
                          VALUES (NOW(), @userId, 1, @total);
                          SELECT LAST_INSERT_ID();",
                        new { userId, total }, tx);

                    foreach (var i in list)
                    {
                        db.Execute(
                            @"INSERT INTO OrderItems (OrderID, ProductID, Quantity, UnitPrice)
                              VALUES (@orderId, @ProductID, @Quantity, @UnitPrice)",
                            new { orderId, i.ProductID, i.Quantity, i.UnitPrice }, tx);
                    }

                    tx.Commit();
                    return orderId;
                }
            }
        }

        public void UpdateOrderStatus(int orderId, int statusId)
        {
            using (var db = Open())
                db.Execute("UPDATE Orders SET StatusID=@statusId WHERE Id=@orderId",
                    new { orderId, statusId });
        }
    }
}
