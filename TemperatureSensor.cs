using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab9_Plesko
{
    public delegate void TemperatureEventHandler(string message);
    public delegate void MotionEventHandler(string message);

    public class TemperatureSensor
    {
        public event TemperatureEventHandler? OnOverheat;

        public void CheckTemperature(int currentTemp)
        {
            if (currentTemp > 30)
            {
                OnOverheat?.Invoke($"!! Температура критическая: {currentTemp}°C!");
            }
        }
    }

    public class MotionSensor
    {
        public event MotionEventHandler? OnMotionDetected;

        public void DetectMotion(bool motionDetected)
        {
            if (motionDetected)
            {
                OnMotionDetected?.Invoke($"Обнаружено движение в коридоре! (время: {DateTime.Now})");
            }
        }
    }

    public class Notifier
    {
        public static void SendTemperatureAlert(string message)
        {
            Console.WriteLine($"[Уведомление] || {message}");
        }

        public static void LogMotionEvent(string message)
        {
            Console.WriteLine($"[Лог] || {message}");
        }
    }
}
