using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace BrowserApp
{
    public partial class Form1 : Form
    {
        private WebView2 webView;
        private ListBox listBoxHistory;
        private HistoryManager historyManager;
        private TextBox txtUrl;
        private Button btnGo;
        private Button btnClearHistory;
        private Button btnClearCache;
        private Button btnDeleteHistoryItem;

        public Form1()
        {
            InitializeComponent();
            InitializeUI();
            historyManager = new HistoryManager();
            LoadHistoryToList();
        }

        private void InitializeUI()
        {
            this.Text = "My Browser with History & Cache Control";
            this.Size = new Size(1200, 700);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Toolbar
            Panel topPanel = new Panel { Dock = DockStyle.Top, Height = 40, BackColor = Color.LightGray };
            txtUrl = new TextBox { Location = new Point(10, 8), Width = 600 };
            btnGo = new Button { Text = "Go", Location = new Point(620, 6), Width = 60 };
            btnGo.Click += (s, e) => Navigate(txtUrl.Text);
            topPanel.Controls.Add(txtUrl);
            topPanel.Controls.Add(btnGo);

            // WebView2
            webView = new WebView2 { Dock = DockStyle.Fill };
            webView.CoreWebView2InitializationCompleted += WebView_CoreWebView2InitializationCompleted;
            webView.NavigationCompleted += WebView_NavigationCompleted;

            // Right Panel (History)
            Panel rightPanel = new Panel { Dock = DockStyle.Right, Width = 300, BackColor = Color.WhiteSmoke };
            Label lblHistory = new Label { Text = "History", Dock = DockStyle.Top, Height = 30, Font = new Font("Segoe UI", 12, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };

            listBoxHistory = new ListBox { Dock = DockStyle.Fill };
            listBoxHistory.DoubleClick += ListBoxHistory_DoubleClick;

            Panel historyButtonsPanel = new Panel { Dock = DockStyle.Bottom, Height = 80 };
            btnDeleteHistoryItem = new Button { Text = "Delete Selected", Dock = DockStyle.Top, Height = 30 };
            btnDeleteHistoryItem.Click += BtnDeleteHistoryItem_Click;
            btnClearHistory = new Button { Text = "Clear All History", Dock = DockStyle.Top, Height = 30, BackColor = Color.LightCoral };
            btnClearHistory.Click += BtnClearHistory_Click;

            historyButtonsPanel.Controls.Add(btnDeleteHistoryItem);
            historyButtonsPanel.Controls.Add(btnClearHistory);

            rightPanel.Controls.Add(listBoxHistory);
            rightPanel.Controls.Add(historyButtonsPanel);
            rightPanel.Controls.Add(lblHistory);

            // Bottom Panel (Cache)
            Panel bottomPanel = new Panel { Dock = DockStyle.Bottom, Height = 50, BackColor = Color.DarkGray };
            btnClearCache = new Button { Text = "Clear WebView2 Cache", Location = new Point(10, 10), Width = 200, BackColor = Color.Orange };
            btnClearCache.Click += BtnClearCache_Click;
            bottomPanel.Controls.Add(btnClearCache);

            // Add to Form
            this.Controls.Add(webView);
            this.Controls.Add(rightPanel);
            this.Controls.Add(bottomPanel);
            this.Controls.Add(topPanel);

            // Load
            this.Load += Form1_Load;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await webView.EnsureCoreWebView2Async(null);
        }

        private void WebView_CoreWebView2InitializationCompleted(object sender, CoreWebView2InitializationCompletedEventArgs e)
        {
            if (e.IsSuccess) webView.CoreWebView2.Navigate("https://www.google.com");
        }

        private void WebView_NavigationCompleted(object sender, CoreWebView2NavigationCompletedEventArgs e)
        {
            if (e.IsSuccess)
            {
                string url = webView.Source.ToString();
                string title = webView.CoreWebView2.DocumentTitle;
                txtUrl.Text = url;

                historyManager.Add(url, title);
                LoadHistoryToList();
            }
        }

        private void Navigate(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;
            if (!url.StartsWith("http")) url = "https://" + url;
            webView.CoreWebView2.Navigate(url);
        }

        private void LoadHistoryToList()
        {
            listBoxHistory.Items.Clear();
            foreach (var item in historyManager.GetAll())
            {
                listBoxHistory.Items.Add(item);
            }
        }

        private void ListBoxHistory_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxHistory.SelectedItem is HistoryItem item) Navigate(item.Url);
        }

        private void BtnDeleteHistoryItem_Click(object sender, EventArgs e)
        {
            if (listBoxHistory.SelectedItem is HistoryItem item)
            {
                historyManager.Remove(item.Url);
                LoadHistoryToList();
            }
        }

        private void BtnClearHistory_Click(object sender, EventArgs e)
        {
            historyManager.Clear();
            LoadHistoryToList();
        }

        private async void BtnClearCache_Click(object sender, EventArgs e)
        {
            if (webView.CoreWebView2 != null)
            {
                try
                {
                    await webView.CoreWebView2.Profile.ClearBrowsingDataAsync(
                        CoreWebView2BrowsingDataKinds.DiskCache | CoreWebView2BrowsingDataKinds.CacheStorage);
                    await webView.CoreWebView2.CallDevToolsProtocolMethodAsync("Network.clearBrowserCache", "{}");
                    MessageBox.Show("Cache cleared successfully!", "Success");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Error");
                }
            }
        }
    }
}