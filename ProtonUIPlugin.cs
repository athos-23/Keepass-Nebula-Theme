
using System;
using System.Windows.Forms;
using KeePass.Plugins;

namespace KeePassProtonUI
{
    public sealed class KeePassProtonUIExt : Plugin
    {
        private IPluginHost host;

        public override bool Initialize(IPluginHost pluginHost)
        {
            if (pluginHost == null)
                return false;

            host = pluginHost;
            return true;
        }

        public override ToolStripMenuItem GetMenuItem(
            PluginMenuType menuType)
        {
            if (menuType != PluginMenuType.Main)
                return null;

            ToolStripMenuItem item =
                new ToolStripMenuItem("KeePass Proton UI");

            item.Click += OnOpenClicked;

            return item;
        }

        private void OnOpenClicked(object sender, EventArgs e)
        {
            if (host == null || host.Database == null ||
                !host.Database.IsOpen)
            {
                MessageBox.Show(
                    "Apri prima un database KeePass.",
                    "KeePass Proton UI",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            try
            {
                ProtonMainWindow window =
                    new ProtonMainWindow(host);

                window.ShowDialog(
                    host.MainWindow);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Errore durante l'apertura:\n" + ex.Message,
                    "KeePass Proton UI",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        public override void Terminate()
        {
            host = null;
        }
    }
}
