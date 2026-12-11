
using System.Collections.Generic;

namespace HomeWork_6.Classes
{
    public class Creator
    {
        private static Dictionary<int, Building> buildings =
            new Dictionary<int, Building>();

        private Creator()
        {
        }

        public static Building CreateBuild(
            double height,
            int floors,
            int apartments,
            int entrances)
        {
            Building building = new Building(
                height,
                floors,
                apartments,
                entrances
            );

            buildings.Add(building.BuildingNumber, building);

            return building;
        }

        public static Building CreateBuild(
            double height,
            int floors,
            int apartments)
        {
            return CreateBuild(height, floors, apartments, 1);
        }

        public static Building? GetBuild(int buildingNumber)
        {
            if (buildings.TryGetValue(
                buildingNumber,
                out Building? building))
            {
                return building;
            }

            return null;
        }

        public static bool DeleteBuild(int buildingNumber)
        {
            return buildings.Remove(buildingNumber);
        }
    }
}
