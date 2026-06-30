using MaterialDesignThemes.Wpf.Transitions;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Scripting;
using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.CodeDom.Compiler;
using System.Collections.Immutable;
using System.ServiceProcess;
using System.Diagnostics;
using System.DirectoryServices.ActiveDirectory;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Threading;
using System.Xml;
using WpfAnimatedGif;



namespace WpfApp1
{

    public class AppSettings
    {




        public bool FirstLaunch { get; set; } = true;
        public bool IsDarkTheme { get; set; } = false;
        public bool CleanCache { get; set; } = true;
        public bool CleanTemp { get; set; } = true;
        public bool CleanRam { get; set; } = true;
        public bool ScriptEnabled { get; set; } = false;
        public bool DefenderDisabled { get; set; } = false;
        public bool WindowsUpdateDisabled { get; set; } = false;
        public bool BluetoothDisabled { get; set; } = false;
        public bool XboxDisabled { get; set; } = false;
        public string Script1 { get; set; } = "";
        public string Script2 { get; set; } = "";

        public string ImagePath { get; set; } = "";
    }

    public partial class MainWindow : Window
    {
        private bool _isInitializing = true;
        private readonly DispatcherTimer _blurTimer = new DispatcherTimer();
        private double _pendingBlurRadius;
        private readonly DispatcherTimer _opacityTimer1 = new DispatcherTimer();
        private readonly DispatcherTimer _opacityTimer2 = new DispatcherTimer();
        private readonly DispatcherTimer _opacityTimer3 = new DispatcherTimer();
        private readonly DispatcherTimer _opacityTimer4 = new DispatcherTimer();
        private readonly DispatcherTimer _opacityTimer5 = new DispatcherTimer();

        private double _pendingOpacity1;
        private double _pendingOpacity2;
        private double _pendingOpacity3;
        private double _pendingOpacity4;
        private double _pendingOpacity5;


        private string SettingsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ApexHub", "settings.json");
        private AppSettings Settings = new AppSettings();


        public MainWindow()
        {
            InitializeComponent();


            LoadSettings();

            // Завантажуємо збережене зображення
            if (!string.IsNullOrEmpty(Settings.ImagePath) && File.Exists(Settings.ImagePath))
            {
                try
                {
                    BitmapImage ima = new BitmapImage();
                    ima.BeginInit();
                    ima.UriSource = new Uri(Settings.ImagePath);
                    ima.EndInit();
                    ImageBehavior.SetAnimatedSource(GifPlayer, ima);

                    if (PlusIcon != null)
                        PlusIcon.Visibility = Visibility.Collapsed;

                    if (shadow != null)
                        shadow.Opacity = 0.8;

                    if (helptext != null)
                        helptext.Opacity = 0;
                }
                catch { }
            }

            // Якщо не перший запуск і є зображення — пропускаємо startMenu
            if (!Settings.FirstLaunch && !string.IsNullOrEmpty(Settings.ImagePath))
            {
                startMenu.Visibility = Visibility.Collapsed;
                maingrid.Visibility = Visibility.Visible;
                maingrid.Opacity = 1;
            }


            if (Settings.IsDarkTheme)
            {
                ApplyDarkTheme();
                ThemeToggle.IsChecked = true;
            }
            else
            {
                ApplyLightTheme();
                ThemeToggle.IsChecked = false;
            }


            TXscript.Text = Settings.Script1;
            TXscript2.Text = Settings.Script2;




            checkST.IsChecked = Settings.CleanCache;
            checkCK.IsChecked = Settings.CleanTemp;
            checkCF.IsChecked = Settings.CleanRam;
            checkCFz.IsChecked = Settings.ScriptEnabled;
            checkCFz1.IsChecked = Settings.DefenderDisabled;
            checkCFz3.IsChecked = Settings.WindowsUpdateDisabled;
            checkCFz5.IsChecked = Settings.BluetoothDisabled;
            checkCFz7.IsChecked = Settings.XboxDisabled;



            Settings.FirstLaunch = false;
            SaveSettings();

            menu1.IsChecked = true;
            currentPage = OptimizationPage;
            OptimizationPage.Opacity = 1;
            _blurTimer.Interval = TimeSpan.FromMilliseconds(20);
            _blurTimer.Tick += BlurTimer_Tick;
            _opacityTimer1.Interval = TimeSpan.FromMilliseconds(20);
            _opacityTimer1.Tick += OpacityTimer1_Tick;

            _opacityTimer2.Interval = TimeSpan.FromMilliseconds(20);
            _opacityTimer2.Tick += OpacityTimer2_Tick;

            _opacityTimer3.Interval = TimeSpan.FromMilliseconds(20);
            _opacityTimer3.Tick += OpacityTimer3_Tick;

            _opacityTimer4.Interval = TimeSpan.FromMilliseconds(20);
            _opacityTimer4.Tick += OpacityTimer4_Tick;

            System.Windows.Media.RenderOptions.ProcessRenderMode = System.Windows.Interop.RenderMode.Default;

            _isInitializing = false;
            SaveSettings();
            SaveSettings();
        }

        private void SaveSettings()
        {
            if (_isInitializing) return;

            try
            {
                string dir = System.IO.Path.GetDirectoryName(SettingsPath);
                Directory.CreateDirectory(dir);
                string json = JsonConvert.SerializeObject(Settings, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(SettingsPath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message);
            }
        }

        private void LoadSettings()
        {
            try
            {
                if (File.Exists(SettingsPath))
                {
                    string json = File.ReadAllText(SettingsPath);
                    Settings = JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
                }
            }
            catch
            {
                Settings = new AppSettings();
            }
        }


        private void MenuButton_Checked(object sender, RoutedEventArgs e)
        {
            RadioButton checked_ = sender as RadioButton;

            if (checked_ == menu1)
                ShowPage(OptimizationPage);
            else if (checked_ == menu2)
                ShowPage(ProfilePage);
            else if (checked_ == menu3)
                ShowPage(SettingsPage);
            else if (checked_ == menu4)
                ShowPage(ScriptsMenu);
        }

        private Grid currentPage = null;

        private void ShowPage(Grid pageToShow)
        {
            if (currentPage == pageToShow)
                return;

            if (currentPage != null)
            {
                var fadeOut = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
                fadeOut.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };



                fadeOut.Completed += (s, args) =>
                {
                    currentPage.Visibility = Visibility.Collapsed;
                    ShowNewPage(pageToShow);
                };
                currentPage.BeginAnimation(UIElement.OpacityProperty, fadeOut);
            }
            else
            {
                ShowNewPage(pageToShow);
            }
        }

        private void ShowNewPage(Grid pageToShow)
        {
            pageToShow.Opacity = 0;
            pageToShow.Visibility = Visibility.Visible;
            pageToShow.IsHitTestVisible = true;

            var fadeIn = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(250));
            fadeIn.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };

            pageToShow.BeginAnimation(UIElement.OpacityProperty, fadeIn);

            currentPage = pageToShow;
        }

        private void ScrollViewer_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            ScrollViewer scrollViewer = (ScrollViewer)sender;


            double scrollStep = 4;

            if (e.Delta > 0)
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - scrollStep);
            else
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + scrollStep);

            e.Handled = true;
        }
        private void LogScrollViewer_PreviewMouseWheel1(object sender, MouseWheelEventArgs e)
        {
            ScrollViewer scrollViewer = (ScrollViewer)sender;


            double scrollStep = 4;

            if (e.Delta > 0)
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - scrollStep);
            else
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + scrollStep);

            e.Handled = true;
        }
        private void LogScrollViewer_PreviewMouseWheel2(object sender, MouseWheelEventArgs e)
        {
            ScrollViewer scrollViewer = (ScrollViewer)sender;


            double scrollStep = 4;

            if (e.Delta > 0)
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - scrollStep);
            else
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + scrollStep);

            e.Handled = true;
        }
        private void LogScrollViewer_PreviewMouseWheel3(object sender, MouseWheelEventArgs e)
        {
            ScrollViewer scrollViewer = (ScrollViewer)sender;


            double scrollStep = 4;

            if (e.Delta > 0)
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset - scrollStep);
            else
                scrollViewer.ScrollToVerticalOffset(scrollViewer.VerticalOffset + scrollStep);

            e.Handled = true;
        }

        private void MyLogoBorder_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.ChangedButton == System.Windows.Input.MouseButton.Left)
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.Filter = "Файли зображень (*.gif;*.png;*.jpg)|*.gif;*.png;*.jpg";
                if (ofd.ShowDialog() == true)
                {
                    try
                    {
                        BitmapImage ima = new BitmapImage();
                        ima.BeginInit();
                        ima.UriSource = new Uri(ofd.FileName);
                        ima.EndInit();

                        ImageBehavior.SetAnimatedSource(GifPlayer, ima);


                        Settings.ImagePath = ofd.FileName;
                        SaveSettings();

                        if (PlusIcon != null)
                            PlusIcon.Visibility = Visibility.Collapsed;

                        if (shadow != null)
                        {
                            DoubleAnimation animshadow = new DoubleAnimation();
                            animshadow.To = 0.8;
                            animshadow.Duration = TimeSpan.FromMilliseconds(700);
                            animshadow.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut };
                            shadow.BeginAnimation(DropShadowEffect.OpacityProperty, animshadow);
                        }

                        if (helptext != null)
                        {
                            DoubleAnimation animshadowTetx = new DoubleAnimation();
                            animshadowTetx.To = 0;
                            animshadowTetx.Duration = TimeSpan.FromMilliseconds(450);
                            animshadowTetx.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut };
                            helptext.BeginAnimation(OpacityProperty, animshadowTetx);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex);
                    }
                }
            }
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (GifPlayer.Source != null)
            {
                var animMenu = new DoubleAnimation
                {
                    To = -600,
                    Duration = TimeSpan.FromMilliseconds(550),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };
                MenuTransform.BeginAnimation(TranslateTransform.XProperty, animMenu);

                var fadeOut = new DoubleAnimation
                {
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(380),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
                };
                fadeOut.Completed += (s, ev) => startMenu.Visibility = Visibility.Collapsed;
                startMenu.BeginAnimation(UIElement.OpacityProperty, fadeOut);


                maingrid.Opacity = 0;
                maingrid.Visibility = Visibility.Visible;

                await Task.Delay(300);

                var fadeIn = new DoubleAnimation
                {
                    To = 1,
                    Duration = TimeSpan.FromMilliseconds(400),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                maingrid.BeginAnimation(UIElement.OpacityProperty, fadeIn);

                var slideUp = new DoubleAnimation
                {
                    To = 0,
                    Duration = TimeSpan.FromMilliseconds(500),
                    EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
                };
                MenuTransform1.BeginAnimation(TranslateTransform.YProperty, slideUp);

                Avatar1.Opacity = 0.0;

                DoubleAnimation Avatar2 = new DoubleAnimation();
                Avatar1.Visibility = Visibility.Collapsed;

                Avatar2.From = 0.0;
                Avatar2.To = 0.0;
                Avatar2.Duration = TimeSpan.FromMilliseconds(100);
                Avatar2.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };


                Avatar1.BeginAnimation(UIElement.OpacityProperty, Avatar2);
            }
            else
            {
                Avatar1.Opacity = 0.0;

                DoubleAnimation Avatar = new DoubleAnimation();
                Avatar1.Visibility = Visibility.Visible;

                Avatar.From = 0.0;
                Avatar.To = 1.0;
                Avatar.Duration = TimeSpan.FromMilliseconds(200);
                Avatar.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };


                Avatar1.BeginAnimation(UIElement.OpacityProperty, Avatar);


            }
        }

        [DllImport("psapi.dll")]
        static extern int EmptyWorkingSet(IntPtr hwProc);

        public async Task PCOptumyzet(Progress<string> progres1)
        {
            try
            {
                string tempPath = System.IO.Path.GetTempPath();
                DirectoryInfo tempDir = new DirectoryInfo(tempPath);

                foreach (FileInfo file in tempDir.GetFiles())
                {
                    try
                    {
                        file.Delete();
                    }
                    catch { }

                }
                Process[] proc = Process.GetProcesses();
                foreach (Process process in proc)
                {
                    try
                    {
                        EmptyWorkingSet(process.Handle);
                    }
                    catch { }
                }

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error: {ex.Message}");
            }


        }
        private bool Directed(string Path)
        {
            try { return true; } catch { return false; }
        }





        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            LogTextBlock.Text = "Starting...\n";

            var progres1 = new Progress<string>(message =>
            {
                LogTextBlock.Text += message + "\n";
                LogScrollViewer.ScrollToBottom();
            });

            bool cleanCache = checkST.IsChecked == true;
            bool cleanCache1 = checkCK.IsChecked == true;
            bool cleanCache2 = checkCF.IsChecked == true;
            await Task.Run(() => DeleteFileInPC(progres1, cleanCache, cleanCache1, cleanCache2));

            string userCode = TXscript.Text;

            if (!string.IsNullOrWhiteSpace(userCode))
            {
                try
                {
                    LogTextBlock.Text += "\nRunning script 1...";
                    LogScrollViewer.ScrollToBottom();

                    var options = ScriptOptions.Default
                        .AddImports("System", "System.IO", "System.Diagnostics", "System.Runtime.InteropServices", "System.Threading.Tasks", "System.Windows")
                        .AddReferences(typeof(object).Assembly, typeof(System.IO.File).Assembly, typeof(System.Diagnostics.Process).Assembly, typeof(System.Threading.Tasks.Task).Assembly, typeof(System.Diagnostics.EventLog).Assembly, typeof(System.Windows.MessageBox).Assembly);

                    await CSharpScript.RunAsync(userCode, options);
                    LogTextBlock.Text += "\nScript 1 finished!";
                    LogScrollViewer.ScrollToBottom();
                }
                catch (CompilationErrorException ex)
                {
                    LogTextBlock.Text += $"\nScript 1 error:\n{string.Join("\n", ex.Diagnostics)}";
                    LogScrollViewer.ScrollToBottom();
                }
                catch (Exception ex)
                {
                    LogTextBlock.Text += $"\nScript 1 error: {ex.Message}";
                    LogScrollViewer.ScrollToBottom();
                }
            }

            string userCode2 = TXscript2.Text;

            if (!string.IsNullOrWhiteSpace(userCode2))
            {
                try
                {
                    LogTextBlock.Text += "\nRunning script 2...";
                    LogScrollViewer.ScrollToBottom();

                    var options2 = ScriptOptions.Default
                        .AddImports("System", "System.IO", "System.Diagnostics", "System.Runtime.InteropServices", "System.Threading.Tasks", "System.Windows")
                        .AddReferences(typeof(object).Assembly, typeof(System.IO.File).Assembly, typeof(System.Diagnostics.Process).Assembly, typeof(System.Threading.Tasks.Task).Assembly, typeof(System.Diagnostics.EventLog).Assembly, typeof(System.Windows.MessageBox).Assembly);

                    await CSharpScript.RunAsync(userCode2, options2);
                    LogTextBlock.Text += "\nScript 2 finished!";
                    LogScrollViewer.ScrollToBottom();
                }
                catch (CompilationErrorException ex)
                {
                    LogTextBlock.Text += $"\nScript 2 error:\n{string.Join("\n", ex.Diagnostics)}";
                    LogScrollViewer.ScrollToBottom();
                }
                catch (Exception ex)
                {
                    LogTextBlock.Text += $"\nScript 2 error: {ex.Message}";
                    LogScrollViewer.ScrollToBottom();
                }
            }

            if (checkCFz.IsChecked == false)
            {
                LogTextBlock.Text += ("\nOWN Menu: OFF");
            }
            else
            {
                bool Emp1 = string.IsNullOrWhiteSpace(TXscript.Text);
                bool Emp2 = string.IsNullOrWhiteSpace(TXscript2.Text);

                if (Emp1 == Emp2)
                {
                    LogTextBlock.Text += "\nScripts Empty";
                }

                else if (Emp1)
                {
                    LogTextBlock.Text += "\nScript 1 Empty";
                }
                else if (Emp2)
                {
                    LogTextBlock.Text += "\nScript 2 Empty";
                }





            }



            if (checkCFz7.IsChecked == true)
            {

                try
                {
                    

                    Process.Start(new ProcessStartInfo("net.exe", "stop WinDefend /y") { CreateNoWindow = true, UseShellExecute = true, Verb = "runas" }).WaitForExit();
                    Process.Start(new ProcessStartInfo("sc.exe", "config WinDefend start= disabled") { CreateNoWindow = true, UseShellExecute = true, Verb = "runas" }).WaitForExit();




                    
                }
                catch (Exception ex)
                {
                    LogTextBlock.Text += $"\nError: {ex.Message}";
                }


            }
            else
            {
                try
                {
                    

                    Process.Start(new ProcessStartInfo("sc.exe", "config WinDefend start= auto") { CreateNoWindow = true, UseShellExecute = true, Verb = "runas" }).WaitForExit();
                    Process.Start(new ProcessStartInfo("net.exe", "start WinDefend") { CreateNoWindow = true, UseShellExecute = true, Verb = "runas" }).WaitForExit();

                    
                }
                catch (Exception ex)
                {
                    LogTextBlock.Text += $"\nError: {ex.Message}";
                }

            }









            if (checkCFz5.IsChecked == true)
            {
                using (ServiceController hf1 = new ServiceController("XblAuthManager"))
                {
                    try
                    {
                        if (hf1.Status == ServiceControllerStatus.Running || hf1.Status == ServiceControllerStatus.StartPending)
                        {
                            hf1.Stop();


                            hf1.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));

                        }

                        ProcessStartInfo pu1 = new ProcessStartInfo()
                        {
                            FileName = "sc.exe",
                            Arguments = "config XblAuthManager start= disabled",
                            UseShellExecute = true,
                            WindowStyle = ProcessWindowStyle.Hidden,
                            Verb = "runas"
                        };

                        using (Process process = Process.Start(pu1))
                        {
                            process?.WaitForExit();
                        }
                    }
                    catch { }
                }

                using (ServiceController hf2 = new ServiceController("XblGameSave"))
                {
                    try
                    {
                        if (hf2.Status == ServiceControllerStatus.Running || hf2.Status == ServiceControllerStatus.StartPending)
                        {
                            hf2.Stop();


                            hf2.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));

                        }

                        ProcessStartInfo pu2 = new ProcessStartInfo()
                        {
                            FileName = "sc.exe",
                            Arguments = "config XblGameSave start= disabled",
                            UseShellExecute = true,
                            WindowStyle = ProcessWindowStyle.Hidden,
                            Verb = "runas"
                        };

                        using (Process process = Process.Start(pu2))
                        {
                            process?.WaitForExit();
                        }
                    }
                    catch { }
                }
                using (ServiceController hf3 = new ServiceController("XboxNetApiSvc"))
                {
                    try
                    {
                        if (hf3.Status == ServiceControllerStatus.Running || hf3.Status == ServiceControllerStatus.StartPending)
                        {
                            hf3.Stop();


                            hf3.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));

                        }

                        ProcessStartInfo pu3 = new ProcessStartInfo()
                        {
                            FileName = "sc.exe",
                            Arguments = "config XboxNetApiSvc start= disabled",
                            UseShellExecute = true,
                            WindowStyle = ProcessWindowStyle.Hidden,
                            Verb = "runas"
                        };

                        using (Process process = Process.Start(pu3))
                        {
                            process?.WaitForExit();
                        }
                    }
                    catch { }
                }
                using (ServiceController hf4 = new ServiceController("XboxGipSvc"))
                {
                    try
                    {
                        if (hf4.Status == ServiceControllerStatus.Running || hf4.Status == ServiceControllerStatus.StartPending)
                        {
                            hf4.Stop();


                            hf4.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));

                        }

                        ProcessStartInfo pu4 = new ProcessStartInfo()
                        {
                            FileName = "sc.exe",
                            Arguments = "config XboxGipSvc start= disabled",
                            UseShellExecute = true,
                            WindowStyle = ProcessWindowStyle.Hidden,
                            Verb = "runas"
                        };

                        using (Process process = Process.Start(pu4))
                        {
                            process?.WaitForExit();
                        }
                    }
                    catch { }
                }
            }
            else
            {

                ProcessStartInfo pu4 = new ProcessStartInfo()
                {
                    FileName = "sc.exe",
                    Arguments = "config XboxGipSvc start= disabled",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    Verb = "runas"
                };



                using (Process process = Process.Start(pu4))
                {
                    process?.WaitForExit();
                }

                using (ServiceController hf4 = new ServiceController("XboxGipSvc"))
                {
                    try
                    {
                        if (hf4.Status == ServiceControllerStatus.Stopped || hf4.Status == ServiceControllerStatus.StopPending)
                        {
                            hf4.Start();


                            hf4.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                        }
                    }
                    catch { }
                }














                ProcessStartInfo pu3 = new ProcessStartInfo()
                {
                    FileName = "sc.exe",
                    Arguments = "config XboxNetApiSvc start= disabled",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    Verb = "runas"
                };



                using (Process process = Process.Start(pu3))
                {
                    process?.WaitForExit();
                }

                using (ServiceController hf3 = new ServiceController("XboxNetApiSvc"))
                {
                    try
                    {
                        if (hf3.Status == ServiceControllerStatus.Stopped || hf3.Status == ServiceControllerStatus.StopPending)
                        {
                            hf3.Start();


                            hf3.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                        }
                    }
                    catch { }
                }


                ProcessStartInfo pu1 = new ProcessStartInfo()
                {
                    FileName = "sc.exe",
                    Arguments = "config XblAuthManager start= disabled",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    Verb = "runas"
                };



                using (Process process = Process.Start(pu1))
                {
                    process?.WaitForExit();
                }

                using (ServiceController hf1 = new ServiceController("XblAuthManager"))
                {
                    try
                    {
                        if (hf1.Status == ServiceControllerStatus.Stopped || hf1.Status == ServiceControllerStatus.StopPending)
                        {
                            hf1.Start();


                            hf1.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                        }
                    }
                    catch { }
                }

                ProcessStartInfo pu2 = new ProcessStartInfo()
                {
                    FileName = "sc.exe",
                    Arguments = "config XblAuthManager start= disabled",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    Verb = "runas"
                };



                using (Process process = Process.Start(pu2))
                {
                    process?.WaitForExit();
                }

                using (ServiceController hf2 = new ServiceController("XblAuthManager"))
                {
                    try
                    {
                        if (hf2.Status == ServiceControllerStatus.Stopped || hf2.Status == ServiceControllerStatus.StopPending)
                        {
                            hf2.Start();


                            hf2.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                        }
                    }
                    catch { }
                }

                if (checkCFz3.IsChecked == true)
                {
                    using (ServiceController ksc2 = new ServiceController("bthserv"))
                    {
                        try
                        {
                            if (ksc2.Status == ServiceControllerStatus.Running || ksc2.Status == ServiceControllerStatus.StartPending)
                            {
                                ksc2.Stop();

                                ksc2.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                            }
                            ProcessStartInfo pro = new ProcessStartInfo()
                            {
                                FileName = "sc.exe",
                                Arguments = "config bthserv start= disabled",
                                UseShellExecute = true,
                                WindowStyle = ProcessWindowStyle.Hidden,
                                Verb = "runas"
                            };

                            using (Process process = Process.Start(pro))
                            {
                                process?.WaitForExit();
                            }


                        }
                        catch { }
                    }
                    using (ServiceController ksc3 = new ServiceController("BluetoothUserService_xxxxx"))
                    {
                        try
                        {
                            if (ksc3.Status == ServiceControllerStatus.Running || ksc3.Status == ServiceControllerStatus.StartPending)
                            {
                                ksc3.Stop();

                                ksc3.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                            }
                            ProcessStartInfo pro1 = new ProcessStartInfo()
                            {
                                FileName = "sc.exe",
                                Arguments = "config BluetoothUserService_xxxxx start= disabled",
                                UseShellExecute = true,
                                WindowStyle = ProcessWindowStyle.Hidden,
                                Verb = "runas"
                            };

                            using (Process process = Process.Start(pro1))
                            {
                                process?.WaitForExit();
                            }


                        }
                        catch { }
                    }

                }
                else
                {
                    using (ServiceController ksc2 = new ServiceController("bthserv"))
                    {
                        try
                        {
                            ProcessStartInfo pro = new ProcessStartInfo()
                            {
                                FileName = "sc.exe",
                                Arguments = "config bthserv start= demand",
                                UseShellExecute = false,
                                CreateNoWindow = true,
                                Verb = "runas"
                            };

                            using (Process process = Process.Start(pro))
                            {
                                process?.WaitForExit();
                            }


                            if (ksc2.Status == ServiceControllerStatus.Stopped || ksc2.Status == ServiceControllerStatus.StopPending)
                            {
                                ksc2.Start();

                                ksc2.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                            }


                        }
                        catch { }
                    }
                    using (ServiceController ksc3 = new ServiceController("BluetoothUserService_xxxxx"))
                    {
                        try
                        {
                            ProcessStartInfo pro1 = new ProcessStartInfo()
                            {
                                FileName = "sc.exe",
                                Arguments = "config bthserv start= demand",
                                UseShellExecute = false,
                                CreateNoWindow = true,
                                Verb = "runas"
                            };

                            using (Process process = Process.Start(pro1))
                            {
                                process?.WaitForExit();
                            }


                            if (ksc3.Status == ServiceControllerStatus.Stopped || ksc3.Status == ServiceControllerStatus.StopPending)
                            {
                                ksc3.Start();

                                ksc3.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                            }


                        }
                        catch { }
                    }



                }




                if (checkCFz1.IsChecked == true)
                {

                    using (ServiceController sc1 = new ServiceController("UsoSvc"))
                    {
                        try
                        {
                            if (sc1.Status == ServiceControllerStatus.Running || sc1.Status == ServiceControllerStatus.StartPending)
                            {
                                sc1.Stop();

                                sc1.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));
                            }

                            ProcessStartInfo psi1 = new ProcessStartInfo()
                            {
                                FileName = "sc.exe",
                                Arguments = "config UsoSvc start= disabled",
                                WindowStyle = ProcessWindowStyle.Hidden,
                                UseShellExecute = true,
                                Verb = "runas"
                            };

                            using (Process process = Process.Start(psi1))
                            {
                                process?.WaitForExit();
                            }
                        }
                        catch { }
                    }

                    using (ServiceController sc = new ServiceController("wuauserv"))
                    {
                        try
                        {

                            if (sc.Status == ServiceControllerStatus.Running ||
                            sc.Status == ServiceControllerStatus.StartPending)
                            {

                                sc.Stop();


                                sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(10));




                            }
                            ProcessStartInfo psi = new ProcessStartInfo()
                            {
                                FileName = "sc.exe",
                                Arguments = "config wuauserv start= disabled",
                                WindowStyle = ProcessWindowStyle.Hidden,
                                UseShellExecute = true,
                                Verb = "runas"
                            };

                            using (Process process = Process.Start(psi))
                            {
                                process?.WaitForExit();
                            }

                            LogTextBlock.Text += "\nService stoped";
                        }
                        catch { }






                    }
                }
                else
                {

                    using (ServiceController sc1 = new ServiceController("UsoSvc"))
                    {
                        try
                        {

                            ProcessStartInfo psi1 = new ProcessStartInfo()
                            {
                                FileName = "sc.exe",
                                Arguments = "config UsoSvc start= demand",
                                CreateNoWindow = true,
                                UseShellExecute = false,
                                Verb = "runas"
                            };
                            using (Process process = Process.Start(psi1)) { process?.WaitForExit(); }


                            if (sc1.Status == ServiceControllerStatus.Stopped || sc1.Status == ServiceControllerStatus.StopPending)
                            {
                                sc1.Start();
                                sc1.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));
                            }
                        }
                        catch { }
                    }



                    using (ServiceController sc = new ServiceController("wuauserv"))
                    {
                        try
                        {
                            // Міняємо тип запуску на "Вручну" (demand)
                            ProcessStartInfo psi = new ProcessStartInfo()
                            {
                                FileName = "sc.exe",
                                Arguments = "config wuauserv start= demand",
                                CreateNoWindow = true,
                                UseShellExecute = false,
                                Verb = "runas"
                            };
                            using (Process process = Process.Start(psi)) { process?.WaitForExit(); }

                            // Запускаємо
                            if (sc.Status == ServiceControllerStatus.Stopped || sc.Status == ServiceControllerStatus.StopPending)
                            {
                                sc.Start();
                                sc.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10)); // Чекаємо Running
                            }

                            LogTextBlock.Text += "\nServices enabled and running";
                        }
                        catch { }
                    }
                }
            }
        }




        public async Task DeleteFileInPC(IProgress<string> progres1, bool cleanCache, bool cleanCash1, bool cleanCash2)
        {


            int FileDeletable = 0;
            int FouldersDeletable = 0;
            int OPmemory = 0;

            try
            {

                string tempPath = System.IO.Path.GetTempPath();
                System.IO.DirectoryInfo dirPath = new DirectoryInfo(tempPath);
                if (cleanCash1)
                {
                    foreach (System.IO.FileInfo file in dirPath.GetFiles())
                    {
                        try
                        {
                            string filename = file.Name;
                            file.Delete();
                            FileDeletable++;
                            progres1.Report($"The file is deleted: {filename}");
                        }

                        catch { }
                    }
                    foreach (System.IO.DirectoryInfo foulders in dirPath.GetDirectories())
                    {
                        try
                        {
                            string fouldersname = foulders.Name;
                            foulders.Delete(true);
                            FouldersDeletable++;
                            progres1.Report($"The folder has been deleted: {fouldersname}");
                        }
                        catch { }
                    }
                }
                else
                {
                    progres1.Report("Cleaning Temp: OFF");
                }

                string pathFiles = @"C:\Windows\Prefetch";
                if (cleanCache && DirectoryExists(pathFiles))
                {


                    progres1.Report($"\nDelete cashe...");

                    System.IO.DirectoryInfo direcINF = new System.IO.DirectoryInfo(pathFiles);

                    foreach (System.IO.FileInfo cashe in direcINF.GetFiles())
                    {

                        try
                        {
                            cashe.Delete();
                            FileDeletable++;
                        }
                        catch { }
                    }
                }
                else
                {
                    progres1.Report("Clear the cache: OFF");
                }
                if (cleanCash2)
                {

                    progres1.Report($"\nOptimization RAM...");

                    System.Diagnostics.Process[] proce = System.Diagnostics.Process.GetProcesses();
                    {
                        foreach (System.Diagnostics.Process process in proce)
                        {
                            try
                            {
                                string processname = process.ProcessName;
                                int processd = EmptyWorkingSet(process.Handle);

                                if (processd != 0)
                                {
                                    OPmemory++;
                                }
                                else
                                {
                                    progres1.Report("\nProcesses closed: 0");
                                }
                            }
                            catch { }
                        }
                    }

                }
                else
                {
                    progres1.Report("Optimization RAM: OFF");
                }



                progres1.Report("\n============================");
                progres1.Report("Optimization is complete!");
                progres1.Report($"Deleted Files: {FileDeletable}");
                progres1.Report($"Folders deleted: {FouldersDeletable}");
                progres1.Report($"Processes are optimized: {OPmemory}");
                progres1.Report("============================");



            }
            catch (Exception ex)
            {
                progres1.Report("\nError: " + ex);
            }
        }




        private bool DirectoryExists(string folderPath)
        {
            try { return System.IO.Directory.Exists(folderPath); } catch { return false; }
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                this.DragMove();
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            _pendingOpacity1 = e.NewValue;

            _opacityTimer1.Stop();
            _opacityTimer1.Start();
        }

        private void Slider_ValueChanged_1(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            _pendingBlurRadius = e.NewValue;

            _blurTimer.Stop();
            _blurTimer.Start();
        }

        private void BlurTimer_Tick(object sender, EventArgs e)
        {
            _blurTimer.Stop();

            blur1.Radius = _pendingBlurRadius;
            blur2.Radius = _pendingBlurRadius;

        }

        private void Slider_ValueChanged_2(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            _pendingOpacity2 = e.NewValue;

            _opacityTimer2.Stop();
            _opacityTimer2.Start();
        }

        private void Slider_ValueChanged_3(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            _pendingOpacity3 = e.NewValue;

            _opacityTimer3.Stop();
            _opacityTimer3.Start();
        }

        private void OpacityTimer1_Tick(object sender, EventArgs e)
        {
            _opacityTimer1.Stop();

            OSBor.Opacity = _pendingOpacity1;
        }

        private void OpacityTimer2_Tick(object sender, EventArgs e)
        {
            _opacityTimer2.Stop();

            op1.Opacity = _pendingOpacity2;
            op2.Opacity = _pendingOpacity2;
        }
        private void OpacityTimer3_Tick(object sender, EventArgs e)
        {
            _opacityTimer3.Stop();

            br1.Opacity = _pendingOpacity3;
            br2.Opacity = _pendingOpacity3;
            br3.Opacity = _pendingOpacity3;
            br4.Opacity = _pendingOpacity3;
            br5.Opacity = _pendingOpacity3;
            br6.Opacity = _pendingOpacity3;

        }
        private void OpacityTimer4_Tick(object sender, EventArgs e)
        {
            _opacityTimer4.Stop();

            hower1.Opacity = _pendingOpacity4;


        }

        private void Slider_ValueChanged_4(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            _pendingOpacity4 = e.NewValue;

            _opacityTimer4.Stop();
            _opacityTimer4.Start();
        }



        private void ThemeToggle_Checked(object sender, RoutedEventArgs e)
        {
            AnimTheme(() => ApplyDarkTheme());
            Settings.IsDarkTheme = true;
            SaveSettings();
        }

        private void ThemeToggle_Unchecked(object sender, RoutedEventArgs e)
        {
            AnimTheme(() => ApplyLightTheme());
            Settings.IsDarkTheme = false;
            SaveSettings();
        }


        private void ApplyDarkTheme()
        {
            SetThemeColor("ThemeMainBackgroundColor", "#0f0f0f");
            SetThemeColor("ThemePanelBackgroundColor", "#161616");
            SetThemeColor("ThemePanelShadowColor", "#151515");
            SetThemeColor("ThemeDeepShadowColor", "#5a5a5a");
            SetThemeColor("ThemeBlackShadowColor", "#606060");

            SetThemeColor("ThemePrimaryTextColor", "#FFF2F0FF");
            SetThemeColor("ThemePrimaryTextSoftColor", "#E8E6E2FF");
            SetThemeColor("ThemePrimaryDarkTextColor", "#FFD8D4F0");
            SetThemeColor("ThemeWindowTitleTextColor", "#FFE9E6FA");
            SetThemeColor("ThemeDarkButtonTextColor", "#FFE3DEF8");
            SetThemeColor("ThemeSeparatorTextColor", "#99E3DEF8");
            SetThemeColor("ThemeHelpTextColor", "#99C9C2DE");
            SetThemeColor("ThemeLightTextColor", "#FFF7F4FF");

            SetThemeColor("ThemeDarkPillColor", "#FF2B2638");
            SetThemeColor("ThemeToggleLightColor", "#555c74");
            SetThemeColor("ThemeToggleMutedColor", "#151a22");
            SetThemeColor("ThemeToggleAccentColor", "#151a22");
            SetThemeColor("ThemeToggleTrackOffColor", "#FF2B2638");

            SetThemeColor("ThemeSliderThumbColor", "#e0e0e0");
            SetThemeColor("ThemeControlAccentDarkColor", "#19212d");
            SetThemeColor("ThemeRunButtonBackgroundColor", "#2a2a2a");

            SetThemeColor("ThemeButtonGradientStartColor", "#323d4d");
            SetThemeColor("ThemeButtonGradientEndColor", "#202225");
            SetThemeColor("ThemeButtonHoverGradientStartColor", "#314664");
            SetThemeColor("ThemeButtonHoverGradientEndColor", "#0f1215");
            SetThemeColor("ThemeButtonHoverBorderColor", "#151a22");

            SetThemeColor("ThemeDefaultButtonBackgroundColor", "#18191b");
            SetThemeColor("ThemeDefaultButtonBorderColor", "#151a22");
            SetThemeColor("ThemeDefaultHoverBackgroundColor", "#151a22");
            SetThemeColor("ThemeDefaultHoverBorderColor", "#151a22");
            SetThemeColor("ThemeDefaultPressedBackgroundColor", "#18191b");
            SetThemeColor("ThemeDefaultPressedBorderColor", "#151a22");
            SetThemeColor("ThemeDisabledBackgroundColor", "#19212d");
            SetThemeColor("ThemeDisabledBorderColor", "#151a22");
            SetThemeColor("ThemeDisabledTextColor", "#151a22");

            SetThemeColor("ThemeDecorPathColor", "#373737");
            SetThemeColor("ThemeBorderBathDRColor", "#ffffff");

            SetThemeColor("ThemeAppOuterBackgroundColor", "#bcbcbc");
            SetThemeColor("ThemeWindowButtonBackgroundColor", "#19212d");
            SetThemeColor("ThemeUploadShadowColor", "#FF171321");
            SetThemeColor("ThemeUploadGradientStartColor", "#535353");
            SetThemeColor("ThemeUploadGradientEndColor", "#151a22");
            SetThemeColor("ThemeHoverWhiteColor", "#22FFFFFF");
            SetThemeColor("ThemeHoverInkColor", "#0Defefef");

            SetThemeColor("ThemePickerLabelColor", "#FFD8D4F0");
            SetThemeColor("ThemePickerHexBackgroundColor", "#FF2B2638");
            SetThemeColor("ThemePickerHexBorderColor", "#FF48415F");
            SetThemeColor("ThemePickerHexTextColor", "#FFF2F0FF");
            SetThemeColor("ThemePickerCheckerColor1", "#FF444444");
            SetThemeColor("ThemePickerCheckerColor2", "#FF222222");

            SetThemeColor("ThemeHoverScriptPanelOS", "#7F2e2e2e");
            SetThemeColor("ThemeHoverScriptPanel", "#161616");

            loog.Opacity = 1;
        }

        private void ApplyLightTheme()
        {
            SetThemeColor("ThemeMainBackgroundColor", "#FFCCD4EC");
            SetThemeColor("ThemePanelBackgroundColor", "#FFCCD4EC");
            SetThemeColor("ThemePanelShadowColor", "#FFA1A8BE");
            SetThemeColor("ThemeDeepShadowColor", "#FF1D2333");
            SetThemeColor("ThemeBlackShadowColor", "#40000000");

            SetThemeColor("ThemePrimaryTextColor", "#FF252A44");
            SetThemeColor("ThemePrimaryTextSoftColor", "#E5252A44");
            SetThemeColor("ThemePrimaryDarkTextColor", "#FF2D2D4A");
            SetThemeColor("ThemeWindowTitleTextColor", "#FF52526D");
            SetThemeColor("ThemeDarkButtonTextColor", "#FF5A5A78");
            SetThemeColor("ThemeSeparatorTextColor", "#FF9397B2");
            SetThemeColor("ThemeHelpTextColor", "#99808080");
            SetThemeColor("ThemeLightTextColor", "#FFD4D4E8");

            SetThemeColor("ThemeDarkPillColor", "#FF2B2638");
            SetThemeColor("ThemeToggleLightColor", "#FFF5F3FA");
            SetThemeColor("ThemeToggleMutedColor", "#FFD9D6EC");
            SetThemeColor("ThemeToggleAccentColor", "#FF12A793");
            SetThemeColor("ThemeToggleTrackOffColor", "#FFD0D0D8");

            SetThemeColor("ThemeSliderTrackColor", "#ADB4CD");
            SetThemeColor("ThemeSliderThumbColor", "#5B6482");
            SetThemeColor("ThemeControlAccentDarkColor", "#FF5C5C78");
            SetThemeColor("ThemeRunButtonBackgroundColor", "#7F5C5C78");

            SetThemeColor("ThemeButtonGradientStartColor", "#FF7A7A9E");
            SetThemeColor("ThemeButtonGradientEndColor", "#FFC5C9EC");
            SetThemeColor("ThemeButtonHoverGradientStartColor", "#FF6E6E92");
            SetThemeColor("ThemeButtonHoverGradientEndColor", "#FFB8BCE0");
            SetThemeColor("ThemeButtonHoverBorderColor", "#FF5A5A78");

            SetThemeColor("ThemeDefaultButtonBackgroundColor", "#FFDDDDDD");
            SetThemeColor("ThemeDefaultButtonBorderColor", "#FF707070");
            SetThemeColor("ThemeDefaultHoverBackgroundColor", "#FFBEE6FD");
            SetThemeColor("ThemeDefaultHoverBorderColor", "#FF3C7FB1");
            SetThemeColor("ThemeDefaultPressedBackgroundColor", "#FFC4E5F6");
            SetThemeColor("ThemeDefaultPressedBorderColor", "#FF2C628B");
            SetThemeColor("ThemeDisabledBackgroundColor", "#FFF4F4F4");
            SetThemeColor("ThemeDisabledBorderColor", "#FFADB2B5");
            SetThemeColor("ThemeDisabledTextColor", "#FF838383");

            SetThemeColor("ThemeDecorPathColor", "#ECA9B1C9");
            SetThemeColor("ThemeAppOuterBackgroundColor", "#FF97A3C4");
            SetThemeColor("ThemeWindowButtonBackgroundColor", "#FFC2CBE8");
            SetThemeColor("ThemeUploadShadowColor", "#FF4F566A");
            SetThemeColor("ThemeUploadGradientStartColor", "#FF9FB6E3");
            SetThemeColor("ThemeUploadGradientEndColor", "#CC8E9CC7");
            SetThemeColor("ThemeHoverWhiteColor", "#15FFFFFF");
            SetThemeColor("ThemeHoverInkColor", "#1537468D");

            SetThemeColor("ThemePickerLabelColor", "#FF52526D");
            SetThemeColor("ThemePickerHexBackgroundColor", "#FFCCD4EC");
            SetThemeColor("ThemePickerHexBorderColor", "#FFADB2B5");
            SetThemeColor("ThemePickerHexTextColor", "#FF252A44");
            SetThemeColor("ThemePickerCheckerColor1", "#FFCCCCCC");
            SetThemeColor("ThemePickerCheckerColor2", "#FFFFFFFF");
            SetThemeColor("ThemeHoverScriptPanelOS", "#FFCCD4EC");
            SetThemeColor("ThemeHoverScriptPanel", "#80CCD4EC");

            loog.Opacity = 0;
        }

        private void SetThemeColor(string key, string hex)
        {
            Resources[key] = (Color)ColorConverter.ConvertFromString(hex);
        }

        private void AnimTheme(Action changeThemeAction)
        {
            var fadeOut = new DoubleAnimation
            {
                From = 1.0,
                To = 0.1,
                Duration = new Duration(TimeSpan.FromMilliseconds(90))
            };

            fadeOut.Completed += (s, e) =>
            {
                changeThemeAction();
                var fadeIn = new DoubleAnimation
                {
                    From = 0.1,
                    To = 1.0,
                    Duration = new Duration(TimeSpan.FromMilliseconds(110))
                };
                OSGRID.BeginAnimation(Grid.OpacityProperty, fadeIn);
            };

            OSGRID.BeginAnimation(Grid.OpacityProperty, fadeOut);
        }

        private void YEsCHECK(object sender, RoutedEventArgs e)
        {
            var AnimCON = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCON.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCON.Completed += (s, args) =>
            {
                checkST.Content = "Yes";
                var AnimCaN = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCaN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkST.BeginAnimation(UIElement.OpacityProperty, AnimCaN);
            };
            checkST.BeginAnimation(UIElement.OpacityProperty, AnimCON);
            Settings.CleanCache = true;
            SaveSettings();
        }

        private void NoCHECK(object sender, RoutedEventArgs e)
        {
            var AnimCsN = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCsN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCsN.Completed += (s, args) =>
            {
                checkST.Content = "No";
                var AnimCdN = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCdN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkST.BeginAnimation(UIElement.OpacityProperty, AnimCdN);
            };
            checkST.BeginAnimation(UIElement.OpacityProperty, AnimCsN);
            Settings.CleanCache = false;
            SaveSettings();
        }

        private void YEsCHECK1(object sender, RoutedEventArgs e)
        {
            var AnimCzN = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCzN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCzN.Completed += (s, args) =>
            {
                checkCK.Content = "Yes";
                var AnimCfN = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCfN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCK.BeginAnimation(UIElement.OpacityProperty, AnimCfN);
            };
            checkCK.BeginAnimation(UIElement.OpacityProperty, AnimCzN);
            Settings.CleanTemp = true;
            SaveSettings();
        }

        private void NoCHECK1(object sender, RoutedEventArgs e)
        {
            var AnimCxN = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCxN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCxN.Completed += (s, args) =>
            {
                checkCK.Content = "No";
                var AnimCvN = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCvN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCK.BeginAnimation(UIElement.OpacityProperty, AnimCvN);
            };
            checkCK.BeginAnimation(UIElement.OpacityProperty, AnimCxN);
            Settings.CleanTemp = false;
            SaveSettings();
        }
        private void YEsCHECK2(object sender, RoutedEventArgs e)
        {
            var AnimCgN = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCgN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCgN.Completed += (s, args) =>
            {
                checkCF.Content = "Yes";
                var AnimCbN = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCbN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCF.BeginAnimation(UIElement.OpacityProperty, AnimCbN);
            };
            checkCF.BeginAnimation(UIElement.OpacityProperty, AnimCgN);
            Settings.CleanRam = true;
            SaveSettings();
        }

        private void NoCHECK2(object sender, RoutedEventArgs e)
        {
            var AnimCqN = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCqN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCqN.Completed += (s, args) =>
            {
                checkCF.Content = "No";
                var AnimCmN = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCmN.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCF.BeginAnimation(UIElement.OpacityProperty, AnimCmN);
            };
            checkCF.BeginAnimation(UIElement.OpacityProperty, AnimCqN);
            Settings.CleanRam = false;


            SaveSettings();
        }
        private void YEsCHECK3(object sender, RoutedEventArgs e)
        {
            var AnimCFz = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCFz.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCFz.Completed += (s, args) =>
            {
                checkCFz.Content = "Yes";
                var AnimCbNz = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCbNz.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz.BeginAnimation(UIElement.OpacityProperty, AnimCbNz);
            };
            checkCFz.BeginAnimation(UIElement.OpacityProperty, AnimCFz);

            ScriptPT.Background = (SolidColorBrush)Resources["ThemeHoverInkBrushScriptOS"];
            TXscript.IsReadOnly = false;
            ScriptPT2.Background = (SolidColorBrush)Resources["ThemeHoverInkBrushScriptOS"];
            TXscript2.IsReadOnly = false;

            Settings.ScriptEnabled = true;
            SaveSettings();
        }

        private void NoCHECK3(object sender, RoutedEventArgs e)
        {
            var AnimCqNx = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCqNx.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCqNx.Completed += (s, args) =>
            {
                checkCFz.Content = "No";
                var AnimCmNv = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCmNv.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz.BeginAnimation(UIElement.OpacityProperty, AnimCmNv);
            };
            checkCFz.BeginAnimation(UIElement.OpacityProperty, AnimCqNx);

            ScriptPT.Background = (SolidColorBrush)Resources["ThemeHoverInkBrushScript"];
            TXscript.IsReadOnly = true;
            ScriptPT2.Background = (SolidColorBrush)Resources["ThemeHoverInkBrushScript"];
            TXscript2.IsReadOnly = true;

            Settings.ScriptEnabled = false;
            SaveSettings();
        }
        private void YEsCHECK4(object sender, RoutedEventArgs e)
        {
            var AnimCFz1 = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCFz1.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCFz1.Completed += (s, args) =>
            {
                checkCFz1.Content = "Yes";
                var AnimCbNz1 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCbNz1.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz1.BeginAnimation(UIElement.OpacityProperty, AnimCbNz1);
            };
            checkCFz1.BeginAnimation(UIElement.OpacityProperty, AnimCFz1);

            Settings.DefenderDisabled = true;
            SaveSettings();
        }

        private void NoCHECK4(object sender, RoutedEventArgs e)
        {
            var AnimCqNx1 = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCqNx1.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCqNx1.Completed += (s, args) =>
            {
                checkCFz1.Content = "No";
                var AnimCmNv1 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCmNv1.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz1.BeginAnimation(UIElement.OpacityProperty, AnimCmNv1);
            };
            checkCFz1.BeginAnimation(UIElement.OpacityProperty, AnimCqNx1);

            Settings.DefenderDisabled = false;
            SaveSettings();
        }
        private void YEsCHECK5(object sender, RoutedEventArgs e)
        {
            var AnimCFz5 = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCFz5.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCFz5.Completed += (s, args) =>
            {
                checkCFz3.Content = "Yes";
                var AnimCbNz5 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCbNz5.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz3.BeginAnimation(UIElement.OpacityProperty, AnimCbNz5);
            };
            checkCFz3.BeginAnimation(UIElement.OpacityProperty, AnimCFz5);

            Settings.WindowsUpdateDisabled = true;
            SaveSettings();
        }

        private void NoCHECK5(object sender, RoutedEventArgs e)
        {
            var AnimCqNx5 = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCqNx5.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCqNx5.Completed += (s, args) =>
            {
                checkCFz3.Content = "No";
                var AnimCmNv5 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCmNv5.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz3.BeginAnimation(UIElement.OpacityProperty, AnimCmNv5);
            };
            checkCFz3.BeginAnimation(UIElement.OpacityProperty, AnimCqNx5);

            Settings.WindowsUpdateDisabled = false;
            SaveSettings();
        }
        private void YEsCHECK6(object sender, RoutedEventArgs e)
        {
            var AnimCFz6 = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCFz6.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCFz6.Completed += (s, args) =>
            {
                checkCFz5.Content = "Yes";
                var AnimCbNz6 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCbNz6.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz5.BeginAnimation(UIElement.OpacityProperty, AnimCbNz6);
            };
            checkCFz5.BeginAnimation(UIElement.OpacityProperty, AnimCFz6);

            Settings.BluetoothDisabled = true;
            SaveSettings();
        }

        private void NoCHECK6(object sender, RoutedEventArgs e)
        {
            var AnimCqNx6 = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCqNx6.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCqNx6.Completed += (s, args) =>
            {
                checkCFz5.Content = "No";
                var AnimCmNv6 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCmNv6.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz5.BeginAnimation(UIElement.OpacityProperty, AnimCmNv6);
            };
            checkCFz5.BeginAnimation(UIElement.OpacityProperty, AnimCqNx6);

            Settings.BluetoothDisabled = false;
            SaveSettings();
        }
        private void YEsCHECK10(object sender, RoutedEventArgs e)
        {
            var AnimCFz7 = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCFz7.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCFz7.Completed += (s, args) =>
            {
                checkCFz7.Content = "Yes";
                var AnimCbNz7 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCbNz7.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz7.BeginAnimation(UIElement.OpacityProperty, AnimCbNz7);
            };
            checkCFz7.BeginAnimation(UIElement.OpacityProperty, AnimCFz7);

            Settings.XboxDisabled = true;
            SaveSettings();
        }

        private void NoCHECK10(object sender, RoutedEventArgs e)
        {
            var AnimCqNx7 = new DoubleAnimation(1, 0, TimeSpan.FromMilliseconds(150));
            AnimCqNx7.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn };
            AnimCqNx7.Completed += (s, args) =>
            {
                checkCFz7.Content = "No";
                var AnimCmNv7 = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(150));
                AnimCmNv7.EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut };
                checkCFz7.BeginAnimation(UIElement.OpacityProperty, AnimCmNv7);
            };
            checkCFz7.BeginAnimation(UIElement.OpacityProperty, AnimCqNx7);

            Settings.XboxDisabled = false;
            SaveSettings();
        }

        private void TXscript_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (Settings != null)
            {
                Settings.Script1 = TXscript.Text;
                SaveSettings();
            }
        }

        private void TXscript2_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (Settings != null)
            {
                Settings.Script2 = TXscript2.Text;
                SaveSettings();
            }
        }






    }
}