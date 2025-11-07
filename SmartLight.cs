using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Lab9_Plesko
{
    public class SmartLight
    {
        public bool IsOn { get; private set; }
        public int Brightness { get; private set; } = 100;

        public event Action<string>? OnStateChanged;

        public void Toggle()
        {
            IsOn = !IsOn;
            Brightness = IsOn ? 100 : 0;

            string state = IsOn ? "включён" : "выключен";
            OnStateChanged?.Invoke($"Свет {state}");
        }

        public void SetBrightness(int brightness)
        {
            Brightness = Math.Clamp(brightness, 0, 100);
            Console.WriteLine($"Яркость установлена на {Brightness}%");
        }

        public string ToJson()
        {
            return JsonConvert.SerializeObject(this, Formatting.Indented);
        }

        public static SmartLight? FromJson(string json)
        {
            return JsonConvert.DeserializeObject<SmartLight>(json);
        }
    }

}
