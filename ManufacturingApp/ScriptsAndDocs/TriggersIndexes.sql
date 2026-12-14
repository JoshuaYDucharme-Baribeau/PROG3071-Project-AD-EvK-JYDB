
Use FogLightManufacturing;
Go

-- Log when a bin hits 0
Create Or Alter Trigger dbo.trg_InventoryBin_AfterUpdate
On dbo.InventoryBin
After Update
As
Begin
    Set Nocount On;

    If Update(CurrentQuantity)
    Begin
        Insert Into dbo.OperationLogs (EventType, LogDescription)
        Select 'Bin Emptied',
        i.BinName + ' (' + c.ComponentName + ') has been emptied!'
        From inserted i
        Inner Join deleted d On i.BinID = d.BinID
        Inner Join dbo.Component c On i.ComponentID = c.ComponentID
        Where i.CurrentQuantity = 0 And d.CurrentQuantity > 0;
    End
End;
Go

-- Indexes
Create Nonclustered Index IX_OperationLogs_Timestamp
On dbo.OperationLogs (LogTimestamp desc) Include (EventType, LogDescription);

Create Nonclustered Index IX_OperationLogd_Fails
On dbo.OperationLogs (EventType)
Where EventType = 'Manufacturing Failure';