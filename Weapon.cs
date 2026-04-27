namespace Lab2
{
    class Weapon : Equipment
    {
        private string type;
        private int damage;
        private string name;

        public Weapon() : base("Неизвестное оружие", 0)
        {
            name = "Неизвестное оружие";
            type = "Неизвестный тип";
            damage = 0;
        }

        public Weapon(string name, string type, int damage) : base(name, 0)
        {
            this.name = name;
            this.type = type;
            this.damage = damage;
        }

        public Weapon(string name, int damage) : base(name, 0)
        {
            this.name = name;
            this.type = "Неизвестный тип";
            this.damage = damage;
        }

        public string getType() => type;
        public int getDamage() => damage;
        public void setType(string type) => this.type = type;
        public void setDamage(int damage) => this.damage = damage;

        public override void showStats()
        {
            Console.WriteLine("Статистика оружия: ");
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Тип: {type}");
            Console.WriteLine($"Урон: {damage}");
        }
    }
}