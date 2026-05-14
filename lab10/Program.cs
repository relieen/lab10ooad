using System;
using System.Text;

namespace lab10
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            bool playAgain = true;

            while (playAgain)
            {
                Console.Clear();
                Console.WriteLine("Проект \"Темний ліс\"");
                Console.WriteLine();

                Console.WriteLine("Оберіть юніта:");
                ShowUnits();
                int unitChoice = ReadChoice(1, 4);
                string unitName = GetUnitName(unitChoice);

                Console.WriteLine();
                Console.WriteLine("Оберіть перший артефакт:");
                ShowArtifacts();
                Artifact firstArtifact = ReadArtifact();

                Console.WriteLine();
                Console.WriteLine("Оберіть другий артефакт:");
                ShowArtifacts();
                Artifact secondArtifact = ReadSecondArtifact(firstArtifact);

                Unit unit = new Unit(unitName, firstArtifact, secondArtifact);

                Console.WriteLine();
                Console.WriteLine("Оберіть сценарій:");
                ShowScenarios();
                int scenarioChoice = ReadChoice(1, 4);

                Context context = new Context();

                switch (scenarioChoice)
                {
                    case 1:
                        context.SetStrategy(new Scenario1Strategy());
                        break;
                    case 2:
                        context.SetStrategy(new Scenario2Strategy());
                        break;
                    case 3:
                        context.SetStrategy(new Scenario3Strategy());
                        break;
                    case 4:
                        context.SetStrategy(new Scenario4Strategy());
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Юніт: " + unit.Name);
                Console.WriteLine("Артефакти: " + GetArtifactName(unit.FirstArtifact) + ", " + GetArtifactName(unit.SecondArtifact));
                context.DoSomeBusinessLogic(unit);

                Console.WriteLine();
                Console.Write("Бажаєте зіграти ще раз? (1 - так, 0 - ні): ");
                playAgain = ReadRepeatChoice();
            }
        }

        static void ShowUnits()
        {
            Console.WriteLine("1 - Ельфійський слідопит");
            Console.WriteLine("2 - Річковий вартовий");
            Console.WriteLine("3 - Гірський мандрівник");
            Console.WriteLine("4 - Тіньовий шукач");
            Console.Write("Ваш вибір: ");
        }

        static void ShowArtifacts()
        {
            Console.WriteLine("1 - Шепіт листя");
            Console.WriteLine("2 - Туманна течія");
            Console.WriteLine("3 - Камінь стрімких стежок");
            Console.Write("Ваш вибір: ");
        }

        static void ShowScenarios()
        {
            Console.WriteLine("1 - Сценарій 1. Пройти через ліс");
            Console.WriteLine("2 - Сценарій 2. Пройти через річку");
            Console.WriteLine("3 - Сценарій 3. Пройти через гори");
            Console.WriteLine("4 - Сценарій 4. Пройти через ліс і річку");
            Console.Write("Ваш вибір: ");
        }

        static string GetUnitName(int choice)
        {
            switch (choice)
            {
                case 1:
                    return "Ельфійський слідопит";
                case 2:
                    return "Річковий вартовий";
                case 3:
                    return "Гірський мандрівник";
                case 4:
                    return "Тіньовий шукач";
                default:
                    return "Ельфійський слідопит";
            }
        }

        static Artifact ReadArtifact()
        {
            return (Artifact)ReadChoice(1, 3);
        }

        static Artifact ReadSecondArtifact(Artifact firstArtifact)
        {
            Artifact secondArtifact = (Artifact)ReadChoice(1, 3);

            while (secondArtifact == firstArtifact)
            {
                Console.Write("Такий артефакт вже обрано. Виберіть інший: ");
                secondArtifact = (Artifact)ReadChoice(1, 3);
            }

            return secondArtifact;
        }

        static int ReadChoice(int min, int max)
        {
            int choice;

            while (!int.TryParse(Console.ReadLine(), out choice) || choice < min || choice > max)
            {
                Console.Write("Помилка. Введіть число від " + min + " до " + max + ": ");
            }

            return choice;
        }

        static bool ReadRepeatChoice()
        {
            int choice;

            while (!int.TryParse(Console.ReadLine(), out choice) || (choice != 0 && choice != 1))
            {
                Console.Write("Помилка. Введіть 1 - так або 0 - ні: ");
            }

            return choice == 1;
        }

        static string GetArtifactName(Artifact artifact)
        {
            switch (artifact)
            {
                case Artifact.WhisperingLeaf:
                    return "Шепіт листя";
                case Artifact.MistCurrent:
                    return "Туманна течія";
                case Artifact.StoneOfSteepPaths:
                    return "Камінь стрімких стежок";
                default:
                    return "";
            }
        }
    }

    enum Artifact
    {
        WhisperingLeaf = 1,
        MistCurrent = 2,
        StoneOfSteepPaths = 3
    }

    class Unit
    {
        public string Name { get; set; }
        public Artifact FirstArtifact { get; set; }
        public Artifact SecondArtifact { get; set; }

        public Unit(string name, Artifact firstArtifact, Artifact secondArtifact)
        {
            Name = name;
            FirstArtifact = firstArtifact;
            SecondArtifact = secondArtifact;
        }

        public bool HasArtifact(Artifact artifact)
        {
            return FirstArtifact == artifact || SecondArtifact == artifact;
        }
    }

    class Context
    {
        private IStrategy _strategy;

        public Context()
        {
        }

        public Context(IStrategy strategy)
        {
            this._strategy = strategy;
        }

        public void SetStrategy(IStrategy strategy)
        {
            this._strategy = strategy;
        }

        public void DoSomeBusinessLogic(Unit unit)
        {
            Console.WriteLine("Обрано: " + this._strategy.GetScenarioName());

            if (this._strategy.DoAlgorithm(unit))
            {
                Console.WriteLine("Юніт успішно пройшов випробовування.");
            }
            else
            {
                Console.WriteLine("Юніт не зміг пройти випробовування.");
            }
        }
    }

    interface IStrategy
    {
        bool DoAlgorithm(Unit unit);
        string GetScenarioName();
    }

    class Scenario1Strategy : IStrategy
    {
        public bool DoAlgorithm(Unit unit)
        {
            return unit.HasArtifact(Artifact.WhisperingLeaf);
        }

        public string GetScenarioName()
        {
            return "Сценарій 1. Пройти через ліс";
        }
    }

    class Scenario2Strategy : IStrategy
    {
        public bool DoAlgorithm(Unit unit)
        {
            return unit.HasArtifact(Artifact.MistCurrent);
        }

        public string GetScenarioName()
        {
            return "Сценарій 2. Пройти через річку";
        }
    }

    class Scenario3Strategy : IStrategy
    {
        public bool DoAlgorithm(Unit unit)
        {
            return unit.HasArtifact(Artifact.StoneOfSteepPaths);
        }

        public string GetScenarioName()
        {
            return "Сценарій 3. Пройти через гори";
        }
    }

    class Scenario4Strategy : IStrategy
    {
        public bool DoAlgorithm(Unit unit)
        {
            return unit.HasArtifact(Artifact.WhisperingLeaf) &&
                   unit.HasArtifact(Artifact.MistCurrent);
        }

        public string GetScenarioName()
        {
            return "Сценарій 4. Пройти через ліс і річку";
        }
    }
}
