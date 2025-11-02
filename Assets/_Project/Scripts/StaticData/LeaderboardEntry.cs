using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace LeaderboardProject.StaticData
{
    [System.Serializable]
    public class LeaderboardEntry
    {
        public string Name;
        public int Score;
        public string Avatar;
        [JsonConverter(typeof(StringEnumConverter))]
        public LeaderboardItemType Type;
        public int Rank;
    }
}