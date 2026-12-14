using FactoryDesignPattern.AbstractFactory.Interface;
using FactoryDesignPattern.AbstractFactory.Products.Sql;

namespace FactoryDesignPattern.AbstractFactory.Factory;

public class SqlDatabaseFactory : IDatabaseFactory
{
    public IDbConnection CreateConnection()
    {
        return new SqlConnection();
    }

    public IDbCommand CreateCommand()
    {
        return new SqlCommand();
    }
}
