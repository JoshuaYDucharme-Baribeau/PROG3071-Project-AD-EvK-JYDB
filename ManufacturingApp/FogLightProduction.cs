using System;
using System.Data;
using Microsoft.Data.SqlClient;

/*
* File             : FogLightProduction.cs
* Project          : ADV SQL Project
* Programmers      : Deland, A.; Ducharme-Baribeau, J.; vanKooy, E.
* First Version    : November 19 2026
* Description      : Source for methods pertaining to production.
*/
namespace ManufacturingApp
{
    internal class FogLightProduction
    {
        const string _connectionString = 
            "Server=localhost;Database=FogLightManufacturing;" +
            "Trusted_Connection=True;TrustServerCertificate=True;";

        /*
        * Method     : ManufactureFogLight
        * Description:
        *   Calls ManufactureFogLights procedure.
        * Parameters :
        *   int amount - The number of lights to manufacture.
        * Returns    : void.
        */
        internal void ManufactureFogLight(int amount)
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("[dbo].[ManufactureFogLights]", conn);
                cmd.CommandType = CommandType.StoredProcedure;


                // Create paramaters to pass between app & procedure
                cmd.Parameters.AddWithValue("@Quantity", amount);
                var outputMessage = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 255)
                { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outputMessage);

                var returnValue = new SqlParameter("@ReturnVal", SqlDbType.Int)
                { Direction = ParameterDirection.ReturnValue };
                cmd.Parameters.Add(returnValue);

                conn.Open();
                cmd.ExecuteNonQuery();

                int resultCode = (int)(returnValue.Value ?? -2);
                string message = outputMessage.Value?.ToString() ?? "Unknown Status";

                if (resultCode == 0)
                {
                    UserInterface.Clear_screen();
                    UserInterface.ManufacturingSuccess(message);
                }
                else
                {
                    UserInterface.ManufacturingError(message);
                }

            }
            catch (SqlException ex)
            {
                UserInterface.ManufacturingError(ex.Message);
            }
            return;
        }

        /*
        * Method     : AddParts
        * Description: 
        *   Calls Restock procedure.
        * Parameters : None.
        * Returns    : void.
        */
        internal void AddParts()
        {
            try
            {
                using SqlConnection conn = new SqlConnection(_connectionString);
                using SqlCommand cmd = new SqlCommand("[dbo].[Restock]", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                // Params to pass between app & procedure
                var outputMessage = new SqlParameter("@ResultMessage", SqlDbType.VarChar, 255);
                { Direction = ParameterDirection.Output };
                cmd.Parameters.Add(outputMessage);

                var returnValue = new SqlParameter("@ReturnVal", SqlDbType.Int)
                { Direction = ParameterDirection.ReturnValue };
                cmd.Parameters.Add(returnValue);

                conn.Open();
                cmd.ExecuteNonQuery();

                int resultCode = (int)(returnValue.Value ?? -2);
                string message = outputMessage.Value?.ToString() ?? "Unknown Status";

                if (resultCode == 0)
                {
                    UserInterface.Clear_screen();
                    UserInterface.ManufacturingSuccess("\n[Restock Successful] " + message);
                }
                else
                {
                    UserInterface.ManufacturingError(message);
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
}
