CREATE TABLE [AccountingEntries] (
    [EntryId] nvarchar(450) NOT NULL,
    [Date] datetime2 NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Debit] decimal(18,2) NOT NULL,
    [Credit] decimal(18,2) NOT NULL,
    [Balance] decimal(18,2) NOT NULL,
    [Reference] nvarchar(max) NOT NULL,
    [Account] nvarchar(max) NOT NULL,
    [IsReconciled] bit NOT NULL,
    CONSTRAINT [PK_AccountingEntries] PRIMARY KEY ([EntryId])
);
GO


CREATE TABLE [Categories] (
    [CategoryId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [ParentCategoryId] int NULL,
    [IsActive] bit NOT NULL,
    [DisplayOrder] int NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
);
GO


CREATE TABLE [Customers] (
    [CustomerId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Company] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [Province] nvarchar(max) NOT NULL,
    [PostalCode] nvarchar(max) NOT NULL,
    [Country] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastContactDate] datetime2 NULL,
    [Notes] nvarchar(max) NOT NULL,
    [TotalPurchases] decimal(18,2) NOT NULL,
    [TotalOrders] int NOT NULL,
    [Rating] int NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
);
GO


CREATE TABLE [Expenses] (
    [ExpenseId] nvarchar(450) NOT NULL,
    [Date] datetime2 NOT NULL,
    [Category] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [PaymentMethod] nvarchar(max) NOT NULL,
    [Supplier] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NOT NULL,
    [ReceiptNumber] nvarchar(max) NOT NULL,
    [Reference] nvarchar(max) NOT NULL,
    [IsRecurring] bit NOT NULL,
    CONSTRAINT [PK_Expenses] PRIMARY KEY ([ExpenseId])
);
GO


CREATE TABLE [MarketingCampaigns] (
    [CampaignId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NULL,
    [Budget] decimal(18,2) NOT NULL,
    [ActualCost] decimal(18,2) NOT NULL,
    [TargetAudience] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [ExpectedRevenue] decimal(18,2) NOT NULL,
    [ActualRevenue] decimal(18,2) NOT NULL,
    [Channel] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [Results] nvarchar(max) NOT NULL,
    [ROI] decimal(18,2) NOT NULL,
    [LeadsGenerated] int NOT NULL,
    [ConversionsAchieved] int NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    [TargetCustomers] nvarchar(max) NOT NULL,
    [TotalSent] int NOT NULL,
    [TotalResponses] int NOT NULL,
    CONSTRAINT [PK_MarketingCampaigns] PRIMARY KEY ([CampaignId])
);
GO


CREATE TABLE [Payments] (
    [PaymentId] int NOT NULL IDENTITY,
    [Date] datetime2 NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [PaymentMethod] nvarchar(max) NOT NULL,
    [Reference] nvarchar(max) NOT NULL,
    [CustomerName] nvarchar(max) NOT NULL,
    [InvoiceNumber] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NOT NULL,
    [TransactionId] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId])
);
GO


CREATE TABLE [PurchaseOrders] (
    [PurchaseOrderId] int NOT NULL IDENTITY,
    [OrderId] nvarchar(max) NOT NULL,
    [OrderNumber] nvarchar(max) NOT NULL,
    [OrderDate] datetime2 NOT NULL,
    [SupplierId] int NOT NULL,
    [SupplierName] nvarchar(max) NOT NULL,
    [SupplierContact] nvarchar(max) NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    [TPS] decimal(18,2) NOT NULL,
    [TVQ] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [ExpectedDeliveryDate] datetime2 NULL,
    [ActualDeliveryDate] datetime2 NULL,
    [Notes] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_PurchaseOrders] PRIMARY KEY ([PurchaseOrderId])
);
GO


CREATE TABLE [StockMovements] (
    [MovementId] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [ProductName] nvarchar(max) NOT NULL,
    [Date] datetime2 NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Quantity] int NOT NULL,
    [Reference] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NOT NULL,
    [UserId] int NOT NULL,
    [UserName] nvarchar(max) NOT NULL,
    [StockBefore] int NOT NULL,
    [StockAfter] int NOT NULL,
    CONSTRAINT [PK_StockMovements] PRIMARY KEY ([MovementId])
);
GO


CREATE TABLE [Suppliers] (
    [SupplierId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [ContactPerson] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [City] nvarchar(max) NOT NULL,
    [Country] nvarchar(max) NOT NULL,
    [PaymentTerms] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierId])
);
GO


CREATE TABLE [TaxConfigurations] (
    [TaxId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Rate] decimal(18,2) NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [ApplicableFrom] datetime2 NULL,
    [ApplicableTo] datetime2 NULL,
    [Description] nvarchar(max) NOT NULL,
    [IsDefault] bit NOT NULL,
    CONSTRAINT [PK_TaxConfigurations] PRIMARY KEY ([TaxId])
);
GO


CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [Username] nvarchar(max) NOT NULL,
    [PasswordHash] nvarchar(max) NOT NULL,
    [FirstName] nvarchar(max) NOT NULL,
    [LastName] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastLoginDate] datetime2 NULL,
    [Department] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId])
);
GO


CREATE TABLE [Warehouses] (
    [WarehouseId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [LocationCode] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Warehouses] PRIMARY KEY ([WarehouseId])
);
GO


CREATE TABLE [CustomerInteractions] (
    [InteractionId] int NOT NULL IDENTITY,
    [CustomerId] int NOT NULL,
    [CustomerName] nvarchar(max) NOT NULL,
    [Date] datetime2 NOT NULL,
    [Type] nvarchar(max) NOT NULL,
    [Subject] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NOT NULL,
    [DocumentPath] nvarchar(max) NOT NULL,
    [Rating] int NULL,
    [FollowUpDate] datetime2 NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedBy] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_CustomerInteractions] PRIMARY KEY ([InteractionId]),
    CONSTRAINT [FK_CustomerInteractions_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Sales] (
    [SaleId] nvarchar(450) NOT NULL,
    [Date] datetime2 NOT NULL,
    [CustomerName] nvarchar(max) NOT NULL,
    [Subtotal] decimal(18,2) NOT NULL,
    [Tax] decimal(18,2) NOT NULL,
    [Total] decimal(18,2) NOT NULL,
    [PaymentStatus] nvarchar(max) NOT NULL,
    [PaymentMethod] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NOT NULL,
    [DeliveryDate] datetime2 NULL,
    [OrderStatus] nvarchar(max) NOT NULL,
    [CustomerId] int NULL,
    CONSTRAINT [PK_Sales] PRIMARY KEY ([SaleId]),
    CONSTRAINT [FK_Sales_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId])
);
GO


CREATE TABLE [ShoppingCarts] (
    [CartId] nvarchar(450) NOT NULL,
    [CustomerId] int NULL,
    [DateCreated] datetime2 NOT NULL,
    CONSTRAINT [PK_ShoppingCarts] PRIMARY KEY ([CartId]),
    CONSTRAINT [FK_ShoppingCarts_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId])
);
GO


CREATE TABLE [PurchaseOrderItem] (
    [PurchaseOrderItemId] int NOT NULL IDENTITY,
    [PurchaseOrderId] int NOT NULL,
    [ProductId] int NOT NULL,
    [ProductSku] nvarchar(max) NOT NULL,
    [ProductName] nvarchar(max) NOT NULL,
    [Quantity] int NOT NULL,
    [UnitCost] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_PurchaseOrderItem] PRIMARY KEY ([PurchaseOrderItemId]),
    CONSTRAINT [FK_PurchaseOrderItem_PurchaseOrders_PurchaseOrderId] FOREIGN KEY ([PurchaseOrderId]) REFERENCES [PurchaseOrders] ([PurchaseOrderId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Products] (
    [ProductId] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [SKU] nvarchar(max) NOT NULL,
    [CategoryId] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [Cost] decimal(18,2) NOT NULL,
    [StockQuantity] int NOT NULL,
    [MinimumStock] int NOT NULL,
    [SupplierId] int NOT NULL,
    [IsActive] bit NOT NULL,
    [ImageUrl] nvarchar(max) NULL,
    [CreatedDate] datetime2 NOT NULL,
    [LastModifiedDate] datetime2 NULL,
    [SafetyStock] int NOT NULL,
    [DeliveryLeadTimeDays] int NOT NULL,
    [SupplierCode] nvarchar(max) NOT NULL,
    [SupplierDiscount] decimal(18,2) NOT NULL,
    [WeightKg] float NOT NULL,
    [StockEntryDate] datetime2 NULL,
    [WarehouseId] int NOT NULL,
    [Quantity] int NOT NULL,
    [Threshold] int NOT NULL,
    [SalePrice] decimal(18,2) NOT NULL,
    [CostPrice] decimal(18,2) NOT NULL,
    [Status] int NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Products_Suppliers_SupplierId] FOREIGN KEY ([SupplierId]) REFERENCES [Suppliers] ([SupplierId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Products_Warehouses_WarehouseId] FOREIGN KEY ([WarehouseId]) REFERENCES [Warehouses] ([WarehouseId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Invoices] (
    [InvoiceId] int NOT NULL IDENTITY,
    [InvoiceNumber] nvarchar(max) NOT NULL,
    [InvoiceDate] datetime2 NOT NULL,
    [DueDate] datetime2 NOT NULL,
    [CustomerName] nvarchar(max) NOT NULL,
    [CustomerPhone] nvarchar(max) NOT NULL,
    [CustomerEmail] nvarchar(max) NOT NULL,
    [CustomerAddress] nvarchar(max) NOT NULL,
    [SaleId] nvarchar(450) NULL,
    [Status] nvarchar(max) NOT NULL,
    [Notes] nvarchar(max) NOT NULL,
    [CreatedDate] datetime2 NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [AmountPaid] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Invoices] PRIMARY KEY ([InvoiceId]),
    CONSTRAINT [FK_Invoices_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([SaleId])
);
GO


CREATE TABLE [SaleItems] (
    [SaleItemId] int NOT NULL IDENTITY,
    [SaleId] nvarchar(450) NOT NULL,
    [ProductSku] nvarchar(max) NOT NULL,
    [ProductName] nvarchar(max) NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] int NOT NULL,
    [UnitPrice] decimal(18,2) NOT NULL,
    [Discount] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_SaleItems] PRIMARY KEY ([SaleItemId]),
    CONSTRAINT [FK_SaleItems_Sales_SaleId] FOREIGN KEY ([SaleId]) REFERENCES [Sales] ([SaleId]) ON DELETE CASCADE
);
GO


CREATE TABLE [ShoppingCartItems] (
    [ItemId] int NOT NULL IDENTITY,
    [CartId] nvarchar(max) NOT NULL,
    [ShoppingCartCartId] nvarchar(450) NULL,
    [ProductId] int NOT NULL,
    [Quantity] int NOT NULL,
    [DateCreated] datetime2 NOT NULL,
    CONSTRAINT [PK_ShoppingCartItems] PRIMARY KEY ([ItemId]),
    CONSTRAINT [FK_ShoppingCartItems_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ShoppingCartItems_ShoppingCarts_ShoppingCartCartId] FOREIGN KEY ([ShoppingCartCartId]) REFERENCES [ShoppingCarts] ([CartId])
);
GO


CREATE INDEX [IX_CustomerInteractions_CustomerId] ON [CustomerInteractions] ([CustomerId]);
GO


CREATE INDEX [IX_Invoices_SaleId] ON [Invoices] ([SaleId]);
GO


CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
GO


CREATE INDEX [IX_Products_SupplierId] ON [Products] ([SupplierId]);
GO


CREATE INDEX [IX_Products_WarehouseId] ON [Products] ([WarehouseId]);
GO


CREATE INDEX [IX_PurchaseOrderItem_PurchaseOrderId] ON [PurchaseOrderItem] ([PurchaseOrderId]);
GO


CREATE INDEX [IX_SaleItems_SaleId] ON [SaleItems] ([SaleId]);
GO


CREATE INDEX [IX_Sales_CustomerId] ON [Sales] ([CustomerId]);
GO


CREATE INDEX [IX_ShoppingCartItems_ProductId] ON [ShoppingCartItems] ([ProductId]);
GO


CREATE INDEX [IX_ShoppingCartItems_ShoppingCartCartId] ON [ShoppingCartItems] ([ShoppingCartCartId]);
GO


CREATE INDEX [IX_ShoppingCarts_CustomerId] ON [ShoppingCarts] ([CustomerId]);
GO


