using _553505_Toropovich_Lab_9.Interfaces;
using _553505_Toropovich_Lab_9.Enums;

namespace _553505_Toropovich_Lab_9.Classes
{
    public abstract class TV
    {
        public string Model { get; set; }
        public ScreenType ScreenType { get; set; }
        public ISignalSource? SignalSource { get; set; }

        protected TV(string model, ScreenType screenType, ISignalSource? signalSource)
        {
            Model = model;
            ScreenType = screenType;
            SignalSource = signalSource;
        }

        public abstract string GetInfo();

        public string Show()
        {
            if (SignalSource != null)
                return SignalSource.GetSignal();
            else
                return "Нет источника сигнала.";
        }
    }
}
