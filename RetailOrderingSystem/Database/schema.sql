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
CREATE TABLE [Brands] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Brands] PRIMARY KEY ([Id])
);

CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

CREATE TABLE [Packagings] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Packagings] PRIMARY KEY ([Id])
);

CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Username] nvarchar(max) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Role] int NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);

CREATE TABLE [Products] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [StockQuantity] int NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [CategoryId] int NOT NULL,
    [BrandId] int NOT NULL,
    [PackagingId] int NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Products_Brands_BrandId] FOREIGN KEY ([BrandId]) REFERENCES [Brands] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Products_Packagings_PackagingId] FOREIGN KEY ([PackagingId]) REFERENCES [Packagings] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Orders] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [OrderDate] datetime2 NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Orders_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [OrderItems] (
    [Id] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] int NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OrderItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrderItems_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_OrderItems_OrderId] ON [OrderItems] ([OrderId]);

CREATE INDEX [IX_OrderItems_ProductId] ON [OrderItems] ([ProductId]);

CREATE INDEX [IX_Orders_UserId] ON [Orders] ([UserId]);

CREATE INDEX [IX_Products_BrandId] ON [Products] ([BrandId]);

CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);

CREATE INDEX [IX_Products_PackagingId] ON [Products] ([PackagingId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260525083830_InitialCreate', N'10.0.8');

COMMIT;
GO

BEGIN TRANSACTION;
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[Brands]'))
    SET IDENTITY_INSERT [Brands] ON;
INSERT INTO [Brands] ([Id], [Description], [Name])
VALUES (1, N'Our own brand', N'InHouse'),
(2, N'Pepsi beverages', N'PepsiCo'),
(3, N'Coke beverages', N'Coca-Cola');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[Brands]'))
    SET IDENTITY_INSERT [Brands] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([Id], [Description], [Name])
VALUES (1, N'Delicious pizzas', N'Pizza'),
(2, N'Refreshing beverages', N'Cold Drinks'),
(3, N'Fresh breads', N'Breads');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Packagings]'))
    SET IDENTITY_INSERT [Packagings] ON;
INSERT INTO [Packagings] ([Id], [Name])
VALUES (1, N'Box'),
(2, N'Bottle'),
(3, N'Can'),
(4, N'Paper Bag');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Name') AND [object_id] = OBJECT_ID(N'[Packagings]'))
    SET IDENTITY_INSERT [Packagings] OFF;

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BrandId', N'CategoryId', N'Description', N'ImageUrl', N'Name', N'PackagingId', N'Price', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
    SET IDENTITY_INSERT [Products] ON;
INSERT INTO [Products] ([Id], [BrandId], [CategoryId], [Description], [ImageUrl], [Name], [PackagingId], [Price], [StockQuantity])
VALUES (1, 1, 1, N'Classic cheese pizza', N'https://images.unsplash.com/photo-1574071318508-1cdbab80d002?w=500', N'Margherita', 1, 9.99, 100),
(2, 1, 1, N'Loaded with veggies', N'https://images.unsplash.com/photo-1604382355076-af4b0eb60143?w=500', N'Veg Supreme', 1, 12.99, 100),
(3, 1, 1, N'Farm fresh pizza', N'https://images.unsplash.com/photo-1513104890138-7c749659a591?w=500', N'Farmhouse', 1, 14.99, 100),
(4, 2, 2, N'Chilled Pepsi', N'https://images.unsplash.com/photo-1629203851122-3726ecdf080e?w=500', N'Pepsi', 2, 1.99, 200),
(5, 3, 2, N'Chilled Coke', N'https://images.unsplash.com/photo-1554866585-cd94860890b7?w=500', N'Coke', 3, 1.99, 200),
(6, 3, 2, N'Lemon lime soda', N'https://images.unsplash.com/photo-1625772299848-391b6a87d7b3?w=500', N'Sprite', 3, 1.99, 200),
(7, 1, 3, N'Freshly baked garlic bread', N'https://images.unsplash.com/photo-1573140247632-f8fd74997d5c?w=500', N'Garlic Bread', 4, 4.99, 50),
(8, 1, 3, N'Bread stuffed with cheese', N'https://images.unsplash.com/photo-1590924978713-35f939be834e?w=500', N'Cheese Bread', 4, 5.99, 50),
(9, 1, 3, N'Healthy brown bread', N'https://images.unsplash.com/photo-1509440159596-0249088772ff?w=500', N'Brown Bread', 4, 3.99, 50);
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BrandId', N'CategoryId', N'Description', N'ImageUrl', N'Name', N'PackagingId', N'Price', N'StockQuantity') AND [object_id] = OBJECT_ID(N'[Products]'))
    SET IDENTITY_INSERT [Products] OFF;

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260525084201_SeedData', N'10.0.8');

COMMIT;
GO

