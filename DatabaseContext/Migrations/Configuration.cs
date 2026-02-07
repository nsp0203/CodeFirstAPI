namespace DatabaseContext.Migrations
{
    using System;
    using System.Configuration;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    public sealed class Configuration : DbMigrationsConfiguration<DatabaseContext.DBCon>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["Migration"]);
            AutomaticMigrationDataLossAllowed = Convert.ToBoolean(ConfigurationManager.AppSettings["Migration"]);
            ContextKey = typeof(DBCon).FullName;
        }

        protected override void Seed(DatabaseContext.DBCon context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
        }
    }
}
