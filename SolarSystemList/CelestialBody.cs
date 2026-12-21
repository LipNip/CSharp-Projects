namespace SolarSystemList
{
    public abstract class CelestialBody
    {
        public string Name { get; set; }
        public double Radius { get; set; }
        public double Mass { get; set; }
        public double Volume => 4.0 / 3.0 * Math.PI * Math.Pow(Radius, 3);    // 𝑉 = 4/3𝜋𝑅³. 4.0 / 3.0 а не 4 / 3 бо 4 / 3 = 1 а 4.0 / 3.0 = 1.3333333333333333... . => скорочений запис get { return ...; }
        public double SurfaceArea => 4 * Math.PI * Math.Pow(Radius, 2);   // S = 4𝜋𝑅²
        public double OrbitalPeriod { get; set; }

        protected CelestialBody(string name, double radius, double mass, double orbitalPeriod)
        {
            Name = name;
            Radius = radius;
            Mass = mass;
            OrbitalPeriod = orbitalPeriod;
        }

        public override string ToString()
        {
            return $"Name: {Name}\nRadius: {Radius} km\nMass: {Mass} kg\nVolume: {Volume} km³\nSurfaceArea: {SurfaceArea} km²\nOrbitalPeriod: {OrbitalPeriod} days";
        }
    }
}
