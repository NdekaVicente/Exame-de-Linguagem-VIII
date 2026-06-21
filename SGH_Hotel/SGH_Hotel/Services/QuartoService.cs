using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SGH_Hotel.Services
{
    public class QuartoService
    {
        private readonly QuartoRepository _quartoRepository;

        public QuartoService()
        {
            _quartoRepository = new QuartoRepository();
        }

        public void AdicionarQuarto(Quarto quarto)
        {
            if (quarto.PrecoNoite <= 0)
                throw new Exception("Preço inválido.");

            if (quarto.Capacidade <= 0)
                throw new Exception("Capacidade inválida.");

            _quartoRepository.Inserir(quarto);
        }
    }
}
