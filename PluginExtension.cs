using Autodesk.AutoCAD.Runtime;
using Autodesk.Windows;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace AutoCAD_2027_Plugin_CS1
{
    public class PluginExtension : IExtensionApplication
    {
        public void Initialize()
        {
            try
            {
                // Core UI elements are not ready yet. 
                // We subscribe to the Idle event loop to wait for the UI engine.
                AcadApp.Idle += OnAutoCADIdle;
            }
            catch (global::System.Exception)
            {
                // Initialization must not throw; ignore non-fatal failures
            }
        }

        private void OnAutoCADIdle(object sender, EventArgs e)
        {
            // Unsubscribe immediately so this code runs EXACTLY once on startup
            AcadApp.Idle -= OnAutoCADIdle;

            try
            {
                // Create a ribbon tab and panel with a button that calls the MyCommand command
                var ribbon = ComponentManager.Ribbon;
                if (ribbon != null)
                {
                    // Use a stable id so we don't create duplicates
                    string tabId = "MY_PLUGIN_TAB";
                    RibbonTab tab = ribbon.FindTab(tabId);
                    if (tab == null)
                    {
                        tab = new RibbonTab { Title = "STRUCTHAVEN", Id = tabId };
                        ribbon.Tabs.Add(tab);
                    }

                    // Create or find panel
                    string panelId = "MY_PLUGIN_PANEL";
                    RibbonPanel panel = tab.Panels.FirstOrDefault(p => p.Source != null && p.Source.Id == panelId);
                    if (panel == null)
                    {
                        var panelSource = new RibbonPanelSource { Title = "Tools", Id = panelId };
                        panel = new RibbonPanel { Source = panelSource };
                        tab.Panels.Add(panel);
                    }

                    // Add a button that executes the command
                    string buttonId = "MYCOMMAND_BUTTON";
                    bool exists = panel.Source.Items.OfType<RibbonButton>().Any(b => b.Id == buttonId);
                    if (!exists)
                    {
                        var btn = new RibbonButton
                        {
                            Id = buttonId,
                            Text = "MyCommand",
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
                                    "AutoCAD_2027_Plugin_CS1.Assets.tablet16.png");

                            btn.LargeImage =
                                LoadEmbeddedImage(
                                    "AutoCAD_2027_Plugin_CS1.Assets.tablet32.png");
                        }
                        catch
                        {

                        }

                        // Use a simple ICommand implementation to execute the AutoCAD command
                        btn.CommandHandler = new ExecuteCommandHandler("MyCommand");

                        // Tooltip / hover description
                        try
                        {
                            btn.ToolTip = "Writes a greeting message to the command line.\nKeyboard shortcut: SH1";
                        }
                        catch { }

                        panel.Source.Items.Add(btn);
                    }

                    // Add a second button that executes the MyPickFirst command
                    string buttonId2 = "MYPICKFIRST_BUTTON";
                    bool exists2 = panel.Source.Items.OfType<RibbonButton>().Any(b => b.Id == buttonId2);
                    if (!exists2)
                    {
                        var btn2 = new RibbonButton
                        {
                            Id = buttonId2,
                            Text = "MyPickFirst",
                            ShowText = true,
                            ShowImage = true,
                            Size = RibbonItemSize.Large,
                            Orientation = System.Windows.Controls.Orientation.Vertical
                        };

                        // Reuse the existing image-loading logic; fall back silently if not available
                        try
                        {

                            btn2.LargeImage =
                                LoadEmbeddedImage(
                                    "AutoCAD_2027_Plugin_CS1.Assets.calc32.png");
                        }
                        catch
                        {
                        }

                        btn2.CommandHandler = new ExecuteCommandHandler("MyPickFirst");

                        // Tooltip / hover description
                        try
                        {
                            btn2.ToolTip = "Run MyPickFirst: operates on the current selection (pickfirst) if present.";
                        }
                        catch { }

                        panel.Source.Items.Add(btn2);
                    }

                    // Force the Ribbon to physically redraw and bring the tab into focus
                    tab.IsActive = true;
                }
            }
            catch (global::System.Exception)
            {
                // Silently swallow background worker exception
            }
        }

        public void Terminate()
        {
            // Add your termination code here
        }

        private static ImageSource LoadEmbeddedImage(string resourceName)
        {
            Assembly asm = Assembly.GetExecutingAssembly();

            using (Stream stream = asm.GetManifestResourceStream(resourceName))
            {
                if (stream == null)
                    return null;

                BitmapImage bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = stream;
                bmp.EndInit();
                bmp.Freeze();

                return bmp;
            }
        }

        // Small ICommand implementation that sends the named command to AutoCAD
        private class ExecuteCommandHandler : ICommand
        {
            private readonly string _commandText;

            public ExecuteCommandHandler(string commandText)
            {
                _commandText = commandText;
            }

            public event EventHandler CanExecuteChanged { add { } remove { } }

            public bool CanExecute(object parameter) => true;

            public void Execute(object parameter)
            {
                try
                {
                    // Ensure the command ends with a space and is terminated properly
                    var doc = AcadApp.DocumentManager.MdiActiveDocument;
                    if (doc != null)
                    {
                        doc.SendStringToExecute(_commandText + "\n", true, false, false);
                    }
                }
                catch
                {
                    // swallow exceptions from UI command invocation
                }
            }
        }
    }
}
