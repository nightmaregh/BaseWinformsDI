using BaseWinformsDI.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BaseWinformsDI.Interfaces
{
    public interface ICategoriaRepositorio
    {
        Task<List<CategoriaDTO>> ObtenerCategoriasAsync();
        Task<string> CrearCategoriaAsync(CategoriaDTO categoria);
        Task<bool> ActualizarCategoriaAsync(CategoriaDTO categoria);
    }
}
