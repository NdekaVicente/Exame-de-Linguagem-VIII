using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
using System;
using System.Collections.Generic;
using System.Text;


namespace SGH_Hotel.Services
{
    public class ClienteService
    {
        private readonly ClienteRepository _clienteRepository;

        public ClienteService()
        {
            _clienteRepository = new ClienteRepository();
        }

        public void AdicionarCliente(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Nome))
                throw new Exception("O nome do cliente é obrigatório.");

            _clienteRepository.Inserir(cliente);
        }
    }
}
