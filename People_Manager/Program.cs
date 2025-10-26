namespace AppObjetos
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());

            /*
             
            var pessoa1 = new Pessoa();

            pessoa1.Nome = "André";
            pessoa1.SetIdade(16);
            pessoa1.Cpf = "12345678910";
            pessoa1.Sexo = "M";

            var pessoa2 = new Pessoa();

            pessoa2.Nome = "Nicolas";
            pessoa2.Sexo = "F";
            pessoa2.Nascimento = new DateTime(2008, 03, 15, 00, 03, 46, 83);
            pessoa2.Cpf = "69";

            var pessoa3 = new Pessoa();
            pessoa3.Nome = "Ana";
            pessoa3.Sexo = "F";
            pessoa3.Cpf = "12345678911";
            */

        }
    }
}