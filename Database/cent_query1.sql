-- 1. Tabela de categorias (renda, compras de supermercado, etc etc...)
CREATE TABLE [dbo].[Categoria] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Nome] NVARCHAR(100) NOT NULL,
    [Tipo] NVARCHAR(20) NOT NULL, -- Receita vs Despesa
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- 2. Contas bancárias, cartões e dinheiro físico
CREATE TABLE [dbo].[Conta] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Nome] NVARCHAR(100) NOT NULL,
    [UserId] NVARCHAR(128) NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- 3. Transações (Master/Detail)
CREATE TABLE [dbo].[Transacao] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [ContaId] INT NOT NULL,
    [CategoriaId] INT NOT NULL,
    [Descricao] NVARCHAR(255) NOT NULL,
    [Valor] DECIMAL(18, 2) NOT NULL,
    [DataTransacao] DATETIME NOT NULL,
    PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Transacao_Conta] FOREIGN KEY ([ContaId]) REFERENCES [dbo].[Conta] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Transacao_Categoria] FOREIGN KEY ([CategoriaId]) REFERENCES [dbo].[Categoria] ([Id]) ON DELETE CASCADE
);