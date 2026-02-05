using System.Data;

namespace DapperCrudDemo.Data;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}
