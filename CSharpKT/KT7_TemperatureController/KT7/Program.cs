using System;
using System.Collections.Generic;

public class TemperatureController
{
    public event Action<int, int> TemperatureChanged;

    private int _temperature = 15;

    public int Temperature
    {
        get { return _temperature; }
    }

    public void SetTemperature(int value)
    {
        if (value != _temperature)
        {
            int old = _temperature;
            _temperature = value;
            TemperatureChanged?.Invoke(old, value);
        }
    }
}

public class AirConditioner
{
    private string _lastMode = "";

    public AirConditioner(TemperatureController controller)
    {
        controller.TemperatureChanged += OnTemperatureChanged;
    }

    private string GetMode(int temperature)
    {
        if (temperature > 25)
        {
            return "cooling";
        }
        if (temperature < 15)
        {
            return "heating";
        }
        return "comfort";
    }

    public void OnTemperatureChanged(int oldTemperature, int newTemperature)
    {
        string mode = GetMode(newTemperature);
        if (mode != _lastMode)
        {
            _lastMode = mode;
            if (mode == "cooling")
            {
                Console.WriteLine("Кондиционер включен");
            }
            else if (mode == "heating")
            {
                Console.WriteLine("Обогреватель включен");
            }
            else
            {
                Console.WriteLine("Комфортная температура, ничего не делаю");
            }
        }
    }
}

public class Window
{
    private string _lastState = "";

    public Window(TemperatureController controller)
    {
        controller.TemperatureChanged += OnTemperatureChanged;
    }

    private string GetState(int temperature)
    {
        return temperature > 35 ? "open" : "closed";
    }

    public void OnTemperatureChanged(int oldTemperature, int newTemperature)
    {
        string state = GetState(newTemperature);
        if (state != _lastState)
        {
            _lastState = state;
            Console.WriteLine(state == "open" ? "Окно открыто" : "Окно закрыто");
        }
    }
}

public class Logger
{
    public List<string> logs;

    public Logger(TemperatureController controller)
    {
        logs = new List<string>();
        controller.TemperatureChanged += OnTemperatureChanged;
    }

    public void OnTemperatureChanged(int oldTemperature, int newTemperature)
    {
        logs.Add($"Температура изменилась с {oldTemperature} на {newTemperature}");
    }
}

class Program
{
    static void Main()
    {
        TemperatureController controller = new TemperatureController();

        AirConditioner conditioner = new AirConditioner(controller);
        Window window = new Window(controller);
        Logger logger = new Logger(controller);

        controller.SetTemperature(20);
        controller.SetTemperature(24);
        controller.SetTemperature(30);
        controller.SetTemperature(10);
        controller.SetTemperature(18);
        controller.SetTemperature(40);
        controller.SetTemperature(40);

        foreach (string log in logger.logs)
        {
            Console.WriteLine(log);
        }
    }
}
