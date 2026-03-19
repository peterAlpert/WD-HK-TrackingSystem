using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WD_HK_TrackingSystem.Migrations
{
    /// <inheritdoc />
    public partial class init2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Checks_Lockers_LockerId",
                table: "Checks");

            migrationBuilder.DropForeignKey(
                name: "FK_Checks_Users_SupervisorId",
                table: "Checks");

            migrationBuilder.DropIndex(
                name: "IX_Checks_LockerId",
                table: "Checks");

            migrationBuilder.DropIndex(
                name: "IX_Checks_SupervisorId",
                table: "Checks");

            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Checks");

            migrationBuilder.DropColumn(
                name: "LockerId",
                table: "Checks");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Checks");

            migrationBuilder.RenameColumn(
                name: "CheckTime",
                table: "Checks",
                newName: "Date");

            migrationBuilder.AlterColumn<string>(
                name: "QrCode",
                table: "Lockers",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Lockers",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Lockers",
                type: "float",
                nullable: false,
                defaultValue: 0.0);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Checks",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "QrCode",
                table: "Checks",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "Lockers");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "Lockers");

            migrationBuilder.DropColumn(
                name: "QrCode",
                table: "Checks");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "Checks",
                newName: "CheckTime");

            migrationBuilder.AlterColumn<string>(
                name: "QrCode",
                table: "Lockers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Checks",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "Checks",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "LockerId",
                table: "Checks",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "Checks",
                type: "float",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Checks_LockerId",
                table: "Checks",
                column: "LockerId");

            migrationBuilder.CreateIndex(
                name: "IX_Checks_SupervisorId",
                table: "Checks",
                column: "SupervisorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Checks_Lockers_LockerId",
                table: "Checks",
                column: "LockerId",
                principalTable: "Lockers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Checks_Users_SupervisorId",
                table: "Checks",
                column: "SupervisorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
