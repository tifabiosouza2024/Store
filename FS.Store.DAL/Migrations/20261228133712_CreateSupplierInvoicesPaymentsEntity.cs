using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace FS.Store.DAL.Migrations;

/// <inheritdoc />
public partial class _20261228133712_CreateSupplierInvoicesPaymentsEntity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "supplier_invoice",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                invoice_number = table.Column<long>(type: "bigint", nullable: true, comment: "Número da nota/pedido"),
                date = table.Column<DateTime>(type: "datetime(0)", nullable: false, comment: "Data/Hora de emissão"),
                amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Valor total da nota"),
                status = table.Column<int>(type: "int", nullable: false, comment: "Status da nota (1 - aberto, 2 - parcialmente pago, 3 - pago)"),
                notes = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, comment: "Observações"),
                supplier_id = table.Column<long>(type: "bigint", nullable: false, comment: "ID do fornecedor"),
                changed_by_user_id = table.Column<Guid>(type: "char(36)", nullable: true, comment: "ID do Usuário que alterou o caixa"),
                created_by_user_id = table.Column<Guid>(type: "char(36)", nullable: false, comment: "Usuário que criou a movimentação"),
                operation_id = table.Column<Guid>(type: "char(36)", nullable: false, comment: "ID da Operação"),
                created_at = table.Column<DateTime>(type: "datetime(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Data de criação do registro"),
                updated_at = table.Column<DateTime>(type: "datetime(0)", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP", comment: "Data de atualização do registro"),
                deleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false, comment: "registro deletado virtualmente")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_supplier_invoice", x => x.id);
                table.ForeignKey(
                    name: "FK_supplier_invoice_operations_operation_id",
                    column: x => x.operation_id,
                    principalTable: "operations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_supplier_invoice_suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "suppliers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_supplier_invoice_users_changed_by_user_id",
                    column: x => x.changed_by_user_id,
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "FK_supplier_invoice_users_created_by_user_id",
                    column: x => x.created_by_user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "supplier_payment",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                paid_at = table.Column<DateTime>(type: "datetime(0)", nullable: false, comment: "Data/Hora do pagamento"),
                amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Valor total pago ao fornecedor"),
                notes = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, comment: "Observações"),
                payment_method = table.Column<int>(type: "int", nullable: false, comment: "Forma de Pagamento"),
                supplier_id = table.Column<long>(type: "bigint", nullable: false, comment: "ID do fornecedor"),
                changed_by_user_id = table.Column<Guid>(type: "char(36)", nullable: true, comment: "ID do Usuário que alterou o caixa"),
                created_by_user_id = table.Column<Guid>(type: "char(36)", nullable: false, comment: "Usuário que criou a movimentação"),
                operation_id = table.Column<Guid>(type: "char(36)", nullable: false, comment: "ID da Operação"),
                created_at = table.Column<DateTime>(type: "datetime(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Data de criação do registro"),
                updated_at = table.Column<DateTime>(type: "datetime(0)", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP", comment: "Data de atualização do registro"),
                deleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false, comment: "registro deletado virtualmente")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_supplier_payment", x => x.id);
                table.ForeignKey(
                    name: "FK_supplier_payment_operations_operation_id",
                    column: x => x.operation_id,
                    principalTable: "operations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_supplier_payment_suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "suppliers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_supplier_payment_users_changed_by_user_id",
                    column: x => x.changed_by_user_id,
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "FK_supplier_payment_users_created_by_user_id",
                    column: x => x.created_by_user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "supplier_payment_allocation",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Valor do pagamento"),
                supplier_payment_id = table.Column<long>(type: "bigint", nullable: false, comment: "ID do pagamento do fornecedor"),
                supplier_invoice_id = table.Column<long>(type: "bigint", nullable: false, comment: "ID da nota do fornecedor"),
                created_at = table.Column<DateTime>(type: "datetime(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Data de criação do registro"),
                updated_at = table.Column<DateTime>(type: "datetime(0)", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP", comment: "Data de atualização do registro"),
                deleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false, comment: "registro deletado virtualmente")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_supplier_payment_allocation", x => x.id);
                table.ForeignKey(
                    name: "FK_supplier_payment_allocation_supplier_invoice_supplier_invoic~",
                    column: x => x.supplier_invoice_id,
                    principalTable: "supplier_invoice",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_supplier_payment_allocation_supplier_payment_supplier_paymen~",
                    column: x => x.supplier_payment_id,
                    principalTable: "supplier_payment",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_invoice_changed_by_user_id",
            table: "supplier_invoice",
            column: "changed_by_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_invoice_created_by_user_id",
            table: "supplier_invoice",
            column: "created_by_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_invoice_operation_id",
            table: "supplier_invoice",
            column: "operation_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_invoice_supplier_id",
            table: "supplier_invoice",
            column: "supplier_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_payment_changed_by_user_id",
            table: "supplier_payment",
            column: "changed_by_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_payment_created_by_user_id",
            table: "supplier_payment",
            column: "created_by_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_payment_operation_id",
            table: "supplier_payment",
            column: "operation_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_payment_supplier_id",
            table: "supplier_payment",
            column: "supplier_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_payment_allocation_supplier_invoice_id",
            table: "supplier_payment_allocation",
            column: "supplier_invoice_id");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_payment_allocation_supplier_payment_id",
            table: "supplier_payment_allocation",
            column: "supplier_payment_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "supplier_payment_allocation");

        migrationBuilder.DropTable(
            name: "supplier_invoice");

        migrationBuilder.DropTable(
            name: "supplier_payment");
    }
}
