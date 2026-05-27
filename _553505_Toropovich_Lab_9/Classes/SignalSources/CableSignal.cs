using _553505_Toropovich_Lab_9.Interfaces;

namespace _553505_Toropovich_Lab_9.Classes.SignalSources
{
    public class CableSignal : ISignalSource
    {
        public string GetSignal()
        {
            return "Показ через кабельное телевидение.";
        }
    }
}
