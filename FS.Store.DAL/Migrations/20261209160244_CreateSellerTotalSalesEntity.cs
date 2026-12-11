using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace FS.Store.DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateSellerTotalSalesEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "seller_total_sales",
                columns: table => new
                {
                    id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    date = table.Column<DateTime>(type: "date", nullable: false, comment: "Data das vendas"),
                    amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false, comment: "Valor total das vendas"),
                    notes = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: true, comment: "Observações"),
                    seller_id = table.Column<Guid>(type: "char(36)", nullable: false, comment: "Vendedor"),
                    operation_id = table.Column<Guid>(type: "char(36)", nullable: false, comment: "ID da Operação"),
                    created_at = table.Column<DateTime>(type: "datetime(0)", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP", comment: "Data de criação do registro"),
                    updated_at = table.Column<DateTime>(type: "datetime(0)", nullable: true, defaultValueSql: "CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP", comment: "Data de atualização do registro"),
                    deleted = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: false, comment: "registro deletado virtualmente")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_seller_total_sales", x => x.id);
                    table.ForeignKey(
                        name: "FK_seller_total_sales_operations_operation_id",
                        column: x => x.operation_id,
                        principalTable: "operations",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_seller_total_sales_users_seller_id",
                        column: x => x.seller_id,
                        principalTable: "users",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                },
                comment: "Registra o valor total vendido pelos vendedores")
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_seller_total_sales_operation_id",
                table: "seller_total_sales",
                column: "operation_id");

            migrationBuilder.CreateIndex(
                name: "IX_seller_total_sales_seller_id",
                table: "seller_total_sales",
                column: "seller_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "seller_total_sales");
        }
    }
}
