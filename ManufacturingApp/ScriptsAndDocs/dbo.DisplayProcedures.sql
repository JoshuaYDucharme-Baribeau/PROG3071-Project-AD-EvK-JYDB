
Use FogLightManufacturing;
Go

Create or Alter Procedure dbo.DisplayStatus
As
Begin
	Set Nocount On;

	Select
		BinName,
		ComponentName,
		BinLocation,
		CurrentQuantity,
		LastUpdated
	From dbo.vw_InventoryStatus
	Order By BinID;
End;
Go

