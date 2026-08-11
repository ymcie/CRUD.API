using System.Data;

namespace CRUD.API.DataAccess.Data;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}
