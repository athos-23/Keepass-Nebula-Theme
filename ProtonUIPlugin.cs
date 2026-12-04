
using System;
using System.Windows.Forms;
using KeePass.Plugins;

namespace KeePassProtonUI
{
    public sealed class KeePassProtonUIExt : Plugin
    {
        private IPluginHost host;
        private ProtonMainForm window;

        public override bool Initialize(IPluginHost pluginHost)
        {
            if (pluginHost == null) return false;

            host = pluginHost;
            return true;
        }

        public override ToolStripMenuItem GetMenuItem(PluginMenuType type)
        {
            if (type != PluginMenuType.Main)
                return null;

            ToolStripMenuItem item =
                new ToolStripMenuItem("KeePass Proton UI");

            item.Click += delegate
            {
                OpenWindow();
            };

            return item;
        }

        private void OpenWindow()
        {
            if (host == null || host.Database == null ||
                !host.Database.IsOpen)
            {
                MessageBox.Show("Apri prima un database.",
                    "KeePass Proton UI");
                return;
            }

            if (window != null && !window.IsDisposed)
            {
                window.Activate();
                window.RefreshEntries();
                return;
            }

            window = new ProtonMainForm(host);
            window.FormClosed += delegate
            {
                window = null;
            };

            window.Show(host.MainWindow);
        }

        public override void Terminate()
        {
            if (window != null && !window.IsDisposed)
                window.Close();

            window = null;
            host = null;
        }
    }
}
