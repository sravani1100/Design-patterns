using FactoryDesignPattern.AbstractFactory.Interface;
using FactoryDesignPattern.AbstractFactory.Products.PostgreSql;

namespace FactoryDesignPattern.AbstractFactory.Factory;

public class PostgreSqlDatabaseFactory : IDatabaseFactory
{
    public IDbConnection CreateConnection()
    {
        return new PostgreSqlConnection();
    }

    public IDbCommand CreateCommand()
    {
        return new PostgreSqlCommand();
    }
}
