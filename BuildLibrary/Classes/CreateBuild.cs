using System.Collections;

namespace BuildLibrary.Classes
{
    public class CreateBuilds
    {
        private static Hashtable buildings = new Hashtable();

     
        public static int CreateBuild(double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(height, floors, apartments, entrances);
            buildings[building.buildingNumber] = building;
            return building.buildingNumber;
        }

        public static int CreateBuild(int buildingNumber, double height, int floors, int apartments, int entrances)
        {
            Building building = new Building(buildingNumber, height, floors, apartments, entrances);
            buildings[buildingNumber] = building;
            return buildingNumber;
        }

        public static Building GetBuilding(int buildingNumber)
        {
            return buildings[buildingNumber] as Building;
        }

        public static bool RemoveBuilding(int buildingNumber)
        {
            if (buildings.Contains(buildingNumber))
            {
                buildings.Remove(buildingNumber);
                return true;
            }
            return false;
        }
    }
}
