using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace FS.Store.DAL.Migrations;

/// <inheritdoc />
public partial class _20261221152135_CreateSupplierEntity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "suppliers",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                legal_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, comment: "Razão social do fornecedor"),
                trade_name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, comment: "Nome fantasia do fornecedor"),
                person_type = table.Column<int>(type: "int", nullable: false, comment: "Tipo de pessoa (Física ou Jurídica)"),
                phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, comment: "Telefone do fornecedor"),
                email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, comment: "Email do fornecedor"),
                tax_id = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, comment: "CPF ou CNPJ do fornecedor"),
                operation_id = table.Column<Guid>(type: "char(36)", nullable: false, comment: "ID da Operação"),
                created_by_user_id = table.Column<Guid>(type: "char(36)", nullable: false, comment: "ID do Usuário que cadastrou o fornecedor"),
                changed_by_user_id = table.Column<Guid>(type: "char(36)", nullable: true, comment: "ID do Usuário que alterou o fornecedor"),
                created_at = table.Column<DateTime>(type: "datetime(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Data de criação do registro"),
                updated_at = table.Column<DateTime>(type: "datetime(0)", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP", comment: "Data de atualização do registro"),
                deleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false, comment: "registro deletado virtualmente")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_suppliers", x => x.id);
                table.ForeignKey(
                    name: "FK_suppliers_operations_operation_id",
                    column: x => x.operation_id,
                    principalTable: "operations",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
                table.ForeignKey(
                    name: "FK_suppliers_users_changed_by_user_id",
                    column: x => x.changed_by_user_id,
                    principalTable: "users",
                    principalColumn: "id");
                table.ForeignKey(
                    name: "FK_suppliers_users_created_by_user_id",
                    column: x => x.created_by_user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateTable(
            name: "supplier_contacts",
            columns: table => new
            {
                id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                name = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false, comment: "Nome do contato"),
                phone = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: true, comment: "Telefone do contato"),
                email = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, comment: "Email do contato"),
                supplier_id = table.Column<long>(type: "bigint", nullable: false, comment: "Fornecedor associado ao contato"),
                created_at = table.Column<DateTime>(type: "datetime(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Data de criação do registro"),
                updated_at = table.Column<DateTime>(type: "datetime(0)", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP", comment: "Data de atualização do registro"),
                deleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false, comment: "registro deletado virtualmente")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_supplier_contacts", x => x.id);
                table.ForeignKey(
                    name: "FK_supplier_contacts_suppliers_supplier_id",
                    column: x => x.supplier_id,
                    principalTable: "suppliers",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Cascade);
            })
            .Annotation("MySQL:Charset", "utf8mb4");

        migrationBuilder.CreateIndex(
            name: "IX_supplier_contacts_supplier_id",
            table: "supplier_contacts",
            column: "supplier_id");

        migrationBuilder.CreateIndex(
            name: "IX_suppliers_changed_by_user_id",
            table: "suppliers",
            column: "changed_by_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_suppliers_created_by_user_id",
            table: "suppliers",
            column: "created_by_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_suppliers_operation_id",
            table: "suppliers",
            column: "operation_id");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "supplier_contacts");

        migrationBuilder.DropTable(
            name: "suppliers");
    }
}
