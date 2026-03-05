using System;


namespace EDeventIntro
{
    // --- 1. THE CONTRACT (Delegate) ---
    // This defines what the "Message" must look like.
    // Any method wanting to listen must take a double (temperature).
    public delegate void TemperatureThresholdHandler(double currentTemp);

    // --- 2. THE PUBLISHER ---
    // This class is the "Radio Station" broadcasting the alert.
    public class Thermostat
    {
        // Declare the event using our delegate contract
        public event TemperatureThresholdHandler TemperatureCritical;

        public void CheckTemperature(double temp)
        {
            Console.WriteLine($"Current Temp: {temp}\u00B0C");

            if (temp > 100)
            {
                // Trigger the event safely using the Null-Conditional Operator (?.)
                // This ensures we don't crash if NO ONE is listening.
                TemperatureCritical?.Invoke(temp);
            }
        }
    }

    // --- 3. THE SUBSCRIBERS ---
    // These classes are the "Listeners" waiting for the broadcast.
    public class AlarmSystem
    {
        public void OnTemperatureCritical(double temp)
        {
            Console.WriteLine($"[ALARM] Ringing! Temperature is dangerously high: {temp}\u00B0C");
        }
    }

    public class EmergencyServices
    {
        public void CallFireDepartment(double temp)
        {
            Console.WriteLine($"[911] Calling Fire Department... Reported temp: {temp}\u00B0C");
        }
    }

    // --- 4. THE PROGRAM (Wiring it all together) ---
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // Create the objects
            Thermostat myThermostat = new Thermostat();
            AlarmSystem myAlarm = new AlarmSystem();
            EmergencyServices my911 = new EmergencyServices();

            // SUBSCRIBE: Hook up the listeners to the event
            // This is "tuning the radio"
            myThermostat.TemperatureCritical += myAlarm.OnTemperatureCritical;
            myThermostat.TemperatureCritical += my911.CallFireDepartment;

            // TEST 1: Safe temperature (No event should fire)
            Console.WriteLine("--- Normal Operation ---");
            myThermostat.CheckTemperature(25.5);

            // TEST 2: Critical temperature (Both listeners should react)
            Console.WriteLine("\n--- Danger Detected ---");
            myThermostat.CheckTemperature(105.2);

            // UNSUBSCRIBE: Show how to detach
            myThermostat.TemperatureCritical -= my911.CallFireDepartment;
            //myThermostat.TemperatureCritical -= myAlarm.OnTemperatureCritical;

            Console.WriteLine("\n--- After Unsubscribing 911 ---");
            myThermostat.CheckTemperature(110.0);

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
