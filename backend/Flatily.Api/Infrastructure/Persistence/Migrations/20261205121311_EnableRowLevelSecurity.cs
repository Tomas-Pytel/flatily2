using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flatily.Api.Infrastructure.Persistence.Migrations
{
    public partial class EnableRowLevelSecurity : Migration
    {
        // This migration enables row-level security for all tables in the public schema
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(SetRowLevelSecurity("enable"));
        }

        // This migration disables row-level security for all tables in the public schema
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(SetRowLevelSecurity("disable"));
        }

        // RLS without policies blocks the Supabase roles anon and authenticated (Data API).
        // Our API connects as the table owner, so RLS does not block it.
        // EF does not know about RLS: every new table needs it too (see RowLevelSecurityTests).
        private static string SetRowLevelSecurity(string action)
        {
            return $"""
                do $$
                declare t record;
                begin
                    for t in select tablename from pg_tables where schemaname = 'public' loop
                        execute format('alter table public.%I {action} row level security', t.tablename);
                    end loop;
                end $$;
                """;
        }
    }
}
