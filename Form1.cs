using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
namespace Baitaptuan5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double opacityValue = 0;
        private void cbLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
                if (cbLocation.Text == "Khác")
                {
                    txtLat.Enabled = true;
                    txtLon.Enabled = true;
                }
                else
                {
                    txtLat.Enabled = false;
                    txtLon.Enabled = false;
                }
            
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbLocation.Items.AddRange(new string[]
           {
        "TP.HCM",
        "Hà Nội",
        "Đà Nẵng",
        "Khác"
             });
            cbLocation.SelectedIndex = 0;
        }

        private async void btnRefresh_Click(object sender, EventArgs e)
        {
            string lat = "";
            string lon = "";

            if (cbLocation.Text == "TP.HCM")
            {
                lat = "10.8231"; lon = "106.6297";
            }
            else if (cbLocation.Text == "Hà Nội")
            {
                lat = "21.0278"; lon = "105.8342";
            }
            else if (cbLocation.Text == "Đà Nẵng")
            {
                lat = "16.0471"; lon = "108.2068";
            }
            else
            {
                lat = txtLat.Text;
                lon = txtLon.Text;
            }

            string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";

            HttpClient client = new HttpClient();
            HttpResponseMessage res = null;

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    res = await client.GetAsync(url);
                    if (res.IsSuccessStatusCode) break;
                }
                catch
                {
                    await Task.Delay(2000);
                }
            }

            if (res == null)
            {
                MessageBox.Show("Không lấy được dữ liệu!");
                return;
            }

            string result = await res.Content.ReadAsStringAsync();
            dynamic data = JsonConvert.DeserializeObject(result);

            if (data == null)
            {
                MessageBox.Show("API trả về dữ liệu rỗng!");
                return;
            }

            double temp = data.current_weather.temperature;
            double wind = data.current_weather.windspeed;
            string time = data.current_weather.time;
            string weatherCode = data.current_weather.weathercode;

            lblTemp.Text = $"Nhiệt độ: {temp}°C";
            lblWind.Text = $"Gió: {wind} km/h";
            lblTime.Text = $"Cập nhật lúc: {time}";

            if (temp > 35)
            {
                lblTemp.ForeColor = Color.Red;
                picWeather.Image = Properties.Resources.sun;    
            }
            else if (weatherCode == "3") 
            {
                picWeather.Image = Properties.Resources.rain;
            }
            else if (wind > 8)
            {
                picWeather.Image = Properties.Resources.wind;
            }
            else
            {
                lblTemp.ForeColor = Color.Black;
                picWeather.Image = Properties.Resources.cloud;
            }

            
            opacityValue = 0;
            this.Opacity = 0;
            timerFade.Enabled = true;
        }

        private void timerFade_Tick(object sender, EventArgs e)
        {
            opacityValue += 0.05;
            this.Opacity = opacityValue;

            if (this.Opacity >= 1)
                timerFade.Enabled = false;
        }
    }
}
