using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingDay.Web.Database.Migrations
{
    /// <inheritdoc />
    public partial class UniqueMobileToken : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // EF runs this in one transaction, but MySQL commits implicitly before ALTER TABLE / CREATE INDEX, so it
            // is not all-or-nothing: the cleanup commits first, then each DDL statement is atomic on its own. Every
            // step is safe to rerun, so a migration that failed halfway is simply applied again on the next start.

            // The unique index can't be created while duplicates exist. For each device token, keep the newest row
            // (highest Id) with the latest activity dates of all its copies, so nobody gets a reminder they shouldn't,
            // and move user links of the removed copies to it; deleting them would cascade to UserTokens.
            migrationBuilder.Sql("""
                CREATE TEMPORARY TABLE MobileTokenKeep AS
                SELECT Token,
                       MAX(Id) AS KeepId,
                       MAX(LastSend) AS LastSend,
                       MAX(LastWorkoutDateTime) AS LastWorkoutDateTime,
                       MAX(LastBodyControlDateTime) AS LastBodyControlDateTime
                FROM MobileTokens
                GROUP BY Token
                HAVING COUNT(*) > 1;
                """);

            migrationBuilder.Sql("""
                UPDATE MobileTokens m
                JOIN MobileTokenKeep k ON m.Id = k.KeepId
                SET m.LastSend = k.LastSend,
                    m.LastWorkoutDateTime = k.LastWorkoutDateTime,
                    m.LastBodyControlDateTime = k.LastBodyControlDateTime;
                """);

            migrationBuilder.Sql("""
                UPDATE UserTokens u
                JOIN MobileTokens m ON u.TokenId = m.Id
                JOIN MobileTokenKeep k ON m.Token = k.Token
                SET u.TokenId = k.KeepId
                WHERE m.Id <> k.KeepId;
                """);

            migrationBuilder.Sql("""
                DELETE m FROM MobileTokens m
                JOIN MobileTokenKeep k ON m.Token = k.Token
                WHERE m.Id <> k.KeepId;
                """);

            migrationBuilder.Sql("DROP TEMPORARY TABLE MobileTokenKeep;");

            // No real FCM token is this long; such a row would make the varchar(255) change fail in strict mode.
            migrationBuilder.Sql("DELETE FROM MobileTokens WHERE CHAR_LENGTH(Token) > 255;");

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "MobileTokens",
                type: "varchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.CreateIndex(
                name: "IX_MobileTokens_Token",
                table: "MobileTokens",
                column: "Token",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_MobileTokens_Token",
                table: "MobileTokens");

            migrationBuilder.AlterColumn<string>(
                name: "Token",
                table: "MobileTokens",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(255)",
                oldMaxLength: 255);
        }
    }
}
