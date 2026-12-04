
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using KeePass.Plugins;
using KeePassLib;
using KeePassLib.Collections;

namespace KeePassProtonUI
{
    public sealed class ProtonMainWindow : Window
    {
        private readonly IPluginHost host;
        private readonly ListBox entriesList;
        private readonly TextBox searchBox;
        private readonly TextBlock detailTitle;
        private readonly TextBlock detailUser;
        private readonly TextBlock detailUrl;
        private readonly TextBlock statusText;

        private readonly List<EntryItem> entries =
            new List<EntryItem>();

        private readonly Brush background =
            new SolidColorBrush(Color.FromRgb(24, 26, 36));

        private readonly Brush panel =
            new SolidColorBrush(Color.FromRgb(33, 36, 49));

        private readonly Brush accent =
            new SolidColorBrush(Color.FromRgb(117, 87, 220));

        private readonly Brush foreground =
            Brushes.White;

        public ProtonMainWindow(IPluginHost pluginHost)
        {
            host = pluginHost;

            Title = "KeePass Proton UI";
            Width = 1100;
            Height = 700;
            MinWidth = 850;
            MinHeight = 550;

            Background = background;
            Foreground = foreground;
            WindowStartupLocation =
                WindowStartupLocation.CenterOwner;

            Grid root = new Grid();

            root.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(190) });

            root.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(280) });

            root.ColumnDefinitions.Add(
                new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Content = root;

            // SIDEBAR
            StackPanel sidebar = new StackPanel();
            sidebar.Background = panel;
            sidebar.Margin = new Thickness(0);
            sidebar.Padding = new Thickness(16);

            TextBlock logo = MakeText(
                "KeePass Proton",
                19,
                FontWeights.Bold);

            sidebar.Children.Add(logo);

            AddSidebarItem(sidebar, "▣   Tutte");
            AddSidebarItem(sidebar, "☆   Preferiti");
            AddSidebarItem(sidebar, "◷   Recenti");
            AddSidebarItem(sidebar, "▤   Gruppi");

            Grid.SetColumn(sidebar, 0);
            root.Children.Add(sidebar);

            // ELENCO CREDENZIALI
            StackPanel listPanel = new StackPanel();
            listPanel.Margin = new Thickness(15);

            TextBlock heading = MakeText(
                "Password",
                21,
                FontWeights.SemiBold);

            listPanel.Children.Add(heading);

            searchBox = new TextBox();
            searchBox.Margin = new Thickness(0, 15, 0, 12);
            searchBox.Padding = new Thickness(10);
            searchBox.Background = panel;
            searchBox.Foreground = foreground;
            searchBox.BorderThickness = new Thickness(0);
            searchBox.ToolTip = "Cerca credenziali";

            searchBox.TextChanged += OnSearchChanged;

            listPanel.Children.Add(searchBox);

            entriesList = new ListBox();
            entriesList.Background = Brushes.Transparent;
            entriesList.BorderThickness = new Thickness(0);
            entriesList.Foreground = foreground;
            entriesList.SelectionChanged +=
                OnEntrySelected;

            listPanel.Children.Add(entriesList);

            Grid.SetColumn(listPanel, 1);
            root.Children.Add(listPanel);

            // DETTAGLI
            StackPanel details = new StackPanel();
            details.Margin = new Thickness(28);

            detailTitle = MakeText(
                "Benvenuto",
                26,
                FontWeights.Bold);

            detailUser = MakeText(
                "Seleziona una credenziale",
                14,
                FontWeights.Normal);

            detailUrl = MakeText(
                "",
                13,
                FontWeights.Normal);

            details.Children.Add(detailTitle);
            details.Children.Add(
                MakeText("DETTAGLI ACCOUNT", 11, FontWeights.Bold));

            details.Children.Add(detailUser);
            details.Children.Add(detailUrl);

            statusText = MakeText(
                "Database KeePass collegato",
                12,
                FontWeights.Normal);

            details.Children.Add(statusText);

            Grid.SetColumn(details, 2);
            root.Children.Add(details);

            LoadEntries();
        }

        private TextBlock MakeText(
            string value,
            double size,
            FontWeight weight)
        {
            return new TextBlock
            {
                Text = value,
                FontSize = size,
                FontWeight = weight,
                Foreground = foreground,
                Margin = new Thickness(0, 8, 0, 12),
                TextWrapping = TextWrapping.Wrap
            };
        }

        private void AddSidebarItem(
            StackPanel panelControl,
            string text)
        {
            TextBlock item = MakeText(
                text,
                13,
                FontWeights.Normal);

            panelControl.Children.Add(item);
        }

        private void LoadEntries()
        {
            entries.Clear();

            PwDatabase db = host.Database;

            if (db == null || !db.IsOpen)
                return;

            foreach (PwEntry entry in
                db.RootGroup.GetEntries(true))
            {
                entries.Add(new EntryItem(entry));
            }

            RefreshList();
        }

        private void RefreshList()
        {
            entriesList.Items.Clear();

            string query = searchBox.Text.Trim();

            IEnumerable<EntryItem> filtered = entries;

            if (query.Length > 0)
            {
                filtered = entries.Where(delegate(EntryItem item)
                {
                    return item.Title.IndexOf(
                        query,
                        StringComparison.OrdinalIgnoreCase) >= 0
                        ||
                        item.Username.IndexOf(
                            query,
                            StringComparison.OrdinalIgnoreCase) >= 0;
                });
            }

            foreach (EntryItem item in filtered)
            {
                TextBlock row = new TextBlock();

                row.Text = item.Title + "\n" +
                    item.Username;

                row.FontSize = 13;
                row.Foreground = foreground;
                row.Margin = new Thickness(8, 10, 8, 10);

                entriesList.Items.Add(
                    new ListBoxItem
                    {
                        Content = row,
                        Tag = item
                    });
            }
        }

        private void OnSearchChanged(
            object sender,
            TextChangedEventArgs e)
        {
            RefreshList();
        }

        private void OnEntrySelected(
            object sender,
            SelectionChangedEventArgs e)
        {
            ListBoxItem selected =
                entriesList.SelectedItem as ListBoxItem;

            if (selected == null)
                return;

            EntryItem item =
                selected.Tag as EntryItem;

            if (item == null)
                return;

            detailTitle.Text = item.Title;
            detailUser.Text = "Username: " + item.Username;
            detailUrl.Text = "URL: " + item.Url;
        }

        private sealed class EntryItem
        {
            public string Title { get; private set; }
            public string Username { get; private set; }
            public string Url { get; private set; }

            public EntryItem(PwEntry entry)
            {
                Title = entry.Strings.ReadSafe("Title");
                Username = entry.Strings.ReadSafe("UserName");
                Url = entry.Strings.ReadSafe("URL");
            }
        }
    }
}
