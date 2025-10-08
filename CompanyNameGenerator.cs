public class CompanyNameGenerator{
   private Random _random;
   private string [] Adjectives = {};
   private string [] Nouns = {};
   private string [] CompanyType = {};

   public CompanyNameGenerator(int seed = 42 ){
      _random = new(seed);
   }

   private string CreateNext(){
      var adjective = Adjectives[_random.Next(Adjectives.Length)];
      var noun = Nouns[_random.Next(Nouns.Length)];
      var companyType = CompanyType[_random.Next(CompanyType.Length)];
      return $"{adjective} {noun} companyType".Trim();
   }
}
