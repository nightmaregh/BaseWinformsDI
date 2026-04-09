using BaseWinformsDI.DTO;
using BaseWinformsDI.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BaseWinformsDI.Servicios
{
    public class CategoriaServicio
    {
        private readonly ICategoriaRepositorio _repo;

        public CategoriaServicio(ICategoriaRepositorio repo)
        {
            _repo = repo;
        }

        public async Task<List<CategoriaDTO>> ObtenerCategoriasAsync()
        {
            var lista = await _repo.ObtenerCategoriasAsync();

            return lista
                .OrderBy(c => c.DescripcionCategoria)
                .ToList();
        }

        public async Task<string> GuardarCategoriaAsync(CategoriaDTO categoria)
        {
            ValidarCategoria(categoria);

            return await _repo.CrearCategoriaAsync(categoria);
        }

        public async Task<bool> ActualizarCategoriaAsync(CategoriaDTO categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.IdCategoria))
                throw new Exception("El Id es obligatorio para actualizar");

            if (string.IsNullOrWhiteSpace(categoria.DescripcionCategoria))
                throw new Exception("La descripción es obligatoria");

            return await _repo.ActualizarCategoriaAsync(categoria);
        }

        private void ValidarCategoria(CategoriaDTO categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.DescripcionCategoria))
                throw new Exception("La descripción es obligatoria");
        }
    }
}
