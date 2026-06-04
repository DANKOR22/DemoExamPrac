using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoExamPrac.Database
{
    internal class DatabaseHelper
    {
        string connStr = "Data Source=DANKOR22;Initial Catalog=DemoExamPrac;Integrated Security=True;TrustServerCertificate=True";

        public DataTable GetCategories()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlDataAdapter adapter = new SqlDataAdapter("SELECT Id, Name FROM Category", conn);
                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }
        public DataTable GetProducts()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open ();

                string sql = @"SELECT Product.Id, Product.Article, Product.Photo, Product.Name, Category.Name AS Category, Provider.Name AS Provider, Producer.name AS Producer, Product.Price, Unit.Name AS UnitName FROM Product
                               JOIN Category ON Product.CategoryId = Category.Id
                               JOIN Provider ON Product.ProviderID = Provider.Id
                               JOIN Producer ON Product.ProducerID = Producer.Id
                               JOIN Unit ON Product.UnitId = Unit.Id";

                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }
        public void AddProduct(string article, string name, decimal price, int categoryId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sqlAdd = @"INSERT INTO Product (Article, Name, UnitId, Price, ProviderID, ProducerID, CategoryId, Discount, AmountStock)
                                  VALUES (@Article, @Name, 1, @Price, 1, 1, @CategoryId, 0, 0)";

                SqlCommand command = new SqlCommand(sqlAdd, conn);
                command.Parameters.AddWithValue("@Article", article);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Price", price);
                command.Parameters.AddWithValue("@Categoryid", categoryId);

                command.ExecuteNonQuery();
            }
        }
        public void DeleteProduct(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open ( );

                string sqlDelete = "DELETE FROM Product WHERE ID = @ID";

                SqlCommand command = new SqlCommand( sqlDelete, conn);
                command.Parameters.AddWithValue("@ID", id);

                command.ExecuteNonQuery();
            }
        }
        public void EditProduct(int id, string article,  string name, decimal price, int categoryId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open ();

                string sqlEdit = @"UPDATE Product SET Article = @Article, Name = @Name, Price = @Price, CategoryId = @CategoryId WHERE ID = @ID";

                SqlCommand command = new SqlCommand(sqlEdit, conn);
                command.Parameters.AddWithValue("@Article", article);
                command.Parameters.AddWithValue("@Name", name);
                command.Parameters.AddWithValue("@Price", price);
                command.Parameters.AddWithValue("@Categoryid", categoryId);
                command.Parameters.AddWithValue("ID", id);

                command.ExecuteNonQuery();
            }
        }
        public DataTable Getuser(string login, string password)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                string sqlUser = @"SELECT u.Id, u.Surname, u.Name, u.Patronymic, u.Login, r.name AS Role FROM Users u
                                   JOIN Role r ON u.RoleId = r.Id
                                   WHERE Login = @Login AND Password = @Password";

                SqlCommand command = new SqlCommand (sqlUser, conn);
                command.Parameters.AddWithValue("@Login", login);
                command.Parameters.AddWithValue("@Password", password);

                SqlDataAdapter adapter = new SqlDataAdapter(command);
                DataTable table = new DataTable();
                adapter.Fill(table);

                return table;
            }
        }
    }
}
