
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using KeePass.Plugins;
using KeePassLib;

namespace KeePassProtonUI
{
    public sealed class ProtonMainForm : Form
    {
        private readonly IPluginHost host;
        private TreeView groups;
        private ListView entries;
        private TextBox search;
        private Label detailTitle;
        private Label detailUser;
        private Label detailUrl;
        private PwGroup selectedGroup;

        private readonly Color background =
            Color.FromArgb(25, 27, 38);

        private readonly Color panel =
            Color.FromArgb(34, 37, 51);

        private readonly Color accent =
            Color.FromArgb(119, 91, 225);

        private readonly Color foreground =
            Color.FromArgb(240, 240, 248);

        public ProtonMainForm(IPluginHost pluginHost)
        {
            host = pluginHost;

            Text = "KeePass Proton UI";
            Size = new Size(1200, 760);
            MinimumSize = new Size(850, 550);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = background;
            ForeColor = foreground;
            Font = new Font("Segoe UI", 9F);

            BuildInterface();
            LoadGroups();
        }

        private void BuildInterface()
        {
            SplitContainer main = new SplitContainer();
            main.Dock = DockStyle.Fill;
            main.SplitterDistance = 205;
            main.BackColor = background;
            main.Panel1.BackColor = panel;
            main.Panel2.BackColor = background;

            Controls.Add(main);

            groups = new TreeView();
            groups.Dock = DockStyle.Fill;
            groups.BackColor = panel;
            groups.ForeColor = foreground;
            groups.BorderStyle = BorderStyle.None;
            groups.HideSelection = false;
            groups.AfterSelect += OnGroupSelected;

            Label logo = new Label();
            logo.Text = "KeePass Proton";
            logo.Font = new Font("Segoe UI", 15F,
                FontStyle.Bold);
            logo.ForeColor = foreground;
            logo.Dock = DockStyle.Top;
            logo.Height = 55;
            logo.TextAlign = ContentAlignment.MiddleCenter;

            main.Panel1.Controls.Add(groups);
            main.Panel1.Controls.Add(logo);

            SplitContainer content = new SplitContainer();
            content.Dock = DockStyle.Fill;
            content.SplitterDistance = 380;
            content.BackColor = background;

            main.Panel2.Controls.Add(content);

            BuildEntryPanel(content.Panel1);
            BuildDetailsPanel(content.Panel2);
        }

        private void BuildEntryPanel(Control parent)
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 105;
            header.Padding = new Padding(12);
            header.BackColor = background;

            Label title = new Label();
            title.Text = "Credenziali";
            title.Font = new Font("Segoe UI", 18F,
                FontStyle.Bold);
            title.ForeColor = foreground;
            title.Dock = DockStyle.Top;
            title.Height = 40;

            search = new TextBox();
            search.Dock = DockStyle.Bottom;
            search.Height = 32;
            search.BackColor = panel;
            search.ForeColor = foreground;
            search.BorderStyle = BorderStyle.FixedSingle;
            search.PlaceholderText = "Cerca credenziali...";
            search.TextChanged += delegate
            {
                RefreshEntries();
            };

            header.Controls.Add(search);
            header.Controls.Add(title);

            entries = new ListView();
            entries.Dock = DockStyle.Fill;
            entries.View = View.Details;
            entries.FullRowSelect = true;
            entries.GridLines = false;
            entries.HideSelection = false;
            entries.MultiSelect = false;
            entries.BackColor = background;
            entries.ForeColor = foreground;
            entries.BorderStyle = BorderStyle.None;
            entries.Columns.Add("Titolo", 180);
            entries.Columns.Add("Username", 150);
            entries.Scrollable = true;

            entries.SelectedIndexChanged += OnEntrySelected;

            parent.Controls.Add(entries);
            parent.Controls.Add(header);
        }

        private void BuildDetailsPanel(Control parent)
        {
            Panel details = new Panel();
            details.Dock = DockStyle.Fill;
            details.Padding = new Padding(25);
            details.BackColor = background;

            detailTitle = MakeLabel(25, FontStyle.Bold);
            detailUser = MakeLabel(11, FontStyle.Regular);
            detailUrl = MakeLabel(11, FontStyle.Regular);

            detailTitle.Text = "Seleziona una credenziale";

            Button copyUser = new Button();
            copyUser.Text = "Copia username";
            copyUser.BackColor = accent;
            copyUser.ForeColor = Color.White;
            copyUser.FlatStyle = FlatStyle.Flat;
            copyUser.AutoSize = true;
            copyUser.Click += delegate
            {
                if (entries.SelectedItems.Count == 0) return;

                PwEntry entry =
                    entries.SelectedItems[0].Tag as PwEntry;

                if (entry != null)
                {
                    string value =
                        entry.Strings.ReadSafe("UserName");

                    if (!string.IsNullOrEmpty(value))
                        Clipboard.SetText(value);
                }
            };

            details.Controls.Add(copyUser);
            details.Controls.Add(detailUrl);
            details.Controls.Add(detailUser);
            details.Controls.Add(detailTitle);

            detailTitle.Location = new Point(25, 25);
            detailUser.Location = new Point(25, 100);
            detailUrl.Location = new Point(25, 140);
            copyUser.Location = new Point(25, 195);

            parent.Controls.Add(details);
        }

        private Label MakeLabel(int size, FontStyle style)
        {
            return new Label
            {
                AutoSize = true,
                ForeColor = foreground,
                Font = new Font("Segoe UI", size, style)
            };
        }

        private void LoadGroups()
        {
            groups.Nodes.Clear();

            PwGroup root = host.Database.RootGroup;

            TreeNode node = CreateGroupNode(root);

            groups.Nodes.Add(node);
            node.Expand();

            if (node.Nodes.Count > 0)
                groups.SelectedNode = node;
            else
                RefreshEntries();
        }

        private TreeNode CreateGroupNode(PwGroup group)
        {
            TreeNode node = new TreeNode(group.Name);
            node.Tag = group;

            foreach (PwGroup child in group.Groups)
                node.Nodes.Add(CreateGroupNode(child));

            return node;
        }

        private void OnGroupSelected(
            object sender, TreeViewEventArgs e)
        {
            selectedGroup = e.Node.Tag as PwGroup;
            RefreshEntries();
        }

        public void RefreshEntries()
        {
            if (entries == null || host.Database == null ||
                !host.Database.IsOpen)
                return;

            entries.BeginUpdate();
            entries.Items.Clear();

            string query = search == null ? "" : search.Text.Trim();

            PwGroup group = selectedGroup ??
                host.Database.RootGroup;

            foreach (PwEntry entry in group.GetEntries(true))
            {
                string title = entry.Strings.ReadSafe("Title");
                string username = entry.Strings.ReadSafe("UserName");
                string url = entry.Strings.ReadSafe("URL");

                bool match =
                    title.IndexOf(query,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    username.IndexOf(query,
                        StringComparison.OrdinalIgnoreCase) >= 0 ||
                    url.IndexOf(query,
                        StringComparison.OrdinalIgnoreCase) >= 0;

                if (!match) continue;

                ListViewItem item = new ListViewItem(title);
                item.SubItems.Add(username);
                item.Tag = entry;

                entries.Items.Add(item);
            }

            entries.EndUpdate();
        }

        private void OnEntrySelected(object sender, EventArgs e)
        {
            if (entries.SelectedItems.Count == 0)
                return;

            PwEntry entry =
                entries.SelectedItems[0].Tag as PwEntry;

            if (entry == null) return;

            detailTitle.Text =
                entry.Strings.ReadSafe("Title");

            detailUser.Text =
                "Username: " +
                entry.Strings.ReadSafe("UserName");

            detailUrl.Text =
                "URL: " + entry.Strings.ReadSafe("URL");
        }
    }
}
