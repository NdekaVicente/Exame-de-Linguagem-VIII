using System;

namespace SGH_Hotel.Utils
{
    public static class Mensagens
    {

        // SUCESSO
        public const string SucessoGuardar =
            "Registo efectuado com sucesso.";

        public const string SucessoEditar =
            "Registo actualizado com sucesso.";

        public const string SucessoEliminar =
            "Registo eliminado com sucesso.";

        public const string SucessoCheckIn =
            "Check-In realizado com sucesso.";

        public const string SucessoCheckOut =
            "Check-Out realizado com sucesso.";

        public const string SucessoReserva =
            "Reserva efectuada com sucesso.";

        public const string SucessoCancelarReserva =
            "Reserva cancelada com sucesso.";

        public const string SucessoServico =
            "Serviço registado com sucesso.";

        public const string SucessoFactura =
            "Factura gerada com sucesso.";

        public const string SucessoPDF =
            "Factura PDF gerada com sucesso.";

        // CONFIRMAÇÕES
        public const string ConfirmarEliminar =
            "Deseja realmente eliminar este registo?";

        public const string ConfirmarCancelarReserva =
            "Deseja cancelar esta reserva?";

        public const string ConfirmarSair =
            "Deseja realmente sair do sistema?";

        // CAMPOS
        public const string CamposObrigatorios =
            "Preencha todos os campos obrigatórios.";

        public const string NomeObrigatorio =
            "Informe o nome.";

        public const string BIObrigatorio =
            "Informe o BI.";

        public const string TelefoneObrigatorio =
            "Informe o telefone.";

        public const string EmailObrigatorio =
            "Informe o e-mail.";

        public const string EmailInvalido =
            "E-mail inválido.";

        public const string SelecioneRegisto =
            "Seleccione um registo.";

        // ERROS
        public const string ErroSistema =
            "Ocorreu um erro inesperado.";

        public const string ErroDisponibilidade =
            "O quarto não está disponível para o período seleccionado.";

        public const string ErroReserva =
            "Reserva não encontrada.";

        public const string ErroCheckIn =
            "Não existe reserva para efectuar o Check-In.";

        public const string ErroCheckOut =
            "Não foi possível efectuar o Check-Out.";

        public const string ErroLogin =
            "Utilizador ou palavra-passe inválidos.";

        public const string ErroLigacaoBD =
            "Erro de ligação à base de dados.";

        // AVISOS
        public const string RealizarCheckOutPrimeiro =
            "Realize primeiro o Check-Out.";

        public const string NenhumRegisto =
            "Nenhum registo encontrado.";
    }
}