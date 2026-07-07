using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms; // Add reference to System.Windows.Forms
namespace Fleetique.Utilities
{
    public interface IFolderBrowserDialogService
    {
        string BrowseForFolder(string description = "Select a folder");
    }

    

public class FolderBrowserDialogService : IFolderBrowserDialogService
    {
        public string BrowseForFolder(string description = "Select a folder")
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = description;
                dialog.ShowNewFolderButton = true;

                DialogResult result = dialog.ShowDialog();
                if (result == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.SelectedPath))
                {
                    return dialog.SelectedPath;
                }
            }
            return null; // user cancelled
        }
    }


}
