using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FS.Store.DAL.Migrations
{
    /// <inheritdoc />
    public partial class CreateTotalSaleByCashInCashClosingEntity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "total_sale_by_cash",
                table: "cash_closing",
                type: "decimal(10,2)",
                nullable: false,
                defaultValue: 0m,
                comment: "Valor total da venda em dinheiro");

            migrationBuilder.Sql(@"
    UPDATE cash_closing cc
	INNER JOIN cash_register_session crs ON crs.id = cc.cash_register_session_id  
	SET cc.total_sale_by_cash = (cc.cash_closing_amount + cc.total_expenses + cc.total_withdrawal ) - (cc.total_cash_inflows + crs.opening_amount );
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "total_sale_by_cash",
                table: "cash_closing");
        }
    }
}
