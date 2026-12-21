using System.Text;

namespace SolarSystemList
{
    internal class Program
    {
        public static void FindAndPrint(string satellite, List<Planet> planets)
        {
            if (string.IsNullOrWhiteSpace(satellite))    //відрізняється від IsNullOrEmpty тим що на пробіли "   " поверне true
            {
                throw new Exception("Satellite Null Or White Space");
            }

            foreach (Planet planet in planets)
            {
                if (planet.Name == satellite)
                {
                    Console.WriteLine(planet + "\n");
                    return;
                }
                foreach (Satellite s in planet.satellites)
                {
                    if (s.Name == satellite)
                    {
                        Console.WriteLine(s + "\n");
                        return;
                    }
                }
            }

            Console.WriteLine($"{satellite} Not Found");
        }

        public static Planet GetHeaviestPlanet(List<Planet> planets)
        {
            if (planets == null || planets.Count == 0)
            {
                return null;
            }
            Planet heaviest = planets[0];
            foreach (Planet planet1 in planets)
            {
                if (heaviest.Mass < planet1.Mass)
                {
                    heaviest = planet1;
                }
            }
            return heaviest;
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;     // щоб показувало степінь (km² замість km?)
            Console.ForegroundColor = ConsoleColor.DarkBlue;

            List<Planet> planets = new List<Planet>();


            Planet Mercury = new Planet("Mercury", 2439.7, 3.301e23, 88.0, 57.9);
            planets.Add(Mercury);


            Planet Venus = new Planet("Venus", 6051.8, 4.867e24, 224.7, 108.2);
            planets.Add(Venus);


            Planet Earth = new Planet("Earth", 6371.0, 5.972e24, 365.25, 149.6);
            Satellite Moon = new Satellite("Moon", 1737.4, 7.342e22, 27.32);
            Earth.AddSatellite(Moon);
            planets.Add(Earth);


            Planet Mars = new Planet("Mars", 3389.5, 6.417e23, 687.0, 227.9);
            Satellite Phobos = new Satellite("Phobos", 11.27, 1.066e16, 0.32);
            Satellite Deimos = new Satellite("Deimos", 6.2, 1.476e15, 1.26);
            Mars.AddSatellite(Phobos);
            Mars.AddSatellite(Deimos);
            planets.Add(Mars);


            Planet Jupiter = new Planet("Jupiter", 69911.0, 1.898e27, 4332.6, 778.5);
            Satellite Amalthea = new Satellite("Amalthea", 83.5, 2.08e18, 0.50);
            Satellite Io = new Satellite("Io", 1821.6, 8.932e22, 1.77);
            Satellite Europa = new Satellite("Europa", 1560.8, 4.800e22, 3.55);
            Satellite Ganymede = new Satellite("Ganymede", 2634.1, 1.482e23, 7.15);
            Satellite Callisto = new Satellite("Callisto", 2410.3, 1.076e23, 16.69);
            Jupiter.AddSatellite(Amalthea);
            Jupiter.AddSatellite(Io);
            Jupiter.AddSatellite(Europa);
            Jupiter.AddSatellite(Ganymede);
            Jupiter.AddSatellite(Callisto);
            planets.Add(Jupiter);


            Planet Saturn = new Planet("Saturn", 58232.0, 5.683e26, 10759.2, 1433.5);
            Satellite Mimas = new Satellite("Mimas", 198.2, 3.749e19, 0.94);
            Satellite Enceladus = new Satellite("Enceladus", 252.1, 1.080e20, 1.37);
            Satellite Tethys = new Satellite("Tethys", 531.1, 6.174e20, 1.89);
            Satellite Dione = new Satellite("Dione", 561.4, 1.095e21, 2.74);
            Satellite Rhea = new Satellite("Rhea", 763.8, 2.307e21, 4.52);
            Satellite Titan = new Satellite("Titan", 2574.7, 1.345e23, 15.95);
            Satellite Hyperion = new Satellite("Hyperion", 135.0, 5.62e18, 21.28);
            Satellite Iapetus = new Satellite("Iapetus", 734.5, 1.806e21, 79.32);
            Satellite Phoebe = new Satellite("Phoebe", 106.5, 8.29e18, 550.5);
            Saturn.AddSatellite(Mimas);
            Saturn.AddSatellite(Enceladus);
            Saturn.AddSatellite(Tethys);
            Saturn.AddSatellite(Dione);
            Saturn.AddSatellite(Rhea);
            Saturn.AddSatellite(Titan);
            Saturn.AddSatellite(Hyperion);
            Saturn.AddSatellite(Iapetus);
            Saturn.AddSatellite(Phoebe);
            planets.Add(Saturn);


            Planet Uranus = new Planet("Uranus", 25362.0, 8.681e25, 30688.5, 2872.5);
            Satellite Miranda = new Satellite("Miranda", 235.8, 6.59e19, 1.41);
            Satellite Ariel = new Satellite("Ariel", 578.9, 1.353e21, 2.52);
            Satellite Umbriel = new Satellite("Umbriel", 584.7, 1.172e21, 4.14);
            Satellite Titania = new Satellite("Titania", 788.4, 3.527e21, 8.71);
            Satellite Oberon = new Satellite("Oberon", 761.4, 3.014e21, 13.46);
            Uranus.AddSatellite(Miranda);
            Uranus.AddSatellite(Ariel);
            Uranus.AddSatellite(Umbriel);
            Uranus.AddSatellite(Titania);
            Uranus.AddSatellite(Oberon);
            planets.Add(Uranus);


            Planet Neptune = new Planet("Neptune", 24622.0, 1.024e26, 60195.0, 4495.1);
            Satellite Proteus = new Satellite("Proteus", 210.0, 4.4e19, 1.12);
            Satellite Triton = new Satellite("Triton", 1353.4, 2.140e22, 5.88);
            Satellite Nereid = new Satellite("Nereid", 178.5, 3.1e19, 360.14);
            Neptune.AddSatellite(Proteus);
            Neptune.AddSatellite(Triton);
            Neptune.AddSatellite(Nereid);
            planets.Add(Neptune);

            foreach (Planet planet in planets)
            {
                Console.WriteLine(planet + "\n==================================================================\n");
            }

            Console.WriteLine("Planet with the greatest mass");
            Console.WriteLine(GetHeaviestPlanet(planets));

            try
            {
                Console.Write("\n\nEnter Satellite To Found: ");
                string satellite = Console.ReadLine();

                FindAndPrint(satellite, planets);
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine(ex.Message);
            }

        }
    }
}
