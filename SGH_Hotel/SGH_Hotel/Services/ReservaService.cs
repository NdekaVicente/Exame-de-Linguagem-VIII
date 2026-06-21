using SGH_Hotel.Exceptions;
using SGH_Hotel.Models;
using SGH_Hotel.Repositories;
using System;
using System.Collections.Generic;
using System.Text;


namespace SGH_Hotel.Services
{
    public class ReservaService
    {
        private readonly ReservaRepository repository = new();

        public void CriarReserva(Reserva reserva)
        {
            if (reserva.DataEntrada >= reserva.DataSaida)
                throw new DataInvalidaException();

            bool disponivel =
                repository.VerificarDisponibilidade(
                    reserva.IdQuarto,
                    reserva.DataEntrada,
                    reserva.DataSaida);

            if (!disponivel)
                throw new QuartoIndisponivelException();

            repository.Inserir(reserva);
        }
    }
}
