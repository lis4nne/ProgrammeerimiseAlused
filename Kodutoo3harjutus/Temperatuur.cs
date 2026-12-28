public class Temperatuur
{
    private double _celsius;

    public double Celsius
    {
        get
        {
            return _celsius;
        }
        set
        {
            if (value >= -273.15)
            {
                _celsius = value;
            }
            else
            {
                Console.WriteLine("Temperatuur on liiga madal!");
            }
        }
    }

    public double Fahrenheit
    {
        get
        {
            return _celsius * 9.0 / 5.0 + 32;
        }
    }
}