using Newtonsoft.Json;
using MyClass;
using HtmlAgilityPack;
using MathLibrary;

namespace Lab9_Plesko
{
    internal class Program
    {
        public delegate void MessageHandler(string text);
        static void ShowMessage(string message)
        {
            Console.WriteLine($"Сообщение: {message}");
        }
        public delegate void NumberHandler(int number);

        static void Double(int num)
        {
            Console.WriteLine($"Удвоено: {num * 2}");
        }
        static void Square(int num)
        {
            Console.WriteLine($"Квадрат: {num * num}");
        }
        static void ShowGameOver()
        {
            Console.WriteLine("GAME OVER");
        }
        public delegate void Logger(string message);
        static void LogToConsole(string message)
        {
            Console.WriteLine($"[CONSOLE] {DateTime.Now}: {message}");
        }

        static void LogToFile(string message)
        {
            Console.WriteLine($"[FILE] {DateTime.Now}: {message}");
        }
        public class Thermometer
        {
            public event Action<string>? TemperatureTooHigh;

            public void Measure(int temperature)
            {
                Console.WriteLine($"Измеренная температура: {temperature}°C");

                if (temperature > 100)
                {
                    TemperatureTooHigh?.Invoke($"Внимание! Температура {temperature}°C превышает допустимую!");
                }
            }
        }
        static void OnTemperatureAlert(string message)
        {
            Console.WriteLine($"🚨 {message}");
        }
        static void PrintLength(string? input)
        {
            if (input is null)
            {
                Console.WriteLine("Строка отсутствует (null)");
            }
            else if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Строка пустая или состоит из пробелов");
            }
            else
            {
                Console.WriteLine($"Длина строки: {input.Length}");
            }
        }
        static void OnLightStateChanged(string message)
        {
            Console.WriteLine($"💡 {message}");
        }
        static async Task Main(string[] args)
        {

            Person2 anton = new Person2("Anton");
            anton.Print();
            Fruit apple = new() { Name = "Яблоко", Quantity = 5 };
            string json = JsonConvert.SerializeObject(apple);
            Console.WriteLine("В JSON: " + json);
            var deserialized = JsonConvert.DeserializeObject<Fruit>(json);
            Console.WriteLine($"Объект: {deserialized?.Name} – {deserialized?.Quantity} шт.");

            Console.Write("Введите URL сайта: ");
            string? url = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(url))
            {
                try
                {
                    HttpClient client = new HttpClient();
                    string html = await client.GetStringAsync(url);

                    HtmlDocument doc = new HtmlDocument();
                    doc.LoadHtml(html);

                    var titleNode = doc.DocumentNode.SelectSingleNode("//title");

                    if (titleNode != null)
                    {
                        Console.WriteLine($"Заголовок страницы: {titleNode.InnerText}");
                    }
                    else
                    {
                        Console.WriteLine("Заголовок страницы не найден");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Ошибка: " + ex.Message);
                }
            }
            else
            {
                Console.WriteLine("URL не может быть пустым.");
            }

            string nonNullableName = "Ария";
            string? nullableName = null;

            Console.WriteLine(nullableName?.Length);

            string? name = null;
            string result = name ?? "Default";
            Console.WriteLine(result);
            int? val = null;
            Console.WriteLine(val);

            val = 22;
            Console.WriteLine(val);

            int? number = null;
            if (number.HasValue)
            {
                Console.WriteLine($"Значение: {number.Value}");
            }
            else
            {
                Console.WriteLine("Значение отсутствует");
            }

            Console.WriteLine(number.GetValueOrDefault());
            Console.WriteLine(number.GetValueOrDefault(10));

            MessageHandler handler = ShowMessage;
            handler("Привет, мир!");

            NumberHandler numberHandler = Double;
            numberHandler += Square;
            numberHandler(5);

            Player player = new Player();

            player.OnDeath += () => Console.WriteLine("Враги празднуют победу!");
            player.OnDeath += ShowGameOver;

            player.TakeDamage(100);

            var tempSensor = new TemperatureSensor();
            var motionSensor = new MotionSensor();
            var smartLight = new SmartLight();

            tempSensor.OnOverheat += Notifier.SendTemperatureAlert;
            motionSensor.OnMotionDetected += Notifier.LogMotionEvent;
            motionSensor.OnMotionDetected += smartLight.TurnOn;

            Console.WriteLine("=== Симуляция умного дома ===");

            tempSensor.CheckTemperature(15); 
            tempSensor.CheckTemperature(35); 

            motionSensor.DetectMotion(false);
            motionSensor.DetectMotion(true);


            //Домашнее задание
            //1
            MathTools math = new MathTools();
            Console.WriteLine($"Сложение: 5 + 3 = {math.Add(5, 3)}");
            Console.WriteLine($"Умножение: 5 * 3 = {math.Multiply(5, 3)}");
            Console.WriteLine($"Степень: 2^8 = {MathTools.Power(2, 8)}");
            //2 Program.cs lab9zad2
            //3 
            Logger logger = LogToConsole;
            logger("Тестовое сообщение через делегат");
            logger += LogToFile;
            logger("Сообщение для всех подписчиков");
            //4
            Thermometer thermometer = new Thermometer();
            thermometer.TemperatureTooHigh += OnTemperatureAlert;
            thermometer.Measure(95);
            thermometer.Measure(105);
            //5
            PrintLength(null);
            PrintLength("");
            PrintLength("   ");
            PrintLength("Hello World");
            //6
            SmartLight light = new SmartLight();
            light.OnStateChanged += OnLightStateChanged;

            light.Toggle();
            light.SetBrightness(75);
            light.Toggle();

            string json1= light.ToJson();
            Console.WriteLine("Состояние лампы в JSON:");
            Console.WriteLine(json1);



        }
    }
    public class Fruit
    {
        public string? Name { get; set; }
        public int Quantity { get; set; }
    }
    }
