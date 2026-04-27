namespace Lab2
{
    class Magic : Weapon
    {
        private string name;
        private int manaCost;
        private List<string> learnedSpells = new List<string>();

        public Magic() : base("Неизвестное оружие", "Магическое", 0)
        {
            name = "Неизвестное оружие";
            manaCost = 0;
        }

        public Magic(string name, int manaCost) : base(name, "Магическое", 0)
        {
            this.name = name;
            this.manaCost = manaCost;
        }

        public Magic(string name) : base(name, "Магическое", 0)
        {
            this.name = name;
            this.manaCost = 0;
        }

        public int getManaCost() => manaCost;
        public void setManaCost(int manaCost) => this.manaCost = manaCost;
        public List<string> getLearnedSpells() => new List<string>(learnedSpells);

        public void learnSpell(string spellName)
        {
            learnedSpells.Add(spellName);
            Console.WriteLine($"Изучено заклинание {spellName}");
        }

        public void castSpell(string spellName)
        {
            if (learnedSpells.Contains(spellName))
                Console.WriteLine($"Применено заклинание {spellName} (стоимость маны: {manaCost})");
            else
                Console.WriteLine($"Заклинание {spellName} не изучено!");
        }

        public override void showStats()
        {
            Console.WriteLine("Статистика магического оружия: ");
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Стоимость маны: {manaCost}");
        }

        public void showLearnedSpells()
        {
            Console.WriteLine("Изученные заклинания: ");
            if (learnedSpells.Count == 0)
                Console.WriteLine("Нет изученных заклинаний");
            else
                foreach (var spell in learnedSpells)
                    Console.WriteLine($"- {spell}");
        }
    }
}