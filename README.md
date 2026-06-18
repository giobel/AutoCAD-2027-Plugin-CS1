## Boilerplate for Autocad 2027 ribbon panel.

### Installation:
1. Create a folder called *AutoCAD_2027_Plugin_CS1.bundle* in %AppData%\Autodesk\ApplicationPlugins\
2. Copy *PackageContents.xml* into this folder 
3. Create a subfolder *Contents*. The post build event will automatically copy the .dll to this folder

<img width="956" height="248" alt="image" src="https://github.com/user-attachments/assets/4a8fda9f-305a-4750-a5f6-4e3544f6302a" />

### Add a button
Open *myCommands.cs*, copy/paste these lines and replace *MyCommand* with another unique name

```csharp
        //command name
        [CommandMethod("MyGroup", "MyCommand", "MyCommandLocal", CommandFlags.Modal)]
        //this can be used as shortcut
        [CommandMethod("MyGroup", "SH1", CommandFlags.Modal)]

        public void MyCommand() // This method can have any name
        {
            // Put your command code here
            Document doc = AcadApp.DocumentManager.MdiActiveDocument;
            Autodesk.AutoCAD.EditorInput.Editor ed;
            if (doc != null)
            {
                ed = doc.Editor;
                ed.WriteMessage("Hello Structhaven member!");
            }
        }
```

Open *PluginExtension.cs*, copy/paste these lines and rename the buttonId, text, icons, command handler and tooltip:

```csharp
// Add a button that executes the command
string buttonId = "MYCOMMAND_BUTTON"; //RENAME
bool exists = panel.Source.Items.OfType<RibbonButton>().Any(b => b.Id == buttonId);
if (!exists)
{
    var btn = new RibbonButton
    {
        Id = buttonId,
        Text = "MyCommand", //RENAME
        ShowText = true,
        ShowImage = true,
        Size = RibbonItemSize.Large,
        Orientation = System.Windows.Controls.Orientation.Vertical
    };

    // Try to load a PNG from the Assets folder next to the plugin DLL; fall back to programmatic image
    try
    {
        btn.Image =
            LoadEmbeddedImage(
                "AutoCAD_2027_Plugin_CS1.Assets.tablet16.png"); //RENAME

        btn.LargeImage =
            LoadEmbeddedImage(
                "AutoCAD_2027_Plugin_CS1.Assets.tablet32.png"); //RENAME
    }
    catch
    {

    }

    // Use a simple ICommand implementation to execute the AutoCAD command
    btn.CommandHandler = new ExecuteCommandHandler("MyCommand"); //RENAME

    // Tooltip / hover description
    try
    {
        btn.ToolTip = "Writes a greeting message to the command line.\nKeyboard shortcut: SH1"; //UPDATE
    }
    catch { }

    panel.Source.Items.Add(btn);
}
```
