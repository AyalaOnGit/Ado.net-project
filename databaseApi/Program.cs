
using System;
using System.Data;
using Microsoft.Data.SqlClient;


class Program {

    private static bool checkExistCategory( int category_id, string connectionString)
    {
        string sqlQ = $"SELECT id FROM dbo.product";
        using SqlConnection connection = new SqlConnection(connectionString);
        {
            SqlCommand command = new SqlCommand(sqlQ, connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read())
                {
                    if((int)reader[0] == category_id)
                    {
                        connection.Close();
                        return true;
                    }      
                }
                connection.Close();
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            } 
        }
    }
    private static void insertData(string connectionString)
    {
        Console.WriteLine("Do you want to insert categories to categories table? (yes/no)");
        string ans = "yes";
        ans = Console.ReadLine();
        while (ans == "yes")
        {
            insertCategory(connectionString);    
            Console.WriteLine("whold yo like to continue? (yes/no)");
            ans = Console.ReadLine();
        }
        ans = "yes";
        Console.WriteLine("Do you want to insert products to products table? (yes/no)");
        ans = Console.ReadLine();
        while (ans == "yes")
        {
            insertProduct(connectionString);
            Console.WriteLine("whold yo like to continue?  (yes/no)");
            ans = Console.ReadLine();
        }  
    }
    private static void insertCategory(string connectionString)
    {
        string category_name;
        Console.WriteLine("enter category name");
        category_name = Console.ReadLine();
        string queryString = "INSERT INTO dbo.category (category_name) VALUES (@category_name);";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            SqlCommand command = new SqlCommand(queryString, connection);
            command.Parameters.Add("@category_name", SqlDbType.VarChar);
            command.Parameters["@category_name"].Value = category_name;
            try
            {   
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                connection.Close();
                Console.WriteLine("rowsAffected: " + rowsAffected);     
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
         
        }
    }
    private static void insertProduct(string connectionString)
    {
        int category_id;
        Console.WriteLine("Enter category id");
        category_id = int.Parse(Console.ReadLine());
        if (!checkExistCategory(category_id, connectionString))
        {
            Console.WriteLine("Enter exist category, pleas again !");
            return;
        }
        string product_name,product_description,price,image_url;
        Console.WriteLine("enter product name");
        product_name = Console.ReadLine();
        Console.WriteLine("enter product description ");
        product_description = Console.ReadLine();
        Console.WriteLine("enter price");
        price = Console.ReadLine();
        Console.WriteLine("enter image url");
        image_url = Console.ReadLine();
        string queryString = "INSERT INTO dbo.product (category_id,product_name,product_description,price,image_url) VALUES (@category_id,@product_name,@product_description,@price,@image_url);";
        using (SqlConnection connection = new SqlConnection(connectionString))
        {
            SqlCommand command = new SqlCommand(queryString, connection);
            command.Parameters.Add("@category_id", SqlDbType.Int).Value = category_id;
            command.Parameters.Add("@product_name", SqlDbType.VarChar).Value = product_name;
            command.Parameters.Add("@product_description", SqlDbType.VarChar).Value = product_description;
            command.Parameters.Add("@price", SqlDbType.Float).Value = price;
            command.Parameters.Add("@image_url", SqlDbType.VarChar).Value = image_url;
    
            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                connection.Close();
                Console.WriteLine("rowsAffected: " + rowsAffected);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }
    }
    private static void PrintData(string table, string connectionString)
    {
        string sqlQ= $"SELECT * FROM {table}";
        using SqlConnection connection = new SqlConnection(connectionString);
        {
            SqlCommand command = new SqlCommand(sqlQ,connection);
            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                while (reader.Read()) {
                    for (int i = 0; i < reader.FieldCount; i++) {  
                        Console.Write($"\t{reader[i]}");
                    }
                    Console.WriteLine();
                }
                connection.Close(); 
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            Console.WriteLine();
        }
           
    }

    static void Main(String[] args)
    {

        string connectionString = "Data Source=srv2\\pupils;Initial Catalog=store_215;Integrated Security=True;Trust Server Certificate=True";
        insertData(connectionString);
        string product = "dbo.product";
        string category = "dbo.category";
        PrintData(product, connectionString);
        PrintData(category, connectionString);

    }
}







