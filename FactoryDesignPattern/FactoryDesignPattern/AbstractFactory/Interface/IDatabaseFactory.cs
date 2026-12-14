namespace FactoryDesignPattern.AbstractFactory.Interface;

public interface IDatabaseFactory
{
    IDbConnection CreateConnection();
    IDbCommand CreateCommand();
}

