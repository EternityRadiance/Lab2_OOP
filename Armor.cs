using System;

namespace Lab2
{
    class Armor : Equipment
    {
        private string type;
        private int protectionPoints;

        public Armor() : base("Неизвестная броня", 0)
        {
            type = "Неизвестный тип";
            protectionPoints = 0;
        }

        public Armor(string name, string type, int protectionPoints) : base(name, 0)
        {
            this.type = type;
            this.protectionPoints = protectionPoints;
        }

        public Armor(string type, int protectionPoints) : base("Неизвестная броня", 0)
        {
            this.type = type;
            this.protectionPoints = protectionPoints;
        }

        public string getType() => type;
        public int getProtectionPoints() => protectionPoints;
        public void setType(string type) => this.type = type;
        public void setProtectionPoints(int pp) => this.protectionPoints = pp;

        public override void showStats()
        {
            Console.WriteLine("Статистика брони:");
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Тип: {type}");
            Console.WriteLine($"Защита: {protectionPoints}");
        }
    }
}