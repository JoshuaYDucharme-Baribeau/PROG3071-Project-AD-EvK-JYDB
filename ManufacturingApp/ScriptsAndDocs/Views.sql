
Use FogLightManufacturing;
Go

Create or Alter View dbo.vw_InventoryStatus
As
Select b.BinID, c.ComponentID, c.ComponentName,
	   b.BinName, b.BinLocation, b.CurrentQuantity, b.LastUpdated
From dbo.InventoryBin b
Inner Join dbo.Component c
On b.ComponentID = c.ComponentID;
Go