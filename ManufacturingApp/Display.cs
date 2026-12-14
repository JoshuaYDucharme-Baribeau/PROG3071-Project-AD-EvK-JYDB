using System;
using System.Data;
using Microsoft.Data.SqlClient;
/*
* File             : Display.cs
* Project          : ADV SQL Project
* Programmers      : Deland, A.; Ducharme-Baribeau, J.; vanKooy, E.
* First Version    : November 20 2026
* Description      : Source for methods pertaining to data displays.
*/
namespace ManufacturingApp
{
	internal class Display
	{
        const string _connectionString =
            "Server=localhost;Database=FogLightManufacturing;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        /*
        * Method     : DisplayProdSum
        * Description:
        *   Displays production summary using dbo.ProductionSummary.
        * Parameters : None.
        * Returns    : void.
        */
        internal void DisplayProdSum()
		{
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("[dbo].[ProductionSummary]", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                
                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();

                UserInterface.Clear_screen();
                Console.WriteLine("=== PRODUCTION SUMMARY ===");

                if (reader.Read())
                {
                    string firstLamp = reader["FirstLampManufactured"] == DBNull.Value
                        ? "N/A"
                        : Convert.ToDateTime(reader["FirstLampManufactured"]).ToString("yyyy-MM-dd HH:mm:ss");

                    string latestLamp = reader["LatestLampManufactured"] == DBNull.Value
                        ? "N/A"
                        : Convert.ToDateTime(reader["LatestLampManufactured"]).ToString("yyyy-MM-dd HH:mm:ss");
                    
                    string dReader = reader["TotalProductionValue"]  == DBNull.Value
                        ? "N/A"
                        : Convert.ToDecimal(reader["TotalProductionValue"]).ToString("F2");

                    Console.WriteLine($"Total Fog Lights Manufactured : {reader["TotalFogLightsManufactured"]}");
                    Console.WriteLine($"Total Production Value        : {dReader}");
                    Console.WriteLine($"First Lamp Manufactured       : {firstLamp}");
                    Console.WriteLine($"Latest Lamp Manufactured      : {latestLamp}");
                    Console.WriteLine($"Successful Production Runs    : {reader["SuccessfulRuns"]}");
                    Console.WriteLine($"Failed Attempts               : {reader["FailedAttempts"]}");
                    Console.WriteLine($"Total Parts Stocked (All-Time): {reader["TotalPartsStocked"]}\n");
                }

                reader.Close();

                // Current inventory in bins
                DisplayInventory(clearScreen: false);
            }
            catch (SqlException ex)
            {
                UserInterface.ManufacturingError(ex.Message);
            }
            return;
        }

        /*
        * Method     : DisplayLogs
        * Description:
        *   Displays the logs from dbo.ManufacturingLogs.
        * Parameters : None.
        * Returns    : void.
        */
        internal void DisplayLogs()
		{
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("[dbo].[ManufacuringLogs]", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();

                UserInterface.Clear_screen();
                Console.WriteLine("=== MANUFACTURING & OPERATIONAL LOGS ===");
                Console.WriteLine($"{"ID",-5} {"Timestamp",-21} {"Event Type",-25} {"Description"}");
                Console.WriteLine(new string('-', 95));

                while (reader.Read())
                {
                    int logId = Convert.ToInt32(reader["LogID"]);
                    DateTime ts = Convert.ToDateTime(reader["LogTimestamp"]);
                    string eventType = reader["EventType"].ToString() ?? "";
                    string desc = reader["LogDescription"].ToString() ?? "";

                    Console.WriteLine($"{logId,-5} {ts:yyyy-MM-dd HH:mm:ss} {eventType,-25} {desc}");
                }
            }
            catch (SqlException ex)
            {
                UserInterface.ManufacturingError(ex.Message);
            }
            return;
        }

        /*
        * Method     : DisplayInventory
        * Description:
        *   Displays inventory from dbo.DisplayStatus.
        * Parameters : None.
        * Returns    : void.
        */
        internal void DisplayInventory(bool clearScreen)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("[dbo].[DisplayStatus]", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                conn.Open();
                using SqlDataReader reader = cmd.ExecuteReader();

                if (clearScreen)
                {
                    UserInterface.Clear_screen();
                }

                Console.WriteLine("=== CURRENT INVENTORY STATUS ===");
                Console.WriteLine($"{"Bin Name",-16} {"Component",-12} {"Location",-14} {"Qty",-6} {"Last Updated"}");
                Console.WriteLine(new string('-', 72));

                while (reader.Read())
                {
                    string binName = reader["BinName"].ToString() ?? "";
                    string compName = reader["ComponentName"].ToString() ?? "";
                    string location = reader["BinLocation"].ToString() ?? "";
                    int qty = Convert.ToInt32(reader["CurrentQuantity"]);
                    DateTime updated = Convert.ToDateTime(reader["LastUpdated"]);

                    Console.WriteLine($"{binName,-16} {compName,-12} {location,-14} {qty,-6} {updated:yyyy-MM-dd HH:mm:ss}");
                }
            }
            catch (SqlException ex)
            {
                UserInterface.ManufacturingError(ex.Message);
            }
            return;
        }
    }
}
