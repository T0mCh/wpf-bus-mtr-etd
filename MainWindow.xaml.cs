using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Newtonsoft.Json;

using System.Windows.Forms;
using System.Drawing;
using System.Net;
using System.Security.Policy;
using System.Security.Cryptography;

using System.IO;
using System.Globalization;
using CsvHelper;


namespace BusEtdWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static System.Threading.Timer DateTimeT { get; set; }
        public static System.Threading.Timer WeatherT { get; set; }
        public static System.Threading.Timer ImageT { get; set; }
        public static System.Threading.Timer BusEtdT { get; set; }
        public static System.Threading.Timer FlipMtrT { get; set; }

        public static List<StackPanelItem> stackPanelItems { get; set; }
        public static List<MtrTtntControl> mtrTtntControls { get; set; }
        public static List<MtrStation> StationList { get; set; }
        public MainWindow()
        {
            // Hide the application icon from the system tray
            this.ShowInTaskbar = false;

            // Check all monitors connected
            var screens = Screen.AllScreens;

            // Find a screen with resolution 960x640 pixels
            var targetScreen = screens.FirstOrDefault(screen => screen.Bounds.Width == 960 && screen.Bounds.Height == 640);

            if (targetScreen != null)
            {
                // Move the window to the target screen and maximize it
                this.WindowStartupLocation = WindowStartupLocation.Manual;
                this.Left = targetScreen.Bounds.Left;
                this.Top = targetScreen.Bounds.Top;
                //this.WindowState = WindowState.Maximized;
                this.WindowStyle = WindowStyle.None;
            }

            //data level init
            stackPanelItems = new List<StackPanelItem>();
            for (int i = 0; i < 6; i++)
            {
                StackPanelItem S = new StackPanelItem();
                S.Visibility = Visibility.Collapsed;
                stackPanelItems.Add(S);
            }

            mtrTtntControls = new List<MtrTtntControl>();
            for (int i = 0; i < 8; i++)
            {
                MtrTtntControl M = new MtrTtntControl();
                M.Visibility = Visibility.Collapsed;
                mtrTtntControls.Add(M);
            }
            loadMtrStationFromCode();

            //base UI level init
            InitializeComponent();
            //UI level init for StackPanelItems
            foreach (StackPanelItem S in stackPanelItems) { RightPanel.Children.Add(S); }
            foreach (MtrTtntControl M in mtrTtntControls) { MtrTtntPanel.Children.Add(M); }

            DateTimeT = new System.Threading.Timer((Object o) => { FlipDateTimeText(); }, null, 0, 1000);              //every second
            WeatherT = new System.Threading.Timer((Object o) => { FlipDateWeatherText(); }, null, 0, 1000 * 60 * 15);   //every 15 minutes
            //ImageT = new System.Threading.Timer((Object o) => { FlipMainImageText(); }, null, 0, 1000 * 60);       //every minute
            BusEtdT = new System.Threading.Timer((Object o) => { FlipBusEtd(); }, null, 0, 1000 * 15);       //every 15 seconds
            FlipMtrT = new System.Threading.Timer((Object o) => { FlipMtrTtnt(); }, null, 0, 1000 * 15);       //every 15 seconds
        }

        public void FlipDateTimeText()
        {
            // Get the current date and time
            DateTime currentDateTime = DateTime.Now;
            // Format the date and time as a string
            string formattedDate = currentDateTime.ToString("yyyy-MM-dd");
            string formattedTime = currentDateTime.ToString("HH:mm:ss");

            // Update the TextBlock on the UI thread
            Dispatcher.Invoke(() =>
            {
                DateTxt.Text = formattedDate;
                TimeTxt.Text = formattedTime;
            });
        }
        public void FlipDateWeatherText()
        {
            //pull JSOn from data gov hk
            string JsonResult = FetchJsonDataAsync("https://data.weather.gov.hk/weatherAPI/opendata/weather.php?dataType=rhrread&lang=tc").Result;
            if (!string.IsNullOrEmpty(JsonResult))
            {
                WeatherData weatherData = JsonConvert.DeserializeObject<WeatherData>(JsonResult);
                string KtTemp = weatherData.temperature.data.Where(x => x.place == "觀塘").FirstOrDefault()?.value.ToString() ?? string.Empty;
                KtTemp = string.IsNullOrWhiteSpace(KtTemp) ? string.Empty : KtTemp + "°C";
                List<int> icons = weatherData.icon;
                List<string> IconUrls = icons.Select(x => $"https://www.hko.gov.hk/images/HKOWxIconOutline/pic{x.ToString()}.png").ToList();

                // Update the TextBlock on the UI thread
                Dispatcher.Invoke(() =>
                {
                    AdjustWeatherImage(IconUrls);
                    AdjustTemp(KtTemp);
                });
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    AdjustWeatherImage(new List<string>() { });
                });
            }
            GC.Collect();
        }
        public void FlipMainImageText()
        {
            if (false)
            {
                //pull JSOn from data gov hk
                string ImageUrl = RedirectPath("https://picsum.photos/800/600");

                // Update the TextBlock on the UI thread
                Dispatcher.Invoke(() =>
                {
                    //MainImage.Source = new BitmapImage(new Uri(ImageUrl));
                    //MainImage.Height = 534;
                    //MainImage.Width = 654;
                    //MainImage.Margin = new Thickness(5); // Add some spacing
                    //MainImage.Stretch = Stretch.UniformToFill; // Maintain aspect ratio
                });
            }
        }
        public void FlipBusEtd()
        {
            string BusCode = "0B8C52E4C34E3B64";
            List<string> TgtRoutes = new List<string>() { "14", "15", "15A", "16M", "38", "215X", "74S" };

            //fetch data from data.giv.hk
            string JsonResult = FetchJsonDataAsync($"https://data.etabus.gov.hk/v1/transport/kmb/stop-eta/{BusCode}").Result;
            BusEtaDataRoot BusEtd = JsonConvert.DeserializeObject<BusEtaDataRoot>(JsonResult);
            if (BusEtd != null)
            {
                DateTime NowDt = DateTime.Now;
                // Update the TextBlock on the UI thread
                Dispatcher.Invoke(() =>
                {
                    List<BusEtaData> PanelItems = new List<BusEtaData>();
                    foreach (BusEtaData data in BusEtd.data.Where(x => x.eta != null && x.eta >= NowDt))
                    {
                        if (PanelItems.Any(x => x.route.ToString() == data.route.ToString())) continue;    //skip if already exists
                        if (!TgtRoutes.Contains(data.route.ToString())) continue;                   //skip if not in Target Routes
                        PanelItems.Add(data);
                    }
                    AdjustBusStackPanelItems(PanelItems);
                });
            }
            else
            {
                Dispatcher.Invoke(() =>
                {
                    AdjustBusStackPanelItems(new List<BusEtaData>() { }); //empty busEtaDatas)
                });
            }
            GC.Collect();

        }
        public void FlipMtrTtnt()
        {
            string Station = "KWT";
            string Line = "KTL";
            string url = $"https://rt.data.gov.hk/v1/transport/mtr/getSchedule.php?line={Line}&sta={Station}";
            string JsonResult = FetchJsonDataAsync(url).Result;
            MtrTtntDataRoot R = JsonConvert.DeserializeObject<MtrTtntDataRoot>(JsonResult);
            Dispatcher.Invoke(() =>
            {
                mtrTtntControls.ForEach(x => x.Visibility = Visibility.Collapsed);

                if (R != null && R.data != null && R.data.trainUpDownData != null)
                {
                    int Cnt = 0;
                    for (int i = 0; i < R.data.trainUpDownData.UP.Count || i < 4; i++)
                    {
                        if (i >= R.data.trainUpDownData.UP.Count) continue;
                        mtrTtntControls[Cnt].Visibility = Visibility.Visible;
                        mtrTtntControls[Cnt].PlatformNumtext.Text = R.data.trainUpDownData.UP[i].plat.ToString();
                        mtrTtntControls[Cnt].DestTxt.Text = GetStationNameFromCode(R.data.trainUpDownData.UP[i].dest.ToString());
                        mtrTtntControls[Cnt].EtdMinTxt.Text = R.data.trainUpDownData.UP[i].ttnt.ToString();
                        Cnt++;
                    }
                    for (int i = 0; i < R.data.trainUpDownData.DOWN.Count || i < 4; i++)
                    {
                        if (i >= R.data.trainUpDownData.DOWN.Count) continue;
                        mtrTtntControls[Cnt].Visibility = Visibility.Visible;
                        mtrTtntControls[Cnt].PlatformNumtext.Text = R.data.trainUpDownData.DOWN[i].plat.ToString();
                        mtrTtntControls[Cnt].DestTxt.Text = GetStationNameFromCode(R.data.trainUpDownData.DOWN[i].dest.ToString());
                        mtrTtntControls[Cnt].EtdMinTxt.Text = R.data.trainUpDownData.DOWN[i].ttnt.ToString();
                        Cnt++;
                    }

                    for(int i = 0; i < 8; i++)
                    {
                        if (i % 2 == 1 && mtrTtntControls[i].Visibility == Visibility.Visible) { mtrTtntControls[i].Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(200, 235, 250, 255)); }
                    }
                }
                else
                {

                }
            });
        }

        #region Util Codes
        public async Task<string> FetchJsonDataAsync(string url)
        {
            //string url = "https://data.weather.gov.hk/weatherAPI/opendata/weather.php?dataType=rhrread&lang=tc";

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string jsonResult = await client.GetStringAsync(url);
                    return jsonResult;
                }
            }
            catch (Exception ex)
            {
                return string.Empty;

            }
        }
        public static string RedirectPath(string url)
        {
            //StringBuilder sb = new StringBuilder();
            string location = string.Copy(url);
            string Finallocation = string.Copy(url);
            while (!string.IsNullOrWhiteSpace(location))
            {
                Finallocation = location;
                //sb.AppendLine(location); // you can also use 'Append'
                HttpWebRequest request = HttpWebRequest.CreateHttp(location);
                request.AllowAutoRedirect = false;
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    location = response.GetResponseHeader("Location");
                }
            }
            return Finallocation;
        }

        public static void loadMtrStationFromCode()
        {
            string csvFilePath = "mtr_lines_and_stations.csv";
            try
            {
                using (var reader = new StreamReader(csvFilePath))
                using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
                {
                    StationList = csv.GetRecords<MtrStation>().ToList(); // List<MtrStation>
                }
            }
            catch (Exception ex)
            {
                // Handle exceptions (e.g., file not found, parsing errors)
            }
        }
        public static string GetStationNameFromCode(string Code)
        {
            return StationList.Where(x => x.StationCode == Code).FirstOrDefault()?.ChineseName ?? string.Empty;
        }

        #endregion
        #region Button Trigger
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            System.Windows.Application.Current.Shutdown();
        }
        #endregion

        #region UI Adjustments
        public void AdjustWeatherImage(List<string> Urls)
        {
            //limit to 3 icons
            if (Urls.Count > 3)
                Urls = Urls.Take(3).ToList();

            WeatherIcon1.Visibility = Visibility.Collapsed;
            WeatherIcon2.Visibility = Visibility.Collapsed;
            WeatherIcon3.Visibility = Visibility.Collapsed;

            WeatherB1.Visibility = Visibility.Collapsed;
            WeatherB2.Visibility = Visibility.Collapsed;
            WeatherB3.Visibility = Visibility.Collapsed;


            if (Urls.Count > 0)
            {
                WeatherIcon1.Visibility = Visibility.Visible;
                WeatherB1.Visibility = Visibility.Visible;
                WeatherIcon1.Source = new BitmapImage(new Uri(Urls[0]));
            }
            if (Urls.Count > 1)
            {
                WeatherIcon2.Visibility = Visibility.Visible;
                WeatherB2.Visibility = Visibility.Visible;
                WeatherIcon2.Source = new BitmapImage(new Uri(Urls[1]));
            }
            if (Urls.Count > 2)
            {
                WeatherIcon3.Visibility = Visibility.Visible;
                WeatherB3.Visibility = Visibility.Visible;
                WeatherIcon3.Source = new BitmapImage(new Uri(Urls[2]));
            }
        }
        public void AdjustTemp(string TempVal)
        {
            TempTxt.Text = TempVal;
        }
        public void AdjustBusStackPanelItems(List<BusEtaData> busEtaDatas)
        {
            stackPanelItems.ForEach(x => x.Visibility = Visibility.Collapsed);
            //limit to 6 items
            if (busEtaDatas.Count > 6) { busEtaDatas = busEtaDatas.Take(6).ToList(); }

            DateTime NowDt = DateTime.Now;
            for (int i = 0; i < 6; i++)
            {
                if (i < busEtaDatas.Count)
                {
                    stackPanelItems[i].Visibility = Visibility.Visible;
                    stackPanelItems[i].Line.Text = busEtaDatas[i].route.ToString();
                    stackPanelItems[i].Dest.Text = "往: " + busEtaDatas[i].dest_tc.ToString();
                    int EtaDiff = Convert.ToInt32((busEtaDatas[i].eta - NowDt).Value.TotalMinutes);
                    stackPanelItems[i].ETD.Text = EtaDiff > 0 ? EtaDiff.ToString() : " - ";
                }
            }
        }
        #endregion
    }
}
