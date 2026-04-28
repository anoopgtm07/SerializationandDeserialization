//Concept of Serialization and Deserialization
using System;
using Newtonsoft.Json;

public class Product{
    public int Id { get; set; }
    public string Name { get; set; }
    public double? Price { get; set; }
    public string? Description { get; set; }
}

public class MyPhone{
    public static void Main(string[] args)
 {
    Product product =new Product() {
        Id = 1,
        Name = "Iphone 14 Pro Max",
        Price = 1099.99,
        Description = "The latest iPhone model with advanced features and improved performance."    
    };
    //This serializes the product object into a JSON string 
    string serializedProduct = JsonConvert.SerializeObject(product);
    Console.WriteLine(serializedProduct);

    //This deserializes the JSON string back into a Product object 
    Product deserializedProductJson = JsonConvert.DeserializeObject<Product>(serializedProduct);
    Console.WriteLine(deserializedProductJson.Name);
    Console.WriteLine(deserializedProductJson.Price);
    Console.WriteLine(deserializedProductJson.Description);
 }
}

 