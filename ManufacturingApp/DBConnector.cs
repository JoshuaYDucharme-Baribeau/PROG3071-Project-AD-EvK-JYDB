/*
 * FILE             : DBConnector.cs
 * PROJECT          : ADV SQL Project
 * PROGRAMMERS      : Deland, A.; Ducharme-Baribeau, J.; vanKooy, E.
 * FIRST VERSION    : November 19 2026
 * DESCRIPTION      : C# Source file for managing the DB connections
 */

using Microsoft.Data.SqlClient;


namespace ManufacturingApp
{

    //static class so that it doesn't need to be instantiated
    static internal class DBConnector
    {
        const string _connectionString = 
            "Server=localhost;Database=FogLightManufacturing;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";
        
        internal static SqlConnection GetConnection()
        { return new SqlConnection(_connectionString); }
    }
}
