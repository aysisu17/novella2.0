using System;

namespace AdventureGame
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Приключенческая новелла: Остров Судьбы";

            // приветствие игрока
            Console.WriteLine("Ты просыпаешься на берегу загадочного острова...");
            Console.WriteLine("Перед тобой лес и пляж.");
            Console.WriteLine("1. Пойти в лес");
            Console.WriteLine("2. Осмотреть пляж");

            int step = 1; // переменная для хранения текущего шага сюжета
            int choice = GetChoice(); // считываем выбор пользователя

            // основной цикл игры
            while (true)
            {
                switch (step)
                {
                    case 1:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы заходишь в густой лес. Слышишь шум воды.");
                            Console.WriteLine("1. Пойти к звуку");
                            Console.WriteLine("2. Остаться и осмотреться");
                            step = 2;
                        }
                        else
                        {
                            Console.WriteLine("\nНа пляже ты находишь старую лодку и рюкзак.");
                            Console.WriteLine("1. Проверить рюкзак");
                            Console.WriteLine("2. Осмотреть лодку");
                            step = 3;
                        }
                        choice = GetChoice();
                        break;

                    case 2:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы находишь реку с чистой водой.");
                            Console.WriteLine("1. Попить воды");
                            Console.WriteLine("2. Построить плот");
                            step = 4;
                        }
                        else
                        {
                            Console.WriteLine("\nВ кустах ты находишь странный след.");
                            Console.WriteLine("1. Проследить");
                            Console.WriteLine("2. Уйти обратно");
                            step = 5;
                        }
                        choice = GetChoice();
                        break;

                    case 3:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nВ рюкзаке компас и записка 'Иди к северным скалам'.");
                            Console.WriteLine("1. Идти на север");
                            Console.WriteLine("2. Игнорировать записку");
                            step = 6;
                        }
                        else
                        {
                            Console.WriteLine("\nЛодка повреждена, но пригодна для починки.");
                            Console.WriteLine("1. Починить лодку");
                            Console.WriteLine("2. Вернуться в лес");
                            step = 7;
                        }
                        choice = GetChoice();
                        break;

                    case 4:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы пьёшь воду и чувствуешь себя лучше.");
                            Console.WriteLine("1. Отдохнуть у реки");
                            Console.WriteLine("2. Идти дальше вдоль реки");
                            step = 8;
                        }
                        else
                        {
                            Console.WriteLine("\nТы делаешь плот из веток и лиан.");
                            Console.WriteLine("1. Поплыть вниз по реке");
                            Console.WriteLine("2. Передумать");
                            step = 9;
                        }
                        choice = GetChoice();
                        break;

                    case 5:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nСледы приводят тебя к старой хижине.");
                            Console.WriteLine("1. Войти внутрь");
                            Console.WriteLine("2. Постучаться");
                            step = 10;
                        }
                        else
                        {
                            Console.WriteLine("\nТы возвращаешься и натыкаешься на змею!");
                            End("Змея кусает тебя...", false);
                            return;
                        }
                        choice = GetChoice();
                        break;

                    case 6:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы идёшь к скалам и находишь пещеру.");
                            Console.WriteLine("1. Зайти внутрь");
                            Console.WriteLine("2. Продолжить путь мимо");
                            step = 11;
                        }
                        else
                        {
                            Console.WriteLine("\nТы остаёшься у берега, но скоро начинаешь уставать...");
                            End("Ты умираешь от жажды.", false);
                            return;
                        }
                        choice = GetChoice();
                        break;

                    case 7:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы чинишь лодку и отплываешь в море!");
                            End("Тебя замечает корабль.", true);
                            return;
                        }
                        else
                        {
                            Console.WriteLine("\nВозвращаясь в лес, ты встречаешь обезьяну с ключом.");
                            Console.WriteLine("1. Поймать обезьяну");
                            Console.WriteLine("2. Уйти");
                            step = 12;
                        }
                        choice = GetChoice();
                        break;

                    case 8:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы засыпаешь, но просыпаешься от приближающихся шагов.");
                            End("Это были дикари...", false);
                            return;
                        }
                        else
                        {
                            Console.WriteLine("\nТы находишь лагерь спасателей!");
                            End("Тебя спасают!", true);
                            return;
                        }

                    case 9:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТечение сильное, но ты держишься!");
                            End("Плот выносит тебя к кораблю.", true);
                            return;
                        }
                        else
                        {
                            Console.WriteLine("\nТы остаёшься и видишь костёр вдали.");
                            Console.WriteLine("1. Проверить");
                            Console.WriteLine("2. Игнорировать");
                            step = 13;
                        }
                        choice = GetChoice();
                        break;

                    case 10:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nВнутри ты находишь старика, он предлагает помощь.");
                            Console.WriteLine("1. Довериться");
                            Console.WriteLine("2. Убежать");
                            step = 14;
                        }
                        else
                        {
                            End("Дверь открывается, и из хижины выходит чудовище!", false);
                            return;
                        }
                        choice = GetChoice();
                        break;

                    case 11:
                        if (choice == 1)
                        {
                            End("В пещере ты находишь артефакт, который переносит тебя домой.", true);
                            return;
                        }
                        else
                        {
                            End("Ты теряешься среди скал.", false);
                            return;
                        }

                    case 12:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы ловишь обезьяну и находишь ключ от сундука.");
                            Console.WriteLine("1. Искать сундук");
                            Console.WriteLine("2. Бросить ключ");
                            step = 15;
                        }
                        else
                        {
                            End("Ты уходишь, и остров навсегда остаётся загадкой.", false);
                            return;
                        }
                        choice = GetChoice();
                        break;

                    case 13:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы находишь старого рыбака.");
                            Console.WriteLine("1. Поговорить");
                            Console.WriteLine("2. Уйти");
                            step = 16;
                        }
                        else
                        {
                            End("Ты засыпаешь у реки и больше не просыпаешься.", false);
                            return;
                        }
                        choice = GetChoice();
                        break;

                    case 14:
                        if (choice == 1)
                        {
                            End("Старик показывает путь к выходу с острова.", true);
                            return;
                        }
                        else
                        {
                            End("Ты бежишь, падаешь в овраг.", false);
                            return;
                        }

                    case 15:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nТы находишь сундук с золотом!");
                            End("Ты разбогател и уплыл домой!", true);
                        }
                        else
                        {
                            End("Ты бросил ключ, и судьба осталась нераскрытой.", false);
                        }
                        return;

                    case 16:
                        if (choice == 1)
                        {
                            Console.WriteLine("\nРыбак обещает отвезти тебя домой.");
                            End("Он держит слово.", true);
                        }
                        else
                        {
                            End("Ты уходишь, но вскоре теряешься.", false);
                        }
                        return;

                    default:
                        End("Ты слишком долго бродил... Остров поглотил тебя.", false);
                        return;
                }
            }
        }

        // метод для безопасного ввода выбора
        static int GetChoice()
        {
            int num;
            while (!int.TryParse(Console.ReadLine(), out num) || (num != 1 && num != 2))
            {
                Console.WriteLine("Ошибка! Введите 1 или 2:");
            }
            return num;
        }

        // метод для окончания игры
        static void End(string text, bool good)
        {
            Console.WriteLine("\n" + text);
            if (good)
                Console.WriteLine("Хорошая концовка!");
            else
                Console.WriteLine("Плохая концовка!");
        }
    }
}
