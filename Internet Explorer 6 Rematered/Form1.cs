using Microsoft.VisualBasic;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.Core; // Added for CoreWebView2 types
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Internet_Explorer_6_Rematered
{
    public partial class Form1 : Form
    {
        // Inside your public partial class Form1 : Form
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wp, IntPtr lp);

        private const int EM_SETMARGINS = 0xD3;
        private const int EC_LEFTMARGIN = 0x1;

        private Image currentFavicon;
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr GetWindow(IntPtr hWnd, uint uCmd);

        private void SetAddressBarTextMargin()
        {
            // Find the actual 'Edit' child window of the ComboBox
            IntPtr textBoxHandle = GetWindow(toolStripComboBox1.ComboBox.Handle, 5);
            if (textBoxHandle == IntPtr.Zero) textBoxHandle = toolStripComboBox1.ComboBox.Handle;

            // 26 pixels is the "Sweet Spot" for IE6 icons
            SendMessage(textBoxHandle, EM_SETMARGINS, (IntPtr)EC_LEFTMARGIN, (IntPtr)26);
        }
        // A manual list to track history titles and URLs
        private List<CoreWebView2HistoryItem> manualHistory = new List<CoreWebView2HistoryItem>();

        // A small helper class to store history
        public class CoreWebView2HistoryItem
        {
            public string Title { get; set; }
            public string Uri { get; set; }
        }
        public Form1()
        {
            InitializeComponent();
            InitializeBrowser();
        }

        private async void InitializeBrowser()
        {
            // 1. Wait for the browser engine to start
            await webView21.EnsureCoreWebView2Async();

            // 2. Set the initial URL
            webView21.Source = new Uri("https://www.google.com");

            // 3. Attach the events so they update EVERY time a new page loads
            webView21.CoreWebView2.DocumentTitleChanged += (s, e) =>
            {
                this.Text = webView21.CoreWebView2.DocumentTitle + " - Microsoft Internet Explorer";
            };

            webView21.CoreWebView2.SourceChanged += (s, e) =>
            {
                toolStripComboBox1.Text = webView21.Source.ToString();
            };
}
        private bool isFullscreen = false;

        // Inside your Form1 class, add this nested class
        private class TextBoxIconWrapper : NativeWindow
        {
            private Form1 _parent;

            public TextBoxIconWrapper(Form1 parent, IntPtr handle)
            {
                _parent = parent;
                this.AssignHandle(handle);
            }

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                // 0xF is WM_PAINT. 0x47 is WM_WINDOWPOSCHANGED (helps with resizing)
                if ((m.Msg == 0xF || m.Msg == 0x47) && _parent.currentFavicon != null)
                {
                    using (Graphics g = Graphics.FromHwnd(this.Handle))
                    {
                        // Draw the favicon inside the text area
                        g.DrawImage(_parent.currentFavicon, new Rectangle(4, 1, 16, 16));
                    }
                }
            }
        }

        private TextBoxIconWrapper _txtWrapper;
        private void ApplyAddressBarHooks()
        {
            // Find the actual text-entry handle
            IntPtr editHandle = GetWindow(toolStripComboBox1.ComboBox.Handle, 5); // 5 = GW_CHILD
            IntPtr target = editHandle != IntPtr.Zero ? editHandle : toolStripComboBox1.ComboBox.Handle;

            // Set the left margin to 26 pixels to clear the 16x16 icon
            SendMessage(target, EM_SETMARGINS, (IntPtr)EC_LEFTMARGIN, (IntPtr)26);

            // Update the Drawing Wrapper if handle changed
            if (_txtWrapper == null || _txtWrapper.Handle != target)
            {
                _txtWrapper = new TextBoxIconWrapper(this, target);
            }

            toolStripComboBox1.ComboBox.Invalidate();
        }
        private void LoadDefaultIcon()
        {
            try
            {
                currentFavicon?.Dispose();

                // Path.Combine ensures it works correctly across all Windows versions
                string iconPath = System.IO.Path.Combine(Application.StartupPath, "Doc.ico");

                if (System.IO.File.Exists(iconPath))
                {
                    currentFavicon = Image.FromFile(iconPath);
                }
                else
                {
                    // If Doc.ico is missing, use a system default so the app doesn't error
                    currentFavicon = SystemIcons.WinLogo.ToBitmap();
                }
            }
            catch
            {
                currentFavicon = null;
            }
        }


    

        private async void Form1_Load(object sender, EventArgs e)
        {


            // Inside your initialization method
            


            // Wait for the CoreWebView2 to be ready
            await webView21.EnsureCoreWebView2Async();


            // This event catches any link that tries to open in a new window
            webView21.CoreWebView2.NewWindowRequested += (s, args) =>
            {
                // 1. Tell the system "I will handle this myself"
                args.Handled = true;

                // 2. Force the link to open in your current WebView2 window instead
                webView21.CoreWebView2.Navigate(args.Uri);
            };


            webView21.NavigationCompleted += (s, args) =>
            {
                // Use 'args' here because 'e' is already taken by Form1_Load
                UpdateBackMenu();

                if (toolStripSplitButton1 != null)
                {
                    toolStripSplitButton1.Enabled = webView21.CoreWebView2.CanGoBack;
                }
            };
            // 1. Get the handle of the actual TextBox inside the ComboBox
            // On modern Windows, the ComboBox has a child window (an 'Edit' control)
            IntPtr editHandle = GetWindow(toolStripComboBox1.ComboBox.Handle, 5); // 5 = GW_CHILD

            // 2. Initialize the wrapper. Use the editHandle if found, otherwise fall back
            _txtWrapper = new TextBoxIconWrapper(this, editHandle != IntPtr.Zero ? editHandle : toolStripComboBox1.ComboBox.Handle);

            // 3. Set the margin one more time to be safe
            SetAddressBarTextMargin();
            // Inside Form1_Load, after InitializeComponent();
  

            SetAddressBarTextMargin();
            // Add this in Form1_Load
         
            await webView21.EnsureCoreWebView2Async();
            webView21.CoreWebView2.Settings.AreDefaultScriptDialogsEnabled = false;

            webView21.CoreWebView2.ScriptDialogOpening += (s, args) =>
            {
                var deferral = args.GetDeferral();
       

                if (args.Kind == CoreWebView2ScriptDialogKind.Alert)
                {
                    MessageBox.Show(this, args.Message, "Microsoft Internet Explorer", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (args.Kind == CoreWebView2ScriptDialogKind.Confirm)
                {
                    // We need to capture the DialogResult
                    DialogResult result = MessageBox.Show(this, args.Message, "Microsoft Internet Explorer", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

                    // If they clicked OK, call Accept. If they clicked Cancel, doing nothing defaults to cancel.
                    if (result == DialogResult.OK)
                    {
                        args.Accept();
                    }
                }
                else if (args.Kind == Microsoft.Web.WebView2.Core.CoreWebView2ScriptDialogKind.Prompt)
                {
                    // Recreating image_d212b5.png
                    // The first parameter is the prompt text, the second is the title
                    string input = Microsoft.VisualBasic.Interaction.InputBox(
                        "Script Prompt:\n\n" + args.Message,
                        "Explorer User Prompt",
                        args.DefaultText
                    );

                    // If 'input' is empty, the user either clicked Cancel or left it blank
                    // In IE6, clicking Cancel didn't send a result back
                    if (!string.IsNullOrEmpty(input))
                    {
                        args.ResultText = input;
                        args.Accept();
                    }
                }

                deferral.Complete();
            };
            webView21.CoreWebView2.FaviconChanged += async (s, args) =>
            {
                try
                {
                    using (var iconStream = await webView21.CoreWebView2.GetFaviconAsync(CoreWebView2FaviconImageFormat.Png))
                    {
                        if (iconStream != null)
                        {
                            // Copy to MemoryStream to prevent NotImplementedException
                            using (var ms = new System.IO.MemoryStream())
                            {
                                await iconStream.CopyToAsync(ms);
                                ms.Position = 0;
                                currentFavicon?.Dispose();
                                currentFavicon = Image.FromStream(ms);
                            }
                        }
                        else
                        {
                            LoadDefaultIcon();
                        }
                    }
                }
                catch
                {
                    LoadDefaultIcon();
                }
                finally
                {
                    ApplyAddressBarHooks();
                }
            };

        // Helper method to load your local IE6-style document icon

        // Update the favicon label whenever the website icon changes

        webView21.Source = new Uri("https://www.google.com/");
            AdjustAddressBarWidth();
        }

        private void UpdateManualHistory(string url)
        {
            // If we are navigating to a new link, discard any "Forward" history that existed
            if (historyIndex < manualHistory.Count - 1)
            {
                manualHistory.RemoveRange(historyIndex + 1, manualHistory.Count - (historyIndex + 1));
            }

            // Only add if it's actually a new page
            if (manualHistory.Count == 0 || manualHistory[historyIndex].Uri != url)
            {
                manualHistory.Add(new CoreWebView2HistoryItem { Title = url, Uri = url });
                historyIndex = manualHistory.Count - 1;
            }
        }
        private async void webView21_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                // 1. Get the new URL
                string currentUrl = webView21.Source.ToString();

                // 2. Update Address Bar and Window Title
                toolStripComboBox1.Text = currentUrl;
          
                // 3. Update the Status Bar
                statusLabel.Text = "Done";
                loadingBar.Visible = false;

                // 4. Update your Manual History tracking
                UpdateManualHistory(currentUrl);

                // 5. Refresh the Back/Forward Dropdown menus
                UpdateBackMenu();
                UpdateForwardMenu();

                // 6. Update Button States
                toolStripSplitButton1.Enabled = webView21.CoreWebView2.CanGoBack;
                toolStripSplitButton2.Enabled = webView21.CoreWebView2.CanGoForward;
            }
            else
            {
                statusLabel.Text = "Navigation failed.";
                loadingBar.Visible = false;
            }
        }
        private int historyIndex = -1;
        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private async void toolStripButton9_Click(object sender, EventArgs e)
        {
            if (webView21 != null && webView21.CoreWebView2 != null)
            {
                // 1. Get the HTML source code from the modern WebView2 engine
                // This JavaScript grabs the entire document as a string
                string htmlSource = await webView21.ExecuteScriptAsync("document.documentElement.outerHTML");

                // 2. Decode the string (it comes back as a JSON-encoded string with escaped quotes)
                string decodedSource = System.Text.Json.JsonSerializer.Deserialize<string>(htmlSource);

                // 3. Create a temporary file path
                string tempFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "IE6_Source.html");

                // 4. Write the source to the file
                System.IO.File.WriteAllText(tempFile, decodedSource);

                // 5. Open Notepad and point it to our temp file
                System.Diagnostics.Process.Start("notepad.exe", tempFile);
            }
        }
        private void AdjustAddressBarWidth()
        {
            try
            {
                // Use the actual name of your ToolStrip (likely toolStrip2)
                // and your ComboBox (likely toolStripComboBox1)
                if (toolStrip2 != null && toolStripComboBox1 != null)
                {
                    int totalWidth = toolStrip2.DisplayRectangle.Width;
                    int occupiedWidth = 0;

                    foreach (ToolStripItem item in toolStrip2.Items)
                    {
                        // We calculate the width of everything EXCEPT the address bar
                        if (item != toolStripComboBox1 && item.Visible)
                        {
                            occupiedWidth += item.Width + item.Margin.Horizontal;
                        }
                    }

                    // Subtract occupied space and a small buffer for the 'Links' area
                    int availableSpace = totalWidth - occupiedWidth - 25;

                    if (availableSpace > 50)
                    {
                        toolStripComboBox1.Width = availableSpace;
                    }
                }
            }
            catch { /* Prevent crashes during early initialization */ }
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            AdjustAddressBarWidth();
        }

        private void toolStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void toolStripComboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            // Do not use += inside here!
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;

                string url = toolStripComboBox1.Text;
                if (!url.StartsWith("http")) url = "http://" + url;
                webView21.CoreWebView2.Navigate(url);
            }
        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {
            string target = toolStripComboBox1.Text;
            if (!target.StartsWith("http")) target = "http://" + target;
            webView21.CoreWebView2.Navigate(target);
        }

        private void webView21_NavigationStarting(object sender, CoreWebView2NavigationStartingEventArgs e)
        {
            toolStripComboBox1.Text = e.Uri;
            // Update status bar to show the user that the click was registered
            statusLabel.Text = "Opening page " + e.Uri + "...";

            // Optional: Show the loading bar
            loadingBar.Visible = true;
            loadingBar.Style = ProgressBarStyle.Marquee;
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void UpdateBackMenu()
        {
            toolStripSplitButton1.DropDownItems.Clear();

            // Loop through our manual list in reverse
            for (int i = manualHistory.Count - 2; i >= 0; i--)
            {
                if (toolStripSplitButton1.DropDownItems.Count > 10) break;

                var entry = manualHistory[i];
                ToolStripMenuItem menuItem = new ToolStripMenuItem(entry.Title);
                menuItem.ToolTipText = entry.Uri;

                // Use 'ev' to avoid the 'e' conflict with Form1_Load
                menuItem.Click += (s, ev) => {
                    webView21.CoreWebView2.Navigate(entry.Uri);
                };

                toolStripSplitButton1.DropDownItems.Add(menuItem);
            }

            if (toolStripSplitButton1.DropDownItems.Count > 0)
            {
                toolStripSplitButton1.DropDownItems.Add(new ToolStripSeparator());
            }

            toolStripSplitButton1.DropDownItems.Add(new ToolStripMenuItem("History  Ctrl+H"));
        }

        private void UpdateForwardMenu()
        {
            // Assuming toolStripSplitButton2 is your Forward button
            toolStripSplitButton2.DropDownItems.Clear();

            // Loop from the next item in history to the end
            for (int i = historyIndex + 1; i < manualHistory.Count; i++)
            {
                if (toolStripSplitButton2.DropDownItems.Count > 10) break;

                var entry = manualHistory[i];
                ToolStripMenuItem menuItem = new ToolStripMenuItem(entry.Title);
                menuItem.ToolTipText = entry.Uri;

                menuItem.Click += (s, ev) => {
                    historyIndex = i; // Update our position
                    webView21.CoreWebView2.Navigate(entry.Uri);
                };

                toolStripSplitButton2.DropDownItems.Add(menuItem);
                if (toolStripSplitButton1.DropDownItems.Count > 0)
                {
                    toolStripSplitButton1.DropDownItems.Add(new ToolStripSeparator());
                }

                toolStripSplitButton1.DropDownItems.Add(new ToolStripMenuItem("History  Ctrl+H"));
            }
        }
        private void toolStripSplitButton1_ButtonClick(object sender, EventArgs e)
        {
            // This handles the main button click (the Back icon)
            if (webView21 != null && webView21.CoreWebView2 != null && webView21.CoreWebView2.CanGoBack)
            {
                webView21.CoreWebView2.GoBack();
            }
        }

        private void toolStripSplitButton2_ButtonClick(object sender, EventArgs e)
        {
            if (webView21.CoreWebView2.CanGoForward)
            {
                historyIndex++; // Move forward in our manual tracking
                webView21.CoreWebView2.GoForward();
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            // No 'if' check needed; if the browser is initialized, it will reload
            if (webView21 != null && webView21.CoreWebView2 != null)
            {
                webView21.CoreWebView2.Reload();
            }
        }

        private void toolStripButton1_Click_1(object sender, EventArgs e)
        {
            // No 'if' check needed; if the browser is initialized, it will reload
            if (webView21 != null && webView21.CoreWebView2 != null)
            {
                webView21.CoreWebView2.Stop();
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            webView21.CoreWebView2.Navigate("https://google.com");
        }

        private void webView21_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton8_Click(object sender, EventArgs e)
        {
            if (webView21 != null && webView21.CoreWebView2 != null)
            {
                // This opens the standard Chromium print dialog
                webView21.CoreWebView2.ShowPrintUI();
            }
        }

        private void webView21_SourceChanged(object sender, CoreWebView2SourceChangedEventArgs e)
        {

        }

        private void tipOfTheDatToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void aboutInternetExplorerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new adbout().Show();
        }

        private void webView21_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {

        }
    }
}
