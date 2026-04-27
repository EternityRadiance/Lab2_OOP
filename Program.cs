namespace Lab2
{
    class Program
    {
        [STAThread]

        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}