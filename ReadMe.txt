INSTRUCTIONS FOR DATABASE SET UP AND RUNNING

1. Ensure the contents of the submission folder are unzipped.

2. Open SQL Server Management Studio 22 and connect to your localhost server.

3. In SQL Server Management Studio 22, open the following scripts found in 'ManufacturingApp/ScriptsAndDocs':
	FogLightDatabase.sql
	AddData_FogLights.sql
	Views.sql
	dbo.Restock.sql
	dbo.ManufactureFogLights.sql
	dbo.DisplayProcedures.sql
	TriggersIndexes.sql

4. Run the entirety of each of the above scripts in the order they are listed above.

5. Start the Console App. You may find the executable here: 'ManufacturingApp/bin/Debug/net10.0/ManufacturingApp.exe'. You may also run the app by opening the 'ManufacturingApp/ManufacturingApp.slnx' and running it from Visual Studio.


FOR VIEWING VISUALIZATIONS

1. Open the Excel workbook 'ManufacturingApp/ManufacturingApp.xlsx'

2. If a security warning appears, select "Enable Content"

3. Note that there may be existing visualizations from previous connections. It is important to go to the data tab and select "Refresh All" (Data>Refresh All) to update the visualizations

4. Excel may prompt you to connect to a database, ensure it is localhost and to select "Use my current Credentials", then press connect.

5. Press 'Okay' if/when prompted to use an unencrypted source

6. NOTE: TO UPDATE THE VISUALIZATION CHARTS --> In Excel go to the data tab and select "Refresh All" (Data>Refresh All). Repeat when the data has changed.