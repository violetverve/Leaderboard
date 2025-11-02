using UnityEngine;
using System.Collections.Generic;

namespace LeaderboardProject.StaticData
{
    [CreateAssetMenu(fileName = "Static Data/Popup Static Data", menuName = "PopupStaticData")]
    public class PopupStaticData : ScriptableObject
    {
        public List<PopupConfig> Popups;
    }
}