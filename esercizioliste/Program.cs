namespace esercizioliste
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> numeri = new List<int>();
            List<int> pari = new List<int>();
            List<string> citta = new List<string>() { "Roma", "Milano", "Napoli","Napoli","Milano","Roma","Torino","Torino" };
            List<string> cittanodup = new List<string>();
            Console.WriteLine("esercizio 1-----------------------");
            for (int i = 0; i < 10; i++) 
            { 
                numeri.Add(i+1);
            }
            foreach (int i in numeri)
            { 
                Console.WriteLine(i);
            }

            Console.WriteLine("esercizio2----------------");
            int somma = 0;
            for(int i = 0;i < numeri.Count; i++) 
            {
                somma = somma + numeri[i];
            }

            Console.WriteLine($" la somma è {somma} ");
            Console.WriteLine("esercizio3----------------");
            foreach(int i in numeri) 
            { 
                if(i % 2 == 0) 
                {
                    pari.Add(i);
                }
            }
            foreach(int i in pari)
            {  
                Console.WriteLine(i);
            }

            Console.WriteLine("esercizio4----------------");

            string elimina = "";
            for(int i = 0; i < citta.Count; i++) 
            {
                elimina = citta[i];
                if (cittanodup.Contains(elimina) == false)
                {
                    cittanodup.Add(elimina);
                }

            }

            foreach (string i in cittanodup) 
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("esercizio5----------------");

            Console.WriteLine(" inserisci un numero");
            int num=Convert.ToInt32(Console.ReadLine());

            if(numeri.Contains(num) == true) 
            {
                
                int indice = numeri.IndexOf(num);
                Console.WriteLine($"il numero è presente nella lista  e si trova in posizione {indice}");
            }

            Console.WriteLine("esercizio6----------------");
            List<int> numerientrambi = new List<int>();

            for (int i = 0; i < numeri.Count; i++)
            {

                if ( pari.Contains(numeri[i])) 
                {
                    numerientrambi.Add(numeri[i]);
                }


            }

            foreach(int i in numerientrambi)
            { Console.WriteLine(i); }

            Console.WriteLine("esercizio7----------------");



        }
    }
}
