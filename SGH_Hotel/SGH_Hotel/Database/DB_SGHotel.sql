CREATE DATABASE SGHHotel;
GO

USE  SGHHotel;
GO

-----------------------------------------------------
-- CLIENTES
-----------------------------------------------------
CREATE TABLE Clientes
(
    IdCliente INT IDENTITY(1,1) PRIMARY KEY,
    Nome NVARCHAR(100) NOT NULL,
    BI NVARCHAR(20),
    Telefone NVARCHAR(20),
    Email NVARCHAR(100),
    Nacionalidade NVARCHAR(50)
);

-----------------------------------------------------
-- QUARTOS
-----------------------------------------------------
CREATE TABLE Quartos
(
    IdQuarto INT IDENTITY(1,1) PRIMARY KEY,
    Numero INT NOT NULL UNIQUE,
    Tipo NVARCHAR(20) NOT NULL,
    Capacidade INT NOT NULL,
    Comodidades NVARCHAR(500),
    PrecoNoite DECIMAL(18,2) NOT NULL,
    Andar INT NOT NULL,
    Disponivel BIT NOT NULL DEFAULT(1)
);

-----------------------------------------------------
-- RESERVAS
-----------------------------------------------------
CREATE TABLE Reservas
(
    IdReserva INT IDENTITY(1,1) PRIMARY KEY,

    IdCliente INT NOT NULL,

    IdQuarto INT NOT NULL,

    DataEntrada DATE NOT NULL,

    DataSaida DATE NOT NULL,

    Estado NVARCHAR(30) NOT NULL DEFAULT('Confirmada'),

    CONSTRAINT FK_Reserva_Cliente
        FOREIGN KEY(IdCliente)
        REFERENCES Clientes(IdCliente),

    CONSTRAINT FK_Reserva_Quarto
        FOREIGN KEY(IdQuarto)
        REFERENCES Quartos(IdQuarto)
);

-----------------------------------------------------
-- ESTADIAS
-----------------------------------------------------
CREATE TABLE Estadias
(
    IdEstadia INT IDENTITY(1,1) PRIMARY KEY,

    IdReserva INT NOT NULL,

    DataCheckIn DATETIME NOT NULL,

    DataCheckOut DATETIME NULL,

    CONSTRAINT FK_Estadia_Reserva
        FOREIGN KEY(IdReserva)
        REFERENCES Reservas(IdReserva)
);

-----------------------------------------------------
-- SERVIÇOS
-----------------------------------------------------
CREATE TABLE ItemServicos
(
    IdItemServico INT IDENTITY(1,1) PRIMARY KEY,

    IdEstadia INT NOT NULL,

    Descricao NVARCHAR(200) NOT NULL,

    Preco DECIMAL(18,2) NOT NULL,

    CONSTRAINT FK_ItemServico_Estadia
        FOREIGN KEY(IdEstadia)
        REFERENCES Estadias(IdEstadia)
);

-----------------------------------------------------
-- FACTURAS
-----------------------------------------------------
CREATE TABLE Facturas
(
    IdFactura INT IDENTITY(1,1) PRIMARY KEY,

    IdEstadia INT NOT NULL,

    TotalNoites DECIMAL(18,2) NOT NULL,

    TotalServicos DECIMAL(18,2) NOT NULL,

    IVA DECIMAL(18,2) NOT NULL,

    TotalPagar DECIMAL(18,2) NOT NULL,

    DataEmissao DATETIME NOT NULL,

    CONSTRAINT FK_Factura_Estadia
        FOREIGN KEY(IdEstadia)
        REFERENCES Estadias(IdEstadia)
);

-----------------------------------------------------
-- UTILIZADORES
-----------------------------------------------------
CREATE TABLE Utilizadores
(
    IdUtilizador INT IDENTITY(1,1) PRIMARY KEY,

    Nome NVARCHAR(100) NOT NULL,

    Utilizador NVARCHAR(50) NOT NULL UNIQUE,

    PalavraPasse NVARCHAR(255) NOT NULL,

    Perfil NVARCHAR(30) NOT NULL
);

-----------------------------------------------------
-- UTILIZADOR ADMINISTRADOR
-----------------------------------------------------
INSERT INTO Utilizadores
(
    Nome,
    Utilizador,
    PalavraPasse,
    Perfil
)
VALUES
(
    'Administrador',
    'admin',
    '1234',
    'Administrador'
);

-----------------------------------------------------
-- ÍNDICES
-----------------------------------------------------
CREATE INDEX IX_Reserva_DataEntrada
ON Reservas(DataEntrada);

CREATE INDEX IX_Reserva_DataSaida
ON Reservas(DataSaida);

CREATE INDEX IX_Factura_Data
ON Facturas(DataEmissao);

CREATE INDEX IX_Cliente_Nome
ON Clientes(Nome);

-----------------------------------------------------
-- DADOS DE EXEMPLO
-----------------------------------------------------
INSERT INTO Quartos
(Numero,Tipo,Capacidade,Comodidades,PrecoNoite,Andar,Disponivel)
VALUES
(101,'Single',1,'TV, Wi-Fi',25000,1,1),
(102,'Duplo',2,'TV, Wi-Fi, AC',35000,1,1),
(201,'Suite',4,'TV, Wi-Fi, AC, Jacuzzi',60000,2,1);
GO

-----------------------------------------------------
-- CONSULTAS DO DASHBOARD
-----------------------------------------------------

-- Total Quartos
SELECT COUNT(*) AS TotalQuartos
FROM Quartos;

-- Quartos Livres
SELECT COUNT(*) AS QuartosLivres
FROM Quartos
WHERE Disponivel=1;

-- Quartos Ocupados
SELECT COUNT(*) AS QuartosOcupados
FROM Quartos
WHERE Disponivel=0;

-- Clientes
SELECT COUNT(*) AS TotalClientes
FROM Clientes;

-- Reservas Confirmadas
SELECT COUNT(*) AS ReservasConfirmadas
FROM Reservas
WHERE Estado='Confirmada';

-- Reservas em Curso
SELECT COUNT(*) AS ReservasEmCurso
FROM Reservas
WHERE Estado='EmCurso';

-- Reservas Finalizadas
SELECT COUNT(*) AS ReservasFinalizadas
FROM Reservas
WHERE Estado='Finalizada';

-- Faturação do dia
SELECT ISNULL(SUM(TotalPagar),0) AS FacturacaoHoje
FROM Facturas
WHERE CAST(DataEmissao AS DATE)=CAST(GETDATE() AS DATE);

-----------------------------------------------------
-- CORRECÇÃO DE ESTADOS ANTIGOS
-----------------------------------------------------
UPDATE Reservas
SET Estado='EmCurso'
WHERE Estado='CheckIn';

UPDATE Reservas
SET Estado='Finalizada'
WHERE Estado='CheckOut';

UPDATE Reservas
SET Estado='Confirmada'
WHERE Estado IS NULL;

select *from Clientes;
GO
select *from Quartos;
