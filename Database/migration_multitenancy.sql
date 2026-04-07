-- Migration: Multitenancy - Add CompanyId to Invoice table
-- Date: 2026-04-07

ALTER TABLE [accounting].[Invoice]
ADD [CompanyId] INT NOT NULL DEFAULT 0;

-- Optional: create index for performance on CompanyId queries
CREATE INDEX IX_Invoice_CompanyId ON [accounting].[Invoice] ([CompanyId]);

-- Note: After running this migration, set CompanyId for existing rows
-- based on the user's company assignment if applicable:
-- UPDATE i SET i.CompanyId = u.CompanyId
-- FROM [accounting].[Invoice] i
-- INNER JOIN [SecurityManagement].[User] u ON i.UserId = u.Id
