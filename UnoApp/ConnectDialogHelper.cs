using System;
using System.Collections.Generic;
using System.Text;

namespace UnoApp;

public class ConnectDialogHelper (ConnectDialog connectDialog , MainWindow mainWindow)
{
    public  Task<ContentDialogResult> ContentDialogResult ()
    {
        connectDialog.XamlRoot = mainWindow.Content!.XamlRoot;
        return connectDialog.ShowAsync().AsTask();
    }
}
