namespace SolarSystemList
{
    public class Planet : CelestialBody
    {
        public double DistanceFromSun { get; set; }
        public List<Satellite> satellites = new List<Satellite>();

        public Planet(string name, double radius, double mass, double orbitalPeriod, double distanceFromSun) : base(name, radius, mass, orbitalPeriod)
        {
            DistanceFromSun = distanceFromSun;
        }

        public void AddSatellite(Satellite satellite)
        {
            if (satellite != null)
            {
                satellites.Add(satellite);
            }
        }

        public override string ToString()
        {
            string res = "Planet\n" + base.ToString() + $"\nDistanceFromSun: {DistanceFromSun} million km";
            if (satellites.Count != 0)
            {
                foreach (Satellite s in satellites)
                {
                    res += "\n" + s;
                }
            }
            return res;
        }
    }
}