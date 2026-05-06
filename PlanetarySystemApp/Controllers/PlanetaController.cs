using PlanetarySystemApp.Models;
using PlanetarySystemApp.Repositories;
using System.Collections.Generic;

namespace PlanetarySystemApp.Controllers
{
    public class PlanetaController
    {
        private readonly PlanetaRepository _planetaRepository;

        public PlanetaController()
        {
            _planetaRepository = new PlanetaRepository();
        }

        public void InserirPlaneta(Planeta planeta)
        {
            _planetaRepository.Inserir(planeta);
        }

        public List<Planeta> ListarPlanetas()
        {
            return _planetaRepository.ListarTodos();
        }

        public void AtualizarPlaneta(Planeta planeta)
        {
            _planetaRepository.Atualizar(planeta);
        }

        public void ExcluirPlaneta(int id)
        {
            _planetaRepository.Excluir(id);
        }

        public Planeta BuscarPlanetaPorId(int id)
        {
            return _planetaRepository.BuscarPorId(id);
        }
    }
}