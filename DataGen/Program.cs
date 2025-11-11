using DataGen;

CompanyNameGenerator cng = new();

// will display 10 company names after generating
var displayCount = 10;
// if you want to display more company names, provide int value as command-line argument
if (args.Length > 0){
   try{
      displayCount = Convert.ToInt32(args[0]);
   }
   catch {
      Console.WriteLine("Can't convert arg 1 to an int.");
      return;
   }
}
var allNames = cng.GetCompanyNames();
foreach (var c in allNames.Take(displayCount)){
   Console.WriteLine(c);
}
StreetAddressGenerator sag = new();
var allStreets = sag.GetStreetAddresses();
foreach (var c in allStreets.Take(displayCount)){
   Console.WriteLine(c);
}
