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
string buttonId2 = "MYPICKFIRST_BUTTON"; //RENAME: buttonId3 = "THIRD_BUTTON"
bool exists2 = panel.Source.Items.OfType<RibbonButton>().Any(b => b.Id == buttonId2); //RENAME: bool exists3 = ... buttonId3...
if (!exists2)
{
    var btn2 = new RibbonButton //RENAME: btn3 = ...
    {
        Id = buttonId2, //RENAME: buttonId3
        Text = "MyPickFirst", //RENAME
        ShowText = true,
        ShowImage = true,
        Size = RibbonItemSize.Large,
        Orientation = System.Windows.Controls.Orientation.Vertical
    };

    // Reuse the existing image-loading logic; fall back silently if not available
    try
{
        btn2.Image = LoadEmbeddedImage("AutoCAD_2027_Plugin_CS1.Assets.tablet16.png"); //RENAME: btn3.Image = ...

        btn2.LargeImage = LoadEmbeddedImage("AutoCAD_2027_Plugin_CS1.Assets.calc32.png"); //RENAME btn3.LargeImage = ...
    }
    catch
    {
    }

    btn2.CommandHandler = new ExecuteCommandHandler("MyPickFirst"); //RENAME btn3.CommandHandler = ... "NewCommandCreatedBefore"

    // Tooltip / hover description
    try
    {
        btn2.ToolTip = "Run MyPickFirst: operates on the current selection (pickfirst) if present."; //RENAME: btn3.Tooltip = ...
    }
    catch { }

    panel.Source.Items.Add(btn2); //RENAME btn3
}```
