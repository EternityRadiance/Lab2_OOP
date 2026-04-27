namespace Lab2
{
    class Rifles : Weapon
    {
        private string name;
        private int ammo;
        private int maxAmmo;

        public Rifles() : base("Неизвестная винтовка", "Неизвестный тип", 0)
        {
            name = "Неизвестная винтовка";
            ammo = 0;
            maxAmmo = 0;
        }

        public Rifles(string name, int maxAmmo) : base(name, "Неизвестный тип", 0)
        {
            this.name = name;
            this.ammo = maxAmmo;
            this.maxAmmo = maxAmmo;
        }

        public Rifles(string name, string type, int maxAmmo) : base(name, type, 0)
        {
            this.name = name;
            this.ammo = maxAmmo;
            this.maxAmmo = maxAmmo;
        }

        public string getName() => name;
        public int getAmmo() => ammo;
        public int getMaxAmmo() => maxAmmo;

        public void reload()
        {
            ammo = maxAmmo;
            Console.WriteLine($"{name} перезаряжено");
        }

        public void shoot()
        {
            if (ammo > 0)
            {
                ammo--;
                Console.WriteLine($"{name}: выстрел. Осталось патронов: {ammo}");
            } 
            else
            {
                Console.WriteLine($"{name}: нет патронов. Перезарядите.");
            }
        }

        public void unload()
        {
            ammo = 0;
            Console.WriteLine($"{name} разряжено");
        }

        public override void showStats()
        {
            Console.WriteLine("Статистика винтовки: ");
            Console.WriteLine($"Название: {name}");
            Console.WriteLine($"Патроны: {ammo}/{maxAmmo}");
        }
    }
}