using BaseWinformsDI.DTO;
using BaseWinformsDI.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Threading.Tasks;

namespace BaseWinformsDI.Repositorios
{
    public class CategoriaRepositorio : ICategoriaRepositorio
    {
        private readonly string _cadenaConexion;

        public CategoriaRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<List<CategoriaDTO>> ObtenerCategoriasAsync()
        {
            var lista = new List<CategoriaDTO>();

            using (var con = new SqlConnection(_cadenaConexion))
            using (var cmd = new SqlCommand(
                "SELECT IdCategoria, DescripcionCategoria, ObservacionCategoria FROM Aplicaciones..Categorias",
                con))
            {
                await con.OpenAsync();

                using (var dr = await cmd.ExecuteReaderAsync())
                {
                    while (await dr.ReadAsync())
                    {
                        lista.Add(new CategoriaDTO
                        {
                            IdCategoria = dr["IdCategoria"].ToString(),
                            DescripcionCategoria = dr["DescripcionCategoria"].ToString(),
                            ObservacionCategoria = dr["ObservacionCategoria"]?.ToString()
                        });
                    }
                }
            }

            return lista;
        }

        public async Task<string> CrearCategoriaAsync(CategoriaDTO categoria)
        {
            using (var con = new SqlConnection(_cadenaConexion))
            using (var cmd = new SqlCommand(
                @"INSERT INTO Categorias (IdCategoria, DescripcionCategoria, ObservacionCategoria)
                  VALUES (@Id, @Descripcion, @Observacion)",
                con))
            {
                cmd.Parameters.AddWithValue("@Id", categoria.IdCategoria);
                cmd.Parameters.AddWithValue("@Descripcion", categoria.DescripcionCategoria);
                cmd.Parameters.AddWithValue("@Observacion", categoria.ObservacionCategoria ?? "");

                await con.OpenAsync();
                await cmd.ExecuteNonQueryAsync();

                return categoria.IdCategoria;
            }
        }

        public async Task<bool> ActualizarCategoriaAsync(CategoriaDTO categoria)
        {
            using (var con = new SqlConnection(_cadenaConexion))
            using (var cmd = new SqlCommand(
                @"UPDATE Categorias
                  SET DescripcionCategoria = @Descripcion,
                      ObservacionCategoria = @Observacion
                  WHERE IdCategoria = @Id",
                con))
            {
                cmd.Parameters.AddWithValue("@Id", categoria.IdCategoria);
                cmd.Parameters.AddWithValue("@Descripcion", categoria.DescripcionCategoria);
                cmd.Parameters.AddWithValue("@Observacion", categoria.ObservacionCategoria ?? "");

                await con.OpenAsync();
                var filas = await cmd.ExecuteNonQueryAsync();

                return filas > 0;
            }
        }

    }
}
