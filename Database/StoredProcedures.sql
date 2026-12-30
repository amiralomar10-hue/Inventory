USE [InventoryDB]
GO
/****** Object:  UserDefinedTableType [dbo].[PurchaseDetailsType]    Script Date: 30/12/2026 04:42:32 م ******/
CREATE TYPE [dbo].[PurchaseDetailsType] AS TABLE(
	[ProductID] [int] NOT NULL,
	[Quantity] [decimal](18, 3) NOT NULL,
	[UnitCost] [decimal](18, 2) NOT NULL,
	PRIMARY KEY CLUSTERED 
(
	[ProductID] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO
/****** Object:  UserDefinedTableType [dbo].[SaleDetailsType]    Script Date: 30/12/2026 04:42:32 م ******/
CREATE TYPE [dbo].[SaleDetailsType] AS TABLE(
	[ProductID] [int] NOT NULL,
	[Quantity] [decimal](18, 3) NOT NULL,
	PRIMARY KEY CLUSTERED 
(
	[ProductID] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO
/****** Object:  UserDefinedTableType [dbo].[SaleReturnDetailsType]    Script Date: 30/12/2026 04:42:32 م ******/
CREATE TYPE [dbo].[SaleReturnDetailsType] AS TABLE(
	[ProductID] [int] NOT NULL,
	[Quantity] [decimal](18, 3) NOT NULL,
	PRIMARY KEY CLUSTERED 
(
	[ProductID] ASC
)WITH (IGNORE_DUP_KEY = OFF)
)
GO
/****** Object:  StoredProcedure [dbo].[SP_AddBranchTransfer]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--BranchTransfer

CREATE   PROCEDURE [dbo].[SP_AddBranchTransfer]
    @SourceBranchID    INT,
    @TargetBranchID    INT,
    @RequestedByUserID INT,
    @Status            TINYINT = 1,
    @NewTransferID     INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @SourceBranchID = @TargetBranchID
            RAISERROR ('Source and target branches must be different.', 16, 1);

        INSERT INTO dbo.BranchTransfers (
            SourceBranchID,
            TargetBranchID,
            RequestedByUserID,
            RequestDate,
            Status
        )
        VALUES (
            @SourceBranchID,
            @TargetBranchID,
            @RequestedByUserID,
            GETDATE(),
            @Status
        );

        SET @NewTransferID = CAST(SCOPE_IDENTITY() AS INT);
    END TRY
    BEGIN CATCH
        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @RequestedByUserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_AddBranchTransferDetail]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_AddBranchTransferDetail]
    @TransferID INT,
    @ProductID  INT,
    @Quantity   DECIMAL(18, 3),
    @UserID     INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        IF @TransferID IS NULL OR @TransferID <= 0
            RAISERROR ('Invalid TransferID.', 16, 1);

        IF @ProductID IS NULL OR @ProductID <= 0
            RAISERROR ('Invalid ProductID.', 16, 1);

        IF @Quantity IS NULL OR @Quantity <= 0
            RAISERROR ('Quantity must be greater than zero.', 16, 1);

        IF NOT EXISTS (SELECT 1 FROM dbo.BranchTransfers WHERE TransferID = @TransferID)
            RAISERROR ('Branch transfer header does not exist.', 16, 1);

        IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductID = @ProductID)
            RAISERROR ('Product does not exist.', 16, 1);

        -- لو كان نفس المنتج موجوداً مسبقاً ضمن نفس الطلب، نجمع الكمية بدل تكرار السطر
        IF EXISTS (
            SELECT 1
            FROM dbo.TransferDetails
            WHERE TransferID = @TransferID
              AND ProductID  = @ProductID
        )
        BEGIN
            UPDATE dbo.TransferDetails
            SET Quantity = Quantity + @Quantity
            WHERE TransferID = @TransferID
              AND ProductID  = @ProductID;
        END
        ELSE
        BEGIN
            INSERT INTO dbo.TransferDetails (TransferID, ProductID, Quantity)
            VALUES (@TransferID, @ProductID, @Quantity);
        END;
    END TRY
    BEGIN CATCH
        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @UserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewAuditLog]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 1) ضبط SP_AddNewAuditLog */
CREATE PROCEDURE [dbo].[SP_AddNewAuditLog]
    @UserID INT,
    @Action NVARCHAR(50),
    @TableName NVARCHAR(100),
    @RecordID INT,
    @OldValues NVARCHAR(MAX) = NULL,
    @NewValues NVARCHAR(MAX) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
    VALUES (@UserID, @Action, @TableName, @RecordID, @OldValues, @NewValues);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS AuditID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBranch]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_AddNewBranch]
@BranchName NVARCHAR(50),
@City  NVARCHAR(40)
AS
BEGIN
INSERT INTO Branches (BranchName , City ) VALUES (@BranchName , @City)
SELECT SCOPE_IDENTITY();
END


GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewBranchInventory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_AddNewBranchInventory]
    @BranchID INT,
    @ProductID INT,
    @Quantity DECIMAL(18,3),
    @ReorderLimit DECIMAL(18,3)
AS
BEGIN
    INSERT INTO BranchInventory (BranchID, ProductID, Quantity, ReorderLimit, LastUpdated)
    VALUES (@BranchID, @ProductID, @Quantity, @ReorderLimit, SYSDATETIME())

    SELECT SCOPE_IDENTITY()
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewCategory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_AddNewCategory]
    @CategoryName NVARCHAR(100)
AS
BEGIN
    INSERT INTO Categories (CategoryName)
    VALUES (@CategoryName)

    SELECT SCOPE_IDENTITY()
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewErrorLog]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--ErrorLog
CREATE   PROCEDURE [dbo].[SP_AddNewErrorLog]
    @ErrorNumber INT,
    @ErrorMessage NVARCHAR(4000),
    @ProcedureName NVARCHAR(128),
    @ErrorLine INT,
    @UserID INT
AS
BEGIN
    INSERT INTO ErrorLog (ErrorNumber, ErrorMessage, ProcedureName, ErrorLine, UserID)
    VALUES (@ErrorNumber, @ErrorMessage, @ProcedureName, @ErrorLine, @UserID)

    SELECT SCOPE_IDENTITY()
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewInventoryTransaction]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




--InventoryTransaction
CREATE   PROCEDURE [dbo].[SP_AddNewInventoryTransaction]
    @BranchID INT,
    @ProductID INT,
    @UserID INT,
    @TransactionType TINYINT,
    @QuantityChange DECIMAL(18,3),
    @ReferenceID INT
AS
BEGIN
    -- TransactionDate takes its DEFAULT (SYSDATETIME())
    INSERT INTO InventoryTransactions (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID)
    VALUES (@BranchID, @ProductID, @UserID, @TransactionType, @QuantityChange, @ReferenceID)

    SELECT SCOPE_IDENTITY()
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewProduct]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_AddNewProduct]
    @ProductName NVARCHAR(100),
    @SKU NVARCHAR(50),
    @ProductionDate DATE,
    @ExpiryDate DATE,
    @Price DECIMAL(18,2),
    @CategoryID INT,
    @SupplierID INT
AS
BEGIN
    -- IsActive takes its DEFAULT (1)
    INSERT INTO Products (ProductName, SKU, ProductionDate, ExpiryDate, Price, CategoryID, SupplierID)
    VALUES (@ProductName, @SKU, @ProductionDate, @ExpiryDate, @Price, @CategoryID, @SupplierID)

    SELECT SCOPE_IDENTITY()
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewSupplier]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_AddNewSupplier]
    @SupplierName NVARCHAR(100),
    @Phone NVARCHAR(25)
AS
BEGIN
    INSERT INTO Suppliers (SupplierName, Phone)
    VALUES (@SupplierName, @Phone)

    SELECT SCOPE_IDENTITY()
END

GO
/****** Object:  StoredProcedure [dbo].[SP_AddNewUser]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 10) المستخدمون */
CREATE PROCEDURE [dbo].[SP_AddNewUser]
    @FirstName NVARCHAR(30),
    @LastName NVARCHAR(30),
    @Email NVARCHAR(100),
    @PasswordHash NVARCHAR(256),
    @RoleID INT,
    @BranchID INT = NULL,
    @CreatedAt DATETIME = NULL,
    @MustChangePassword BIT = 1,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @NewUserID INT;

    BEGIN TRY
        IF @BranchID IS NULL OR @BranchID <= 0
            SET @BranchID = NULL;

        IF @CreatedAt IS NULL
            SET @CreatedAt = GETDATE();

        BEGIN TRANSACTION;

            INSERT INTO Users (FirstName, LastName, Email, PasswordHash, RoleID, BranchID, CreatedAt, MustChangePassword)
            VALUES (TRIM(@FirstName), TRIM(@LastName), TRIM(@Email), @PasswordHash, @RoleID, @BranchID, @CreatedAt, @MustChangePassword);

            SET @NewUserID = CAST(SCOPE_IDENTITY() AS INT);

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (
                ISNULL(@ActorUserID, @NewUserID),
                N'CREATE_USER',
                N'Users',
                @NewUserID,
                NULL,
                CONCAT(N'Email=', TRIM(@Email), N';RoleID=', @RoleID, N';BranchID=', ISNULL(CAST(@BranchID AS NVARCHAR(20)), N'NULL'))
            );

        COMMIT TRANSACTION;

        SELECT @NewUserID AS NewUserID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_ApproveBranchTransfer]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 7) اعتماد تحويل بين الفروع */
CREATE PROCEDURE [dbo].[SP_ApproveBranchTransfer]
    @TransferID       INT,
    @ApprovedByUserID INT,
    @ApprovedStatus   TINYINT = 2
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

            UPDATE dbo.BranchTransfers
            SET ApprovedByUserID = @ApprovedByUserID,
                ApprovedDate     = GETDATE(),
                Status           = @ApprovedStatus
            WHERE TransferID = @TransferID AND Status = 1;

            IF @@ROWCOUNT = 0
                RAISERROR ('Transfer record not found.', 16, 1);

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (@ApprovedByUserID, N'APPROVE_TRANSFER', N'BranchTransfers', @TransferID, N'Status=1', CONCAT(N'Status=', @ApprovedStatus));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @ApprovedByUserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_CancelSaleInvoice]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 4) إلغاء فاتورة مبيعات */
CREATE PROCEDURE [dbo].[SP_CancelSaleInvoice]
    @SaleInvoiceID INT,
    @UserID        INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @TypeSaleCancel TINYINT = 7;
    DECLARE @BranchID INT;
    DECLARE @OldStatus TINYINT;
    DECLARE @LinesCount INT;

    BEGIN TRY
        BEGIN TRANSACTION;

            SELECT @BranchID = BranchID, @OldStatus = Status
            FROM SaleInvoices
            WHERE SaleInvoiceID = @SaleInvoiceID;

            IF @BranchID IS NULL OR @OldStatus = 2
                RAISERROR('The invoice does not exist or is not in Completed status.', 16, 1);

            IF EXISTS (SELECT 1 FROM SaleReturns WHERE SaleInvoiceID = @SaleInvoiceID)
                RAISERROR('An invoice that has returns cannot be cancelled.', 16, 1);

            UPDATE SaleInvoices
            SET Status = 2
            WHERE SaleInvoiceID = @SaleInvoiceID
              AND Status <> 2;

            SELECT @LinesCount = COUNT(*)
            FROM SaleDetails
            WHERE SaleInvoiceID = @SaleInvoiceID;

            UPDATE bi
            SET bi.Quantity = bi.Quantity + sd.Quantity,
                bi.LastUpdated = SYSDATETIME()
            FROM BranchInventory bi
            INNER JOIN SaleDetails sd ON sd.ProductID = bi.ProductID
            WHERE bi.BranchID = @BranchID
              AND sd.SaleInvoiceID = @SaleInvoiceID;

            IF @@ROWCOUNT <> @LinesCount
                RAISERROR('One or more products no longer have an inventory record in this branch.', 16, 1);

            INSERT INTO InventoryTransactions (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            SELECT @BranchID, ProductID, @UserID, @TypeSaleCancel, Quantity, @SaleInvoiceID, SYSDATETIME()
            FROM SaleDetails
            WHERE SaleInvoiceID = @SaleInvoiceID;

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (
                @UserID,
                N'CANCEL_SALE',
                N'SaleInvoices',
                @SaleInvoiceID,
                CONCAT(N'BranchID=', @BranchID, N';Status=', @OldStatus),
                CONCAT(N'BranchID=', @BranchID, N';Status=2')
            );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE();

        EXEC SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @UserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_ChangePassword]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_ChangePassword]
    @UserID INT,
    @PasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

            UPDATE Users
            SET PasswordHash = @PasswordHash,
                MustChangePassword = 0
            WHERE UserID = @UserID;

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (@UserID, N'CHANGE_PASSWORD', N'Users', @UserID, NULL, N'MustChangePassword=0');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_CompleteBranchTransfer]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_CompleteBranchTransfer]
    @TransferID       INT,
    @ExecutedByUserID INT,
    @CompletedStatus  TINYINT = 3
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

            UPDATE dbo.BranchTransfers
            SET ExecutedByUserID = @ExecutedByUserID,
                ExecutedDate     = GETDATE(),
                Status           = @CompletedStatus
            WHERE TransferID = @TransferID AND Status = 2;

            IF @@ROWCOUNT = 0
                RAISERROR ('Transfer cannot be completed unless it is approved.', 16, 1);

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (@ExecutedByUserID, N'COMPLETE_TRANSFER', N'BranchTransfers', @TransferID, N'Status=2', CONCAT(N'Status=', @CompletedStatus));

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @ExecutedByUserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_CreatePurchaseInvoice]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 2) فواتير الشراء */
CREATE PROCEDURE [dbo].[SP_CreatePurchaseInvoice]
    @SupplierID INT,
    @BranchID   INT,
    @UserID     INT,
    @Details    PurchaseDetailsType READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @TypePurchase TINYINT = 1;
    DECLARE @PurchaseInvoiceID INT;
    DECLARE @TotalAmount DECIMAL(18,2);
    DECLARE @LinesCount INT;

    BEGIN TRY
        SELECT @LinesCount = COUNT(*) FROM @Details;

        IF @LinesCount = 0
            RAISERROR('The purchase must contain at least one product.', 16, 1);

        IF EXISTS (SELECT 1 FROM @Details WHERE Quantity <= 0)
            RAISERROR('Quantity must be greater than zero.', 16, 1);

        IF EXISTS (SELECT 1 FROM @Details WHERE UnitCost <= 0)
            RAISERROR('UnitCost must be greater than zero.', 16, 1);

        IF NOT EXISTS (SELECT 1 FROM Suppliers WHERE SupplierID = @SupplierID AND IsActive = 1)
            RAISERROR('The supplier does not exist or is not active.', 16, 1);

        IF NOT EXISTS (SELECT 1 FROM Branches WHERE BranchID = @BranchID AND IsActive = 1)
            RAISERROR('The branch does not exist or is not active.', 16, 1);

        SELECT @TotalAmount = CAST(SUM(Quantity * UnitCost) AS DECIMAL(18,2))
        FROM @Details;

        BEGIN TRANSACTION;

            INSERT INTO PurchaseInvoices (SupplierID, BranchID, CreatedByUserID, TotalAmount)
            VALUES (@SupplierID, @BranchID, @UserID, @TotalAmount);

            SET @PurchaseInvoiceID = SCOPE_IDENTITY();

            INSERT INTO PurchaseDetails (PurchaseInvoiceID, ProductID, Quantity, UnitCost)
            SELECT @PurchaseInvoiceID, ProductID, Quantity, UnitCost
            FROM @Details;

            UPDATE bi
            SET bi.Quantity = bi.Quantity + d.Quantity,
                bi.LastUpdated = SYSDATETIME()
            FROM BranchInventory bi
            INNER JOIN @Details d ON d.ProductID = bi.ProductID
            WHERE bi.BranchID = @BranchID;

            IF @@ROWCOUNT <> @LinesCount
                RAISERROR('One or more products do not have an inventory record in this branch.', 16, 1);

            INSERT INTO InventoryTransactions (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            SELECT @BranchID, ProductID, @UserID, @TypePurchase, Quantity, @PurchaseInvoiceID, SYSDATETIME()
            FROM @Details;

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (
                @UserID,
                N'CREATE_PURCHASE',
                N'PurchaseInvoices',
                @PurchaseInvoiceID,
                NULL,
                CONCAT(N'BranchID=', @BranchID, N';SupplierID=', @SupplierID, N';TotalAmount=', @TotalAmount, N';Lines=', @LinesCount)
            );

        COMMIT TRANSACTION;

        SELECT @PurchaseInvoiceID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @UserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_CreateSaleInvoice]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 3) فواتير المبيعات */
CREATE PROCEDURE [dbo].[SP_CreateSaleInvoice]
    @BranchID INT,
    @UserID   INT,
    @Details  dbo.SaleDetailsType READONLY
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @TypeSale TINYINT = 2;
    DECLARE @SaleInvoiceID INT;
    DECLARE @LinesCount INT;
    DECLARE @TotalAmount DECIMAL(18,2);

    BEGIN TRY
        SELECT @LinesCount = COUNT(*) FROM @Details;

        IF @LinesCount = 0
            RAISERROR('The sale must contain at least one product.', 16, 1);

        IF EXISTS (SELECT 1 FROM @Details WHERE Quantity <= 0)
            RAISERROR('Quantity must be greater than zero.', 16, 1);

        IF NOT EXISTS (SELECT 1 FROM Branches WHERE BranchID = @BranchID AND IsActive = 1)
            RAISERROR('The branch does not exist or is not active.', 16, 1);

        IF EXISTS (SELECT 1
                   FROM @Details d
                   LEFT JOIN Products p ON p.ProductID = d.ProductID AND p.IsActive = 1
                   WHERE p.ProductID IS NULL)
            RAISERROR('One or more products do not exist or are not active.', 16, 1);

        BEGIN TRANSACTION;

            INSERT INTO SaleInvoices (BranchID, CreatedByUserID)
            VALUES (@BranchID, @UserID);

            SET @SaleInvoiceID = SCOPE_IDENTITY();

            INSERT INTO SaleDetails (SaleInvoiceID, ProductID, Quantity, UnitPrice)
            SELECT @SaleInvoiceID, d.ProductID, d.Quantity, p.Price
            FROM @Details d
            INNER JOIN Products p ON p.ProductID = d.ProductID;

            SELECT @TotalAmount = CAST(SUM(Quantity * UnitPrice) AS DECIMAL(18,2))
            FROM SaleDetails
            WHERE SaleInvoiceID = @SaleInvoiceID;

            UPDATE SaleInvoices
            SET TotalAmount = @TotalAmount
            WHERE SaleInvoiceID = @SaleInvoiceID;

            UPDATE bi
            SET bi.Quantity = bi.Quantity - d.Quantity,
                bi.LastUpdated = SYSDATETIME()
            FROM BranchInventory bi
            INNER JOIN @Details d ON d.ProductID = bi.ProductID
            WHERE bi.BranchID = @BranchID
              AND bi.Quantity >= d.Quantity;

            IF @@ROWCOUNT <> @LinesCount
                RAISERROR('Insufficient quantity for one or more products, or a product is not in this branch inventory.', 16, 1);

            INSERT INTO InventoryTransactions (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            SELECT @BranchID, ProductID, @UserID, @TypeSale, -Quantity, @SaleInvoiceID, SYSDATETIME()
            FROM @Details;

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (
                @UserID,
                N'CREATE_SALE',
                N'SaleInvoices',
                @SaleInvoiceID,
                NULL,
                CONCAT(N'BranchID=', @BranchID, N';TotalAmount=', @TotalAmount, N';Lines=', @LinesCount)
            );

        COMMIT TRANSACTION;

        SELECT @SaleInvoiceID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE();

        EXEC SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @UserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_CreateSaleReturn]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 5) مرتجع مبيعات */
CREATE PROCEDURE [dbo].[SP_CreateSaleReturn]
    @SaleInvoiceID INT,
    @UserID        INT,
    @Details       dbo.SaleReturnDetailsType READONLY,
    @Reason        NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @TypeSaleReturn TINYINT = 3;
    DECLARE @ReturnID INT;
    DECLARE @BranchID INT;
    DECLARE @LinesCount INT;
    DECLARE @TotalAmount DECIMAL(18,2);

    BEGIN TRY
        SELECT @LinesCount = COUNT(*) FROM @Details;

        IF @LinesCount = 0
            RAISERROR('The return must contain at least one product.', 16, 1);

        IF EXISTS (SELECT 1 FROM @Details WHERE Quantity <= 0)
            RAISERROR('Quantity must be greater than zero.', 16, 1);

        BEGIN TRANSACTION;

            UPDATE SaleInvoices
            SET Status = Status
            WHERE SaleInvoiceID = @SaleInvoiceID
              AND Status = 1;

            IF @@ROWCOUNT = 0
                RAISERROR('The invoice does not exist or is not in Completed status.', 16, 1);

            SELECT @BranchID = BranchID
            FROM SaleInvoices
            WHERE SaleInvoiceID = @SaleInvoiceID;

            IF EXISTS (SELECT 1
                       FROM @Details d
                       LEFT JOIN SaleDetails sd
                              ON sd.SaleInvoiceID = @SaleInvoiceID
                             AND sd.ProductID = d.ProductID
                       WHERE sd.SaleDetailID IS NULL)
            BEGIN
                RAISERROR('One or more products are not on the invoice.', 16, 1);
                RETURN;
            END;

            IF EXISTS (SELECT 1 FROM @Details d
                       INNER JOIN SaleDetails sd
                               ON sd.SaleInvoiceID = @SaleInvoiceID
                              AND sd.ProductID = d.ProductID
                       WHERE d.Quantity > sd.Quantity - ISNULL((SELECT SUM(rd.Quantity)
                                                                FROM SaleReturnDetails rd
                                                                INNER JOIN SaleReturns r ON r.ReturnID = rd.ReturnID
                                                                WHERE r.SaleInvoiceID = @SaleInvoiceID
                                                                  AND rd.ProductID = d.ProductID), 0))
            BEGIN
                RAISERROR('A returned quantity is greater than the quantity sold minus previous returns.', 16, 1);
                RETURN;
            END;

            SELECT @TotalAmount = CAST(SUM(d.Quantity * sd.UnitPrice) AS DECIMAL(18,2))
            FROM @Details d
            INNER JOIN SaleDetails sd
                    ON sd.SaleInvoiceID = @SaleInvoiceID
                   AND sd.ProductID = d.ProductID;

            INSERT INTO SaleReturns (SaleInvoiceID, BranchID, CreatedByUserID, TotalAmount, Reason)
            VALUES (@SaleInvoiceID, @BranchID, @UserID, @TotalAmount, @Reason);

            SET @ReturnID = SCOPE_IDENTITY();

            INSERT INTO SaleReturnDetails (ReturnID, ProductID, Quantity, UnitPrice)
            SELECT @ReturnID, d.ProductID, d.Quantity, sd.UnitPrice
            FROM @Details d
            INNER JOIN SaleDetails sd
                    ON sd.SaleInvoiceID = @SaleInvoiceID
                   AND sd.ProductID = d.ProductID;

            UPDATE bi
            SET bi.Quantity = bi.Quantity + d.Quantity,
                bi.LastUpdated = SYSDATETIME()
            FROM BranchInventory bi
            INNER JOIN @Details d ON d.ProductID = bi.ProductID
            WHERE bi.BranchID = @BranchID;

            IF @@ROWCOUNT <> @LinesCount
            BEGIN
                RAISERROR('One or more products no longer have an inventory record in this branch.', 16, 1);
                RETURN;
            END;

            INSERT INTO InventoryTransactions (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            SELECT @BranchID, ProductID, @UserID, @TypeSaleReturn, Quantity, @ReturnID, SYSDATETIME()
            FROM @Details;

            IF NOT EXISTS (SELECT 1
                           FROM SaleDetails sd
                           WHERE sd.SaleInvoiceID = @SaleInvoiceID
                             AND sd.Quantity > ISNULL((SELECT SUM(rd.Quantity)
                                                       FROM SaleReturnDetails rd
                                                       INNER JOIN SaleReturns r ON r.ReturnID = rd.ReturnID
                                                       WHERE r.SaleInvoiceID = @SaleInvoiceID
                                                         AND rd.ProductID = sd.ProductID), 0))
            BEGIN
                UPDATE SaleInvoices
                SET Status = 3
                WHERE SaleInvoiceID = @SaleInvoiceID;
            END;

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (
                @UserID,
                N'CREATE_SALE_RETURN',
                N'SaleReturns',
                @ReturnID,
                CONCAT(N'SaleInvoiceID=', @SaleInvoiceID),
                CONCAT(N'BranchID=', @BranchID, N';TotalAmount=', @TotalAmount, N';Reason=', ISNULL(@Reason, N''))
            );

        COMMIT TRANSACTION;

        SELECT @ReturnID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ErrorSeverity INT            = ERROR_SEVERITY(),
            @ErrorState    INT            = ERROR_STATE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE();

        EXEC SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @UserID;

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_CreateStockAdjustment]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 6) تسوية/جرد المخزون */
CREATE PROCEDURE [dbo].[SP_CreateStockAdjustment]
    @BranchID       INT,
    @ProductID      INT,
    @UserID         INT,
    @AdjustmentType TINYINT,
    @Quantity       DECIMAL(18,3),
    @Reason         NVARCHAR(250) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @TypeAdjustment TINYINT = 4;
    DECLARE @AdjustmentID INT;
    DECLARE @QuantityChange DECIMAL(18,3);
    DECLARE @OldQty DECIMAL(18,3);

    BEGIN TRY
        IF @AdjustmentType NOT IN (1, 2)
            RAISERROR('AdjustmentType must be 1 (increase) or 2 (decrease).', 16, 1);

        IF @Quantity <= 0
            RAISERROR('Quantity must be greater than zero.', 16, 1);

        SET @QuantityChange = CASE WHEN @AdjustmentType = 1 THEN @Quantity ELSE -@Quantity END;

        BEGIN TRANSACTION;

            SELECT @OldQty = Quantity
            FROM BranchInventory
            WHERE BranchID = @BranchID AND ProductID = @ProductID;

            INSERT INTO StockAdjustments (BranchID, ProductID, UserID, AdjustmentType, QuantityChange, Reason)
            VALUES (@BranchID, @ProductID, @UserID, @AdjustmentType, @QuantityChange, @Reason);

            SET @AdjustmentID = SCOPE_IDENTITY();

            UPDATE BranchInventory
            SET Quantity = Quantity + @QuantityChange,
                LastUpdated = SYSDATETIME()
            WHERE BranchID = @BranchID
              AND ProductID = @ProductID
              AND Quantity + @QuantityChange >= 0;

            IF @@ROWCOUNT = 0
                RAISERROR('The product is not in this branch inventory, or the decrease is more than the available quantity.', 16, 1);

            INSERT INTO InventoryTransactions (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            VALUES (@BranchID, @ProductID, @UserID, @TypeAdjustment, @QuantityChange, @AdjustmentID, SYSDATETIME());

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (
                @UserID,
                N'STOCK_ADJUSTMENT',
                N'StockAdjustments',
                @AdjustmentID,
                CONCAT(N'BranchID=', @BranchID, N';ProductID=', @ProductID, N';Qty=', @OldQty),
                CONCAT(N'Type=', @AdjustmentType, N';Delta=', @QuantityChange, N';Reason=', ISNULL(@Reason, N''))
            );

        COMMIT TRANSACTION;

        SELECT @AdjustmentID;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE();

        EXEC SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @UserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteBranch]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_DeleteBranch]
@BranchID INT 
AS
BEGIN
DELETE FROM Branches 
WHERE BranchID = @BranchID
END


GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteBranchInventory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_DeleteBranchInventory]
    @BranchInventoryID INT
AS
BEGIN
    DELETE FROM BranchInventory
    WHERE BranchInventoryID = @BranchInventoryID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteCategory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_DeleteCategory]
    @CategoryID INT
AS
BEGIN
    DELETE FROM Categories
    WHERE CategoryID = @CategoryID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteProduct]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_DeleteProduct]
    @ProductID INT
AS
BEGIN
    DELETE FROM Products
    WHERE ProductID = @ProductID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteSupplier]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_DeleteSupplier]
    @SupplierID INT
AS
BEGIN
    DELETE FROM Suppliers
    WHERE SupplierID = @SupplierID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_DeleteUser]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_DeleteUser]
    @UserID INT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @DeletedEmail NVARCHAR(100);

    BEGIN TRY
        SELECT @DeletedEmail = Email FROM Users WHERE UserID = @UserID;

        BEGIN TRANSACTION;

            DELETE FROM Users WHERE UserID = @UserID;

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (
                ISNULL(@ActorUserID, @UserID),
                N'DELETE_USER',
                N'Users',
                @UserID,
                CONCAT(N'Email=', ISNULL(@DeletedEmail, N'')),
                NULL
            );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_ExecuteTransferItem]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_ExecuteTransferItem]
    @TransferID   INT,
    @ProductID    INT,
    @Quantity     DECIMAL(18, 3),
    @ExecutedByID INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @FromBranchID INT, @ToBranchID INT, @Status TINYINT;
    DECLARE @TypeTransferOut TINYINT = 5;
    DECLARE @TypeTransferIn  TINYINT = 6;

    BEGIN TRY
        IF @Quantity <= 0
            RAISERROR ('Quantity must be greater than zero.', 16, 1);

        SELECT
            @FromBranchID = SourceBranchID,
            @ToBranchID   = TargetBranchID,
            @Status       = Status
        FROM dbo.BranchTransfers
        WHERE TransferID = @TransferID;

        IF @FromBranchID IS NULL
            RAISERROR ('Transfer not found.', 16, 1);

        IF @Status <> 2 -- Approved
            RAISERROR ('Transfer must be approved before execution.', 16, 1);

        BEGIN TRANSACTION;

            UPDATE dbo.BranchInventory
            SET Quantity = Quantity - @Quantity,
                LastUpdated = SYSDATETIME()
            WHERE BranchID  = @FromBranchID
              AND ProductID = @ProductID
              AND Quantity >= @Quantity;

            IF @@ROWCOUNT = 0
                RAISERROR ('Insufficient quantity in source branch or product not found.', 16, 1);

            INSERT INTO dbo.InventoryTransactions
                (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            VALUES
                (@FromBranchID, @ProductID, @ExecutedByID, @TypeTransferOut, -@Quantity, @TransferID, SYSDATETIME());

            UPDATE dbo.BranchInventory
            SET Quantity = Quantity + @Quantity,
                LastUpdated = SYSDATETIME()
            WHERE BranchID  = @ToBranchID
              AND ProductID = @ProductID;

            IF @@ROWCOUNT = 0
            BEGIN
                INSERT INTO dbo.BranchInventory (BranchID, ProductID, Quantity, ReorderLimit, LastUpdated)
                VALUES (@ToBranchID, @ProductID, @Quantity, 0, SYSDATETIME());
            END;

            INSERT INTO dbo.InventoryTransactions
                (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            VALUES
                (@ToBranchID, @ProductID, @ExecutedByID, @TypeTransferIn, @Quantity, @TransferID, SYSDATETIME());

            IF NOT EXISTS (
                SELECT 1 FROM dbo.TransferDetails
                WHERE TransferID = @TransferID AND ProductID = @ProductID
            )
            BEGIN
                INSERT INTO dbo.TransferDetails (TransferID, ProductID, Quantity)
                VALUES (@TransferID, @ProductID, @Quantity);
            END;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @ExecutedByID;
        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllBranches]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--Branches
CREATE   PROCEDURE [dbo].[SP_GetAllBranches]
AS
BEGIN
SELECT * FROM Branches
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllBranchInventory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--BranchInventory
CREATE   PROCEDURE [dbo].[SP_GetAllBranchInventory]
AS
BEGIN
    SELECT bi.BranchInventoryID, bi.BranchID, b.BranchName,
           bi.ProductID, p.ProductName, p.SKU,
           bi.Quantity, bi.ReorderLimit, bi.LastUpdated
    FROM BranchInventory bi
    INNER JOIN Branches b ON b.BranchID = bi.BranchID
    INNER JOIN Products p ON p.ProductID = bi.ProductID
    ORDER BY b.BranchName, p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllBranchTransfers]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetAllBranchTransfers]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TransferID,
        SourceBranchID,
        TargetBranchID,
        RequestedByUserID,
        RequestDate,
        ApprovedByUserID,
        ApprovedDate,
        ExecutedByUserID,
        ExecutedDate,
        Status
    FROM dbo.BranchTransfers
    ORDER BY TransferID DESC;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllCategories]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetAllCategories]
AS
BEGIN
    SELECT CategoryID, CategoryName
    FROM Categories
    ORDER BY CategoryName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllProducts]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--Products

CREATE   PROCEDURE [dbo].[SP_GetAllProducts]
AS
BEGIN
    SELECT p.ProductID, p.ProductName, p.SKU, p.ProductionDate, p.ExpiryDate, p.Price,
           p.CategoryID, c.CategoryName,
           p.SupplierID, s.SupplierName,
           p.IsActive
    FROM Products p
    LEFT JOIN Categories c ON c.CategoryID = p.CategoryID
    INNER JOIN Suppliers s ON s.SupplierID = p.SupplierID
    ORDER BY p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPurchaseDetails]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetAllPurchaseDetails]
AS
BEGIN
    SELECT d.DetailID, d.PurchaseInvoiceID,
           d.ProductID, p.ProductName, p.SKU,
           d.Quantity, d.UnitCost,
           CAST(d.Quantity * d.UnitCost AS DECIMAL(18,2)) AS LineTotal
    FROM PurchaseDetails d
    INNER JOIN Products p ON p.ProductID = d.ProductID
    ORDER BY d.PurchaseInvoiceID DESC, p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllPurchaseInvoices]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetAllPurchaseInvoices]
AS
BEGIN
    SELECT * FROM PurchaseInvoices
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllRoles]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_GetAllRoles]
AS
BEGIN
SELECT RoleID AS ID , RoleName	AS [Role Name] FROM Roles
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSaleDetails]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetAllSaleDetails]
AS
BEGIN
    SELECT d.SaleDetailID, d.SaleInvoiceID,
           d.ProductID, p.ProductName, p.SKU,
           d.Quantity, d.UnitPrice,
           CAST(d.Quantity * d.UnitPrice AS DECIMAL(18,2)) AS LineTotal
    FROM SaleDetails d
    INNER JOIN Products p ON p.ProductID = d.ProductID
    ORDER BY d.SaleInvoiceID DESC, p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSaleInvoices]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE PROCEDURE [dbo].[SP_GetAllSaleInvoices]
    @BranchID INT = NULL,
    @Status   TINYINT = NULL,
    @FromDate DATE = NULL,
    @ToDate   DATE = NULL
AS
BEGIN
    SELECT si.SaleInvoiceID,
           si.BranchID, b.BranchName,
           si.CreatedByUserID, u.FirstName + N' ' + u.LastName AS CreatedByName,
           si.InvoiceDate, si.TotalAmount,
           CASE
               WHEN si.Status = 1 THEN N'Completed'
               ELSE N'Cancelled'
           END AS [Status]
    FROM SaleInvoices si
    INNER JOIN Branches b ON b.BranchID = si.BranchID
    INNER JOIN Users u ON u.UserID = si.CreatedByUserID
    WHERE (@BranchID IS NULL OR si.BranchID = @BranchID)
      AND (@Status IS NULL OR si.Status = @Status)
      AND (@FromDate IS NULL OR si.InvoiceDate >= @FromDate)
      AND (@ToDate IS NULL OR si.InvoiceDate < DATEADD(DAY, 1, @ToDate))
    ORDER BY si.InvoiceDate DESC
    OPTION (RECOMPILE);
END
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSaleReturnDetails]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetAllSaleReturnDetails]
AS
BEGIN
    SELECT d.ReturnDetailID, d.ReturnID,
           d.ProductID, p.ProductName, p.SKU,
           d.Quantity, d.UnitPrice,
           CAST(d.Quantity * d.UnitPrice AS DECIMAL(18,2)) AS LineTotal
    FROM SaleReturnDetails d
    INNER JOIN Products p ON p.ProductID = d.ProductID
    ORDER BY d.ReturnID DESC, p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSaleReturns]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_GetAllSaleReturns]
    @BranchID INT = NULL,
    @SaleInvoiceID INT = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SELECT r.ReturnID, r.SaleInvoiceID,
           r.BranchID, b.BranchName,
           r.CreatedByUserID, u.FirstName + N' ' + u.LastName AS CreatedByName,
           r.ReturnDate, r.TotalAmount, r.Reason
    FROM SaleReturns r
    INNER JOIN Branches b ON b.BranchID = r.BranchID
    INNER JOIN Users u ON u.UserID = r.CreatedByUserID
    WHERE (@BranchID IS NULL OR r.BranchID = @BranchID)
      AND (@SaleInvoiceID IS NULL OR r.SaleInvoiceID = @SaleInvoiceID)
      AND (@FromDate IS NULL OR r.ReturnDate >= @FromDate)
      AND (@ToDate IS NULL OR r.ReturnDate < DATEADD(DAY, 1, @ToDate))
    ORDER BY r.ReturnDate DESC
    OPTION (RECOMPILE)
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllStockAdjustments]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   PROCEDURE [dbo].[SP_GetAllStockAdjustments]
    @BranchID INT = NULL,
    @ProductID INT = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SELECT a.AdjustmentID,
           a.BranchID, b.BranchName,
           a.ProductID, p.ProductName, p.SKU,
           a.UserID, u.FirstName + N' ' + u.LastName AS UserFullName,
           a.AdjustmentType, a.QuantityChange, a.Reason, a.AdjustmentDate
    FROM StockAdjustments a
    INNER JOIN Branches b ON b.BranchID = a.BranchID
    INNER JOIN Products p ON p.ProductID = a.ProductID
    INNER JOIN Users u ON u.UserID = a.UserID
    WHERE (@BranchID IS NULL OR a.BranchID = @BranchID)
      AND (@ProductID IS NULL OR a.ProductID = @ProductID)
      AND (@FromDate IS NULL OR a.AdjustmentDate >= @FromDate)
      AND (@ToDate IS NULL OR a.AdjustmentDate < DATEADD(DAY, 1, @ToDate))
    ORDER BY a.AdjustmentDate DESC
    OPTION (RECOMPILE)
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllSuppliers]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO




--Suppliers

CREATE   PROCEDURE [dbo].[SP_GetAllSuppliers]
AS
BEGIN
    SELECT SupplierID, SupplierName, Phone, IsActive
    FROM Suppliers
    ORDER BY SupplierName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllTransferDetails]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetAllTransferDetails]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TransferID,
        ProductID,
        Quantity
    FROM dbo.TransferDetails
    ORDER BY TransferID DESC, ProductID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetAllUsers]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--Users

CREATE   PROCEDURE [dbo].[SP_GetAllUsers]
AS
BEGIN
SELECT * FROM Users
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetAuditLog]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetAuditLog]
    @UserID INT = NULL,
    @TableName NVARCHAR(100) = NULL,
    @RecordID INT = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SELECT a.AuditID, a.UserID, u.FirstName + N' ' + u.LastName AS UserFullName,
           a.Action, a.TableName, a.RecordID, a.OldValues, a.NewValues, a.ActionDate
    FROM AuditLog a
    INNER JOIN Users u ON u.UserID = a.UserID
    WHERE (@UserID IS NULL OR a.UserID = @UserID)
      AND (@TableName IS NULL OR a.TableName = @TableName)
      AND (@RecordID IS NULL OR a.RecordID = @RecordID)
      AND (@FromDate IS NULL OR a.ActionDate >= @FromDate)
      AND (@ToDate IS NULL OR a.ActionDate < DATEADD(DAY, 1, @ToDate))
    ORDER BY a.ActionDate DESC
    OPTION (RECOMPILE)
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetBranchByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   PROCEDURE [dbo].[SP_GetBranchByID]
@BranchID INT
AS
BEGIN
SELECT * FROM Branches WHERE BranchID = @BranchID 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetBranchByName]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetBranchByName]
@BranchName NVARCHAR(50)
AS
BEGIN
SELECT * FROM Branches WHERE BranchName = @BranchName 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetBranchInventoryByBranchAndProduct]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetBranchInventoryByBranchAndProduct]
    @BranchID INT,
    @ProductID INT
AS
BEGIN
    SELECT BranchInventoryID, BranchID, ProductID, Quantity, ReorderLimit, LastUpdated
    FROM BranchInventory
    WHERE BranchID = @BranchID AND ProductID = @ProductID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetBranchInventoryByBranchID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetBranchInventoryByBranchID]
    @BranchID INT
AS
BEGIN
    SELECT bi.BranchInventoryID, bi.BranchID,
           bi.ProductID, p.ProductName, p.SKU,
           bi.Quantity, bi.ReorderLimit, bi.LastUpdated
    FROM BranchInventory bi
    INNER JOIN Products p ON p.ProductID = bi.ProductID
    WHERE bi.BranchID = @BranchID
    ORDER BY p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetBranchInventoryByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetBranchInventoryByID]
    @BranchInventoryID INT
AS
BEGIN
    SELECT BranchInventoryID, BranchID, ProductID, Quantity, ReorderLimit, LastUpdated
    FROM BranchInventory
    WHERE BranchInventoryID = @BranchInventoryID
END

GO
/****** Object:  StoredProcedure [dbo].[sp_GetBranchLowStockProducts]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[sp_GetBranchLowStockProducts]
    @BranchID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        p.ProductID,
        p.ProductName,
        ISNULL(bi.Quantity, 0) AS Quantity,
        ISNULL(bi.ReorderLimit, 0) AS ReorderLimit,
        CASE
            WHEN ISNULL(bi.Quantity, 0) <= ISNULL(bi.ReorderLimit, 0) THEN CAST(1 AS BIT)
            ELSE CAST(0 AS BIT)
        END AS IsLowStock,
        CASE
            WHEN ISNULL(bi.Quantity, 0) < ISNULL(bi.ReorderLimit, 0)
                THEN ISNULL(bi.ReorderLimit, 0) - ISNULL(bi.Quantity, 0)
            ELSE CAST(0 AS DECIMAL(18, 3))
        END AS SuggestedQty
    FROM dbo.Products p
    LEFT JOIN dbo.BranchInventory bi
        ON bi.ProductID = p.ProductID
       AND bi.BranchID = @BranchID
    ORDER BY
        IsLowStock DESC,
        p.ProductName ASC;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetBranchTransferByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetBranchTransferByID]
    @TransferID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TransferID,
        SourceBranchID,
        TargetBranchID,
        RequestedByUserID,
        RequestDate,
        ApprovedByUserID,
        ApprovedDate,
        ExecutedByUserID,
        ExecutedDate,
        Status
    FROM dbo.BranchTransfers
    WHERE TransferID = @TransferID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetCategoryByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetCategoryByID]
    @CategoryID INT
AS
BEGIN
    SELECT CategoryID, CategoryName
    FROM Categories
    WHERE CategoryID = @CategoryID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetCategoryByName]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
--Category
CREATE   PROCEDURE [dbo].[SP_GetCategoryByName]
    @CategoryName NVARCHAR(100)
AS
BEGIN
    SELECT CategoryID, CategoryName
    FROM Categories
    WHERE CategoryName = @CategoryName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetErrorLog]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetErrorLog]
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SELECT e.ErrorID, e.ErrorNumber, e.ErrorMessage, e.ProcedureName, e.ErrorLine,
           e.UserID, u.FirstName + N' ' + u.LastName AS UserFullName, e.ErrorDate
    FROM ErrorLog e
    LEFT JOIN Users u ON u.UserID = e.UserID
    WHERE (@FromDate IS NULL OR e.ErrorDate >= @FromDate)
      AND (@ToDate IS NULL OR e.ErrorDate < DATEADD(DAY, 1, @ToDate))
    ORDER BY e.ErrorDate DESC
    OPTION (RECOMPILE)
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetInventoryTransactions]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE   PROCEDURE [dbo].[SP_GetInventoryTransactions]
    @BranchID INT = NULL,
    @ProductID INT = NULL,
    @TransactionType TINYINT = NULL,
    @FromDate DATE = NULL,
    @ToDate DATE = NULL
AS
BEGIN
    SELECT t.TransactionID, t.BranchID, b.BranchName,
           t.ProductID, p.ProductName, p.SKU,
           t.UserID, u.FirstName + N' ' + u.LastName AS UserFullName,
           t.TransactionType, t.QuantityChange, t.ReferenceID, t.TransactionDate
    FROM InventoryTransactions t
    INNER JOIN Branches b ON b.BranchID = t.BranchID
    INNER JOIN Products p ON p.ProductID = t.ProductID
    INNER JOIN Users u ON u.UserID = t.UserID
    WHERE (@BranchID IS NULL OR t.BranchID = @BranchID)
      AND (@ProductID IS NULL OR t.ProductID = @ProductID)
      AND (@TransactionType IS NULL OR t.TransactionType = @TransactionType)
      AND (@FromDate IS NULL OR t.TransactionDate >= @FromDate)
      AND (@ToDate IS NULL OR t.TransactionDate < DATEADD(DAY, 1, @ToDate))
    ORDER BY t.TransactionDate DESC
    OPTION (RECOMPILE)
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetProductByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetProductByID]
    @ProductID INT
AS
BEGIN
    SELECT ProductID, ProductName, SKU, ProductionDate, ExpiryDate, Price,
           CategoryID, SupplierID, IsActive
    FROM Products
    WHERE ProductID = @ProductID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetProductBySKU]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetProductBySKU]
    @SKU NVARCHAR(50)
AS
BEGIN
    SELECT ProductID, ProductName, SKU, ProductionDate, ExpiryDate, Price,
           CategoryID, SupplierID, IsActive
    FROM Products
    WHERE SKU = @SKU
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetPurchaseDetailsByInvoiceID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--PurchaseDerails

CREATE   PROCEDURE [dbo].[SP_GetPurchaseDetailsByInvoiceID]
    @PurchaseInvoiceID INT
AS
BEGIN
    SELECT d.DetailID, d.PurchaseInvoiceID,
           d.ProductID, p.ProductName, p.SKU,
           d.Quantity, d.UnitCost,
           CAST(d.Quantity * d.UnitCost AS DECIMAL(18,2)) AS LineTotal
    FROM PurchaseDetails d
    INNER JOIN Products p ON p.ProductID = d.ProductID
    WHERE d.PurchaseInvoiceID = @PurchaseInvoiceID
    ORDER BY p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetPurchaseInvoiceByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


--PurchaseInvoice

CREATE   PROCEDURE [dbo].[SP_GetPurchaseInvoiceByID]
    @PurchaseInvoiceID INT
AS
BEGIN
    SELECT *
	FROM PurchaseInvoices
	WHERE PurchaseInvoiceID = @PurchaseInvoiceID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetRoleByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   PROCEDURE [dbo].[SP_GetRoleByID]
@RoleID INT
AS
BEGIN
SELECT * FROM Roles WHERE RoleID = @RoleID 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetSaleDetailsByInvoiceID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetSaleDetailsByInvoiceID]
    @SaleInvoiceID INT
AS
BEGIN
    SELECT d.SaleDetailID, d.SaleInvoiceID,
           d.ProductID, p.ProductName, p.SKU,
           d.Quantity, d.UnitPrice,
           CAST(d.Quantity * d.UnitPrice AS DECIMAL(18,2)) AS LineTotal
    FROM SaleDetails d
    INNER JOIN Products p ON p.ProductID = d.ProductID
    WHERE d.SaleInvoiceID = @SaleInvoiceID
    ORDER BY p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetSaleInvoiceByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetSaleInvoiceByID]
    @SaleInvoiceID INT
AS
BEGIN
    SELECT SaleInvoiceID, BranchID, CreatedByUserID, InvoiceDate, TotalAmount, Status
    FROM SaleInvoices
    WHERE SaleInvoiceID = @SaleInvoiceID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetSaleReturnByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetSaleReturnByID]
    @ReturnID INT
AS
BEGIN
    SELECT ReturnID, SaleInvoiceID, BranchID, CreatedByUserID, ReturnDate, TotalAmount, Reason
    FROM SaleReturns
    WHERE ReturnID = @ReturnID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetSaleReturnDetailsByReturnID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   PROCEDURE [dbo].[SP_GetSaleReturnDetailsByReturnID]
    @ReturnID INT
AS
BEGIN
    SELECT d.ReturnDetailID, d.ReturnID,
           d.ProductID, p.ProductName, p.SKU,
           d.Quantity, d.UnitPrice,
           CAST(d.Quantity * d.UnitPrice AS DECIMAL(18,2)) AS LineTotal
    FROM SaleReturnDetails d
    INNER JOIN Products p ON p.ProductID = d.ProductID
    WHERE d.ReturnID = @ReturnID
    ORDER BY p.ProductName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetStockAdjustmentByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetStockAdjustmentByID]
    @AdjustmentID INT
AS
BEGIN
    SELECT AdjustmentID, BranchID, ProductID, UserID, AdjustmentType, QuantityChange, Reason, AdjustmentDate
    FROM StockAdjustments
    WHERE AdjustmentID = @AdjustmentID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetSupplierByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetSupplierByID]
    @SupplierID INT
AS
BEGIN
    SELECT SupplierID, SupplierName, Phone, IsActive
    FROM Suppliers
    WHERE SupplierID = @SupplierID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetTransferDetailsByTransferID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetTransferDetailsByTransferID]
    @TransferID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        TransferID,
        ProductID,
        Quantity
    FROM dbo.TransferDetails
    WHERE TransferID = @TransferID
    ORDER BY ProductID;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_GetUserByEmailAndPassword]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetUserByEmailAndPassword]
@Email NVARCHAR(100),
@Password NVARCHAR(256)
AS
BEGIN
SELECT * FROM Users WHERE Email = @Email AND PasswordHash = @Password 
END


GO
/****** Object:  StoredProcedure [dbo].[SP_GetUserByID]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE   PROCEDURE [dbo].[SP_GetUserByID]
@UserID INT
AS
BEGIN
SELECT * FROM Users WHERE UserID = @UserID 
END

GO
/****** Object:  StoredProcedure [dbo].[SP_GetUserByName]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_GetUserByName]
@FirstName NVARCHAR(30),
@LastName NVARCHAR(30)
AS
BEGIN
SELECT * FROM Users WHERE FirstName = @FirstName AND LastName = @LastName 
END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistBranch]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   PROCEDURE [dbo].[SP_IsExistBranch]
  @BranchID INT
	AS
	BEGIN
     SELECT Found = 1  FROM Branches WHERE BranchID = @BranchID
	END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistBranchInventory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_IsExistBranchInventory]
    @BranchInventoryID INT
AS
BEGIN
    SELECT Found = 1
    FROM BranchInventory
    WHERE BranchInventoryID = @BranchInventoryID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistBranchInventoryByBranchAndProduct]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_IsExistBranchInventoryByBranchAndProduct]
    @BranchID INT,
    @ProductID INT
AS
BEGIN
    SELECT Found = 1
    FROM BranchInventory
    WHERE BranchID = @BranchID AND ProductID = @ProductID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistCategory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_IsExistCategory]
    @CategoryID INT
AS
BEGIN
    SELECT Found = 1
    FROM Categories
    WHERE CategoryID = @CategoryID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistCategoryByName]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_IsExistCategoryByName]
    @CategoryName NVARCHAR(100)
AS
BEGIN
    SELECT Found = 1
    FROM Categories
    WHERE CategoryName = @CategoryName
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistProduct]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_IsExistProduct]
    @ProductID INT
AS
BEGIN
    SELECT Found = 1
    FROM Products
    WHERE ProductID = @ProductID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistProductBySKU]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_IsExistProductBySKU]
    @SKU NVARCHAR(50)
AS
BEGIN
    SELECT Found = 1
    FROM Products
    WHERE SKU = @SKU
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistRole]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_IsExistRole]
  @RoleID INT
	AS
	BEGIN
     SELECT Found = 1  FROM Roles WHERE RoleID = @RoleID
	END
GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistSupplier]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_IsExistSupplier]
    @SupplierID INT
AS
BEGIN
    SELECT Found = 1
    FROM Suppliers
    WHERE SupplierID = @SupplierID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_IsExistUser]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO



CREATE   PROCEDURE [dbo].[SP_IsExistUser]
  @UserID INT
	AS
	BEGIN
     SELECT Found = 1  FROM Users WHERE UserID = @UserID
	END
GO
/****** Object:  StoredProcedure [dbo].[SP_MarkBranchTransferExecuted]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

/* 9) تأكيد تنفيذ تحويل */
CREATE PROCEDURE [dbo].[SP_MarkBranchTransferExecuted]
    @TransferID     INT,
    @ExecutedByID   INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

            UPDATE dbo.BranchTransfers
            SET Status         = 3,
                ExecutedByUserID = @ExecutedByID,
                ExecutedDate   = SYSDATETIME()
            WHERE TransferID = @TransferID
              AND Status = 2;

            IF @@ROWCOUNT = 0
                RAISERROR ('Transfer not found or not in Approved status.', 16, 1);

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (@ExecutedByID, N'EXECUTE_TRANSFER', N'BranchTransfers', @TransferID, N'Status=2', N'Status=3');

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @ExecutedByID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_Transfer]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--TransferDetails
CREATE   PROCEDURE [dbo].[SP_Transfer]
    @FromBranchID INT,
    @ToBranchID   INT,
    @Quantity     DECIMAL(18, 3),
    @Transfer     INT,
    @ProductID    INT,
    @UserID       INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

   DECLARE @TypeTransferOut TINYINT = 5;
    DECLARE @TypeTransferIn  TINYINT = 6;

    BEGIN TRY
        IF @Quantity <= 0
            RAISERROR ('Quantity must be greater than zero.', 16, 1);

        IF @FromBranchID = @ToBranchID
            RAISERROR ('Source and target branches must be different.', 16, 1);

        BEGIN TRANSACTION;

            UPDATE dbo.BranchInventory
            SET Quantity = Quantity - @Quantity,
                LastUpdated = SYSDATETIME()
            WHERE BranchID  = @FromBranchID
              AND ProductID = @ProductID
              AND Quantity >= @Quantity;

            IF @@ROWCOUNT = 0
                RAISERROR ('Insufficient quantity in source branch or product not found.', 16, 1);

            INSERT INTO InventoryTransactions (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            VALUES (@FromBranchID, @ProductID, @UserID, @TypeTransferOut, -@Quantity, @Transfer, SYSDATETIME());

            UPDATE dbo.BranchInventory
            SET Quantity = Quantity + @Quantity,
                LastUpdated = SYSDATETIME()
            WHERE BranchID  = @ToBranchID
              AND ProductID = @ProductID;

            IF @@ROWCOUNT = 0
            BEGIN
                INSERT INTO dbo.BranchInventory (BranchID, ProductID, Quantity, ReorderLimit, LastUpdated)
                VALUES (@ToBranchID, @ProductID, @Quantity, 0, SYSDATETIME());
            END;

            INSERT INTO InventoryTransactions (BranchID, ProductID, UserID, TransactionType, QuantityChange, ReferenceID, TransactionDate)
            VALUES (@ToBranchID, @ProductID, @UserID, @TypeTransferIn, @Quantity, @Transfer, SYSDATETIME());

            INSERT INTO dbo.TransferDetails (TransferID, ProductID, Quantity)
            VALUES (@Transfer, @ProductID, @Quantity);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @UserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateBranch]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_UpdateBranch]
@BranchID INT , 
@BranchName NVARCHAR(50),
@City  NVARCHAR(40),
@IsActive BIT
AS
BEGIN
UPDATE Branches 
SET BranchName = @BranchName ,
City = @City ,
IsActive = @IsActive
WHERE BranchID = @BranchID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateBranchInventory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- BranchID and ProductID are not updatable (they define the row's identity)
CREATE   PROCEDURE [dbo].[SP_UpdateBranchInventory]
    @BranchInventoryID INT,
    @Quantity DECIMAL(18,3),
    @ReorderLimit DECIMAL(18,3)
AS
BEGIN
    UPDATE BranchInventory
    SET Quantity = @Quantity,
        ReorderLimit = @ReorderLimit,
        LastUpdated = SYSDATETIME()
    WHERE BranchInventoryID = @BranchInventoryID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateBranchTransfer]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_UpdateBranchTransfer]
    @TransferID     INT,
    @SourceBranchID INT,
    @TargetBranchID INT,
    @Status         TINYINT,
    @UserID         INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        IF @SourceBranchID = @TargetBranchID
            RAISERROR ('Source and target branches must be different.', 16, 1);

        BEGIN TRANSACTION;

            UPDATE dbo.BranchTransfers
            SET SourceBranchID = @SourceBranchID,
                TargetBranchID = @TargetBranchID,
                Status         = @Status
            WHERE TransferID = @TransferID AND Status =1;

            IF @@ROWCOUNT = 0
                RAISERROR ('Transfer record not found.', 16, 1);

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        DECLARE
            @ErrorNumber   INT            = ERROR_NUMBER(),
            @ErrorMessage  NVARCHAR(4000) = ERROR_MESSAGE(),
            @ProcedureName NVARCHAR(128)  = ERROR_PROCEDURE(),
            @ErrorLine     INT            = ERROR_LINE(),
            @return_value  INT;

        EXEC @return_value = dbo.SP_AddNewErrorLog
            @ErrorNumber   = @ErrorNumber,
            @ErrorMessage  = @ErrorMessage,
            @ProcedureName = @ProcedureName,
            @ErrorLine     = @ErrorLine,
            @UserID        = @UserID;

        THROW;
    END CATCH;
END;
GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateCategory]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_UpdateCategory]
    @CategoryID INT,
    @CategoryName NVARCHAR(100)
AS
BEGIN
    UPDATE Categories
    SET CategoryName = @CategoryName
    WHERE CategoryID = @CategoryID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateProduct]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_UpdateProduct]
    @ProductID INT,
    @ProductName NVARCHAR(100),
    @SKU NVARCHAR(50),
    @ProductionDate DATE,
    @ExpiryDate DATE,
    @Price DECIMAL(18,2),
    @CategoryID INT,
    @SupplierID INT,
    @IsActive BIT
AS
BEGIN
    UPDATE Products
    SET ProductName = @ProductName,
        SKU = @SKU,
        ProductionDate = @ProductionDate,
        ExpiryDate = @ExpiryDate,
        Price = @Price,
        CategoryID = @CategoryID,
        SupplierID = @SupplierID,
        IsActive = @IsActive
    WHERE ProductID = @ProductID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateSupplier]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE   PROCEDURE [dbo].[SP_UpdateSupplier]
    @SupplierID INT,
    @SupplierName NVARCHAR(100),
    @Phone NVARCHAR(25),
    @IsActive BIT
AS
BEGIN
    UPDATE Suppliers
    SET SupplierName = @SupplierName,
        Phone = @Phone,
        IsActive = @IsActive
    WHERE SupplierID = @SupplierID
END

GO
/****** Object:  StoredProcedure [dbo].[SP_UpdateUser]    Script Date: 30/12/2026 04:42:32 م ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE PROCEDURE [dbo].[SP_UpdateUser]
    @UserID INT,
    @FirstName NVARCHAR(30),
    @LastName NVARCHAR(30),
    @Email NVARCHAR(100),
    @RoleID INT,
    @BranchID INT,
    @IsActive BIT,
    @CreatedAt DATETIME,
    @MustChangePassword BIT,
    @ActorUserID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @OldRoleID INT, @OldBranchID INT, @OldIsActive BIT;

    BEGIN TRY
        SELECT @OldRoleID = RoleID, @OldBranchID = BranchID, @OldIsActive = IsActive
        FROM Users WHERE UserID = @UserID;

        BEGIN TRANSACTION;

            UPDATE Users
            SET FirstName = @FirstName,
                LastName = @LastName,
                Email = @Email,
                RoleID = @RoleID,
                BranchID = @BranchID,
                IsActive = @IsActive,
                CreatedAt = @CreatedAt,
                MustChangePassword = @MustChangePassword
            WHERE UserID = @UserID;

            INSERT INTO dbo.AuditLog (UserID, Action, TableName, RecordID, OldValues, NewValues)
            VALUES (
                ISNULL(@ActorUserID, @UserID),
                N'UPDATE_USER',
                N'Users',
                @UserID,
                CONCAT(N'RoleID=', @OldRoleID, N';BranchID=', ISNULL(CAST(@OldBranchID AS NVARCHAR(20)), N'NULL'), N';IsActive=', @OldIsActive),
                CONCAT(N'RoleID=', @RoleID, N';BranchID=', ISNULL(CAST(@BranchID AS NVARCHAR(20)), N'NULL'), N';IsActive=', @IsActive)
            );

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH;
END;
GO
