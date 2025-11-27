using BuildLibrary;
using BuildLibrary.Classes;

namespace test2
{
    class Program
    {
        static void Main(string[] args)
        {
            int building1 = CreateBuilds.CreateBuild(30.2, 15, 345, 7);
            int building2 = CreateBuilds.CreateBuild(49.2, 17, 198, 8);

            Building b1 = CreateBuilds.GetBuilding(building1);
            Building b2 = CreateBuilds.GetBuilding(building2);

            b1.PrintInfo();

            CreateBuilds.RemoveBuilding(building2);

        }
    }
}