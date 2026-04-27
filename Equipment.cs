namespace Lab2
{
    abstract class Equipment
    {
        private string name;
        private int price;

        public Equipment()
        {
            name = " ";
            price = 0;
        }

        public Equipment(string name, int price)
        {
            this.name = name;
            this.price = price;
        }

        public string getName() => name;
        public int getPrice() => price;
        public void setName(string name) => this.name = name;
        public void setPrice(int price) => this.price = price;

        public void buyItem(int buyPrice) =>
            Console.WriteLine($"Куплен \"{name}\" за {buyPrice}");

        public void sellItem(int sellPrice) =>
            Console.WriteLine($"Продан \"{name}\" за {sellPrice}");

        public void equipItem() =>
            Console.WriteLine($"Экипирован \"{name}\"");

        public abstract void showStats();
    }
}