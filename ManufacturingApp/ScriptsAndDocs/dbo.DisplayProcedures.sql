
Use FogLightManufacturing;
Go

Create or Alter Procedure dbo.DisplayStatus
As
Begin
	Set Nocount On;

	Select BinName, ComponentName, BinLocation,
	CurrentQuantity, LastUpdated

	From dbo.vw_InventoryStatus
	Order By BinID;
End;
Go

Create or Alter Procedure dbo.ProductionSummary
As
Begin
	Set Nocount On;

	Select Count(*) As TotalFogLights, IsNull(Sum(Price), 0.00) As TotalProductionValue,
	Min(FogLightTimestamp) As FirstLamp, Max(FoglightTimestamp) As LastLamp,
	(Select Count(*) From dbo.manufacturingInstances Where Status = 'Success') As SuccessfulRuns,
	(Select Count(*) From dbo.OperationLogs Where EventType = 'Manufacturing Failure') As FailedAttempts,
	(Select IsNull(Sum(QuantityAdded), 0) From dbo.RestockHistory) As TotalParts
	From dbo.FogLight;
End;
Go
Create or Alter Procedure dbo.ManufacturingLogs
As
Begin
	Set Nocount On;

	Select LogID, EventType, LogDescription, LogTimestamp

	From dbo.OperationLogs
	Order By LogTimestamp Desc;
End;
Go