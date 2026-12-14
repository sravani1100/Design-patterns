using FactoryDesignPattern.AbstractFactory.Interface;

namespace FactoryDesignPattern.AbstractFactory.Products.Sql;

public class SqlCommand : IDbCommand
{
    public void Execute()
    {
        Console.WriteLine("SQL Command Executed.");
    }
}
