using Microsoft.EntityFrameworkCore;
using MySqlConnector;

namespace LocacaoMidias.Infrastructure;

public static class DbExceptionHelper
{
    public const string MensagemReferenciaAoExcluir =
        "Não é possível excluir este registro pois existem outros registros vinculados a ele.";

    public static bool IsUniqueViolation(DbUpdateException ex)
    {
        return FindMySqlException(ex)?.Number == 1062;
    }

    public static bool IsForeignKeyViolation(DbUpdateException ex)
    {
        var number = FindMySqlException(ex)?.Number;
        return number is 1451 or 1452;
    }

    private static MySqlException? FindMySqlException(Exception? ex)
    {
        while (ex is not null)
        {
            if (ex is MySqlException mysqlEx)
            {
                return mysqlEx;
            }
            ex = ex.InnerException;
        }
        return null;
    }
}
