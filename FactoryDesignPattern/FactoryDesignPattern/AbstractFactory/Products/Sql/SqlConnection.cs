using FactoryDesignPattern.AbstractFactory.Interface;

namespace FactoryDesignPattern.AbstractFactory.Products.Sql;

public class SqlConnection : IDbConnection
{
    public void Connect()
    {
        Console.WriteLine("SQL Server Connected.");
    }
}
