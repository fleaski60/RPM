using System;

namespace Computer
{

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== 1. Создание конфигурации через Строителя (Builder) ===");
            Computer customPc = new ComputerBuilder()
                .WithCPU("Intel Core i9")
                .WithRAM(64)
                .WithGPU("NVIDIA RTX 4090")
                .WithComponent("Водяное охлаждение")
                .WithComponent("Карта захвата видео")
                .Build();
            Console.WriteLine("Кастомный ПК:");
            customPc.Display();


            Console.WriteLine("=== 2. Демонстрация Поверхностного и Глубокого копирования (Prototype) ===");
            Computer original = new HomeComputerFactory().Construct();
            Console.WriteLine("Оригинал (до изменений):");
            original.Display();

            Computer shallowClone = original.ShallowCopy();
            shallowClone.AdditionalComponents.Add("Микрофон (добавлен в ShallowCopy)");

            Computer deepClone = original.DeepCopy();
            deepClone.AdditionalComponents.Add("Колонки (добавлены в DeepCopy)");

            Console.WriteLine("Оригинал (ПОСЛЕ изменений в клонах):");
            original.Display();

            Console.WriteLine("Shallow Clone (Поверхностный):");
            shallowClone.Display();

            Console.WriteLine("Deep Clone (Глубокий):");
            deepClone.Display();


            Console.WriteLine("=== 3. Проверка работы Singleton (Реестр прототипов) ===");
            PrototypeRegistry registry1 = PrototypeRegistry.Instance;
            PrototypeRegistry registry2 = PrototypeRegistry.Instance;

            bool isSameInstance = object.ReferenceEquals(registry1, registry2);
            Console.WriteLine($"registry1 и registry2 ссылаются на один объект? : {isSameInstance}\n");

            Console.WriteLine("Запрашиваем прототип 'gaming' из реестра...");
            Computer gamingPc1 = registry1.GetPrototype("gaming");
            Console.WriteLine("Gaming PC 1 (Из реестра):");
            gamingPc1.Display();

            Console.WriteLine("Изменяем параметры Gaming PC 1 (добавляем 'Второй монитор')...");
            gamingPc1.AdditionalComponents.Add("Второй монитор");
            gamingPc1.RAM = 128;

            Console.WriteLine("Запрашиваем прототип 'gaming' из реестра ПОВТОРНО...");
            Computer gamingPc2 = registry2.GetPrototype("gaming");

            Console.WriteLine("Gaming PC 1 (Модифицированный клон):");
            gamingPc1.Display();

            Console.WriteLine("Gaming PC 2 (Новый клон из реестра, должен быть без изменений):");
            gamingPc2.Display();

            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadLine();
        }
    }
}