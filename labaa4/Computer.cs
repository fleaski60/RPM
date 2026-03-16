using System;
using System.Collections.Generic;

namespace Computer
{
    public class Computer
    {
        public string CPU { get; set; }
        public int RAM { get; set; } // в ГБ
        public string GPU { get; set; }
        public List<string> AdditionalComponents { get; set; }

        public Computer()
        {
            AdditionalComponents = new List<string>();
        }

        // вывод инф
        public void Display()
        {
            Console.WriteLine($"CPU: {CPU} | RAM: {RAM}GB | GPU: {GPU}");
            if (AdditionalComponents.Count > 0)
            {
                Console.WriteLine($"Доп. компоненты: {string.Join(", ", AdditionalComponents)}");
            }
            else
            {
                Console.WriteLine("Доп. компоненты: Нет");
            }
            Console.WriteLine();
        }

        public Computer ShallowCopy()
        {
            return (Computer)this.MemberwiseClone();
        }

        public Computer DeepCopy()
        {
            Computer clone = (Computer)this.MemberwiseClone();
            // Явно создаем новый список и копируем в него элементы
            clone.AdditionalComponents = new List<string>(this.AdditionalComponents);
            return clone;
        }
    }
}