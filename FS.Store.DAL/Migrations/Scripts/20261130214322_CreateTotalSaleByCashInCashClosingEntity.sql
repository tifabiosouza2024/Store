START TRANSACTION;
ALTER TABLE `cash_closing` ADD `total_sale_by_cash` decimal(10,2) NOT NULL DEFAULT 0.0;

UPDATE cash_closing cc
INNER JOIN cash_register_session crs ON crs.id = cc.cash_register_session_id  
SET cc.total_sale_by_cash = (cc.cash_closing_amount + cc.total_expenses + cc.total_withdrawal ) - (cc.total_cash_inflows + crs.opening_amount );

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261130214322_CreateTotalSaleByCashInCashClosingEntity', '10.0.14');

COMMIT;

