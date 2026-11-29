using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.Mvc;
using practical_08.Models;
namespace practical_08.Controllers
{
public class InventoryController : Controller
{
private string connectionString =
ConfigurationManager.ConnectionStrings["InventoryConnection"].ConnectionString;
// READ: Display all inventory products
public ActionResult Index()
{
List<Inventory> products = new List<Inventory>();
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = "SELECT * FROM Inventory";
SqlCommand cmd = new SqlCommand(query, con);
con.Open();
SqlDataReader reader = cmd.ExecuteReader();
while (reader.Read())
{
Inventory item = new Inventory();
item.ProductId = (int)reader["ProductId"];
item.ProductName = reader["ProductName"].ToString();
item.Category = reader["Category"].ToString();
item.Quantity = (int)reader["Quantity"];
item.Price = (decimal)reader["Price"];
products.Add(item);
}
}
return View(products);
}
// CREATE: Display the form
public ActionResult Create()
{
return View();
}
// CREATE: Save the new product
[HttpPost]
public ActionResult Create(Inventory item)
{
if (ModelState.IsValid)
{
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = @"INSERT INTO Inventory
(ProductName, Category, Quantity, Price)
VALUES
(@ProductName, @Category, @Quantity, @Price)";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductName", item.ProductName);
cmd.Parameters.AddWithValue("@Category", item.Category);
cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
cmd.Parameters.AddWithValue("@Price", item.Price);
con.Open();
cmd.ExecuteNonQuery();
}
return RedirectToAction("Index");
}
return View(item);
}
// UPDATE: Display the existing product
public ActionResult Edit(int id)
{
Inventory item = null;
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = @"SELECT * FROM Inventory
WHERE ProductId = @ProductId";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductId", id);
con.Open();
using (SqlDataReader reader = cmd.ExecuteReader())
{
if (reader.Read())
{
item = new Inventory
{
ProductId = (int)reader["ProductId"],
ProductName = reader["ProductName"].ToString(),
Category = reader["Category"].ToString(),
Quantity = (int)reader["Quantity"],
Price = (decimal)reader["Price"]
};
}
}
}
if (item == null)
return HttpNotFound();
return View(item);
}
// UPDATE: Save the edited product
[HttpPost]
public ActionResult Edit(Inventory item)
{
if (ModelState.IsValid)
{
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = @"UPDATE Inventory
SET ProductName = @ProductName,
Category = @Category,
Quantity = @Quantity,
Price = @Price
WHERE ProductId = @ProductId";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductId", item.ProductId);
cmd.Parameters.AddWithValue("@ProductName", item.ProductName);
cmd.Parameters.AddWithValue("@Category", item.Category);
cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
cmd.Parameters.AddWithValue("@Price", item.Price);
con.Open();
cmd.ExecuteNonQuery();
}
return RedirectToAction("Index");
}
return View(item);
}
// DELETE: Display confirmation page
public ActionResult Delete(int id)
{
Inventory item = null;
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = "SELECT * FROM Inventory WHERE ProductId = @ProductId";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductId", id);
con.Open();
using (SqlDataReader reader = cmd.ExecuteReader())
{
if (reader.Read())
{
item = new Inventory
{
ProductId = (int)reader["ProductId"],
ProductName = reader["ProductName"].ToString(),
Category = reader["Category"].ToString(),
Quantity = (int)reader["Quantity"],
Price = (decimal)reader["Price"]
};
}
}
}
if (item == null)
return HttpNotFound();
return View(item);
}
// DELETE: Remove the product from the database
[HttpPost]
public ActionResult DeleteConfirmed(int id)
{
using (SqlConnection con = new SqlConnection(connectionString))
{
string query = "DELETE FROM Inventory WHERE ProductId = @ProductId";
SqlCommand cmd = new SqlCommand(query, con);
cmd.Parameters.AddWithValue("@ProductId", id);
con.Open();
cmd.ExecuteNonQuery();
}
return RedirectToAction("Index");
}
}
}
