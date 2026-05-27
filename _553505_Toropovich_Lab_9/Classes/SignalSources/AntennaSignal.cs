using _553505_Toropovich_Lab_9.Interfaces;

namespace _553505_Toropovich_Lab_9.Classes.SignalSources
{
    public class AntennaSignal : ISignalSource
    {
        public string GetSignal()
        {
            return "Показ через эфирную антенну.";
        }
    }
}
