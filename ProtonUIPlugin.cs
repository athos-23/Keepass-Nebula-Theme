
using System;
using System.Windows.Forms;
using KeePass.Plugins;
using System.Windows.Interop;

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

                WindowInteropHelper helper =
    new WindowInteropHelper(window);

helper.Owner = host.MainWindow.Handle;

window.ShowDialog();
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
