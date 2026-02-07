using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using DatabaseContext.Entities;
using DatabaseContext.IniHelper;
using static System.Data.Entity.Migrations.Model.UpdateDatabaseOperation;

namespace DatabaseContext
{
    public class DBCon : DbContext
    {
        public DBCon() : base(GetConnectionString()) { }

        private static string GetConnectionString()
        {
            string name = IniConfigHelper.GetValue("Database", "Name");
            string providerName = IniConfigHelper.GetValue("Database", "ProviderName");
            string dataSource = IniConfigHelper.GetValue("Database", "DataSource");
            string databaseName = IniConfigHelper.GetValue("Database", "DatabaseName");
            string userId = IniConfigHelper.GetValue("Database", "UserId");
            string password = IniConfigHelper.GetValue("Database", "Password");
            string integratedSec = IniConfigHelper.GetValue("Database", "IntegratedSecurity");

            string connectionString = $"Data Source = {dataSource}; Initial Catalog = {databaseName}; User Id = {userId}; Password = {password}; Encrypt=True;TrustServerCertificate=True";

            System.Diagnostics.Debug.WriteLine("ConnectionString: " + connectionString);
            return connectionString;
        }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            var Migration = Convert.ToBoolean(ConfigurationManager.AppSettings["Migration"]);
            if (Migration)
            {
                Database.SetInitializer<DBCon>(new MigrateDatabaseToLatestVersion<DBCon, DatabaseContext.Migrations.Configuration>());
            }
            else
            {
                Database.SetInitializer<DBCon>(new CreateDatabaseIfNotExists<DBCon>());
            }
        }


        public DbSet<User> Users { get; set; }

    }
}