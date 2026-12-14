using FactoryDesignPattern.AbstractFactory.Interface;

namespace FactoryDesignPattern.AbstractFactory.Products.PostgreSql;

public class PostgreSqlCommand : IDbCommand
{
    public void Execute()
    {
        Console.WriteLine("PostgreSql Command Executed.");
    }
}
