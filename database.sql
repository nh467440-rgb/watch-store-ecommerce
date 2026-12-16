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
GO

CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Categories] (
    [CategoryId] int NOT NULL IDENTITY,
    [CategoryName] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
);
GO

CREATE TABLE [ContactInfos] (
    [Id] int NOT NULL IDENTITY,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Address] nvarchar(max) NOT NULL,
    [SystemEmail] nvarchar(max) NOT NULL,
    [SystemEmailPassword] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ContactInfos] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [ContactMessages] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Message] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [IsRead] bit NOT NULL,
    [Reply] nvarchar(max) NULL,
    [IsReplied] bit NOT NULL,
    CONSTRAINT [PK_ContactMessages] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Orders] (
    [OrderId] int NOT NULL IDENTITY,
    [CustomerName] nvarchar(100) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [Phone] nvarchar(max) NOT NULL,
    [Address] nvarchar(200) NOT NULL,
    [OrderDate] datetime2 NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId])
);
GO

CREATE TABLE [ProductAttributes] (
    [AttributeId] int NOT NULL IDENTITY,
    [AttributeName] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ProductAttributes] PRIMARY KEY ([AttributeId])
);
GO

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(128) NOT NULL,
    [ProviderKey] nvarchar(128) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(128) NOT NULL,
    [Name] nvarchar(128) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);
GO

CREATE TABLE [Products] (
    [ProductId] int NOT NULL IDENTITY,
    [Name] nvarchar(150) NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [Quantity] int NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [CategoryId] int NOT NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
    CONSTRAINT [FK_Products_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProductAttributeValues] (
    [ValueId] int NOT NULL IDENTITY,
    [ValueName] nvarchar(max) NOT NULL,
    [AttributeId] int NOT NULL,
    [DefaultPrice] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_ProductAttributeValues] PRIMARY KEY ([ValueId]),
    CONSTRAINT [FK_ProductAttributeValues_ProductAttributes_AttributeId] FOREIGN KEY ([AttributeId]) REFERENCES [ProductAttributes] ([AttributeId]) ON DELETE CASCADE
);
GO

CREATE TABLE [OrderDetails] (
    [OrderDetailId] int NOT NULL IDENTITY,
    [OrderId] int NOT NULL,
    [ProductId] int NOT NULL,
    [Quantity] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([OrderDetailId]),
    CONSTRAINT [FK_OrderDetails_Orders_OrderId] FOREIGN KEY ([OrderId]) REFERENCES [Orders] ([OrderId]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderDetails_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProductImages] (
    [ImageId] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_ProductImages] PRIMARY KEY ([ImageId]),
    CONSTRAINT [FK_ProductImages_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProductVariants] (
    [VariantId] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [SKU] nvarchar(max) NULL,
    [StockQuantity] int NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_ProductVariants] PRIMARY KEY ([VariantId]),
    CONSTRAINT [FK_ProductVariants_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
);
GO

CREATE TABLE [Carts] (
    [CartId] int NOT NULL IDENTITY,
    [UserId] nvarchar(max) NOT NULL,
    [ProductId] int NOT NULL,
    [VariantId] int NULL,
    [Quantity] int NOT NULL,
    CONSTRAINT [PK_Carts] PRIMARY KEY ([CartId]),
    CONSTRAINT [FK_Carts_ProductVariants_VariantId] FOREIGN KEY ([VariantId]) REFERENCES [ProductVariants] ([VariantId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Carts_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
);
GO

CREATE TABLE [ProductVariantValues] (
    [VariantId] int NOT NULL,
    [ValueId] int NOT NULL,
    CONSTRAINT [PK_ProductVariantValues] PRIMARY KEY ([VariantId], [ValueId]),
    CONSTRAINT [FK_ProductVariantValues_ProductAttributeValues_ValueId] FOREIGN KEY ([ValueId]) REFERENCES [ProductAttributeValues] ([ValueId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductVariantValues_ProductVariants_VariantId] FOREIGN KEY ([VariantId]) REFERENCES [ProductVariants] ([VariantId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);
GO

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;
GO

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);
GO

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);
GO

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);
GO

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;
GO

CREATE INDEX [IX_Carts_ProductId] ON [Carts] ([ProductId]);
GO

CREATE INDEX [IX_Carts_VariantId] ON [Carts] ([VariantId]);
GO

CREATE INDEX [IX_OrderDetails_OrderId] ON [OrderDetails] ([OrderId]);
GO

CREATE INDEX [IX_OrderDetails_ProductId] ON [OrderDetails] ([ProductId]);
GO

CREATE INDEX [IX_ProductAttributeValues_AttributeId] ON [ProductAttributeValues] ([AttributeId]);
GO

CREATE INDEX [IX_ProductImages_ProductId] ON [ProductImages] ([ProductId]);
GO

CREATE INDEX [IX_Products_CategoryId] ON [Products] ([CategoryId]);
GO

CREATE INDEX [IX_ProductVariants_ProductId] ON [ProductVariants] ([ProductId]);
GO

CREATE INDEX [IX_ProductVariantValues_ValueId] ON [ProductVariantValues] ([ValueId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260319142635_Init', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Coupons] (
    [Id] int NOT NULL IDENTITY,
    [Code] nvarchar(max) NOT NULL,
    [DiscountPercent] int NULL,
    [DiscountAmount] decimal(18,2) NULL,
    [Quantity] int NOT NULL,
    [MinOrderValue] decimal(18,2) NOT NULL,
    [ExpiryDate] datetime2 NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Coupons] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [CouponUsages] (
    [Id] int NOT NULL IDENTITY,
    [CouponId] int NOT NULL,
    [UserId] nvarchar(max) NOT NULL,
    [UsedDate] datetime2 NOT NULL,
    CONSTRAINT [PK_CouponUsages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_CouponUsages_Coupons_CouponId] FOREIGN KEY ([CouponId]) REFERENCES [Coupons] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_CouponUsages_CouponId] ON [CouponUsages] ([CouponId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260320004343_AddCoupon', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Coupons] ADD [DiscountType] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Coupons] ADD [StartDate] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260320131416_AddCouponFields', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [ContactInfos] ADD [BankAccount] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [ContactInfos] ADD [BankName] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [ContactInfos] ADD [City] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [ContactInfos] ADD [PaymentMethod] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [ContactInfos] ADD [ShopName] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260320153026_AddPaymentAndShop', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AspNetUsers] ADD [Address] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [AspNetUsers] ADD [Avatar] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [AspNetUsers] ADD [FullName] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321023048_UpdateApplicationUser', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [ShippingFees] (
    [Id] int NOT NULL IDENTITY,
    [City] nvarchar(max) NOT NULL,
    [Fee] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_ShippingFees] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321041306_AddShippingFee', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [ShippingFees] ADD [Region] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321044558_AddRegionToShippingFee', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Coupons] ADD [Description] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321062444_UpdateCouponTable', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Orders] ADD [UserId] nvarchar(450) NOT NULL DEFAULT N'';
GO

CREATE INDEX [IX_Orders_UserId] ON [Orders] ([UserId]);
GO

ALTER TABLE [Orders] ADD CONSTRAINT [FK_Orders_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321073140_UpdateOrder_AddUserIdAndFields', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321092233_AddShippingRegionCityToUsers', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [AspNetUsers] ADD [ShippingCity] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [AspNetUsers] ADD [ShippingRegion] nvarchar(max) NOT NULL DEFAULT N'';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260321094307_AddRegisterShippingFields', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var0 sysname;
SELECT @var0 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'CustomerName');
IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var0 + '];');
ALTER TABLE [Orders] ALTER COLUMN [CustomerName] nvarchar(max) NOT NULL;
GO

DECLARE @var1 sysname;
SELECT @var1 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Address');
IF @var1 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var1 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Address] nvarchar(max) NOT NULL;
GO

ALTER TABLE [Orders] ADD [OrderCode] nvarchar(max) NOT NULL DEFAULT N'';
GO

ALTER TABLE [Orders] ADD [PaymentMethod] nvarchar(max) NULL;
GO

ALTER TABLE [Orders] ADD [ShippingCity] nvarchar(max) NULL;
GO

ALTER TABLE [Orders] ADD [ShippingFee] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

ALTER TABLE [Orders] ADD [ShippingRegion] nvarchar(max) NULL;
GO

ALTER TABLE [Orders] ADD [Subtotal] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260322044552_UpdateOrderTable', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [ContactInfos] ADD [AdminEmail] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260323061416_AddAdminEmailToContactInfo', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [UserCoupons] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [CouponId] int NOT NULL,
    [CollectedAt] datetime2 NOT NULL,
    [IsUsed] bit NOT NULL,
    [UsedAt] datetime2 NULL,
    CONSTRAINT [PK_UserCoupons] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_UserCoupons_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_UserCoupons_Coupons_CouponId] FOREIGN KEY ([CouponId]) REFERENCES [Coupons] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_UserCoupons_CouponId] ON [UserCoupons] ([CouponId]);
GO

CREATE UNIQUE INDEX [IX_UserCoupons_UserId_CouponId] ON [UserCoupons] ([UserId], [CouponId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260323145800_AddUserCoupon', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [Orders] ADD [CouponCode] nvarchar(max) NULL;
GO

ALTER TABLE [Orders] ADD [DiscountAmount] decimal(18,2) NOT NULL DEFAULT 0.0;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260323154154_AddDiscountAmountAndCouponCodeToOrder', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260323154742_AddOrderCouponFields', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [ContactMessages] ADD [RepliedAt] datetime2 NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324011132_AddRepliedAtToContactMessage', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [ContactInfos] ADD [FacebookLink] nvarchar(max) NULL;
GO

ALTER TABLE [ContactInfos] ADD [FloatingEmail] nvarchar(max) NULL;
GO

ALTER TABLE [ContactInfos] ADD [FloatingPhone] nvarchar(max) NULL;
GO

ALTER TABLE [ContactInfos] ADD [MessengerLink] nvarchar(max) NULL;
GO

ALTER TABLE [ContactInfos] ADD [ZaloLink] nvarchar(max) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324021557_AddFloatingContactFieldsToContactInfo', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [NewsSections] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(150) NOT NULL,
    [Slug] nvarchar(160) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_NewsSections] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [NewsTags] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Slug] nvarchar(120) NOT NULL,
    CONSTRAINT [PK_NewsTags] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [NewsPosts] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(250) NOT NULL,
    [Slug] nvarchar(260) NOT NULL,
    [Summary] nvarchar(500) NULL,
    [Content] nvarchar(max) NOT NULL,
    [Thumbnail] nvarchar(255) NULL,
    [NewsSectionId] int NOT NULL,
    [Status] nvarchar(30) NOT NULL,
    [IsVisible] bit NOT NULL,
    [PublishedAt] datetime2 NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_NewsPosts] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_NewsPosts_NewsSections_NewsSectionId] FOREIGN KEY ([NewsSectionId]) REFERENCES [NewsSections] ([Id]) ON DELETE NO ACTION
);
GO

CREATE TABLE [NewsPostTags] (
    [NewsPostId] int NOT NULL,
    [NewsTagId] int NOT NULL,
    CONSTRAINT [PK_NewsPostTags] PRIMARY KEY ([NewsPostId], [NewsTagId]),
    CONSTRAINT [FK_NewsPostTags_NewsPosts_NewsPostId] FOREIGN KEY ([NewsPostId]) REFERENCES [NewsPosts] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_NewsPostTags_NewsTags_NewsTagId] FOREIGN KEY ([NewsTagId]) REFERENCES [NewsTags] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_NewsPosts_NewsSectionId] ON [NewsPosts] ([NewsSectionId]);
GO

CREATE INDEX [IX_NewsPostTags_NewsTagId] ON [NewsPostTags] ([NewsTagId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324054649_AddNewsTables', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [ProductReviews] (
    [ReviewId] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [Rating] int NOT NULL,
    [Comment] nvarchar(1000) NOT NULL,
    [UserName] nvarchar(100) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ProductReviews] PRIMARY KEY ([ReviewId]),
    CONSTRAINT [FK_ProductReviews_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ProductReviews_ProductId] ON [ProductReviews] ([ProductId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324141440_AddProductReview', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [ProductReviews] ADD [IsVerifiedPurchase] bit NOT NULL DEFAULT CAST(0 AS bit);
GO

ALTER TABLE [ProductReviews] ADD [UpdatedAt] datetime2 NULL;
GO

ALTER TABLE [ProductReviews] ADD [UserId] nvarchar(max) NOT NULL DEFAULT N'';
GO

CREATE TABLE [ProductComments] (
    [CommentId] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [UserId] nvarchar(max) NOT NULL,
    [UserName] nvarchar(100) NOT NULL,
    [Content] nvarchar(1000) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ProductComments] PRIMARY KEY ([CommentId]),
    CONSTRAINT [FK_ProductComments_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ProductComments_ProductId] ON [ProductComments] ([ProductId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260324144012_AddProductReviewAndComment', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [ProductDiscounts] (
    [DiscountId] int NOT NULL IDENTITY,
    [ProductId] int NOT NULL,
    [VariantId] int NULL,
    [DiscountType] nvarchar(20) NOT NULL,
    [DiscountValue] decimal(18,2) NOT NULL,
    [StartDate] datetime2 NOT NULL,
    [EndDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_ProductDiscounts] PRIMARY KEY ([DiscountId]),
    CONSTRAINT [FK_ProductDiscounts_ProductVariants_VariantId] FOREIGN KEY ([VariantId]) REFERENCES [ProductVariants] ([VariantId]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ProductDiscounts_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ProductDiscounts_ProductId] ON [ProductDiscounts] ([ProductId]);
GO

CREATE INDEX [IX_ProductDiscounts_VariantId] ON [ProductDiscounts] ([VariantId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260325010449_AddProductDiscount', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [FavoriteProducts] (
    [FavoriteProductId] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ProductId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_FavoriteProducts] PRIMARY KEY ([FavoriteProductId]),
    CONSTRAINT [FK_FavoriteProducts_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([ProductId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_FavoriteProducts_ProductId] ON [FavoriteProducts] ([ProductId]);
GO

CREATE UNIQUE INDEX [IX_FavoriteProducts_UserId_ProductId] ON [FavoriteProducts] ([UserId], [ProductId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260325031911_AddFavoriteProducts', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Banners] (
    [BannerId] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [LinkUrl] nvarchar(500) NULL,
    [ImageUrl] nvarchar(500) NOT NULL,
    [DisplayOrder] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Banners] PRIMARY KEY ([BannerId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260325052154_AddBanner', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var2 sysname;
SELECT @var2 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Banners]') AND [c].[name] = N'CreatedAt');
IF @var2 IS NOT NULL EXEC(N'ALTER TABLE [Banners] DROP CONSTRAINT [' + @var2 + '];');
ALTER TABLE [Banners] DROP COLUMN [CreatedAt];
GO

DECLARE @var3 sysname;
SELECT @var3 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Banners]') AND [c].[name] = N'Title');
IF @var3 IS NOT NULL EXEC(N'ALTER TABLE [Banners] DROP CONSTRAINT [' + @var3 + '];');
ALTER TABLE [Banners] ALTER COLUMN [Title] nvarchar(150) NOT NULL;
GO

DECLARE @var4 sysname;
SELECT @var4 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Banners]') AND [c].[name] = N'LinkUrl');
IF @var4 IS NOT NULL EXEC(N'ALTER TABLE [Banners] DROP CONSTRAINT [' + @var4 + '];');
ALTER TABLE [Banners] ALTER COLUMN [LinkUrl] nvarchar(300) NULL;
GO

DECLARE @var5 sysname;
SELECT @var5 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Banners]') AND [c].[name] = N'ImageUrl');
IF @var5 IS NOT NULL EXEC(N'ALTER TABLE [Banners] DROP CONSTRAINT [' + @var5 + '];');
ALTER TABLE [Banners] ALTER COLUMN [ImageUrl] nvarchar(max) NOT NULL;
GO

ALTER TABLE [Banners] ADD [ButtonText] nvarchar(50) NULL;
GO

ALTER TABLE [Banners] ADD [Description] nvarchar(500) NULL;
GO

ALTER TABLE [Banners] ADD [Subtitle] nvarchar(100) NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260325081924_AddCreatedAtToBanner', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var6 sysname;
SELECT @var6 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Banners]') AND [c].[name] = N'ImageUrl');
IF @var6 IS NOT NULL EXEC(N'ALTER TABLE [Banners] DROP CONSTRAINT [' + @var6 + '];');
ALTER TABLE [Banners] ALTER COLUMN [ImageUrl] nvarchar(max) NULL;
GO

ALTER TABLE [AspNetUsers] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260325152108_AddCreatedAtToApplicationUser', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [AboutPages] (
    [AboutPageId] int NOT NULL IDENTITY,
    [MainTitle] nvarchar(200) NOT NULL,
    [SubTitle] nvarchar(200) NULL,
    [Content] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_AboutPages] PRIMARY KEY ([AboutPageId])
);
GO

CREATE TABLE [AboutPageImages] (
    [AboutPageImageId] int NOT NULL IDENTITY,
    [AboutPageId] int NOT NULL,
    [ImageUrl] nvarchar(500) NOT NULL,
    [DisplayOrder] int NOT NULL,
    CONSTRAINT [PK_AboutPageImages] PRIMARY KEY ([AboutPageImageId]),
    CONSTRAINT [FK_AboutPageImages_AboutPages_AboutPageId] FOREIGN KEY ([AboutPageId]) REFERENCES [AboutPages] ([AboutPageId]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_AboutPageImages_AboutPageId] ON [AboutPageImages] ([AboutPageId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260326050319_AddAboutPage', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [PopupSettings] (
    [PopupSettingId] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [ButtonText] nvarchar(100) NOT NULL,
    [ButtonLink] nvarchar(300) NOT NULL,
    [ImageUrl] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_PopupSettings] PRIMARY KEY ([PopupSettingId])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260326053254_AddPopupSetting', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [ShippingFees] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [ShippingFees] ADD [CreatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [ShippingFees] ADD [UpdatedAt] datetime2 NULL;
GO

ALTER TABLE [ShippingFees] ADD [UpdatedByUserId] nvarchar(450) NULL;
GO

DECLARE @var7 sysname;
SELECT @var7 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PopupSettings]') AND [c].[name] = N'ButtonText');
IF @var7 IS NOT NULL EXEC(N'ALTER TABLE [PopupSettings] DROP CONSTRAINT [' + @var7 + '];');
ALTER TABLE [PopupSettings] ALTER COLUMN [ButtonText] nvarchar(100) NULL;
GO

DECLARE @var8 sysname;
SELECT @var8 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[PopupSettings]') AND [c].[name] = N'ButtonLink');
IF @var8 IS NOT NULL EXEC(N'ALTER TABLE [PopupSettings] DROP CONSTRAINT [' + @var8 + '];');
ALTER TABLE [PopupSettings] ALTER COLUMN [ButtonLink] nvarchar(300) NULL;
GO

ALTER TABLE [PopupSettings] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [PopupSettings] ADD [CreatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [PopupSettings] ADD [UpdatedAt] datetime2 NULL;
GO

ALTER TABLE [PopupSettings] ADD [UpdatedByUserId] nvarchar(450) NULL;
GO

DECLARE @var9 sysname;
SELECT @var9 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'SystemEmailPassword');
IF @var9 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var9 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [SystemEmailPassword] nvarchar(max) NULL;
GO

DECLARE @var10 sysname;
SELECT @var10 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'SystemEmail');
IF @var10 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var10 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [SystemEmail] nvarchar(max) NULL;
GO

DECLARE @var11 sysname;
SELECT @var11 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'ShopName');
IF @var11 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var11 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [ShopName] nvarchar(max) NULL;
GO

DECLARE @var12 sysname;
SELECT @var12 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'PaymentMethod');
IF @var12 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var12 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [PaymentMethod] nvarchar(max) NULL;
GO

DECLARE @var13 sysname;
SELECT @var13 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'City');
IF @var13 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var13 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [City] nvarchar(max) NULL;
GO

DECLARE @var14 sysname;
SELECT @var14 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'BankName');
IF @var14 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var14 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [BankName] nvarchar(max) NULL;
GO

DECLARE @var15 sysname;
SELECT @var15 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'BankAccount');
IF @var15 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var15 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [BankAccount] nvarchar(max) NULL;
GO

ALTER TABLE [ContactInfos] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [ContactInfos] ADD [CreatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [ContactInfos] ADD [UpdatedAt] datetime2 NULL;
GO

ALTER TABLE [ContactInfos] ADD [UpdatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [Banners] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [Banners] ADD [CreatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [Banners] ADD [UpdatedAt] datetime2 NULL;
GO

ALTER TABLE [Banners] ADD [UpdatedByUserId] nvarchar(450) NULL;
GO

CREATE INDEX [IX_ShippingFees_CreatedByUserId] ON [ShippingFees] ([CreatedByUserId]);
GO

CREATE INDEX [IX_ShippingFees_UpdatedByUserId] ON [ShippingFees] ([UpdatedByUserId]);
GO

CREATE INDEX [IX_PopupSettings_CreatedByUserId] ON [PopupSettings] ([CreatedByUserId]);
GO

CREATE INDEX [IX_PopupSettings_UpdatedByUserId] ON [PopupSettings] ([UpdatedByUserId]);
GO

CREATE INDEX [IX_ContactInfos_CreatedByUserId] ON [ContactInfos] ([CreatedByUserId]);
GO

CREATE INDEX [IX_ContactInfos_UpdatedByUserId] ON [ContactInfos] ([UpdatedByUserId]);
GO

CREATE INDEX [IX_Banners_CreatedByUserId] ON [Banners] ([CreatedByUserId]);
GO

CREATE INDEX [IX_Banners_UpdatedByUserId] ON [Banners] ([UpdatedByUserId]);
GO

ALTER TABLE [Banners] ADD CONSTRAINT [FK_Banners_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [Banners] ADD CONSTRAINT [FK_Banners_AspNetUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [ContactInfos] ADD CONSTRAINT [FK_ContactInfos_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [ContactInfos] ADD CONSTRAINT [FK_ContactInfos_AspNetUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [PopupSettings] ADD CONSTRAINT [FK_PopupSettings_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [PopupSettings] ADD CONSTRAINT [FK_PopupSettings_AspNetUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [ShippingFees] ADD CONSTRAINT [FK_ShippingFees_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [ShippingFees] ADD CONSTRAINT [FK_ShippingFees_AspNetUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260327062330_AddAdminAuditFieldsForConfigTables', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

ALTER TABLE [NewsSections] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [NewsSections] ADD [CreatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [NewsSections] ADD [UpdatedAt] datetime2 NULL;
GO

ALTER TABLE [NewsSections] ADD [UpdatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [NewsPosts] ADD [CreatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [NewsPosts] ADD [UpdatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [AboutPages] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [AboutPages] ADD [CreatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [AboutPages] ADD [UpdatedAt] datetime2 NULL;
GO

ALTER TABLE [AboutPages] ADD [UpdatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [AboutPageImages] ADD [CreatedAt] datetime2 NOT NULL DEFAULT '0001-01-01T00:00:00.0000000';
GO

ALTER TABLE [AboutPageImages] ADD [CreatedByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [AboutPageImages] ADD [UpdatedAt] datetime2 NULL;
GO

ALTER TABLE [AboutPageImages] ADD [UpdatedByUserId] nvarchar(450) NULL;
GO

CREATE INDEX [IX_NewsSections_CreatedByUserId] ON [NewsSections] ([CreatedByUserId]);
GO

CREATE INDEX [IX_NewsSections_UpdatedByUserId] ON [NewsSections] ([UpdatedByUserId]);
GO

CREATE INDEX [IX_NewsPosts_CreatedByUserId] ON [NewsPosts] ([CreatedByUserId]);
GO

CREATE INDEX [IX_NewsPosts_UpdatedByUserId] ON [NewsPosts] ([UpdatedByUserId]);
GO

CREATE INDEX [IX_AboutPages_CreatedByUserId] ON [AboutPages] ([CreatedByUserId]);
GO

CREATE INDEX [IX_AboutPages_UpdatedByUserId] ON [AboutPages] ([UpdatedByUserId]);
GO

CREATE INDEX [IX_AboutPageImages_CreatedByUserId] ON [AboutPageImages] ([CreatedByUserId]);
GO

CREATE INDEX [IX_AboutPageImages_UpdatedByUserId] ON [AboutPageImages] ([UpdatedByUserId]);
GO

ALTER TABLE [AboutPageImages] ADD CONSTRAINT [FK_AboutPageImages_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [AboutPageImages] ADD CONSTRAINT [FK_AboutPageImages_AspNetUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [AboutPages] ADD CONSTRAINT [FK_AboutPages_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [AboutPages] ADD CONSTRAINT [FK_AboutPages_AspNetUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [NewsPosts] ADD CONSTRAINT [FK_NewsPosts_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [NewsPosts] ADD CONSTRAINT [FK_NewsPosts_AspNetUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [NewsSections] ADD CONSTRAINT [FK_NewsSections_AspNetUsers_CreatedByUserId] FOREIGN KEY ([CreatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [NewsSections] ADD CONSTRAINT [FK_NewsSections_AspNetUsers_UpdatedByUserId] FOREIGN KEY ([UpdatedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260327064635_AddAdminAuditFieldsForNewsAndAbout', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var16 sysname;
SELECT @var16 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactMessages]') AND [c].[name] = N'Name');
IF @var16 IS NOT NULL EXEC(N'ALTER TABLE [ContactMessages] DROP CONSTRAINT [' + @var16 + '];');
ALTER TABLE [ContactMessages] ALTER COLUMN [Name] nvarchar(100) NOT NULL;
GO

DECLARE @var17 sysname;
SELECT @var17 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactMessages]') AND [c].[name] = N'Email');
IF @var17 IS NOT NULL EXEC(N'ALTER TABLE [ContactMessages] DROP CONSTRAINT [' + @var17 + '];');
ALTER TABLE [ContactMessages] ALTER COLUMN [Email] nvarchar(150) NOT NULL;
GO

ALTER TABLE [ContactMessages] ADD [ReadAt] datetime2 NULL;
GO

ALTER TABLE [ContactMessages] ADD [ReadByUserId] nvarchar(450) NULL;
GO

ALTER TABLE [ContactMessages] ADD [RepliedByUserId] nvarchar(450) NULL;
GO

CREATE INDEX [IX_ContactMessages_ReadByUserId] ON [ContactMessages] ([ReadByUserId]);
GO

CREATE INDEX [IX_ContactMessages_RepliedByUserId] ON [ContactMessages] ([RepliedByUserId]);
GO

ALTER TABLE [ContactMessages] ADD CONSTRAINT [FK_ContactMessages_AspNetUsers_ReadByUserId] FOREIGN KEY ([ReadByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

ALTER TABLE [ContactMessages] ADD CONSTRAINT [FK_ContactMessages_AspNetUsers_RepliedByUserId] FOREIGN KEY ([RepliedByUserId]) REFERENCES [AspNetUsers] ([Id]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260327065640_AddAdminHandlingFieldsForContactMessage', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var18 sysname;
SELECT @var18 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ShippingFees]') AND [c].[name] = N'Region');
IF @var18 IS NOT NULL EXEC(N'ALTER TABLE [ShippingFees] DROP CONSTRAINT [' + @var18 + '];');
ALTER TABLE [ShippingFees] ALTER COLUMN [Region] nvarchar(50) NOT NULL;
GO

DECLARE @var19 sysname;
SELECT @var19 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ShippingFees]') AND [c].[name] = N'City');
IF @var19 IS NOT NULL EXEC(N'ALTER TABLE [ShippingFees] DROP CONSTRAINT [' + @var19 + '];');
ALTER TABLE [ShippingFees] ALTER COLUMN [City] nvarchar(100) NOT NULL;
GO

DECLARE @var20 sysname;
SELECT @var20 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductVariants]') AND [c].[name] = N'SKU');
IF @var20 IS NOT NULL EXEC(N'ALTER TABLE [ProductVariants] DROP CONSTRAINT [' + @var20 + '];');
ALTER TABLE [ProductVariants] ALTER COLUMN [SKU] nvarchar(100) NULL;
GO

DECLARE @var21 sysname;
SELECT @var21 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'ImageUrl');
IF @var21 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT [' + @var21 + '];');
ALTER TABLE [Products] ALTER COLUMN [ImageUrl] nvarchar(500) NOT NULL;
GO

DECLARE @var22 sysname;
SELECT @var22 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductReviews]') AND [c].[name] = N'UserId');
IF @var22 IS NOT NULL EXEC(N'ALTER TABLE [ProductReviews] DROP CONSTRAINT [' + @var22 + '];');
ALTER TABLE [ProductReviews] ALTER COLUMN [UserId] nvarchar(450) NOT NULL;
GO

DECLARE @var23 sysname;
SELECT @var23 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductImages]') AND [c].[name] = N'ImageUrl');
IF @var23 IS NOT NULL EXEC(N'ALTER TABLE [ProductImages] DROP CONSTRAINT [' + @var23 + '];');
ALTER TABLE [ProductImages] ALTER COLUMN [ImageUrl] nvarchar(500) NOT NULL;
GO

DECLARE @var24 sysname;
SELECT @var24 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductComments]') AND [c].[name] = N'UserId');
IF @var24 IS NOT NULL EXEC(N'ALTER TABLE [ProductComments] DROP CONSTRAINT [' + @var24 + '];');
ALTER TABLE [ProductComments] ALTER COLUMN [UserId] nvarchar(450) NOT NULL;
GO

DECLARE @var25 sysname;
SELECT @var25 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductAttributeValues]') AND [c].[name] = N'ValueName');
IF @var25 IS NOT NULL EXEC(N'ALTER TABLE [ProductAttributeValues] DROP CONSTRAINT [' + @var25 + '];');
ALTER TABLE [ProductAttributeValues] ALTER COLUMN [ValueName] nvarchar(100) NOT NULL;
GO

DECLARE @var26 sysname;
SELECT @var26 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductAttributes]') AND [c].[name] = N'AttributeName');
IF @var26 IS NOT NULL EXEC(N'ALTER TABLE [ProductAttributes] DROP CONSTRAINT [' + @var26 + '];');
ALTER TABLE [ProductAttributes] ALTER COLUMN [AttributeName] nvarchar(100) NOT NULL;
GO

DECLARE @var27 sysname;
SELECT @var27 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Status');
IF @var27 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var27 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Status] nvarchar(30) NOT NULL;
GO

DECLARE @var28 sysname;
SELECT @var28 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'ShippingRegion');
IF @var28 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var28 + '];');
ALTER TABLE [Orders] ALTER COLUMN [ShippingRegion] nvarchar(100) NULL;
GO

DECLARE @var29 sysname;
SELECT @var29 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'ShippingCity');
IF @var29 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var29 + '];');
ALTER TABLE [Orders] ALTER COLUMN [ShippingCity] nvarchar(100) NULL;
GO

DECLARE @var30 sysname;
SELECT @var30 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Phone');
IF @var30 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var30 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Phone] nvarchar(20) NOT NULL;
GO

DECLARE @var31 sysname;
SELECT @var31 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'PaymentMethod');
IF @var31 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var31 + '];');
ALTER TABLE [Orders] ALTER COLUMN [PaymentMethod] nvarchar(30) NULL;
GO

DECLARE @var32 sysname;
SELECT @var32 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'OrderCode');
IF @var32 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var32 + '];');
ALTER TABLE [Orders] ALTER COLUMN [OrderCode] nvarchar(50) NOT NULL;
GO

DECLARE @var33 sysname;
SELECT @var33 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Email');
IF @var33 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var33 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Email] nvarchar(150) NOT NULL;
GO

DECLARE @var34 sysname;
SELECT @var34 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'CustomerName');
IF @var34 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var34 + '];');
ALTER TABLE [Orders] ALTER COLUMN [CustomerName] nvarchar(150) NOT NULL;
GO

DECLARE @var35 sysname;
SELECT @var35 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'CouponCode');
IF @var35 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var35 + '];');
ALTER TABLE [Orders] ALTER COLUMN [CouponCode] nvarchar(50) NULL;
GO

DECLARE @var36 sysname;
SELECT @var36 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Address');
IF @var36 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var36 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Address] nvarchar(300) NOT NULL;
GO

DECLARE @var37 sysname;
SELECT @var37 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CouponUsages]') AND [c].[name] = N'UserId');
IF @var37 IS NOT NULL EXEC(N'ALTER TABLE [CouponUsages] DROP CONSTRAINT [' + @var37 + '];');
ALTER TABLE [CouponUsages] ALTER COLUMN [UserId] nvarchar(450) NOT NULL;
GO

DECLARE @var38 sysname;
SELECT @var38 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Coupons]') AND [c].[name] = N'DiscountType');
IF @var38 IS NOT NULL EXEC(N'ALTER TABLE [Coupons] DROP CONSTRAINT [' + @var38 + '];');
ALTER TABLE [Coupons] ALTER COLUMN [DiscountType] nvarchar(30) NOT NULL;
GO

DECLARE @var39 sysname;
SELECT @var39 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Coupons]') AND [c].[name] = N'Description');
IF @var39 IS NOT NULL EXEC(N'ALTER TABLE [Coupons] DROP CONSTRAINT [' + @var39 + '];');
ALTER TABLE [Coupons] ALTER COLUMN [Description] nvarchar(500) NULL;
GO

DECLARE @var40 sysname;
SELECT @var40 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Coupons]') AND [c].[name] = N'Code');
IF @var40 IS NOT NULL EXEC(N'ALTER TABLE [Coupons] DROP CONSTRAINT [' + @var40 + '];');
ALTER TABLE [Coupons] ALTER COLUMN [Code] nvarchar(50) NOT NULL;
GO

DECLARE @var41 sysname;
SELECT @var41 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'ZaloLink');
IF @var41 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var41 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [ZaloLink] nvarchar(500) NULL;
GO

DECLARE @var42 sysname;
SELECT @var42 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'SystemEmailPassword');
IF @var42 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var42 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [SystemEmailPassword] nvarchar(255) NULL;
GO

DECLARE @var43 sysname;
SELECT @var43 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'SystemEmail');
IF @var43 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var43 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [SystemEmail] nvarchar(150) NULL;
GO

DECLARE @var44 sysname;
SELECT @var44 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'ShopName');
IF @var44 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var44 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [ShopName] nvarchar(150) NULL;
GO

DECLARE @var45 sysname;
SELECT @var45 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'Phone');
IF @var45 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var45 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [Phone] nvarchar(20) NOT NULL;
GO

DECLARE @var46 sysname;
SELECT @var46 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'PaymentMethod');
IF @var46 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var46 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [PaymentMethod] nvarchar(20) NULL;
GO

DECLARE @var47 sysname;
SELECT @var47 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'MessengerLink');
IF @var47 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var47 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [MessengerLink] nvarchar(500) NULL;
GO

DECLARE @var48 sysname;
SELECT @var48 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'FloatingPhone');
IF @var48 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var48 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [FloatingPhone] nvarchar(20) NULL;
GO

DECLARE @var49 sysname;
SELECT @var49 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'FloatingEmail');
IF @var49 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var49 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [FloatingEmail] nvarchar(150) NULL;
GO

DECLARE @var50 sysname;
SELECT @var50 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'FacebookLink');
IF @var50 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var50 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [FacebookLink] nvarchar(500) NULL;
GO

DECLARE @var51 sysname;
SELECT @var51 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'Email');
IF @var51 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var51 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [Email] nvarchar(150) NOT NULL;
GO

DECLARE @var52 sysname;
SELECT @var52 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'City');
IF @var52 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var52 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [City] nvarchar(100) NULL;
GO

DECLARE @var53 sysname;
SELECT @var53 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'BankName');
IF @var53 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var53 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [BankName] nvarchar(150) NULL;
GO

DECLARE @var54 sysname;
SELECT @var54 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'BankAccount');
IF @var54 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var54 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [BankAccount] nvarchar(50) NULL;
GO

DECLARE @var55 sysname;
SELECT @var55 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'AdminEmail');
IF @var55 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var55 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [AdminEmail] nvarchar(150) NULL;
GO

DECLARE @var56 sysname;
SELECT @var56 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'Address');
IF @var56 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var56 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [Address] nvarchar(300) NOT NULL;
GO

DECLARE @var57 sysname;
SELECT @var57 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Carts]') AND [c].[name] = N'UserId');
IF @var57 IS NOT NULL EXEC(N'ALTER TABLE [Carts] DROP CONSTRAINT [' + @var57 + '];');
ALTER TABLE [Carts] ALTER COLUMN [UserId] nvarchar(450) NOT NULL;
GO

DECLARE @var58 sysname;
SELECT @var58 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Banners]') AND [c].[name] = N'ImageUrl');
IF @var58 IS NOT NULL EXEC(N'ALTER TABLE [Banners] DROP CONSTRAINT [' + @var58 + '];');
ALTER TABLE [Banners] ALTER COLUMN [ImageUrl] nvarchar(500) NULL;
GO

DECLARE @var59 sysname;
SELECT @var59 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'ShippingRegion');
IF @var59 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var59 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [ShippingRegion] nvarchar(100) NOT NULL;
GO

DECLARE @var60 sysname;
SELECT @var60 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'ShippingCity');
IF @var60 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var60 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [ShippingCity] nvarchar(100) NOT NULL;
GO

DECLARE @var61 sysname;
SELECT @var61 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'FullName');
IF @var61 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var61 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [FullName] nvarchar(150) NOT NULL;
GO

DECLARE @var62 sysname;
SELECT @var62 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'Avatar');
IF @var62 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var62 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [Avatar] nvarchar(500) NOT NULL;
GO

DECLARE @var63 sysname;
SELECT @var63 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'Address');
IF @var63 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var63 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [Address] nvarchar(300) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260401153856_CheckValidationUpdate', N'8.0.24');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

DECLARE @var64 sysname;
SELECT @var64 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ShippingFees]') AND [c].[name] = N'Region');
IF @var64 IS NOT NULL EXEC(N'ALTER TABLE [ShippingFees] DROP CONSTRAINT [' + @var64 + '];');
ALTER TABLE [ShippingFees] ALTER COLUMN [Region] nvarchar(max) NOT NULL;
GO

DECLARE @var65 sysname;
SELECT @var65 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ShippingFees]') AND [c].[name] = N'City');
IF @var65 IS NOT NULL EXEC(N'ALTER TABLE [ShippingFees] DROP CONSTRAINT [' + @var65 + '];');
ALTER TABLE [ShippingFees] ALTER COLUMN [City] nvarchar(max) NOT NULL;
GO

DECLARE @var66 sysname;
SELECT @var66 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductVariants]') AND [c].[name] = N'SKU');
IF @var66 IS NOT NULL EXEC(N'ALTER TABLE [ProductVariants] DROP CONSTRAINT [' + @var66 + '];');
ALTER TABLE [ProductVariants] ALTER COLUMN [SKU] nvarchar(max) NULL;
GO

DECLARE @var67 sysname;
SELECT @var67 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Products]') AND [c].[name] = N'ImageUrl');
IF @var67 IS NOT NULL EXEC(N'ALTER TABLE [Products] DROP CONSTRAINT [' + @var67 + '];');
ALTER TABLE [Products] ALTER COLUMN [ImageUrl] nvarchar(max) NOT NULL;
GO

DECLARE @var68 sysname;
SELECT @var68 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductReviews]') AND [c].[name] = N'UserId');
IF @var68 IS NOT NULL EXEC(N'ALTER TABLE [ProductReviews] DROP CONSTRAINT [' + @var68 + '];');
ALTER TABLE [ProductReviews] ALTER COLUMN [UserId] nvarchar(max) NOT NULL;
GO

DECLARE @var69 sysname;
SELECT @var69 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductImages]') AND [c].[name] = N'ImageUrl');
IF @var69 IS NOT NULL EXEC(N'ALTER TABLE [ProductImages] DROP CONSTRAINT [' + @var69 + '];');
ALTER TABLE [ProductImages] ALTER COLUMN [ImageUrl] nvarchar(max) NOT NULL;
GO

DECLARE @var70 sysname;
SELECT @var70 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductComments]') AND [c].[name] = N'UserId');
IF @var70 IS NOT NULL EXEC(N'ALTER TABLE [ProductComments] DROP CONSTRAINT [' + @var70 + '];');
ALTER TABLE [ProductComments] ALTER COLUMN [UserId] nvarchar(max) NOT NULL;
GO

DECLARE @var71 sysname;
SELECT @var71 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductAttributeValues]') AND [c].[name] = N'ValueName');
IF @var71 IS NOT NULL EXEC(N'ALTER TABLE [ProductAttributeValues] DROP CONSTRAINT [' + @var71 + '];');
ALTER TABLE [ProductAttributeValues] ALTER COLUMN [ValueName] nvarchar(max) NOT NULL;
GO

DECLARE @var72 sysname;
SELECT @var72 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ProductAttributes]') AND [c].[name] = N'AttributeName');
IF @var72 IS NOT NULL EXEC(N'ALTER TABLE [ProductAttributes] DROP CONSTRAINT [' + @var72 + '];');
ALTER TABLE [ProductAttributes] ALTER COLUMN [AttributeName] nvarchar(max) NOT NULL;
GO

DECLARE @var73 sysname;
SELECT @var73 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Status');
IF @var73 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var73 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Status] nvarchar(max) NOT NULL;
GO

DECLARE @var74 sysname;
SELECT @var74 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'ShippingRegion');
IF @var74 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var74 + '];');
ALTER TABLE [Orders] ALTER COLUMN [ShippingRegion] nvarchar(max) NULL;
GO

DECLARE @var75 sysname;
SELECT @var75 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'ShippingCity');
IF @var75 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var75 + '];');
ALTER TABLE [Orders] ALTER COLUMN [ShippingCity] nvarchar(max) NULL;
GO

DECLARE @var76 sysname;
SELECT @var76 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Phone');
IF @var76 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var76 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Phone] nvarchar(max) NOT NULL;
GO

DECLARE @var77 sysname;
SELECT @var77 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'PaymentMethod');
IF @var77 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var77 + '];');
ALTER TABLE [Orders] ALTER COLUMN [PaymentMethod] nvarchar(max) NULL;
GO

DECLARE @var78 sysname;
SELECT @var78 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'OrderCode');
IF @var78 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var78 + '];');
ALTER TABLE [Orders] ALTER COLUMN [OrderCode] nvarchar(max) NOT NULL;
GO

DECLARE @var79 sysname;
SELECT @var79 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Email');
IF @var79 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var79 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Email] nvarchar(max) NOT NULL;
GO

DECLARE @var80 sysname;
SELECT @var80 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'CustomerName');
IF @var80 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var80 + '];');
ALTER TABLE [Orders] ALTER COLUMN [CustomerName] nvarchar(max) NOT NULL;
GO

DECLARE @var81 sysname;
SELECT @var81 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'CouponCode');
IF @var81 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var81 + '];');
ALTER TABLE [Orders] ALTER COLUMN [CouponCode] nvarchar(max) NULL;
GO

DECLARE @var82 sysname;
SELECT @var82 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Orders]') AND [c].[name] = N'Address');
IF @var82 IS NOT NULL EXEC(N'ALTER TABLE [Orders] DROP CONSTRAINT [' + @var82 + '];');
ALTER TABLE [Orders] ALTER COLUMN [Address] nvarchar(max) NOT NULL;
GO

DECLARE @var83 sysname;
SELECT @var83 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[CouponUsages]') AND [c].[name] = N'UserId');
IF @var83 IS NOT NULL EXEC(N'ALTER TABLE [CouponUsages] DROP CONSTRAINT [' + @var83 + '];');
ALTER TABLE [CouponUsages] ALTER COLUMN [UserId] nvarchar(max) NOT NULL;
GO

DECLARE @var84 sysname;
SELECT @var84 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Coupons]') AND [c].[name] = N'DiscountType');
IF @var84 IS NOT NULL EXEC(N'ALTER TABLE [Coupons] DROP CONSTRAINT [' + @var84 + '];');
ALTER TABLE [Coupons] ALTER COLUMN [DiscountType] nvarchar(max) NOT NULL;
GO

DECLARE @var85 sysname;
SELECT @var85 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Coupons]') AND [c].[name] = N'Description');
IF @var85 IS NOT NULL EXEC(N'ALTER TABLE [Coupons] DROP CONSTRAINT [' + @var85 + '];');
ALTER TABLE [Coupons] ALTER COLUMN [Description] nvarchar(max) NULL;
GO

DECLARE @var86 sysname;
SELECT @var86 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Coupons]') AND [c].[name] = N'Code');
IF @var86 IS NOT NULL EXEC(N'ALTER TABLE [Coupons] DROP CONSTRAINT [' + @var86 + '];');
ALTER TABLE [Coupons] ALTER COLUMN [Code] nvarchar(max) NOT NULL;
GO

DECLARE @var87 sysname;
SELECT @var87 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'ZaloLink');
IF @var87 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var87 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [ZaloLink] nvarchar(max) NULL;
GO

DECLARE @var88 sysname;
SELECT @var88 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'SystemEmailPassword');
IF @var88 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var88 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [SystemEmailPassword] nvarchar(max) NULL;
GO

DECLARE @var89 sysname;
SELECT @var89 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'SystemEmail');
IF @var89 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var89 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [SystemEmail] nvarchar(max) NULL;
GO

DECLARE @var90 sysname;
SELECT @var90 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'ShopName');
IF @var90 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var90 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [ShopName] nvarchar(max) NULL;
GO

DECLARE @var91 sysname;
SELECT @var91 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'Phone');
IF @var91 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var91 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [Phone] nvarchar(max) NOT NULL;
GO

DECLARE @var92 sysname;
SELECT @var92 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'PaymentMethod');
IF @var92 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var92 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [PaymentMethod] nvarchar(max) NULL;
GO

DECLARE @var93 sysname;
SELECT @var93 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'MessengerLink');
IF @var93 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var93 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [MessengerLink] nvarchar(max) NULL;
GO

DECLARE @var94 sysname;
SELECT @var94 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'FloatingPhone');
IF @var94 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var94 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [FloatingPhone] nvarchar(max) NULL;
GO

DECLARE @var95 sysname;
SELECT @var95 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'FloatingEmail');
IF @var95 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var95 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [FloatingEmail] nvarchar(max) NULL;
GO

DECLARE @var96 sysname;
SELECT @var96 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'FacebookLink');
IF @var96 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var96 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [FacebookLink] nvarchar(max) NULL;
GO

DECLARE @var97 sysname;
SELECT @var97 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'Email');
IF @var97 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var97 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [Email] nvarchar(max) NOT NULL;
GO

DECLARE @var98 sysname;
SELECT @var98 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'City');
IF @var98 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var98 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [City] nvarchar(max) NULL;
GO

DECLARE @var99 sysname;
SELECT @var99 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'BankName');
IF @var99 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var99 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [BankName] nvarchar(max) NULL;
GO

DECLARE @var100 sysname;
SELECT @var100 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'BankAccount');
IF @var100 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var100 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [BankAccount] nvarchar(max) NULL;
GO

DECLARE @var101 sysname;
SELECT @var101 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'AdminEmail');
IF @var101 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var101 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [AdminEmail] nvarchar(max) NULL;
GO

DECLARE @var102 sysname;
SELECT @var102 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[ContactInfos]') AND [c].[name] = N'Address');
IF @var102 IS NOT NULL EXEC(N'ALTER TABLE [ContactInfos] DROP CONSTRAINT [' + @var102 + '];');
ALTER TABLE [ContactInfos] ALTER COLUMN [Address] nvarchar(max) NOT NULL;
GO

DECLARE @var103 sysname;
SELECT @var103 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Carts]') AND [c].[name] = N'UserId');
IF @var103 IS NOT NULL EXEC(N'ALTER TABLE [Carts] DROP CONSTRAINT [' + @var103 + '];');
ALTER TABLE [Carts] ALTER COLUMN [UserId] nvarchar(max) NOT NULL;
GO

DECLARE @var104 sysname;
SELECT @var104 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Banners]') AND [c].[name] = N'ImageUrl');
IF @var104 IS NOT NULL EXEC(N'ALTER TABLE [Banners] DROP CONSTRAINT [' + @var104 + '];');
ALTER TABLE [Banners] ALTER COLUMN [ImageUrl] nvarchar(max) NULL;
GO

DECLARE @var105 sysname;
SELECT @var105 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'ShippingRegion');
IF @var105 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var105 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [ShippingRegion] nvarchar(max) NOT NULL;
GO

DECLARE @var106 sysname;
SELECT @var106 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'ShippingCity');
IF @var106 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var106 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [ShippingCity] nvarchar(max) NOT NULL;
GO

DECLARE @var107 sysname;
SELECT @var107 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'FullName');
IF @var107 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var107 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [FullName] nvarchar(max) NOT NULL;
GO

DECLARE @var108 sysname;
SELECT @var108 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'Avatar');
IF @var108 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var108 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [Avatar] nvarchar(max) NOT NULL;
GO

DECLARE @var109 sysname;
SELECT @var109 = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[AspNetUsers]') AND [c].[name] = N'Address');
IF @var109 IS NOT NULL EXEC(N'ALTER TABLE [AspNetUsers] DROP CONSTRAINT [' + @var109 + '];');
ALTER TABLE [AspNetUsers] ALTER COLUMN [Address] nvarchar(max) NOT NULL;
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260401155602_RevertValidationChanges', N'8.0.24');
GO

COMMIT;
GO

