namespace ESN4
{

    internal class Program
    {

        static string TrasformaFase(string fra)
        {
            string fMin = fra.ToLower(), fFin = "";

            for (int i = 0; i < fra.Length; i++)
            {

                if (fMin[i] == 'a' || fMin[i] == 'e' || fMin[i] == 'i' || fMin[i] == 'o' || fMin[i] == 'u')
                {
                    fFin = fFin + "";
                }
                else
                {
                    fFin = fFin + fMin[i];
                }
            }

            return fFin;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("Es 4");

            string f, fFinale;

            Console.Write("dimi una frase: ");
            f = Console.ReadLine();

            Console.WriteLine($"Frase finale: {fFinale = TrasformaFase(f)}");
        }
    }

}
