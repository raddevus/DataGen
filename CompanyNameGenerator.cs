
public class CompanyNameGenerator{
   private Random _random;
   private string [] Adjectives = {"Super","Ugly","Green","Jumbo","Simple"};
   private string [] Nouns = {"Rock","Paper","Scissors","Home","Table"};
   private string [] CompanyType = {"Inc", "LLC", "Co:.",""};

   public CompanyNameGenerator(int seed = 42 ){
      _random = new(seed);
   }

   private string CreateNext(){
      var adjective = Adjectives[_random.Next(Adjectives.Length)];
      var noun = Nouns[_random.Next(Nouns.Length)];
      var companyType = CompanyType[_random.Next(CompanyType.Length)];
      return $"{adjective} {noun} {companyType}".Trim();
   }

   public IEnumerable<string> GetCompanyNames(){
      HashSet<string> generated = new();
      int adjectivesCount = Adjectives.Distinct().Count();
      int nounsCount = Nouns.Distinct().Count();
      int companyTypesCount = CompanyType.Distinct().Count();
      int maxCount = (int)(adjectivesCount * nounsCount * companyTypesCount * .8);
      Console.WriteLine($"Will generate {maxCount} company names");
      while (generated.Count < maxCount){
         string value = CreateNext();
         if (generated.Add(value)) yield return value;
      }
   }
}
