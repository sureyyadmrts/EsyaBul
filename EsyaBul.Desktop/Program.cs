using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using EsyaBul.Core;
using Microsoft.Data.Sqlite;

namespace EsyaBul.Desktop;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        UserLookAndFeel.Default.SetSkinStyle("WXI");

        try
        {
            var dataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EsyaBul");
            Directory.CreateDirectory(dataFolder);

            var repository = new SqliteItemRepository(Path.Combine(dataFolder, "esyabul.sqlite"));
            Application.Run(new MainForm(new ItemService(repository), new MatchService()));
        }
        catch (Exception exception) when (exception is SqliteException or IOException or UnauthorizedAccessException)
        {
            XtraMessageBox.Show("EşyaBul veritabanını açamadı. Uygulamanın veri klasörüne yazılabildiğini kontrol et.",
                "EşyaBul", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
