using _553505_Toropovich_Lab_9.Interfaces;
using _553505_Toropovich_Lab_9.Enums;

namespace _553505_Toropovich_Lab_9.Classes
{
    public class OLEDTV : TV, IMotionDetection, IBrowser
    {
        public OLEDTV(string model, ISignalSource? signalSource)
            : base(model, ScreenType.OLED, signalSource)
        {
        }

        public override string GetInfo()
        {
            return $"OLED-телевизор \"{Model}\". " +
                   $"Тип экрана: {ScreenType}. " +
                   $"Особенности: идеальный чёрный цвет, широкие углы обзора.";
        }

        public void DetectMotion()
        {
            Console.WriteLine($"[{Model}] Распознавание движений активировано. Жест распознан.");
        }

        public void BrowseInternet()
        {
            Console.WriteLine($"[{Model}] Использован интернет-браузер на OLED-экране.");
        }
    }
}
