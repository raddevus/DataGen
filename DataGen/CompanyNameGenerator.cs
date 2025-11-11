namespace DataGen;
public class CompanyNameGenerator{
   private Random _random;
   private string [] Adjectives = {
    "Agile","Bold","Bright","Brisk","Brilliant","Calm","Clever","Clear","Cloudy","Cool",
    "Creative","Crisp","Curious","Daring","Deep","Dynamic","Eager","Early","Easy","Electric",
    "Elegant","Epic","Fast","Fearless","Fierce","Fresh","Friendly","Giant","Global","Golden",
    "Grand","Green","Happy","Hardy","Heroic","High","Humble","Hyper","Ideal","Infinite",
    "Innovative","Instant","Intrepid","Jolly","Jumbo","Kind","Lean","Light","Lively","Loyal",
    "Lucky","Magic","Massive","Mighty","Modern","Modest","Nimble","Noble","Open","Optimal",
    "Peaceful","Perfect","Playful","Polished","Powerful","Prime","Proud","Pure","Quick","Quiet",
    "Rapid","Rare","Ready","Real","Red","Reliable","Rich","Robust","Savvy","Sharp",
    "Shiny","Simple","Smart","Solid","Speedy","Steady","Strong","Super","Swift","Tidy",
    "Tiny","True","Trusty","Unique","Upbeat","Vast","Vibrant","Warm","Wise","Witty"
};
   private string [] Nouns  = {
    "Arrow","Atlas","Aurora","Beacon","Bridge","Burst","Byte","Canvas","Circuit","Clarity",
    "Cloud","Core","Craft","Crate","Dash","Data","Drive","Echo","Edge","Element",
    "Engine","Field","Flame","Flow","Forge","Frame","Front","Fusion","Gear","Globe",
    "Grid","Halo","Harbor","Horizon","Hub","Idea","Impact","Index","Insight","Jet",
    "Lab","Launch","Layer","Leaf","Light","Link","Logic","Loop","Matrix","Method",
    "Mind","Mode","Motion","Nest","Node","Orbit","Origin","Path","Peak","Pixel",
    "Point","Portal","Pulse","Quest","Radar","Ray","Realm","Rise","River","Root",
    "Scope","Shift","Signal","Sky","Source","Spark","Sphere","Stack","Stage","Star",
    "Stone","Stream","Structure","Studio","Surge","Switch","System","Thread","Token","Trail",
    "Unit","Vault","Vector","Verse","View","Wave","Well","Wing","Wire","Zone"
};
 
   private string [] CompanyType = {
    "LLC","Inc.","Ltd.","Co.","Corp.","GmbH","S.A.","Pty Ltd","PLC","BV"
}; 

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
