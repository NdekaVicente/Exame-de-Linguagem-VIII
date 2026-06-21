using SGH_Hotel.Repositories;


    public class GestorHotel
    {
        private readonly DashboardRepository dashboardRepository = new();


        public int ObterTotalQuartos()
        {
            return dashboardRepository.TotalQuartos();
        }

        public int ObterQuartosDisponiveis()
        {
            return dashboardRepository.QuartosLivres();
        }

        public int ObterQuartosOcupados()
        {
            return dashboardRepository.QuartosOcupados();
        }

        public int ObterTotalClientes()
        {
            return dashboardRepository.TotalClientes();
        }

        public int ObterTotalReservas()
        {
            return dashboardRepository.TotalReservas();
        }

        public decimal ObterFacturacaoHoje()
        {
            return dashboardRepository.FacturacaoHoje();
        }

        public decimal ObterTaxaOcupacao()
        {
            int total = dashboardRepository.TotalQuartos();

            int ocupados = dashboardRepository.QuartosOcupados();

            if (total == 0)
                return 0;

            return (ocupados * 100m) / total;
        }
       
     
}
