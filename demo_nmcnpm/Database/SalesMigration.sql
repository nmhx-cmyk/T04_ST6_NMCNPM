IF OBJECT_ID(N'dbo.tblInvoiceProductItem', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.tblInvoiceProductItem
    (
        invoice_id INT NOT NULL,
        product_item_id INT NOT NULL,

        CONSTRAINT PK_InvoiceProductItem
            PRIMARY KEY (invoice_id, product_item_id),
        CONSTRAINT UQ_InvoiceProductItem_ProductItem
            UNIQUE (product_item_id),
        CONSTRAINT FK_InvoiceProductItem_Invoice
            FOREIGN KEY (invoice_id) REFERENCES dbo.tblInvoice(invoice_id),
        CONSTRAINT FK_InvoiceProductItem_ProductItem
            FOREIGN KEY (product_item_id) REFERENCES dbo.tblProductItem(product_item_id)
    );
END;
GO

SELECT * FROM sys.tables WHERE name = 'tblInvoiceProductItem'
