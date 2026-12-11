START TRANSACTION;
CREATE TABLE `seller_total_sales` (
    `id` bigint NOT NULL AUTO_INCREMENT,
    `date` date NOT NULL,
    `amount` decimal(18,2) NOT NULL,
    `notes` varchar(255) NULL,
    `seller_id` char(36) NOT NULL,
    `operation_id` char(36) NOT NULL,
    `created_at` datetime(0) NOT NULL DEFAULT CURRENT_TIMESTAMP,
    `updated_at` datetime(0) NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    `deleted` tinyint(1) NOT NULL DEFAULT FALSE,
    PRIMARY KEY (`id`),
    CONSTRAINT `FK_seller_total_sales_operations_operation_id` FOREIGN KEY (`operation_id`) REFERENCES `operations` (`id`) ON DELETE CASCADE,
    CONSTRAINT `FK_seller_total_sales_users_seller_id` FOREIGN KEY (`seller_id`) REFERENCES `users` (`id`) ON DELETE CASCADE
);

CREATE INDEX `IX_seller_total_sales_operation_id` ON `seller_total_sales` (`operation_id`);

CREATE INDEX `IX_seller_total_sales_seller_id` ON `seller_total_sales` (`seller_id`);

INSERT INTO `__EFMigrationsHistory` (`MigrationId`, `ProductVersion`)
VALUES ('20261209160244_CreateSellerTotalSalesEntity', '10.0.14');

COMMIT;

