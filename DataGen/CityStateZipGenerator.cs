namespace DataGen;

public class CityStateZipGenerator{

   private (String City, System.String State, System.String ZipCode)[] CityStates {get;set;} = new (string City, string State, string ZipCode)[]
   {
       ("Birmingham", "AL", "35203"), ("Mobile", "AL", "36602"), ("Montgomery", "AL", "36104"),
       ("Anchorage", "AK", "99501"), ("Fairbanks", "AK", "99701"), ("Juneau", "AK", "99801"),
       ("Phoenix", "AZ", "85001"), ("Tucson", "AZ", "85701"), ("Flagstaff", "AZ", "86001"),
       ("Little Rock", "AR", "72201"), ("Fayetteville", "AR", "72701"), ("Hot Springs", "AR", "71901"),
       ("Los Angeles", "CA", "90001"), ("San Francisco", "CA", "94102"), ("San Diego", "CA", "92101"),
       ("Denver", "CO", "80202"), ("Colorado Springs", "CO", "80903"), ("Boulder", "CO", "80301"),
       ("Bridgeport", "CT", "06604"), ("Hartford", "CT", "06103"), ("New Haven", "CT", "06510"),
       ("Wilmington", "DE", "19801"), ("Dover", "DE", "19901"), ("Newark", "DE", "19711"),
       ("Miami", "FL", "33101"), ("Orlando", "FL", "32801"), ("Tampa", "FL", "33602"),
       ("Atlanta", "GA", "30303"), ("Savannah", "GA", "31401"), ("Augusta", "GA", "30901"),
       ("Honolulu", "HI", "96813"), ("Hilo", "HI", "96720"), ("Kailua", "HI", "96734"),
       ("Boise", "ID", "83702"), ("Idaho Falls", "ID", "83402"), ("Pocatello", "ID", "83201"),
       ("Chicago", "IL", "60601"), ("Springfield", "IL", "62701"), ("Peoria", "IL", "61602"),
       ("Indianapolis", "IN", "46204"), ("Fort Wayne", "IN", "46802"), ("Evansville", "IN", "47708"),
       ("Des Moines", "IA", "50309"), ("Cedar Rapids", "IA", "52401"), ("Davenport", "IA", "52801"),
       ("Wichita", "KS", "67202"), ("Topeka", "KS", "66603"), ("Lawrence", "KS", "66044"),
       ("Louisville", "KY", "40202"), ("Lexington", "KY", "40507"), ("Bowling Green", "KY", "42101"),
       ("New Orleans", "LA", "70112"), ("Baton Rouge", "LA", "70802"), ("Shreveport", "LA", "71101"),
       ("Portland", "ME", "04101"), ("Bangor", "ME", "04401"), ("Lewiston", "ME", "04240"),
       ("Baltimore", "MD", "21201"), ("Annapolis", "MD", "21401"), ("Frederick", "MD", "21701"),
       ("Boston", "MA", "02108"), ("Worcester", "MA", "01608"), ("Springfield", "MA", "01103"),
       ("Detroit", "MI", "48226"), ("Grand Rapids", "MI", "49503"), ("Ann Arbor", "MI", "48104"),
       ("Minneapolis", "MN", "55401"), ("St. Paul", "MN", "55101"), ("Duluth", "MN", "55802"),
       ("Jackson", "MS", "39201"), ("Gulfport", "MS", "39501"), ("Hattiesburg", "MS", "39401"),
       ("Kansas City", "MO", "64106"), ("St. Louis", "MO", "63101"), ("Springfield", "MO", "65806"),
       ("Billings", "MT", "59101"), ("Missoula", "MT", "59801"), ("Bozeman", "MT", "59715"),
       ("Omaha", "NE", "68102"), ("Lincoln", "NE", "68508"), ("Bellevue", "NE", "68005"),
       ("Las Vegas", "NV", "89101"), ("Reno", "NV", "89501"), ("Carson City", "NV", "89701"),
       ("Manchester", "NH", "03101"), ("Nashua", "NH", "03060"), ("Concord", "NH", "03301"),
       ("Newark", "NJ", "07102"), ("Jersey City", "NJ", "07302"), ("Trenton", "NJ", "08608"),
       ("Albuquerque", "NM", "87102"), ("Santa Fe", "NM", "87501"), ("Las Cruces", "NM", "88001"),
       ("New York", "NY", "10001"), ("Buffalo", "NY", "14201"), ("Rochester", "NY", "14604"),
       ("Charlotte", "NC", "28202"), ("Raleigh", "NC", "27601"), ("Greensboro", "NC", "27401"),
       ("Fargo", "ND", "58102"), ("Bismarck", "ND", "58501"), ("Grand Forks", "ND", "58201"),
       ("Columbus", "OH", "43215"), ("Cleveland", "OH", "44114"), ("Cincinnati", "OH", "45202"),
       ("Oklahoma City", "OK", "73102"), ("Tulsa", "OK", "74103"), ("Norman", "OK", "73069"),
       ("Portland", "OR", "97201"), ("Eugene", "OR", "97401"), ("Salem", "OR", "97301"),
       ("Philadelphia", "PA", "19107"), ("Pittsburgh", "PA", "15222"), ("Allentown", "PA", "18101"),
       ("Providence", "RI", "02903"), ("Warwick", "RI", "02886"), ("Cranston", "RI", "02910"),
       ("Charleston", "SC", "29401"), ("Columbia", "SC", "29201"), ("Greenville", "SC", "29601"),
       ("Sioux Falls", "SD", "57104"), ("Rapid City", "SD", "57701"), ("Aberdeen", "SD", "57401"),
       ("Nashville", "TN", "37203"), ("Memphis", "TN", "38103"), ("Knoxville", "TN", "37902"),
       ("Houston", "TX", "77002"), ("Dallas", "TX", "75201"), ("Austin", "TX", "78701"),
       ("Salt Lake City", "UT", "84101"), ("Provo", "UT", "84601"), ("Ogden", "UT", "84401"),
       ("Burlington", "VT", "05401"), ("Montpelier", "VT", "05602"), ("Rutland", "VT", "05701"),
       ("Virginia Beach", "VA", "23451"), ("Richmond", "VA", "23219"), ("Norfolk", "VA", "23510"),
       ("Seattle", "WA", "98101"), ("Spokane", "WA", "99201"), ("Tacoma", "WA", "98402"),
       ("Charleston", "WV", "25301"), ("Huntington", "WV", "25701"), ("Morgantown", "WV", "26505"),
       ("Milwaukee", "WI", "53202"), ("Madison", "WI", "53703"), ("Green Bay", "WI", "54301"),
       ("Cheyenne", "WY", "82001"), ("Casper", "WY", "82601"), ("Laramie", "WY", "82070")
   };
   public Random _random;
   public CityStateZipGenerator(){
      _random = new();
   }

   public (System.String City, System.String State, System.String ZipCode) GetCityStateZip(){
      return CityStates[_random.Next(CityStates.Length)];
   }
}
