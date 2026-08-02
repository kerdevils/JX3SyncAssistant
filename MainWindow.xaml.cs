using System;
using System.Windows;
using Microsoft.Win32;
using System.Windows.Controls;
using System.IO;
using System.Collections.Generic;
using System.Net;
using System.ComponentModel;
using JX3SyncAssistant.Properties;
using System.Linq;

namespace JX3SyncAssistant
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        public const string VERSION = "0.8.5";
        public string NewVersionBody = "";
        public string NewVersionUrl = "";
        public string NewVersionName = "";
        public string resultMD5 = "";
        public Dictionary<string, bool> options;

        public MainWindow()
        {
            // 在 InitializeComponent 之前设置窗口位置
            if (Settings.Default.WindowLeft > 0 && Settings.Default.WindowTop > 0)
            {
                // 确保窗口在屏幕范围内
                double left = Settings.Default.WindowLeft;
                double top = Settings.Default.WindowTop;
                
                // 获取主屏幕工作区
                var workingArea = System.Windows.SystemParameters.WorkArea;
                
                // 确保窗口不会超出屏幕
                if (left + 710 > workingArea.Right)
                    left = workingArea.Right - 710;
                if (top + 350 > workingArea.Bottom)
                    top = workingArea.Bottom - 350;
                if (left < workingArea.Left)
                    left = workingArea.Left;
                if (top < workingArea.Top)
                    top = workingArea.Top;
                
                this.Left = left;
                this.Top = top;
                this.WindowStartupLocation = WindowStartupLocation.Manual;
            }
            else
            {
                // 如果没有保存的位置，居中显示
                this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }
            
            InitializeComponent();
        }

        private Label CreatePresetLabel(string presetName, int fontSize)
        {
            return new Label
            {
                Content = Helper.GetPresetDisplayName(presetName),
                Tag = presetName,
                Height = 14,
                FontSize = fontSize,
                Padding = new Thickness(5, 0, 0, 0)
            };
        }

        private void RefreshPresetDisplayName(ListBox presetList, string presetName)
        {
            foreach (Label label in presetList.Items.OfType<Label>())
            {
                if ((string)label.Tag == presetName)
                {
                    label.Content = Helper.GetPresetDisplayName(presetName);
                }
            }
        }

        private async void MainWindowLoaded(object sender, RoutedEventArgs e)
        {
            SourceSelect.SelectedIndex = 0;
            TargetSelect.SelectedIndex = 0;
            SourceFilePath.Text = AppDomain.CurrentDomain.BaseDirectory + "userdata.zip";
            TargetFilePath.Text = AppDomain.CurrentDomain.BaseDirectory + "userdata.zip";
           
            // 注释掉自动更新检查，避免版本验证问题
            /*
            Release[] Versions = await Helper.GetVersionsFromGiteeRelease(LogPanel);
            Versions = Versions.Reverse().ToArray();
            if(Versions.Length > 0)
            {
                NewVersionUrl = Versions[0].assets[0]["browser_download_url"];
                NewVersionName = Versions[0].assets[0]["name"];
                foreach (Release Version in Versions)
                {
                    if (Version.name.Substring(1) == VERSION)
                    {
                        break;
                    }
                    NewVersionBody += $"{Version.name}\n{Version.body}\n";
                }
                if (NewVersionBody != "")
                {
                    UpdateButton.Visibility = Visibility.Visible;
                }
            }
            */
        }

        // 窗口关闭时保存设置
        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            // 保存窗口位置（只在正常显示时保存）
            if (this.WindowState == WindowState.Normal)
            {
                Settings.Default.WindowLeft = this.Left;
                Settings.Default.WindowTop = this.Top;
            }
            
            // 保存源角色选择
            if (SourceAccounts.SelectedItem is Label sourceAccountLabel)
            {
                Settings.Default.SourceAccount = sourceAccountLabel.Content as string;
            }
            if (SourceAreas.SelectedItem is Label sourceAreaLabel)
            {
                Settings.Default.SourceArea = sourceAreaLabel.Content as string;
            }
            if (SourceServers.SelectedItem is Label sourceServerLabel)
            {
                Settings.Default.SourceServer = sourceServerLabel.Content as string;
            }
            if (SourceRoles.SelectedItem is Label sourceRoleLabel)
            {
                Settings.Default.SourceRole = sourceRoleLabel.Content as string;
            }
            
            // 保存目标角色选择
            if (TargetAccounts.SelectedItem is Label targetAccountLabel)
            {
                Settings.Default.TargetAccount = targetAccountLabel.Content as string;
            }
            if (TargetAreas.SelectedItem is Label targetAreaLabel)
            {
                Settings.Default.TargetArea = targetAreaLabel.Content as string;
            }
            if (TargetServers.SelectedItem is Label targetServerLabel)
            {
                Settings.Default.TargetServer = targetServerLabel.Content as string;
            }
            if (TargetRoles.SelectedItem is Label targetRoleLabel)
            {
                Settings.Default.TargetRole = targetRoleLabel.Content as string;
            }
            
            Settings.Default.Save();
            base.OnClosing(e);
        }

        private void SourceSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SourceRoleGrid.Visibility = Visibility.Hidden;
            SourceFileGrid.Visibility = Visibility.Hidden;
            SourceUrlGrid.Visibility = Visibility.Hidden;
            SourcePresetGrid.Visibility = Visibility.Hidden;

            if (SourceSelect.SelectedIndex == 0 || SourceSelect.SelectedIndex == 1)
            {
                SourceRoleGrid.Visibility = Visibility.Visible;
                try
                {
                    SourceFolder.Text = Helper.GetGameFolder(SourceSelect.SelectedIndex != 0, LogPanel);
                }
                catch (Exception E)
                {
                    Helper.Log(E.Message, LogPanel);
                    Helper.Log(E.StackTrace, LogPanel);
                    SourceFolder.Text = "获取程序路径失败，请手动选择";
                }
                if(Settings.Default.SourceRoleSelect == "combo")
                {
                    if (Settings.Default.DataLoadFrom != null && Settings.Default.DataLoadFrom != "")
                    {
                        SourceFilePath.Text = Settings.Default.DataLoadFrom;
                    }
                    else
                    {
                        SourceFilePath.Text = AppDomain.CurrentDomain.BaseDirectory + "userdata.zip";
                    }

                    SourceRoleComboSelect.Visibility = Visibility.Visible;
                    SourceRoleLayerSelect.Visibility = Visibility.Hidden;
                }
                else
                {
                    SourceRoleComboSelect.Visibility = Visibility.Hidden;
                    SourceRoleLayerSelect.Visibility = Visibility.Visible;
                }
            }
            else if(SourceSelect.SelectedIndex == 2)
            {
                SourcePresetGrid.Visibility = Visibility.Visible;
                string[] presets = Helper.GetAllPreset();
                SourcePresetList.Items.Clear();
                foreach (string preset in presets) {
                    SourcePresetList.Items.Add(CreatePresetLabel(preset, 12));
                }
            }
            else if (SourceSelect.SelectedIndex == 3)
            {
                if (Settings.Default.DataLoadFrom != null && Settings.Default.DataLoadFrom != "")
                {
                    SourceFilePath.Text = Settings.Default.DataLoadFrom;
                }
                else
                {
                    SourceFilePath.Text = AppDomain.CurrentDomain.BaseDirectory + "userdata.zip";
                }
                SourceFileGrid.Visibility = Visibility.Visible;
            }
        }

        private void SourceFolder_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if(Directory.Exists(SourceFolder.Text + @"\userdata"))
                {
                    DirectoryInfo dir = new DirectoryInfo(SourceFolder.Text + @"\userdata");
                    DirectoryInfo[] subDirs = dir.GetDirectories();
                    SourceAccounts.Items.Clear();
                    int savedAccountIndex = -1;
                    int i = 0;
                    foreach (DirectoryInfo subDir in subDirs)
                    {
                        if (subDir.Name != "fight_stat")
                        {
                            Label label = new Label { Content = subDir.Name };
                            SourceAccounts.Items.Add(label);
                            // 检查是否是保存的账号
                            if (Settings.Default.SourceAccount != null && subDir.Name == Settings.Default.SourceAccount)
                            {
                                savedAccountIndex = i;
                            }
                            i++;
                        }
                    }
                    string[] roles = Helper.GetAllRoles(SourceFolder.Text + @"\userdata");
                    SourceRoleList.Items.Clear();
                    foreach (string role in roles)
                    {
                        Label label = new Label
                        {
                            Content = role,
                            Height = 12,
                            FontSize = 11,
                            Padding = new Thickness(5, 0, 0, 0)
                        };
                        SourceRoleList.Items.Add(label);
                    }
                    // 如果有保存的账号，选择它
                    if (savedAccountIndex >= 0)
                    {
                        SourceAccounts.SelectedIndex = savedAccountIndex;
                    }
                    else if (SourceAccounts.Items.Count > 0)
                    {
                        SourceAccounts.SelectedIndex = 0;
                    }
                }
                else
                {
                    SourceAccounts.Items.Clear();
                    SourceRoleList.Items.Clear();
                }
            }
            catch(Exception E)
            {
                Helper.Log(SourceFolder.Text, LogPanel);
                Helper.Log(E.Message, LogPanel);
                Helper.Log(E.StackTrace, LogPanel);
                SourceAccounts.Items.Clear();
                SourceRoleList.Items.Clear();
            }

        }
       
        private void SourceAccounts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SourceAccounts.SelectedIndex == -1) {
                SourceAreas.Items.Clear();
                SourceServers.Items.Clear();
                SourceRoles.Items.Clear();
                return;
            };
            try
            {
                DirectoryInfo dir = new DirectoryInfo(SourceFolder.Text + @"\userdata\" + (SourceAccounts.SelectedItem as Label).Content);
                DirectoryInfo[] subDirs = dir.GetDirectories();
                SourceAreas.Items.Clear();
                int savedAreaIndex = -1;
                int i = 0;
                foreach (DirectoryInfo subDir in subDirs)
                {
                    // 检查这个大区下是否有服务器有角色
                    bool hasRole = false;
                    DirectoryInfo[] serverDirs = subDir.GetDirectories();
                    foreach (DirectoryInfo serverDir in serverDirs)
                    {
                        if (serverDir.GetDirectories().Length > 0)
                        {
                            hasRole = true;
                            break;
                        }
                    }
                    if (hasRole)
                    {
                        Label label = new Label { Content = subDir.Name };
                        SourceAreas.Items.Add(label);
                        // 检查是否是保存的大区
                        if (Settings.Default.SourceArea != null && subDir.Name == Settings.Default.SourceArea)
                        {
                            savedAreaIndex = i;
                        }
                        i++;
                    }
                }
                // 如果有保存的大区，选择它
                if (savedAreaIndex >= 0)
                {
                    SourceAreas.SelectedIndex = savedAreaIndex;
                }
                else if (SourceAreas.Items.Count > 0)
                {
                    SourceAreas.SelectedIndex = 0;
                }
            }
            catch ( Exception E)
            {
                SourceAreas.Items.Clear();
                Helper.Log(E.Message, LogPanel);
                Helper.Log(E.StackTrace, LogPanel);
            }
        }

        private void SourceAreas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SourceAreas.SelectedIndex == -1)
            {
                SourceServers.Items.Clear();
                SourceRoles.Items.Clear();
                return;
            };
            try
            {
                DirectoryInfo dir = new DirectoryInfo(SourceFolder.Text + @"\userdata\" + (SourceAccounts.SelectedItem as Label).Content + "\\" + (SourceAreas.SelectedItem as Label).Content);
                DirectoryInfo[] subDirs = dir.GetDirectories();
                SourceServers.Items.Clear();
                int savedServerIndex = -1;
                int i = 0;
                foreach (DirectoryInfo subDir in subDirs)
                {
                    // 检查这个服务器下是否有角色
                    if (subDir.GetDirectories().Length > 0)
                    {
                        Label label = new Label { Content = subDir.Name };
                        SourceServers.Items.Add(label);
                        // 检查是否是保存的服务器
                        if (Settings.Default.SourceServer != null && subDir.Name == Settings.Default.SourceServer)
                        {
                            savedServerIndex = i;
                        }
                        i++;
                    }
                }
                // 如果有保存的服务器，选择它
                if (savedServerIndex >= 0)
                {
                    SourceServers.SelectedIndex = savedServerIndex;
                }
                else if (SourceServers.Items.Count > 0)
                {
                    SourceServers.SelectedIndex = 0;
                }
            }
            catch (Exception E)
            {
                SourceServers.Items.Clear();
                Helper.Log(E.Message, LogPanel);
                Helper.Log(E.StackTrace, LogPanel);
            }
        }

        private void SourceServers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SourceServers.SelectedIndex == -1) {
                SourceRoles.Items.Clear();
                return;
            };
            try
            {
                DirectoryInfo dir = new DirectoryInfo(SourceFolder.Text + @"\userdata\" + (SourceAccounts.SelectedItem as Label).Content + "\\" + (SourceAreas.SelectedItem as Label).Content + "\\" + (SourceServers.SelectedItem as Label).Content);
                DirectoryInfo[] subDirs = dir.GetDirectories();
                SourceRoles.Items.Clear();
                int savedRoleIndex = -1;
                int i = 0;
                foreach (DirectoryInfo subDir in subDirs)
                {
                    Label label = new Label { Content = subDir.Name};
                    SourceRoles.Items.Add(label);
                    // 检查是否是保存的角色
                    if (Settings.Default.SourceRole != null && subDir.Name == Settings.Default.SourceRole)
                    {
                        savedRoleIndex = i;
                    }
                    i++;
                }
                // 如果有保存的角色，选择它
                if (savedRoleIndex >= 0)
                {
                    SourceRoles.SelectedIndex = savedRoleIndex;
                }
                else if (SourceRoles.Items.Count > 0)
                {
                    SourceRoles.SelectedIndex = 0;
                }
            }
            catch (Exception E)
            {
                SourceRoles.Items.Clear(); 
                Helper.Log(E.Message, LogPanel);
                Helper.Log(E.StackTrace, LogPanel);
            }
        }

        private void TargetSelect_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TargetRoleGrid.Visibility = Visibility.Hidden;
            TargetFileGrid.Visibility = Visibility.Hidden;
            TargetUrlGrid.Visibility = Visibility.Hidden;
            TargetPresetGrid.Visibility = Visibility.Hidden;

            if (TargetSelect.SelectedIndex == 0 || TargetSelect.SelectedIndex == 1)
            {
                TargetRoleGrid.Visibility = Visibility.Visible;
                try
                {
                    TargetFolder.Text = Helper.GetGameFolder(TargetSelect.SelectedIndex != 0, LogPanel);
                }
                catch (Exception E)
                {
                    Helper.Log(E.Message, LogPanel);
                    Helper.Log(E.StackTrace, LogPanel);
                    TargetFolder.Text = "获取程序路径失败，请手动选择";
                }
                if (Settings.Default.TargetRoleSelect == "combo")
                {
                    TargetRoleComboSelect.Visibility = Visibility.Visible;
                    TargetRoleLayerSelect.Visibility = Visibility.Hidden;
                }
                else
                {
                    TargetRoleComboSelect.Visibility = Visibility.Hidden;
                    TargetRoleLayerSelect.Visibility = Visibility.Visible;
                }
            }
            else if (TargetSelect.SelectedIndex == 2)
            {
                TargetPresetGrid.Visibility = Visibility.Visible;
                string[] presets = Helper.GetAllPreset();
                TargetPresetList.Items.Clear();
                foreach (string preset in presets)
                {
                    TargetPresetList.Items.Add(CreatePresetLabel(preset, 13));
                }
            }
            else if (TargetSelect.SelectedIndex == 3)
            {
                if (Settings.Default.DataSaveTo != null && Settings.Default.DataSaveTo != "")
                {
                    TargetFilePath.Text = Settings.Default.DataSaveTo;
                }
                else
                {
                    TargetFilePath.Text = AppDomain.CurrentDomain.BaseDirectory + "userdata.zip";
                }
                TargetFileGrid.Visibility = Visibility.Visible;
            }
        }

        private void TargetFolder_TextChanged(object sender, TextChangedEventArgs e)
        {
            try
            {
                if (Directory.Exists(TargetFolder.Text + @"\userdata"))
                {
                    DirectoryInfo dir = new DirectoryInfo(TargetFolder.Text + @"\userdata");
                    DirectoryInfo[] subDirs = dir.GetDirectories();
                    TargetAccounts.Items.Clear();
                    int savedAccountIndex = -1;
                    int i = 0;
                    foreach (DirectoryInfo subDir in subDirs)
                    {
                        if (subDir.Name != "fight_stat")
                        {
                            Label label = new Label { Content = subDir.Name };
                            TargetAccounts.Items.Add(label);
                            // 检查是否是保存的账号
                            if (Settings.Default.TargetAccount != null && subDir.Name == Settings.Default.TargetAccount)
                            {
                                savedAccountIndex = i;
                            }
                            i++;
                        }
                    }
                    string[] roles = Helper.GetAllRoles(TargetFolder.Text + @"\userdata");
                    TargetRoleList.Items.Clear();
                    foreach (string role in roles)
                    {
                        Label label = new Label
                        {
                            Content = role,
                            Height = 12,
                            FontSize = 11,
                            Padding = new Thickness(5, 0, 0, 0)
                        };
                        TargetRoleList.Items.Add(label);
                    }
                    // 如果有保存的账号，选择它
                    if (savedAccountIndex >= 0)
                    {
                        TargetAccounts.SelectedIndex = savedAccountIndex;
                    }
                    else if (TargetAccounts.Items.Count > 0)
                    {
                        TargetAccounts.SelectedIndex = 0;
                    }
                }
                else {
                    TargetAccounts.Items.Clear();
                    TargetRoleList.Items.Clear();
                }
            }
            catch(Exception E)
            {
                Helper.Log(TargetFolder.Text, LogPanel);
                Helper.Log(E.Message, LogPanel);
                Helper.Log(E.StackTrace, LogPanel);
                TargetAccounts.Items.Clear();
                TargetRoleList.Items.Clear();
            }
        }

        private void TargetAccounts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TargetAccounts.SelectedIndex == -1) {
                TargetAreas.Items.Clear();
                TargetServers.Items.Clear();
                TargetRoles.Items.Clear();
                return;
            };
            try
            {
                DirectoryInfo dir = new DirectoryInfo(TargetFolder.Text + @"\userdata\" + (TargetAccounts.SelectedItem as Label).Content);
                DirectoryInfo[] subDirs = dir.GetDirectories();
                TargetAreas.Items.Clear();
                int savedAreaIndex = -1;
                int i = 0;
                foreach (DirectoryInfo subDir in subDirs)
                {
                    // 检查这个大区下是否有服务器有角色
                    bool hasRole = false;
                    DirectoryInfo[] serverDirs = subDir.GetDirectories();
                    foreach (DirectoryInfo serverDir in serverDirs)
                    {
                        if (serverDir.GetDirectories().Length > 0)
                        {
                            hasRole = true;
                            break;
                        }
                    }
                    if (hasRole)
                    {
                        Label label = new Label { Content = subDir.Name };
                        TargetAreas.Items.Add(label);
                        // 检查是否是保存的大区
                        if (Settings.Default.TargetArea != null && subDir.Name == Settings.Default.TargetArea)
                        {
                            savedAreaIndex = i;
                        }
                        i++;
                    }
                }
                // 如果有保存的大区，选择它
                if (savedAreaIndex >= 0)
                {
                    TargetAreas.SelectedIndex = savedAreaIndex;
                }
                else if (TargetAreas.Items.Count > 0)
                {
                    TargetAreas.SelectedIndex = 0;
                }
            }
            catch (Exception E)
            {
                TargetAreas.Items.Clear();
                Helper.Log(E.Message, LogPanel);
                Helper.Log(E.StackTrace, LogPanel);
            }
        }

        private void TargetAreas_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TargetAreas.SelectedIndex == -1) {
                TargetServers.Items.Clear();
                TargetRoles.Items.Clear();
                return;

            };
            try
            {
                DirectoryInfo dir = new DirectoryInfo(TargetFolder.Text + @"\userdata\" + (TargetAccounts.SelectedItem as Label).Content + "\\" + (TargetAreas.SelectedItem as Label).Content);
                DirectoryInfo[] subDirs = dir.GetDirectories();
                TargetServers.Items.Clear();
                int savedServerIndex = -1;
                int i = 0;
                foreach (DirectoryInfo subDir in subDirs)
                {
                    // 检查这个服务器下是否有角色
                    if (subDir.GetDirectories().Length > 0)
                    {
                        Label label = new Label { Content = subDir.Name };
                        TargetServers.Items.Add(label);
                        // 检查是否是保存的服务器
                        if (Settings.Default.TargetServer != null && subDir.Name == Settings.Default.TargetServer)
                        {
                            savedServerIndex = i;
                        }
                        i++;
                    }
                }
                // 如果有保存的服务器，选择它
                if (savedServerIndex >= 0)
                {
                    TargetServers.SelectedIndex = savedServerIndex;
                }
                else if (TargetServers.Items.Count > 0)
                {
                    TargetServers.SelectedIndex = 0;
                }
            }
            catch (Exception E)
            {
                TargetServers.Items.Clear();
                Helper.Log(E.Message, LogPanel);
                Helper.Log(E.StackTrace, LogPanel);
            }
        }

        private void TargetServers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TargetServers.SelectedIndex == -1) {
                TargetRoles.Items.Clear();
                return;
            };
            try
            {
                DirectoryInfo dir = new DirectoryInfo(TargetFolder.Text + @"\userdata\" + (TargetAccounts.SelectedItem as Label).Content + "\\" + (TargetAreas.SelectedItem as Label).Content + "\\" + (TargetServers.SelectedItem as Label).Content);
                DirectoryInfo[] subDirs = dir.GetDirectories();
                TargetRoles.Items.Clear();
                int savedRoleIndex = -1;
                int i = 0;
                foreach (DirectoryInfo subDir in subDirs)
                {
                    Label label = new Label { Content = subDir.Name };
                    TargetRoles.Items.Add(label);
                    // 检查是否是保存的角色
                    if (Settings.Default.TargetRole != null && subDir.Name == Settings.Default.TargetRole)
                    {
                        savedRoleIndex = i;
                    }
                    i++;
                }
                // 如果有保存的角色，选择它
                if (savedRoleIndex >= 0)
                {
                    TargetRoles.SelectedIndex = savedRoleIndex;
                }
                else if (TargetRoles.Items.Count > 0)
                {
                    TargetRoles.SelectedIndex = 0;
                }
            }
            catch (Exception E)
            {
                TargetRoles.Items.Clear();
                Helper.Log(E.Message, LogPanel);
                Helper.Log(E.StackTrace, LogPanel);
            }
        }

        private void Go_Click(object sender, RoutedEventArgs e)
        {

           options = new Dictionary<string, bool>{
                { "userdata", (bool)UISettings.IsChecked },
                { "userdata_async", (bool)ServerSyncSettings.IsChecked },
                { "jx_role_config", (bool)JXNoticeSettings.IsChecked },
                { "my_role_config", (bool)MYRoleSettings.IsChecked },
                { "jx_config", (bool)JXGlobalSettings.IsChecked },
                { "my_config", (bool)MYGlobalSettings.IsChecked },
                { "backup", (bool)BackupSettings.IsChecked }
            };
            Go.IsEnabled = false;
            //get source zip file
            if (processLeft())
            {
                //unpack zip file to target
                if (processRight())
                {
                    processEnd();
                }
                else
                {
                    Go.IsEnabled = true;
                }
            }
            else {
                Go.IsEnabled = true;
            }
        }

        private bool processLeft()
        {
            if (SourceSelect.SelectedIndex == 0 || SourceSelect.SelectedIndex == 1)
            {
                if (SourceAccounts.SelectedIndex != -1)
                {
                    //get sync options
                    
                    try
                    {
                        string SourceGameFolder = SourceFolder.Text;
                        if (SourceSelect.SelectedIndex == 0)
                        {
                            Settings.Default.GameFolder = SourceGameFolder;
                        }
                        else
                        {
                            Settings.Default.ExpGameFolder = SourceGameFolder;
                        }
                        if(SourceRoleComboSelect.Visibility == Visibility.Visible)
                        {
                            Settings.Default.SourceRoleSelect = "combo";
                        }
                        else
                        {
                            Settings.Default.SourceRoleSelect = "layer";
                        }
                        Settings.Default.Save();

                        Dictionary<string, string> roleInfo = new Dictionary<string, string> {
                            { "account", (string)(SourceAccounts.SelectedItem as Label).Content },
                            { "area", (string)(SourceAreas.SelectedItem as Label).Content },
                            { "server", (string)(SourceServers.SelectedItem as Label).Content },
                            { "role", (string)(SourceRoles.SelectedItem as Label).Content }
                        };
                        Helper.GetZipFromUserdata(SourceGameFolder, "__userdata.zip", roleInfo, options, LogPanel);
                    }
                    catch (Exception E)
                    {
                        Helper.Log("getZipFromUserdata() Run Error!", LogPanel);
                        Helper.Log(E.Message, LogPanel);
                        Helper.Log(E.StackTrace, LogPanel);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("请先选择作为数据来源的角色", "表示错误的对话框");
                    return false;
                }
            }
            else if (SourceSelect.SelectedIndex == 2)
            {
                Label label = (Label)SourcePresetList.SelectedItem;
                if (label != null)
                {
                    string presetName = (string)label.Tag;
                    string filename = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(presetName)).Replace("/", "_");
                    if (File.Exists($@".\preset\{filename}.zip"))
                    {
                        File.Copy($@".\preset\{filename}.zip", AppDomain.CurrentDomain.BaseDirectory + "\\__userdata.zip", true);
                        return true;
                    }
                    else
                    {
                        MessageBox.Show("雾草，我那么大一个预设文件呢？", "满头大汉");
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("你选了个寂寞？", "表示疑惑地对话框");
                    return false;
                }
            }
            else if (SourceSelect.SelectedIndex == 3)
            {
                if (SourceFilePath.Text != AppDomain.CurrentDomain.BaseDirectory + "\\userdata.zip")
                {
                    if (File.Exists(SourceFilePath.Text))
                    {
                        File.Copy(SourceFilePath.Text, AppDomain.CurrentDomain.BaseDirectory + "\\__userdata.zip", true);
                        Settings.Default.DataLoadFrom = SourceFilePath.Text;
                        Settings.Default.Save();
                    }
                    else
                    {
                        MessageBox.Show("源文件不存在哦，需要我为您变出来么（？ \n (可以在左边选择角色，右边选择本地数据文件进行文件的导出)", "表示疑惑地对话框");
                        Go.IsEnabled = true;
                        return false;
                    }
                }
            }
            return true;
        }

        private bool processRight()
        {
            if (TargetSelect.SelectedIndex == 0 || TargetSelect.SelectedIndex == 1)
            {
                if (TargetAccounts.SelectedIndex != -1)
                {
                    try
                    {
                        string TargetGameFolder = TargetFolder.Text;
                        if (TargetSelect.SelectedIndex == 0)
                        {
                            Settings.Default.GameFolder = TargetGameFolder;
                        }
                        else
                        {
                            Settings.Default.ExpGameFolder = TargetGameFolder;
                        }
                        if (TargetRoleComboSelect.Visibility == Visibility.Visible)
                        {
                            Settings.Default.TargetRoleSelect = "combo";
                        }
                        else
                        {
                            Settings.Default.TargetRoleSelect = "layer";
                        }
                        Settings.Default.Save();

                        Dictionary<string, string> roleInfo = new Dictionary<string, string> {
                            { "account", (string)(TargetAccounts.SelectedItem as Label).Content },
                            { "area", (string)(TargetAreas.SelectedItem as Label).Content },
                            { "server", (string)(TargetServers.SelectedItem as Label).Content },
                            { "role", (string)(TargetRoles.SelectedItem as Label).Content }
                        };
                        if (options["backup"])
                        {
                            Helper.GetZipFromUserdata(TargetGameFolder, "backup.zip", roleInfo, options, LogPanel);
                        }
                        Helper.UnpackToUserdata(TargetGameFolder, "__userdata.zip", roleInfo, LogPanel);
                    }
                    catch (Exception E)
                    {
                        Helper.Log("UnpackToUserdata() Run Error!", LogPanel);
                        Helper.Log(E.Message, LogPanel);
                        Helper.Log(E.StackTrace, LogPanel);
                        Go.IsEnabled = true;
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("请先选择作为数据目标的角色", "表示错误的对话框");
                    return false;
                }
            }
            else if (TargetSelect.SelectedIndex == 2)
            {
                string presetName = TargetPresetName.Text;
                if (presetName == "") {
                    MessageBox.Show("给你的预设起个名字吧\n没错就是下面那个输入框输入", "表示错误的对话框");
                    return false;
                }
                string filename = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(presetName)).Replace("/", "_");
                if (File.Exists($@".\preset\{filename}.zip"))
                {
                    MessageBoxResult mbr = MessageBox.Show($@"预设{presetName}已存在，是否覆盖该预设？该操作不可逆！", "要小心操作哦", MessageBoxButton.YesNo);
                    if (mbr == MessageBoxResult.Yes)
                    {
                        File.Delete($@".\preset\{filename}.zip");
                        File.Move(AppDomain.CurrentDomain.BaseDirectory + "\\__userdata.zip", $@".\preset\{filename}.zip");
                        RefreshPresetDisplayName(SourcePresetList, presetName);
                        RefreshPresetDisplayName(TargetPresetList, presetName);
                    }
                    else
                    {
                        return false;
                    }
                }
                else {
                    File.Move(AppDomain.CurrentDomain.BaseDirectory + "\\__userdata.zip", $@".\preset\{filename}.zip");
                    TargetPresetList.Items.Add(CreatePresetLabel(presetName, 12));
                    SourcePresetList.Items.Add(CreatePresetLabel(presetName, 12));
                }
            }
            else if (TargetSelect.SelectedIndex == 3)
            {
                if (TargetFilePath.Text != AppDomain.CurrentDomain.BaseDirectory + "\\userdata.zip")
                {
                    try
                    {
                        if (!Directory.Exists(Path.GetDirectoryName(TargetFilePath.Text)))
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(TargetFilePath.Text));
                        }
                        if (File.Exists(TargetFilePath.Text))
                        {
                            File.Delete(TargetFilePath.Text);
                        }
                        File.Move("__userdata.zip", TargetFilePath.Text);
                        Helper.Log($"INFO: file \"userdata.zip\" has been moved to {TargetFilePath.Text}", LogPanel);
                        Settings.Default.DataSaveTo = TargetFilePath.Text;
                        Settings.Default.Save();
                    }
                    catch (Exception E)
                    {
                        MessageBox.Show("输出数据文件的过程中遇到了问题，请检查目标目录是否存在以及目标目录是否有同名文件是否正在被占用", "文件错误");
                        Helper.Log(E.Message, LogPanel);
                        Helper.Log(E.StackTrace, LogPanel);
                    }
                }
            }
            return true;
        }

        private void processEnd()
        {
            if (SourceSelect.SelectedIndex == 3 && TargetSelect.SelectedIndex == 3)
            {
                MessageBox.Show("我已经听话地把这个文件已经从左边移到右边了\n\n但是您为什么不自己Ctrl+C Ctrl+V呢  w(ﾟДﾟ)w", "表示疑惑的提示框");
            }
            else
            {
                MessageBox.Show("没有意外的话应该成功了吧（？", "不太确定的表示操作成功的提示框");
            }
            Go.IsEnabled = true;
        }

        private void SourceBrowse_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.FolderBrowserDialog fbd = new System.Windows.Forms.FolderBrowserDialog();
            fbd.Description = "选择包含userdata文件夹与interface文件夹的目录即可。\n在你下一次使用时程序会自动选择旧的目录";
            if(fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string folder = fbd.SelectedPath;
                if (Directory.Exists($@"{folder}\interface") && Directory.Exists($@"{folder}\userdata"))
                {
                    SourceFolder.Text = folder;
                }
                else
                {
                    MessageBox.Show("没有在你选择的目录下面找到userdata和interface\n是不是找错位置了啦？", "表示疑惑的对话框");
                }
            }
        }

        private void TargetBrowse_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Forms.FolderBrowserDialog fbd = new System.Windows.Forms.FolderBrowserDialog();
            fbd.Description = "选择包含userdata文件夹与interface文件夹的目录即可。\n在你下一次使用时程序会自动选择旧的目录";
            if (fbd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string folder = fbd.SelectedPath;
                if (Directory.Exists($@"{folder}\interface") && Directory.Exists($@"{folder}\userdata"))
                {
                    TargetFolder.Text = folder;
                }
                else
                {
                    MessageBox.Show("没有在你选择的目录下面找到userdata和interface\n是不是找错位置了啦？", "表示疑惑的对话框");
                }
            }
        }

        private void AboutButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "原版来自 秀秀不咕,修改 丢饭团的叽@唯我独尊\n"+
                "这两人都是双梦的,有问题可以私聊\n"+
                "修复了茗伊插件目标监控数据同步问题，同时支持新旧两种格式\n" +
                "增加了账号搜索功能\n" +
                "增加了记忆选择的账号/角色和窗口位置功能\n" , "关于");
        }

        private void LogButton_Click(object sender, RoutedEventArgs e)
        {
            if(this.Height == 580)
            {
                this.Height = 350;
            }
            else
            {
                this.Height = 580;
            }
        }

        private void SourceRoleSelectModeSwitchButton_Click(object sender, RoutedEventArgs e)
        {
            if (SourceRoleComboSelect.Visibility == Visibility.Visible)
            {
                SourceRoleComboSelect.Visibility = Visibility.Hidden;
                SourceRoleLayerSelect.Visibility = Visibility.Visible;
            }
            else
            {
                SourceRoleComboSelect.Visibility = Visibility.Visible;
                SourceRoleLayerSelect.Visibility = Visibility.Hidden;
            }
        }

        private void TargetRoleSelectModeSwitchButton_Click(object sender, RoutedEventArgs e)
        {
            if (TargetRoleComboSelect.Visibility == Visibility.Visible)
            {
                Helper.FromComboToLayer(TargetRoleList, TargetAccounts, TargetAreas, TargetServers, TargetRoles);
                TargetRoleComboSelect.Visibility = Visibility.Hidden;
                TargetRoleLayerSelect.Visibility = Visibility.Visible;
            }
            else
            {
                Helper.FromLayerToCombo(TargetRoleList, TargetAccounts, TargetAreas, TargetServers, TargetRoles);
                TargetRoleComboSelect.Visibility = Visibility.Visible;
                TargetRoleLayerSelect.Visibility = Visibility.Hidden;
            }
        }

        private void SourceRoleList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Helper.FromComboToLayer(SourceRoleList, SourceAccounts, SourceAreas, SourceServers, SourceRoles);
        }

        private void SourceRoles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Helper.FromLayerToCombo(SourceRoleList, SourceAccounts, SourceAreas, SourceServers, SourceRoles);
        }

        private void TargetRoleList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Helper.FromComboToLayer(TargetRoleList, TargetAccounts, TargetAreas, TargetServers, TargetRoles);
        }

        private void TargetRoles_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Helper.FromLayerToCombo(TargetRoleList, TargetAccounts, TargetAreas, TargetServers, TargetRoles);
        }

        private void SourceSearchRoleSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string key = SourceSearchRoleSearch.Text;
            if (key.Length < 2)
            {
                return;
            };
            int i = 0;
            foreach(Label role in SourceRoleList.Items)
            {
                if(((string)role.Content).IndexOf(key) != -1)
                {
                    SourceRoleList.SelectedIndex = i;
                }
                else
                i++;
            }
        }

        private void TargetSearchRoleSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string key = TargetSearchRoleSearch.Text;
            if (key.Length < 2)
            {
                return; ;
            }
            int i = 0;
            foreach (Label role in TargetRoleList.Items)
            {
                if (((string)role.Content).IndexOf(key) != -1)
                {
                    TargetRoleList.SelectedIndex = i;
                }
                i++;
            }
        }

        private void SourceFileBrowse_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "ZipFile |*.zip";
            try
            {
                ofd.InitialDirectory = Path.GetDirectoryName(SourceFilePath.Text);
                ofd.FileName = Path.GetFileName(SourceFilePath.Text);
            }
            catch
            {
                ofd.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
                ofd.FileName = "userdata.zip";
            }
            if (ofd.ShowDialog() == true)
            {
                string folder = ofd.FileName;
                SourceFilePath.Text = folder;
            }
        }

        private void TargetFileBrowse_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "ZipFile | *.zip";
            try
            {
                sfd.InitialDirectory = Path.GetDirectoryName(TargetFilePath.Text);
            }
            catch
            {
                sfd.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            }
            sfd.FileName = "userdata.zip";
            if (sfd.ShowDialog() == true)
            {
                string folder = sfd.FileName;
                TargetFilePath.Text = folder;
            }
        }

        private void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show(NewVersionBody + "\n\n是否需要现在下载？按确定下载，取消当作没看到（ \n文件将会被下载到本程序的同目录，您也可以去本程序的发布页面自行下载。\n注意:由于我比较穷，所以使用的是gitee的release下载，所以下载的速度不会很快", "一个告诉你有更新的对话框", MessageBoxButton.OKCancel) == MessageBoxResult.OK) {
                try
                {
                    DownloadProgressBar.Visibility = Visibility.Visible;
                    DownloadProgressLabel.Visibility = Visibility.Visible;
                    WebClient wc = new WebClient();
                    wc.DownloadProgressChanged += DownloadProgressChanged;
                    wc.DownloadFileCompleted += DownloadFileCompleted;
                    Helper.Log($"INFO: Start download new version app from \"{NewVersionUrl}\" to \"{NewVersionName}\" failed", LogPanel);

                    wc.DownloadFileAsync(new Uri(NewVersionUrl), NewVersionName);
                }
                catch(Exception E)
                {
                    Helper.Log($"ERROR: Downloading new version app from \"{NewVersionUrl}\" to \"{NewVersionName}\" failed", LogPanel);
                    Helper.Log(E.Message, LogPanel);
                    Helper.Log(E.StackTrace, LogPanel);
                }
                
            }
        }

        private void DownloadFileCompleted(object sender,AsyncCompletedEventArgs e)
        {
            DownloadProgressBar.Visibility = Visibility.Hidden;
            DownloadProgressLabel.Visibility = Visibility.Hidden;
        }

        private void DownloadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            DownloadProgressBar.Maximum = 0;
            DownloadProgressBar.Maximum = (int)e.TotalBytesToReceive;
            DownloadProgressBar.Value = (int)e.BytesReceived;
            DownloadProgressLabel.Content = string.Format("{0:F}M/{1:F}M", e.BytesReceived/1024/1024.0, e.TotalBytesToReceive/1024/1024.0);
        }

        private void UploadUserdataCompleted(object sender, AsyncCompletedEventArgs e)
        {
            processEnd();
            UploadProgressBar.Visibility = Visibility.Hidden;
            UploadProgressLabel.Visibility = Visibility.Hidden;
            TargetFileMD5.Text = resultMD5;
        }

        private void DownloadUserdataCompleted(object sender, AsyncCompletedEventArgs e)
        {
            UploadProgressBar.Visibility = Visibility.Hidden;
            UploadProgressLabel.Visibility = Visibility.Hidden;
            processRight();
        }

        private void UploadProgressChanged(object sender, UploadProgressChangedEventArgs e)
        {
            UploadProgressBar.Maximum = (int)e.TotalBytesToSend;
            UploadProgressBar.Value = (int)e.BytesSent;
            UploadProgressLabel.Content = string.Format("{0}K / {1}K", e.BytesSent / 1024, e.TotalBytesToSend / 1024);
        }
        
        private void UploadProgressChanged(object sender, DownloadProgressChangedEventArgs e)
        {
            UploadProgressBar.Maximum = (int)e.TotalBytesToReceive;
            UploadProgressBar.Value = (int)e.BytesReceived;
            UploadProgressLabel.Content = string.Format("{0}K / {1}K", e.BytesReceived / 1024, e.TotalBytesToReceive / 1024);
        }

        private void SourcePresetSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            string key = SourcePresetSearch.Text;
            if (key.Length < 1)
            {
                return;
            };
            int i = 0;
            foreach (Label role in SourcePresetList.Items)
            {
                if (((string)role.Content).IndexOf(key) != -1)
                {
                    SourcePresetList.SelectedIndex = i;
                    SourcePresetList.ScrollIntoView(SourcePresetList.SelectedItem);
                }
                else
                    i++;
            }
        }

        private void SourcePresetList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
        
        private void SourcePresetDelete_Click(object sender, RoutedEventArgs e)
        {
            int index = SourcePresetList.SelectedIndex;
            Label label = (Label)SourcePresetList.SelectedItem;
            if (label != null) {
                string presetName = (string)label.Tag;
                string filename = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(presetName)).Replace("/", "_");
                if (File.Exists($@".\preset\{filename}.zip")) {
                    MessageBoxResult mbr = MessageBox.Show($@"确定要删除预设{presetName}吗？该操作不可逆！", "要小心操作哦", MessageBoxButton.YesNo);
                    if(mbr == MessageBoxResult.Yes)
                    {
                        File.Delete($@".\preset\{filename}.zip");
                        SourcePresetList.Items.RemoveAt(index);
                    }
                }
            } else {
                return;
            }
        }

        private void TargetPresetName_TextChanged(object sender, TextChangedEventArgs e)
        {
            string key = TargetPresetName.Text;
            if (key.Length < 1)
            {
                return;
            };
            int i = 0;
            foreach (Label role in TargetPresetList.Items)
            {
                if (((string)role.Content).IndexOf(key) != -1)
                {
                    TargetPresetList.SelectedIndex = i;
                    TargetPresetList.ScrollIntoView(TargetPresetList.SelectedItem);
                }
                else
                    i++;
            }
        }

        private void TargetPresetList_SelectionChanged(object sender, RoutedEventArgs e)
        {
            Label label = TargetPresetList.SelectedItem as Label;
            if (label == null) { return; }
            string presetName = (string)label.Tag;
            if (presetName == "") { return; };
            TargetPresetName.Text = presetName;
        }
    }
}
