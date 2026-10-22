
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PDKS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddTenantRowLevelSecurity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                ALTER TABLE public.tenants
                    ENABLE ROW LEVEL SECURITY;

                ALTER TABLE public.tenants
                    FORCE ROW LEVEL SECURITY;

                CREATE POLICY tenants_tenant_isolation
                    ON public.tenants
                    AS PERMISSIVE
                    FOR ALL
                    TO pdks_runtime
                    USING (
                        "Id" = NULLIF(
                            current_setting('app.tenant_id', true),
                            ''
                        )::uuid
                    )
                    WITH CHECK (
                        "Id" = NULLIF(
                            current_setting('app.tenant_id', true),
                            ''
                        )::uuid
                    );
                """);

            migrationBuilder.Sql(
                """
                ALTER TABLE public.companies
                    ENABLE ROW LEVEL SECURITY;

                ALTER TABLE public.companies
                    FORCE ROW LEVEL SECURITY;

                CREATE POLICY companies_tenant_isolation
                    ON public.companies
                    AS PERMISSIVE
                    FOR ALL
                    TO pdks_runtime
                    USING (
                        "TenantId" = NULLIF(
                            current_setting('app.tenant_id', true),
                            ''
                        )::uuid
                    )
                    WITH CHECK (
                        "TenantId" = NULLIF(
                            current_setting('app.tenant_id', true),
                            ''
                        )::uuid
                    );
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(
                """
                DROP POLICY IF EXISTS companies_tenant_isolation
                    ON public.companies;

                ALTER TABLE public.companies
                    NO FORCE ROW LEVEL SECURITY;

                ALTER TABLE public.companies
                    DISABLE ROW LEVEL SECURITY;
                """);

            migrationBuilder.Sql(
                """
                DROP POLICY IF EXISTS tenants_tenant_isolation
                    ON public.tenants;

                ALTER TABLE public.tenants
                    NO FORCE ROW LEVEL SECURITY;

                ALTER TABLE public.tenants
                    DISABLE ROW LEVEL SECURITY;
                """);
        }
    }
}
