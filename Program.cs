
CompanyNameGenerator cng = new();
Console.WriteLine("did it!");
var allNames = cng.GetCompanyNames();
foreach (var c in allNames.Take(10)){
   Console.WriteLine(c);
}
