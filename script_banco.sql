IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [Administradores] (
    [Id] int NOT NULL IDENTITY,
    [nomeAdmin] nvarchar(max) NOT NULL,
    [email] nvarchar(max) NOT NULL,
    [senha] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Administradores] PRIMARY KEY ([Id])
);

CREATE TABLE [Cotacoes] (
    [Id] int NOT NULL IDENTITY,
    [dataCriacao] datetime2 NOT NULL,
    [prazo] datetime2 NOT NULL,
    [status] bit NOT NULL,
    CONSTRAINT [PK_Cotacoes] PRIMARY KEY ([Id])
);

CREATE TABLE [CotacoesFornecedores] (
    [Id] int NOT NULL IDENTITY,
    [idCotacao] int NOT NULL,
    [idFornecedor] int NOT NULL,
    CONSTRAINT [PK_CotacoesFornecedores] PRIMARY KEY ([Id])
);

CREATE TABLE [Fornecedores] (
    [Id] int NOT NULL IDENTITY,
    [nomeFornecedor] nvarchar(max) NOT NULL,
    [cnpj] nvarchar(max) NOT NULL,
    [telefone] nvarchar(max) NOT NULL,
    [email] nvarchar(max) NOT NULL,
    [senha] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Fornecedores] PRIMARY KEY ([Id])
);

CREATE TABLE [ItensCotacao] (
    [Id] int NOT NULL IDENTITY,
    [idCotacao] int NOT NULL,
    [idProduto] int NOT NULL,
    [quantidade] int NOT NULL,
    CONSTRAINT [PK_ItensCotacao] PRIMARY KEY ([Id])
);

CREATE TABLE [Produtos] (
    [Id] int NOT NULL IDENTITY,
    [nome] nvarchar(max) NOT NULL,
    [descricao] nvarchar(max) NOT NULL,
    [unidade] int NOT NULL,
    CONSTRAINT [PK_Produtos] PRIMARY KEY ([Id])
);

CREATE TABLE [PropostasItens] (
    [Id] int NOT NULL IDENTITY,
    [precoUnitario] decimal(18,2) NOT NULL,
    [idItemCotacao] int NOT NULL,
    [ItemCotacaoId] int NOT NULL,
    [idCotacaoFornecedor] int NOT NULL,
    [CotacaoFornecedorId] int NOT NULL,
    CONSTRAINT [PK_PropostasItens] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_PropostasItens_CotacoesFornecedores_CotacaoFornecedorId] FOREIGN KEY ([CotacaoFornecedorId]) REFERENCES [CotacoesFornecedores] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_PropostasItens_ItensCotacao_ItemCotacaoId] FOREIGN KEY ([ItemCotacaoId]) REFERENCES [ItensCotacao] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_PropostasItens_CotacaoFornecedorId] ON [PropostasItens] ([CotacaoFornecedorId]);

CREATE INDEX [IX_PropostasItens_ItemCotacaoId] ON [PropostasItens] ([ItemCotacaoId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251111043719_VersaoInicial', N'9.0.0');

ALTER TABLE [PropostasItens] ADD [quantidade] int NOT NULL DEFAULT 0;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251112185731_AjustePropostaItem', N'9.0.0');

ALTER TABLE [PropostasItens] DROP CONSTRAINT [FK_PropostasItens_CotacoesFornecedores_CotacaoFornecedorId];

ALTER TABLE [PropostasItens] DROP CONSTRAINT [FK_PropostasItens_ItensCotacao_ItemCotacaoId];

DROP TABLE [CotacoesFornecedores];

DROP TABLE [ItensCotacao];

DROP INDEX [IX_PropostasItens_CotacaoFornecedorId] ON [PropostasItens];

DROP INDEX [IX_PropostasItens_ItemCotacaoId] ON [PropostasItens];

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PropostasItens]') AND [c].[name] = N'CotacaoFornecedorId');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [PropostasItens] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [PropostasItens] DROP COLUMN [CotacaoFornecedorId];

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PropostasItens]') AND [c].[name] = N'ItemCotacaoId');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [PropostasItens] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [PropostasItens] DROP COLUMN [ItemCotacaoId];

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PropostasItens]') AND [c].[name] = N'idCotacaoFornecedor');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [PropostasItens] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [PropostasItens] DROP COLUMN [idCotacaoFornecedor];

EXEC sp_rename N'[PropostasItens].[quantidade]', N'idFornecedor', 'COLUMN';

EXEC sp_rename N'[PropostasItens].[precoUnitario]', N'valor', 'COLUMN';

EXEC sp_rename N'[PropostasItens].[idItemCotacao]', N'idCotacao', 'COLUMN';

ALTER TABLE [PropostasItens] ADD [cotacaoId] int NULL;

ALTER TABLE [PropostasItens] ADD [descricao] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [PropostasItens] ADD [fornecedorId] int NULL;

ALTER TABLE [Cotacoes] ADD [descricao] nvarchar(max) NOT NULL DEFAULT N'';

ALTER TABLE [Cotacoes] ADD [idProduto] int NOT NULL DEFAULT 0;

ALTER TABLE [Cotacoes] ADD [produtoId] int NULL;

CREATE INDEX [IX_PropostasItens_cotacaoId] ON [PropostasItens] ([cotacaoId]);

CREATE INDEX [IX_PropostasItens_fornecedorId] ON [PropostasItens] ([fornecedorId]);

CREATE INDEX [IX_Cotacoes_produtoId] ON [Cotacoes] ([produtoId]);

ALTER TABLE [Cotacoes] ADD CONSTRAINT [FK_Cotacoes_Produtos_produtoId] FOREIGN KEY ([produtoId]) REFERENCES [Produtos] ([Id]);

ALTER TABLE [PropostasItens] ADD CONSTRAINT [FK_PropostasItens_Cotacoes_cotacaoId] FOREIGN KEY ([cotacaoId]) REFERENCES [Cotacoes] ([Id]);

ALTER TABLE [PropostasItens] ADD CONSTRAINT [FK_PropostasItens_Fornecedores_fornecedorId] FOREIGN KEY ([fornecedorId]) REFERENCES [Fornecedores] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251113020637_CorrigirDados', N'9.0.0');

ALTER TABLE [PropostasItens] DROP CONSTRAINT [FK_PropostasItens_Cotacoes_cotacaoId];

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PropostasItens]') AND [c].[name] = N'descricao');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [PropostasItens] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [PropostasItens] DROP COLUMN [descricao];

EXEC sp_rename N'[PropostasItens].[valor]', N'PrecoUnitario', 'COLUMN';

EXEC sp_rename N'[PropostasItens].[idCotacao]', N'idItemCotacao', 'COLUMN';

EXEC sp_rename N'[PropostasItens].[cotacaoId]', N'itemCotacaoId', 'COLUMN';

EXEC sp_rename N'[PropostasItens].[IX_PropostasItens_cotacaoId]', N'IX_PropostasItens_itemCotacaoId', 'INDEX';

CREATE TABLE [ItemCotacao] (
    [Id] int NOT NULL IDENTITY,
    [Quantidade] int NOT NULL,
    [idCotacao] int NOT NULL,
    [cotacaoId] int NULL,
    [idProduto] int NOT NULL,
    [produtoId] int NULL,
    CONSTRAINT [PK_ItemCotacao] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ItemCotacao_Cotacoes_cotacaoId] FOREIGN KEY ([cotacaoId]) REFERENCES [Cotacoes] ([Id]),
    CONSTRAINT [FK_ItemCotacao_Produtos_produtoId] FOREIGN KEY ([produtoId]) REFERENCES [Produtos] ([Id])
);

CREATE INDEX [IX_ItemCotacao_cotacaoId] ON [ItemCotacao] ([cotacaoId]);

CREATE INDEX [IX_ItemCotacao_produtoId] ON [ItemCotacao] ([produtoId]);

ALTER TABLE [PropostasItens] ADD CONSTRAINT [FK_PropostasItens_ItemCotacao_itemCotacaoId] FOREIGN KEY ([itemCotacaoId]) REFERENCES [ItemCotacao] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251113030513_CorrigirDadosFinal', N'9.0.0');

ALTER TABLE [ItemCotacao] DROP CONSTRAINT [FK_ItemCotacao_Cotacoes_cotacaoId];

ALTER TABLE [ItemCotacao] DROP CONSTRAINT [FK_ItemCotacao_Produtos_produtoId];

ALTER TABLE [PropostasItens] DROP CONSTRAINT [FK_PropostasItens_ItemCotacao_itemCotacaoId];

ALTER TABLE [ItemCotacao] DROP CONSTRAINT [PK_ItemCotacao];

EXEC sp_rename N'[ItemCotacao]', N'ItensCotacao', 'OBJECT';

EXEC sp_rename N'[ItensCotacao].[IX_ItemCotacao_produtoId]', N'IX_ItensCotacao_produtoId', 'INDEX';

EXEC sp_rename N'[ItensCotacao].[IX_ItemCotacao_cotacaoId]', N'IX_ItensCotacao_cotacaoId', 'INDEX';

ALTER TABLE [ItensCotacao] ADD CONSTRAINT [PK_ItensCotacao] PRIMARY KEY ([Id]);

ALTER TABLE [ItensCotacao] ADD CONSTRAINT [FK_ItensCotacao_Cotacoes_cotacaoId] FOREIGN KEY ([cotacaoId]) REFERENCES [Cotacoes] ([Id]);

ALTER TABLE [ItensCotacao] ADD CONSTRAINT [FK_ItensCotacao_Produtos_produtoId] FOREIGN KEY ([produtoId]) REFERENCES [Produtos] ([Id]);

ALTER TABLE [PropostasItens] ADD CONSTRAINT [FK_PropostasItens_ItensCotacao_itemCotacaoId] FOREIGN KEY ([itemCotacaoId]) REFERENCES [ItensCotacao] ([Id]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251113034349_CorrigirDadosFinal2', N'9.0.0');

ALTER TABLE [Cotacoes] DROP CONSTRAINT [FK_Cotacoes_Produtos_produtoId];

DROP INDEX [IX_Cotacoes_produtoId] ON [Cotacoes];

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Cotacoes]') AND [c].[name] = N'idProduto');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Cotacoes] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [Cotacoes] DROP COLUMN [idProduto];

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Cotacoes]') AND [c].[name] = N'produtoId');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Cotacoes] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [Cotacoes] DROP COLUMN [produtoId];

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251122011821_AjusteCotacao', N'9.0.0');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251122033155_AjusteSenhaHash', N'9.0.0');

ALTER TABLE [ItensCotacao] DROP CONSTRAINT [FK_ItensCotacao_Cotacoes_cotacaoId];

ALTER TABLE [ItensCotacao] DROP CONSTRAINT [FK_ItensCotacao_Produtos_produtoId];

ALTER TABLE [PropostasItens] DROP CONSTRAINT [FK_PropostasItens_Fornecedores_fornecedorId];

ALTER TABLE [PropostasItens] DROP CONSTRAINT [FK_PropostasItens_ItensCotacao_itemCotacaoId];

DROP INDEX [IX_PropostasItens_fornecedorId] ON [PropostasItens];

DROP INDEX [IX_PropostasItens_itemCotacaoId] ON [PropostasItens];

DROP INDEX [IX_ItensCotacao_cotacaoId] ON [ItensCotacao];

DROP INDEX [IX_ItensCotacao_produtoId] ON [ItensCotacao];

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PropostasItens]') AND [c].[name] = N'fornecedorId');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [PropostasItens] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [PropostasItens] DROP COLUMN [fornecedorId];

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PropostasItens]') AND [c].[name] = N'itemCotacaoId');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [PropostasItens] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [PropostasItens] DROP COLUMN [itemCotacaoId];

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ItensCotacao]') AND [c].[name] = N'cotacaoId');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [ItensCotacao] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [ItensCotacao] DROP COLUMN [cotacaoId];

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ItensCotacao]') AND [c].[name] = N'produtoId');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [ItensCotacao] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [ItensCotacao] DROP COLUMN [produtoId];

CREATE INDEX [IX_PropostasItens_idFornecedor] ON [PropostasItens] ([idFornecedor]);

CREATE INDEX [IX_PropostasItens_idItemCotacao] ON [PropostasItens] ([idItemCotacao]);

CREATE INDEX [IX_ItensCotacao_idCotacao] ON [ItensCotacao] ([idCotacao]);

CREATE INDEX [IX_ItensCotacao_idProduto] ON [ItensCotacao] ([idProduto]);

ALTER TABLE [ItensCotacao] ADD CONSTRAINT [FK_ItensCotacao_Cotacoes_idCotacao] FOREIGN KEY ([idCotacao]) REFERENCES [Cotacoes] ([Id]) ON DELETE CASCADE;

ALTER TABLE [ItensCotacao] ADD CONSTRAINT [FK_ItensCotacao_Produtos_idProduto] FOREIGN KEY ([idProduto]) REFERENCES [Produtos] ([Id]) ON DELETE CASCADE;

ALTER TABLE [PropostasItens] ADD CONSTRAINT [FK_PropostasItens_Fornecedores_idFornecedor] FOREIGN KEY ([idFornecedor]) REFERENCES [Fornecedores] ([Id]) ON DELETE CASCADE;

ALTER TABLE [PropostasItens] ADD CONSTRAINT [FK_PropostasItens_ItensCotacao_idItemCotacao] FOREIGN KEY ([idItemCotacao]) REFERENCES [ItensCotacao] ([Id]) ON DELETE CASCADE;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251122045621_AjusteChavesEstrangeiras', N'9.0.0');

COMMIT;
GO

