using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Shapes;
using System.Xml.Linq;

namespace BusEtdWpf
{
    #region Weather Data
    public class Datum
    {
        public string unit { get; set; }
        public string place { get; set; }
        public int max { get; set; }
        public string main { get; set; }
        public decimal value { get; set; }
        public string desc { get; set; }
    }
    public class Humidity
    {
        public DateTime recordTime { get; set; }
        public List<Datum> data { get; set; }
    }
    public class Rainfall
    {
        public List<Datum> data { get; set; }
        public DateTime startTime { get; set; }
        public DateTime endTime { get; set; }
    }
    public class WeatherData
    {
        public Rainfall rainfall { get; set; }
        public string[] warningMessage { get; set; }
        public List<int> icon { get; set; }
        public DateTime iconUpdateTime { get; set; }
        public Uvindex uvindex { get; set; }
        public DateTime updateTime { get; set; }
        public Temperature temperature { get; set; }
        public string[] tcmessage { get; set; }
        public string mintempFrom00To09 { get; set; }
        public string rainfallFrom00To12 { get; set; }
        public string rainfallLastMonth { get; set; }
        public string rainfallJanuaryToLastMonth { get; set; }
        public Humidity humidity { get; set; }
    }
    public class Temperature
    {
        public List<Datum> data { get; set; }
        public DateTime recordTime { get; set; }
    }
    public class Uvindex
    {
        public List<Datum> data { get; set; }
        public string recordDesc { get; set; }
    }

    #endregion
    #region Bus ETA Data
    public class BusEtaData
    {
        public string co { get; set; }
        public string route { get; set; }
        public string dir { get; set; }
        public int service_type { get; set; }
        public int seq { get; set; }
        public string dest_tc { get; set; }
        public string dest_sc { get; set; }
        public string dest_en { get; set; }
        public int eta_seq { get; set; }
        public DateTime? eta { get; set; }
        public string rmk_tc { get; set; }
        public string rmk_sc { get; set; }
        public string rmk_en { get; set; }
        public DateTime data_timestamp { get; set; }
    }
    public class BusEtaDataRoot
    {
        public string type { get; set; }
        public string version { get; set; }
        public DateTime generated_timestamp { get; set; }
        public List<BusEtaData> data { get; set; }
    }
    #endregion
    #region MTR TTNT Data
    public class MtrTtntData
    {
        [JsonProperty("KTL-KWT")]
        public TrainUpDownData trainUpDownData { get; set; }
    }

    public class DOWN
    {
        public string seq { get; set; }
        public string dest { get; set; }
        public string plat { get; set; }
        public string time { get; set; }
        public string ttnt { get; set; }
        public string valid { get; set; }
        public string source { get; set; }
    }

    public class TrainUpDownData
    {
        public string curr_time { get; set; }
        public string sys_time { get; set; }
        public List<UP> UP { get; set; }
        public List<DOWN> DOWN { get; set; }
    }

    public class MtrTtntDataRoot
    {
        public string sys_time { get; set; }
        public string curr_time { get; set; }
        public MtrTtntData data { get; set; }
        public string isdelay { get; set; }
        public int status { get; set; }
        public string message { get; set; }
    }

    public class UP
    {
        public string seq { get; set; }
        public string dest { get; set; }
        public string plat { get; set; }
        public string time { get; set; }
        public string ttnt { get; set; }
        public string valid { get; set; }
        public string source { get; set; }
    }
    #endregion

    #region MTR Station Data Class
    public class MtrStation
    {
        public string LineCode { get; set; }
        public string Direction { get; set; }
        public string StationCode { get; set; }
        public string StationID { get; set; }
        public string ChineseName { get; set; }
        public string EnglishName { get; set; }
        public string Sequence { get; set; }

    }
    #endregion
}
