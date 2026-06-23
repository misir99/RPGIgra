namespace RPGIgra
{
    public interface IUnistivo
    {
        void PrimiStetu(int steta);
    }

    public class Lik : IUnistivo
    {
        public string ime { get; set; }
        public int zdravlje { get; set; }
        public int napad { get; set; }

        public Lik(string ime, int zdravlje, int napad)
        {
            this.ime = ime;
            this.zdravlje = zdravlje;
            this.napad = napad;
        }

        private static Random kockica = new Random();
        public virtual void PrimiStetu(int steta)
        {
            
          
            zdravlje -= steta;
            if(zdravlje < 0)
            {
                zdravlje = 0;
            }
            Console.WriteLine($"{ime} je primio stetu {steta} i sada ima zdravlja {zdravlje}");
        }


        public int IzracunajNapad()
        {
           int varijacija = kockica.Next(-5, 6);
            int ukupnaSteta = napad + varijacija;

            int sansaZaKriticni = kockica.Next(1, 101);
                        if (sansaZaKriticni >= 80)
            {
                ukupnaSteta *= 2;
                Console.WriteLine("Kritični udar!");
                
            }
                        return ukupnaSteta;
        }

    }

    public class Igrac : Lik
    {
        int Zlato { get; set; }
        int Iskustvo { get; set; }
        int Level { get; set; } = 1;
        public Igrac(string ime) : base(ime, 100, 30)
        {
            Zlato = 0;
            Iskustvo = 0;
        }
       
        public void DodajNagradu(int kupljenoZlato, int kupljenoIskustvo)
        {
            Zlato += kupljenoZlato;
            Iskustvo += kupljenoIskustvo;

            while (Iskustvo >= 100)
            {
                Iskustvo -= 100;
                Level++;
                zdravlje += 20;
                napad += 5;

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"🎉 {ime} je dostigao level {Level}! Zdravlje i napad su povećani!");
            }

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"{ime}, dobio je {kupljenoZlato} zlata i {kupljenoIskustvo} xp");
            Console.ResetColor();
        }

        public override void PrimiStetu(int steta)
        {
            zdravlje -= steta;
            if(zdravlje < 0)
            {
                zdravlje = 0;
            }
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"💥 {ime} je primio stetu {steta} i sada ima zdravlja {zdravlje}");
            Console.ResetColor();

        }
    }
    public class Neprijatelj : Lik
    {
        public int zlatoKojeIspada { get; set; }
        public int iskustvoKojeDaje { get; set; }
        public Neprijatelj(string ime, int zdravlje, int napad, int zlatoKojeIspada, int iskustvoKojeDaje) : base(ime, zdravlje, napad)
        {
            this.zlatoKojeIspada = zlatoKojeIspada;
            this.iskustvoKojeDaje = iskustvoKojeDaje;
        }

    }

    public class Sanduk : IUnistivo
    {
        public int zdravlje { get; set; } = 30;
        public void PrimiStetu(int steta)
        {
                       zdravlje -= steta;
            Console.WriteLine($"🪵 Sanduk je primio stetu {steta} i sada ima zdravlja {zdravlje}");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Igrac igrac = new Igrac("leca");
            List<Neprijatelj> dungeoni = new List<Neprijatelj>()
            {
                new Neprijatelj("Goblin", 40, 10, 20, 40),
                new Neprijatelj("Kameni Troll", 80, 15, 50, 80),
                new Neprijatelj("Rzarač", 150, 25, 200, 200)
            };
            int trenutniDungeon = 0;
            Console.WriteLine("borba pocinje!");
            bool igracSeBrani = false;
           Neprijatelj neprijatelj = dungeoni[trenutniDungeon];

            while (true)
            {
                Console.WriteLine("-----------------------------------");
                Console.WriteLine($"{igrac.ime}, zdravlje{igrac.zdravlje}");
                Console.WriteLine($"{neprijatelj.ime}, zdravlje{neprijatelj.zdravlje}");
                Console.WriteLine("1 Napadni");
                Console.WriteLine("2. Brani se (Smanjuje iduću štetu za pola");
                Console.WriteLine("3. Pobjegni iz borbe");

                int odabir;
                while(!int.TryParse(Console.ReadLine(), out odabir) || odabir < 1 || odabir > 3)
                {
                    Console.WriteLine("Nevažeći odabir. Molimo unesite 1, 2 ili 3.");
                }
                bool igracJePreskocioNapad = false;
                switch (odabir)
                {
                    case 1:
                        {
                            neprijatelj.PrimiStetu(igrac.IzracunajNapad());
                            break;
                        }

                    case 2:
                        {
                            Console.WriteLine($"{igrac.ime} se brani i smanjuje iduću štetu za pola");
                            igracSeBrani = true;
                            igracJePreskocioNapad = true;
                            break;
                        }
                    case 3:
                        { 
                        Console.WriteLine($"{igrac.ime} pokušava pobjeći iz borbe");
                        return;
                }

                }
                if(neprijatelj.zdravlje <= 0)
                {
                    igrac.DodajNagradu(neprijatelj.zlatoKojeIspada, neprijatelj.iskustvoKojeDaje);
                                        Console.WriteLine($"{igrac.ime} je pobijedio");
                    trenutniDungeon++;
                    if (trenutniDungeon >= dungeoni.Count) 
                    {
                        Console.WriteLine("Čestitamo! Očistio si cijelu tamnicu i pobijedio u igri!");
                        break;
                    }
                    else
                    {
                        neprijatelj = dungeoni[trenutniDungeon];
                        Console.WriteLine($"Sljedeći neprijatelj je {neprijatelj.ime}");

                        Console.WriteLine("Pritisni bilo koju tipku za nastavak...");
                        Console.ReadKey();

                        continue;
                    }
                       
                }

                Console.WriteLine($"\n Neprijatelj kreće u napad!");
                int stetaNeprijatelja = neprijatelj.IzracunajNapad();

                if (igracSeBrani)
                {
                    stetaNeprijatelja /= 2;
                    Console.WriteLine($" obrana je uspjela! Šteta neprijatelja je smanjena na {stetaNeprijatelja}");
                    igracSeBrani = false;
                }

                igrac.PrimiStetu(stetaNeprijatelja);

                if(igrac.zdravlje <= 0)
                {
                    Console.WriteLine($"\n {neprijatelj.ime} vas je porazio");
                    break;
                }
            }
            
           
        }
       
    }
}
