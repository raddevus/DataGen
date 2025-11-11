using DataGen;

namespace DataGen.Tests;

public class CityStateZipTests 
{
    [Fact]
    public void GetThreeCityStates()
    {
       CityStateZipGenerator cszg = new();
       for (int i = 0; i < 3; i++){
         Console.WriteLine(cszg.GetCityStateZip());
       }
    }
}
