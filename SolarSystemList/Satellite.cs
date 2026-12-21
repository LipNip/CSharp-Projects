namespace SolarSystemList
{
    public class Satellite : CelestialBody
    {
        public Satellite(string name, double radius, double mass, double orbitalPeriod) : base(name, radius, mass, orbitalPeriod)
        {
        }

        public override string ToString()
        {
            return "\nSatellite\n" + base.ToString();
        }
    }
}
