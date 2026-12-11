using SQLite;
using DBCC.Modelos;
namespace DBCC.Datos;
// Esta clase solo abre SQLite y crea las tablas. El CRUD está en cada página.
public static class BaseDatos
{
 public static async Task<SQLiteAsyncConnection> AbrirAsync()
 {
  var db = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "dbcc_semana12.db3"));
  await db.CreateTableAsync<Usuario>();
  await db.CreateTableAsync<MiembrosModel>();
  await db.CreateTableAsync<ActividadesModel>();
  await db.CreateTableAsync<EventosModel>();
  await db.CreateTableAsync<ParticipacionModel>();
  return db;
 }
}
