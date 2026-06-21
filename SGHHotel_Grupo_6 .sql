/* ============================================================================
   SCRIPT SQL DE CRIAÇÃO E POPULAÇÃO DA BASE DE DADOS
   Sistema de Gestão Hoteleira (SGHHotel)
   ----------------------------------------------------------------------------
   Conteúdo:
     1. Criação da base de dados
     2. Criação do esquema relacional (tabelas, chaves primárias e estrangeiras)
     3. Criação de índices
     4. Definição de valores por omissão (DEFAULT)
     5. População da base de dados com dados semente (seed data) para demonstração
   SGBD alvo: Microsoft SQL Server
   ============================================================================ */


/* ============================================================================
   1. CRIAÇÃO DA BASE DE DADOS
   ============================================================================ */

-- Remove a base de dados se já existir, garantindo que o script pode ser
-- executado várias vezes sem gerar erros (re-execução idempotente)
IF DB_ID(N'SGHHotel') IS NOT NULL
BEGIN
    ALTER DATABASE [SGHHotel] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [SGHHotel];
END
GO

CREATE DATABASE [SGHHotel];
GO

USE [SGHHotel];
GO


/* ============================================================================
   2. CRIAÇÃO DO ESQUEMA RELACIONAL
   ----------------------------------------------------------------------------
   Ordem de criação das tabelas: respeita as dependências de chave estrangeira
   (tabelas "pai" são criadas antes das tabelas "filho").
   ============================================================================ */

-- ----------------------------------------------------------------------------
-- Tabela: Clientes
-- Guarda os dados de identificação e contacto dos clientes do hotel.
-- ----------------------------------------------------------------------------
CREATE TABLE [dbo].[Clientes] (
    [IdCliente]      INT IDENTITY(1,1) NOT NULL,   -- Identificador único do cliente
    [Nome]           NVARCHAR(100)     NOT NULL,   -- Nome completo do cliente
    [BI]             NVARCHAR(20)      NULL,       -- Número do Bilhete de Identidade
    [Telefone]       NVARCHAR(20)      NULL,       -- Contacto telefónico
    [Email]          NVARCHAR(100)     NULL,       -- Endereço de correio eletrónico
    [Nacionalidade]  NVARCHAR(50)      NULL,       -- Nacionalidade do cliente
    CONSTRAINT [PK_Clientes] PRIMARY KEY CLUSTERED ([IdCliente] ASC)
);
GO

-- ----------------------------------------------------------------------------
-- Tabela: Quartos
-- Guarda os dados de cada quarto disponível no hotel.
-- ----------------------------------------------------------------------------
CREATE TABLE [dbo].[Quartos] (
    [IdQuarto]       INT IDENTITY(1,1) NOT NULL,            -- Identificador único do quarto
    [Numero]         INT               NOT NULL,            -- Número do quarto (único)
    [Tipo]           NVARCHAR(20)      NOT NULL,            -- Tipo de quarto (Single, Duplo, Suite, ...)
    [Capacidade]     INT               NOT NULL,            -- Número máximo de hóspedes
    [Comodidades]    NVARCHAR(500)     NULL,                -- Lista de comodidades disponíveis
    [PrecoNoite]     DECIMAL(18,2)     NOT NULL,            -- Preço por noite
    [Andar]          INT               NOT NULL,            -- Andar onde se localiza o quarto
    [Disponivel]     BIT               NOT NULL DEFAULT(1), -- Indica se o quarto está disponível (1) ou não (0)
    CONSTRAINT [PK_Quartos] PRIMARY KEY CLUSTERED ([IdQuarto] ASC),
    CONSTRAINT [UQ_Quartos_Numero] UNIQUE ([Numero])
);
GO

-- ----------------------------------------------------------------------------
-- Tabela: Reservas
-- Regista as reservas efetuadas pelos clientes para um determinado quarto.
-- ----------------------------------------------------------------------------
CREATE TABLE [dbo].[Reservas] (
    [IdReserva]      INT IDENTITY(1,1) NOT NULL,                       -- Identificador único da reserva
    [IdCliente]      INT               NOT NULL,                       -- Cliente que efetuou a reserva
    [IdQuarto]       INT               NOT NULL,                       -- Quarto reservado
    [DataEntrada]    DATE              NOT NULL,                       -- Data prevista de entrada (check-in)
    [DataSaida]      DATE              NOT NULL,                       -- Data prevista de saída (check-out)
    [Estado]         NVARCHAR(30)      NOT NULL DEFAULT('Confirmada'), -- Estado da reserva (Confirmada, Finalizada, Cancelada, ...)
    CONSTRAINT [PK_Reservas] PRIMARY KEY CLUSTERED ([IdReserva] ASC),
    CONSTRAINT [FK_Reserva_Cliente] FOREIGN KEY ([IdCliente]) REFERENCES [dbo].[Clientes] ([IdCliente]),
    CONSTRAINT [FK_Reserva_Quarto]  FOREIGN KEY ([IdQuarto])  REFERENCES [dbo].[Quartos]  ([IdQuarto])
);
GO

-- ----------------------------------------------------------------------------
-- Tabela: Estadias
-- Regista a estadia efetiva associada a uma reserva (check-in / check-out reais).
-- ----------------------------------------------------------------------------
CREATE TABLE [dbo].[Estadias] (
    [IdEstadia]      INT IDENTITY(1,1) NOT NULL,   -- Identificador único da estadia
    [IdReserva]      INT               NOT NULL,   -- Reserva associada a esta estadia
    [DataCheckIn]    DATETIME          NOT NULL,   -- Data/hora real do check-in
    [DataCheckOut]   DATETIME          NULL,        -- Data/hora real do check-out (NULL enquanto o hóspede não sai)
    CONSTRAINT [PK_Estadias] PRIMARY KEY CLUSTERED ([IdEstadia] ASC),
    CONSTRAINT [FK_Estadia_Reserva] FOREIGN KEY ([IdReserva]) REFERENCES [dbo].[Reservas] ([IdReserva])
);
GO

-- ----------------------------------------------------------------------------
-- Tabela: ItemServicos
-- Regista os serviços extra consumidos durante uma estadia (lavandaria, mini bar, etc.).
-- ----------------------------------------------------------------------------
CREATE TABLE [dbo].[ItemServicos] (
    [IdItemServico]  INT IDENTITY(1,1) NOT NULL,   -- Identificador único do item de serviço
    [IdEstadia]      INT               NOT NULL,   -- Estadia à qual o serviço está associado
    [Descricao]      NVARCHAR(200)     NOT NULL,   -- Descrição do serviço prestado
    [Preco]          DECIMAL(18,2)     NOT NULL,   -- Preço do serviço
    CONSTRAINT [PK_ItemServicos] PRIMARY KEY CLUSTERED ([IdItemServico] ASC),
    CONSTRAINT [FK_ItemServico_Estadia] FOREIGN KEY ([IdEstadia]) REFERENCES [dbo].[Estadias] ([IdEstadia])
);
GO

-- ----------------------------------------------------------------------------
-- Tabela: Facturas
-- Regista a factura final emitida no fecho de uma estadia.
-- ----------------------------------------------------------------------------
CREATE TABLE [dbo].[Facturas] (
    [IdFactura]      INT IDENTITY(1,1) NOT NULL,   -- Identificador único da factura
    [IdEstadia]      INT               NOT NULL,   -- Estadia à qual a factura corresponde
    [TotalNoites]    DECIMAL(18,2)     NOT NULL,   -- Valor total referente às noites de estadia
    [TotalServicos]  DECIMAL(18,2)     NOT NULL,   -- Valor total referente aos serviços extra consumidos
    [IVA]            DECIMAL(18,2)     NOT NULL,   -- Valor do imposto (IVA) aplicado
    [TotalPagar]     DECIMAL(18,2)     NOT NULL,   -- Valor final a pagar pelo cliente
    [DataEmissao]    DATETIME          NOT NULL,   -- Data/hora de emissão da factura
    CONSTRAINT [PK_Facturas] PRIMARY KEY CLUSTERED ([IdFactura] ASC),
    CONSTRAINT [FK_Factura_Estadia] FOREIGN KEY ([IdEstadia]) REFERENCES [dbo].[Estadias] ([IdEstadia])
);
GO

-- ----------------------------------------------------------------------------
-- Tabela: Utilizadores
-- Guarda as contas de acesso ao sistema (funcionários do hotel).
-- ----------------------------------------------------------------------------
CREATE TABLE [dbo].[Utilizadores] (
    [IdUtilizador]   INT IDENTITY(1,1) NOT NULL,   -- Identificador único do utilizador
    [Nome]           NVARCHAR(100)     NOT NULL,   -- Nome completo do utilizador/funcionário
    [Utilizador]     NVARCHAR(50)      NOT NULL,   -- Nome de utilizador (login), único
    [PalavraPasse]   NVARCHAR(255)     NOT NULL,   -- Palavra-passe de acesso
    [Perfil]         NVARCHAR(30)      NOT NULL,   -- Perfil de acesso (Administrador, Recepcionista, ...)
    CONSTRAINT [PK_Utilizadores] PRIMARY KEY CLUSTERED ([IdUtilizador] ASC),
    CONSTRAINT [UQ_Utilizadores_Utilizador] UNIQUE ([Utilizador])
);
GO


/* ============================================================================
   3. CRIAÇÃO DE ÍNDICES
   ----------------------------------------------------------------------------
   Índices não-clusterizados adicionais para otimizar consultas frequentes
   sobre colunas usadas em pesquisas e ordenações.
   ============================================================================ */

-- Otimiza a pesquisa de clientes pelo nome
CREATE NONCLUSTERED INDEX [IX_Cliente_Nome] ON [dbo].[Clientes] ([Nome] ASC);
GO

-- Otimiza a pesquisa de reservas pela data de entrada
CREATE NONCLUSTERED INDEX [IX_Reserva_DataEntrada] ON [dbo].[Reservas] ([DataEntrada] ASC);
GO

-- Otimiza a pesquisa de reservas pela data de saída
CREATE NONCLUSTERED INDEX [IX_Reserva_DataSaida] ON [dbo].[Reservas] ([DataSaida] ASC);
GO

-- Otimiza a pesquisa de facturas pela data de emissão
CREATE NONCLUSTERED INDEX [IX_Factura_Data] ON [dbo].[Facturas] ([DataEmissao] ASC);
GO


/* ============================================================================
   4. POPULAÇÃO DA BASE DE DADOS (DADOS SEMENTE / SEED DATA)
   ----------------------------------------------------------------------------
   Conjunto de dados de demonstração que permite testar o esquema relacional
   e validar as relações entre as tabelas. A ordem de inserção respeita as
   dependências de chave estrangeira.
   ============================================================================ */

-- ----------------------------------------------------------------------------
-- 4.1 Clientes
-- ----------------------------------------------------------------------------
SET IDENTITY_INSERT [dbo].[Clientes] ON;
INSERT INTO [dbo].[Clientes] ([IdCliente], [Nome], [BI], [Telefone], [Email], [Nacionalidade]) VALUES
    (1, N'Ivete Sofia Afonso', N'008371197LA041', N'930323965', N'ivete@gmail.com',        N'Angolana'),
    (2, N'Ndeka Vicente',      N'007993183UE042', N'945095252', N'ndeka@gmail.com',        N'Angolano'),
    (4, N'João Manuel',        N'003456789LA045', N'923111111', N'joaomanuel@gamil.com',   N'Angolana'),
    (5, N'Maria Pedro',        N'004567891LA046', N'923222222', N'mariapedro@gmail.com',   N'Angolana'),
    (6, N'Carlos António',     N'005678912LA047', N'923333333', N'carlosantonio@gmail.com',N'Congolesa');
SET IDENTITY_INSERT [dbo].[Clientes] OFF;
GO

-- ----------------------------------------------------------------------------
-- 4.2 Quartos
-- ----------------------------------------------------------------------------
SET IDENTITY_INSERT [dbo].[Quartos] ON;
INSERT INTO [dbo].[Quartos] ([IdQuarto], [Numero], [Tipo], [Capacidade], [Comodidades], [PrecoNoite], [Andar], [Disponivel]) VALUES
    (1, 101, N'Single', 1, N'TV, Wi-Fi',               25000.00, 1, 1),
    (2, 102, N'Duplo',  2, N'TV, Wi-Fi, AC',            35000.00, 1, 1),
    (3, 201, N'Suite',  4, N'TV, Wi-Fi, AC, Jacuzzi',   60000.00, 2, 1),
    (4, 1,   N'Duplo',  4, N'TV,AC',                    10000.00, 3, 1);
SET IDENTITY_INSERT [dbo].[Quartos] OFF;
GO

-- ----------------------------------------------------------------------------
-- 4.3 Reservas
-- ----------------------------------------------------------------------------
SET IDENTITY_INSERT [dbo].[Reservas] ON;
INSERT INTO [dbo].[Reservas] ([IdReserva], [IdCliente], [IdQuarto], [DataEntrada], [DataSaida], [Estado]) VALUES
    (1, 1, 1, '2026-06-22', '2026-07-11', N'Finalizada'),
    (2, 1, 4, '2026-06-23', '2026-07-02', N'Confirmada');
SET IDENTITY_INSERT [dbo].[Reservas] OFF;
GO

-- ----------------------------------------------------------------------------
-- 4.4 Estadias
-- ----------------------------------------------------------------------------
SET IDENTITY_INSERT [dbo].[Estadias] ON;
INSERT INTO [dbo].[Estadias] ([IdEstadia], [IdReserva], [DataCheckIn], [DataCheckOut]) VALUES
    (1, 1, '2026-06-21T13:15:39.100', '2026-06-21T13:20:15.337'),
    (2, 1, '2026-06-21T13:16:08.227', '2026-06-21T13:34:10.153'),
    (3, 1, '2026-06-21T13:27:30.330', NULL);
SET IDENTITY_INSERT [dbo].[Estadias] OFF;
GO

-- ----------------------------------------------------------------------------
-- 4.5 ItemServicos
-- ----------------------------------------------------------------------------
SET IDENTITY_INSERT [dbo].[ItemServicos] ON;
INSERT INTO [dbo].[ItemServicos] ([IdItemServico], [IdEstadia], [Descricao], [Preco]) VALUES
    (1, 1, N'Lavandaria',        3000.00),
    (2, 1, N'Internet Premium',  2500.00),
    (3, 2, N'Lavandaria',        3000.00),
    (4, 2, N'Mini Bar',          7000.00);
SET IDENTITY_INSERT [dbo].[ItemServicos] OFF;
GO

-- ----------------------------------------------------------------------------
-- 4.6 Facturas
-- ----------------------------------------------------------------------------
SET IDENTITY_INSERT [dbo].[Facturas] ON;
INSERT INTO [dbo].[Facturas] ([IdFactura], [IdEstadia], [TotalNoites], [TotalServicos], [IVA], [TotalPagar], [DataEmissao]) VALUES
    (1, 1, 25000.00,  5500.00, 4270.00, 34770.00, '2026-06-21T13:20:15.327'),
    (2, 2, 25000.00, 10000.00, 4900.00, 39900.00, '2026-06-21T13:34:10.040');
SET IDENTITY_INSERT [dbo].[Facturas] OFF;
GO

-- ----------------------------------------------------------------------------
-- 4.7 Utilizadores
-- ----------------------------------------------------------------------------
SET IDENTITY_INSERT [dbo].[Utilizadores] ON;
INSERT INTO [dbo].[Utilizadores] ([IdUtilizador], [Nome], [Utilizador], [PalavraPasse], [Perfil]) VALUES
    (1, N'Administrador', N'admin',  N'1234', N'Administrador'),
    (2, N'Ivete Sofia',   N'Ivete',  N'1122', N'Recepcionista');
SET IDENTITY_INSERT [dbo].[Utilizadores] OFF;
GO


/* ============================================================================
   FIM DO SCRIPT
   ============================================================================ */
