using _553505_Toropovich_Lab_9.Classes;
using _553505_Toropovich_Lab_9.Classes.SignalSources;
using _553505_Toropovich_Lab_9.Interfaces;
using System;

namespace _553505_Toropovich_Lab_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
              Console.WriteLine("\n╔═════════════════════════════════╗");
                Console.WriteLine("║           ГЛАВНОЕ МЕНЮ          ║");
                Console.WriteLine("╠═════════════════════════════════╣");
                Console.WriteLine("║  1. Автоматический тест         ║");
                Console.WriteLine("║  2. Ручной режим                ║");
                Console.WriteLine("║  0. Выход                       ║");
                Console.WriteLine("╚═════════════════════════════════╝");
                Console.Write("\nВыберите пункт: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        RunAutoTest();
                        break;
                    case "2":
                        RunManualMode();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void RunAutoTest()
        {
            Console.Clear();
            Console.WriteLine("╔═════════════════════════════════════════════════════════════╗");
            Console.WriteLine("                       АВТОТЕСТ");
            Console.WriteLine("═══════════════════════════════════════════════════════════════");

            Console.WriteLine("\n1. СОЗДАНИЕ ТЕЛЕВИЗОРОВ ЧЕРЕЗ СТРОИТЕЛЕЙ");

            List<TV> tvs = new List<TV>();

            // Телевизор 1: PlasmaTV + HDMI
            var builder1 = new PlasmaTvBuilder();
            builder1.SetModel("PlasmaPro X100");
            builder1.SetSignalSource(new HDMISignal());
            TV tv1 = builder1.Build();
            tvs.Add(tv1);
            Console.WriteLine("   Создан: PlasmaTV \"PlasmaPro X100\" + HDMI");

            // Телевизор 2: PlasmaTV + Антенна
            var builder2 = new PlasmaTvBuilder();
            builder2.SetModel("PlasmaLite A50");
            builder2.SetSignalSource(new AntennaSignal());
            TV tv2 = builder2.Build();
            tvs.Add(tv2);
            Console.WriteLine("   Создан: PlasmaTV \"PlasmaLite A50\" + Антенна");

            // Телевизор 3: OLEDTV + Кабель
            var builder3 = new OLEDTvBuilder();
            builder3.SetModel("OLEDVision 4K");
            builder3.SetSignalSource(new CableSignal());
            TV tv3 = builder3.Build();
            tvs.Add(tv3);
            Console.WriteLine("   Создан: OLEDTV \"OLEDVision 4K\" + Кабель");

            // Телевизор 4: OLEDTV БЕЗ источника
            var builder4 = new OLEDTvBuilder();
            builder4.SetModel("OLEDBasic");
            TV tv4 = builder4.Build();
            tvs.Add(tv4);
            Console.WriteLine("   Создан: OLEDTV \"OLEDBasic\" (без источника)");

            Console.WriteLine("\n2. ВЫЗОВ ВСЕХ МЕТОДОВ ДЛЯ КАЖДОГО ОБЪЕКТА");
            Console.WriteLine("   Проверка через оператор is с интерфейсными ссылками.\n");

            int index = 1;
            foreach (var tv in tvs)
            {
                Console.WriteLine($"────── ТЕЛЕВИЗОР {index} ──────");
                Console.WriteLine($"GetInfo(): {tv.GetInfo()}");
                Console.WriteLine($"Show(): {tv.Show()}");

                if (tv is IBrowser browser)
                    browser.BrowseInternet();
                else
                    Console.WriteLine("   Браузер не поддерживается.");

                if (tv is IMotionDetection motion)
                    motion.DetectMotion();
                else
                    Console.WriteLine("   Распознавание движений не поддерживается.");

                if (tv is IVoiceAssistant voice)
                    voice.ActivateVoiceControl();
                else
                    Console.WriteLine("   Голосовой помощник не поддерживается.");

                Console.WriteLine();
                index++;
            }

            Console.WriteLine("═══════════════════════════════════════════════════════════════");
            Console.WriteLine("                   Тест продемонстрирован");
            Console.WriteLine("╚═════════════════════════════════════════════════════════════╝");
        }

        static void RunManualMode()
        {
            TV? currentTV = null;
            string? tvTypeName = null;

            while (true)
            {
                Console.Clear();
              Console.WriteLine("\n╔══════════════════════════════════════════╗");
                Console.WriteLine("║              РУЧНОЙ РЕЖИМ                ║");
                Console.WriteLine("╠══════════════════════════════════════════╣");
                Console.WriteLine("║ 1. Создать телевизор                     ║");
                Console.WriteLine("║ 2. Показать информацию (GetInfo)         ║");
                Console.WriteLine("║ 3. Показать сигнал (Show)                ║");
                Console.WriteLine("║ 4. Запустить браузер                     ║");
                Console.WriteLine("║ 5. Распознать движение                   ║");
                Console.WriteLine("║ 6. Активировать голосового помощника     ║");
                Console.WriteLine("║ 7. Показать все доступные методы         ║");
                Console.WriteLine("║ 0. Вернуться в главное меню              ║");
                Console.WriteLine("╚══════════════════════════════════════════╝");

                if (currentTV != null)
                    Console.WriteLine("\nТекущий телевизор: " + currentTV.Model + " (" + tvTypeName + ")");
                else
                    Console.WriteLine("\nТекущий телевизор: не создан");

                Console.Write("\nВыберите пункт: ");
                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateTV(out currentTV, out tvTypeName);
                        break;

                    case "2":
                        if (currentTV == null)
                        {
                            Console.WriteLine("Сначала создайте телевизор.");
                            break;
                        }
                        Console.WriteLine($"\nGetInfo(): {currentTV.GetInfo()}");
                        break;

                    case "3":
                        if (currentTV == null)
                        {
                            Console.WriteLine("Сначала создайте телевизор.");
                            break;
                        }
                        Console.WriteLine($"\nShow(): {currentTV.Show()}");
                        break;

                    case "4":
                        if (currentTV == null)
                        {
                            Console.WriteLine("Сначала создайте телевизор.");
                            break;
                        }
                        if (currentTV is IBrowser browser)
                            browser.BrowseInternet();
                        else
                            Console.WriteLine("\nБраузер не поддерживается.");
                        break;

                    case "5":
                        if (currentTV == null)
                        {
                            Console.WriteLine("Сначала создайте телевизор.");
                            break;
                        }
                        if (currentTV is IMotionDetection motion)
                            motion.DetectMotion();
                        else
                            Console.WriteLine("\nРаспознавание движений не поддерживается.");
                        break;

                    case "6":
                        if (currentTV == null)
                        {
                            Console.WriteLine("Сначала создайте телевизор.");
                            break;
                        }
                        if (currentTV is IVoiceAssistant voice)
                            voice.ActivateVoiceControl();
                        else
                            Console.WriteLine("\nГолосовой помощник не поддерживается.");
                        break;

                    case "7":
                        if (currentTV == null)
                        {
                            Console.WriteLine("Сначала создайте телевизор.");
                            break;
                        }
                        ShowAllMethods(currentTV, tvTypeName!);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void CreateTV(out TV? tv, out string? typeName)
        {
            tv = null;
            typeName = null;

          Console.WriteLine("\nВыберите тип телевизора:");
            Console.WriteLine("1. Плазменный (PlasmaTV)");
            Console.WriteLine("2. OLED (OLEDTV)");
                Console.Write("Ваш выбор: ");

            string? typeChoice = Console.ReadLine();

            TvBuilder builder;

            switch (typeChoice)
            {
                case "1":
                    builder = new PlasmaTvBuilder();
                    typeName = "PlasmaTV";
                    break;
                case "2":
                    builder = new OLEDTvBuilder();
                    typeName = "OLEDTV";
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Создание отменено.");
                    return;
            }

            Console.Write("Введите модель телевизора: ");
            string? model = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(model))
            {
                Console.WriteLine("Ошибка: модель не может быть пустой.");
                return;
            }
            builder.SetModel(model);

            Console.WriteLine("Выберите источник сигнала:");
            Console.WriteLine("1. Антенна (эфир)");
            Console.WriteLine("2. Кабель");
            Console.WriteLine("3. HDMI");
            Console.WriteLine("0. Без источника");
            Console.Write("Ваш выбор: ");

            string? sourceChoice = Console.ReadLine();
            ISignalSource? source = null;

            switch (sourceChoice)
            {
                case "1":
                    source = new AntennaSignal();
                    break;
                case "2":
                    source = new CableSignal();
                    break;
                case "3":
                    source = new HDMISignal();
                    break;
                case "0":
                    break;
                default:
                    Console.WriteLine("Неверный выбор. Будет выбрано \"Без источника\".");
                    break;
            }
            builder.SetSignalSource(source);

            tv = builder.Build();
            Console.WriteLine($"\nТелевизор \"{model}\" ({typeName}) успешно создан!");
        }

        static void ShowAllMethods(TV tv, string typeName)
        {
          Console.WriteLine("\n╔══════════════════════════════════════════╗");
            Console.WriteLine("         ВСЕ ДОСТУПНЫЕ МЕТОДЫ");
            Console.WriteLine($"Тип: {typeName}");
            Console.WriteLine($"Модель: {tv.Model}");
            Console.WriteLine($"Тип экрана: {tv.ScreenType}");
            Console.WriteLine();
            Console.WriteLine($"GetInfo(): {tv.GetInfo()}");
            Console.WriteLine($"Show(): {tv.Show()}");

            if (tv is IBrowser browser)
                browser.BrowseInternet();
            else
                Console.WriteLine("Браузер не поддерживается.");

            if (tv is IMotionDetection motion)
                motion.DetectMotion();
            else
                Console.WriteLine("Распознавание движений не поддерживается.");

            if (tv is IVoiceAssistant voice)
                voice.ActivateVoiceControl();
            else
                Console.WriteLine("Голосовой помощник не поддерживается.");
        }
    }
}