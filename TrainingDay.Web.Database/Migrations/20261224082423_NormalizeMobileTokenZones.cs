using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TrainingDay.Web.Database.Migrations
{
    /// <inheritdoc />
    public partial class NormalizeMobileTokenZones : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // The app used to register before Firebase gave it a token, which saved a row with an empty one. It can't
            // receive pushes, and FirebaseTokenDto rejects empty tokens now. Links in UserTokens go with it (cascade).
            migrationBuilder.Sql("DELETE FROM MobileTokens WHERE TRIM(Token) = '';");

            // Data only: rewrites the zone formats older app versions sent to "+03:00", the format MobileTokenManager
            // stores now. Each step skips rows that are already converted, so it is safe to rerun. Values without a
            // readable offset are left alone; reminders use the default zone for them, and the app replaces them the
            // next time it registers.

            // TimeZoneInfo.DisplayName: "(UTC+03:00) Minsk"
            migrationBuilder.Sql("""
                UPDATE MobileTokens
                SET Zone = SUBSTRING(Zone, 5, 6)
                WHERE Zone REGEXP '^[(](UTC|GMT)[+-](0[0-9]|1[0-4]):[0-5][0-9][)]';
                """);

            // "(UTC) Coordinated Universal Time"
            migrationBuilder.Sql("""
                UPDATE MobileTokens
                SET Zone = '+00:00'
                WHERE Zone REGEXP '^[(](UTC|GMT)[)]';
                """);

            // Negative BaseUtcOffset.ToString(): "-05:00:00"
            migrationBuilder.Sql("""
                UPDATE MobileTokens
                SET Zone = LEFT(Zone, 6)
                WHERE Zone REGEXP '^[+-](0[0-9]|1[0-4]):[0-5][0-9]:[0-5][0-9]$';
                """);

            // Zero or positive BaseUtcOffset.ToString(): "03:00:00", and "03:00"
            migrationBuilder.Sql("""
                UPDATE MobileTokens
                SET Zone = CONCAT('+', LEFT(Zone, 5))
                WHERE Zone REGEXP '^(0[0-9]|1[0-4]):[0-5][0-9](:[0-5][0-9])?$';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // The deleted row was unusable. The original formats aren't kept, and earlier server versions read "+03:00" too, so there is nothing to undo.
        }
    }
}
