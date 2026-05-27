using _553505_Toropovich_Lab_9.Interfaces;
using _553505_Toropovich_Lab_9.Enums;

namespace _553505_Toropovich_Lab_9.Classes
{
    public class PlasmaTV : TV, IBrowser, IVoiceAssistant
    {
        public PlasmaTV(string model, ISignalSource? signalSource)
            : base(model, ScreenType.Plasma, signalSource)
        {
        }

        public override string GetInfo()
        {
            return $"Плазменный телевизор \"{Model}\". " +
                   $"Тип экрана: {ScreenType}. " +
                   $"Особенности: высокая контрастность, естественная цветопередача.";
        }

        public void BrowseInternet()
        {
            Console.WriteLine($"[{Model}] Запущен интернет-браузер на плазменном экране.");
        }

        public void ActivateVoiceControl()
        {
            Console.WriteLine($"[{Model}] Голосовой помощник активирован.");
        }
    }
}
