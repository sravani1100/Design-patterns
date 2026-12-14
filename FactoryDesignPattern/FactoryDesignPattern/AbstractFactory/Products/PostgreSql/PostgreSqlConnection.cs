using FactoryDesignPattern.AbstractFactory.Interface;

namespace FactoryDesignPattern.AbstractFactory.Products.PostgreSql;

public class PostgreSqlConnection : IDbConnection
{
    public void Connect()
    {
        Console.WriteLine("PostgreSql Connected.");
    }
}
