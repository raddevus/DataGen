namespace DataGen;

public class StreetAddressGenerator{
   private Random _random;
   private string [] Names = {
    "Oakwood","Maple","Cedar","Pine","Elm","Willow","Birch","Chestnut","Spruce","Redwood",
    "Riverbend","Lakeshore","Bayview","Hilltop","Meadow","Brookside","Valley","Ridge","Canyon","Summit",
    "Sunset","Sunrise","Golden","Silver","Crystal","Amber","Sapphire","Emerald","Diamond","Pearl",
    "Main","Broadway","Center","Union","Liberty","Washington","Jefferson","Lincoln","Roosevelt","Franklin",
    "Adams","Jackson","Madison","Monroe","Grant","Cleveland","Kennedy","Reagan","Clinton","Obama",
    "Heritage","Freedom","Independence","Patriot","Veterans","Frontier","Prospect","Commerce","Market","Exchange",
    "Innovation","Enterprise","Venture","Progress","Unity","Harmony","Tranquil","Serenity","Peaceful","Hope",
    "Aspen","Juniper","Hickory","Sycamore","Laurel","Magnolia","Dogwood","Poplar","Cottonwood","Alder",
    "Foxglove","Bluebell","Marigold","Rosewood","Ivy","Fern","Thistle","Clover","Daisy","Lily",
    "Stonebridge","Ironwood","Copperfield","Windmill","Millstone","Harvest","Prairie","Homestead","Overlook","Highland"
};
 
   private string [] RoadTypes = {
    "Street","Avenue","Road","Lane","Boulevard","Drive","Court","Place","Terrace","Way",
    "Circle","Trail","Parkway","Loop","Crescent","Highway","Alley","Row","Path","Run",
    "View","Walk","Point","Glen","Ridge","Hill","Knoll","Pass","Crossing","Commons",
    "Square","Center","Heights","Hollow","Landing","Meadow","Creek","Fork","Branch","Trace",
    "Turn","Vista","Bridge","Harbor","Bay","Field","Garden","Plaza","Promenade","Esplanade"
};

   public StreetAddressGenerator(int seed = 42 ){
      _random = new();
   }

   private string CreateNext(){
      var streetNumber = _random.Next(100, 10001);
      var name = Names[_random.Next(Names.Length)];
      var roadType = RoadTypes[_random.Next(RoadTypes.Length)];
      return $"{streetNumber} {name} {roadType}".Trim();
   }

   public IEnumerable<string> GetStreetAddresses(){
      HashSet<string> generated = new();
      int namesCount = Names.Distinct().Count();
      int roadTypesCount = RoadTypes.Distinct().Count();
      int maxCount = (int)(namesCount * roadTypesCount  * .8);
      Console.WriteLine($"Will generate {maxCount} street addresses");
      while (generated.Count < maxCount){
         string value = CreateNext();
         if (generated.Add(value)) yield return value;
      }
   }
}
