using UnityEngine;

namespace SoulOfTheRelic
{
    [CreateAssetMenu(fileName = "LevelConfig", menuName = "Sin Tamer/Level Config")]
    public class LevelConfigSO : ScriptableObject
    {
        [Header("Level Identity")]
        public string levelCode;
        public string levelName;
        public int chapter = 1;
        public int phase = 1;
        public SinType sinType = SinType.Sloth;
        public string bossId = "";
        public bool isSinMachineBoss = false;

        [Header("Turn Budget & Grid")]
        public int maxTurns = 30;
        public int parMoves = 28;
        public int width = 9;
        public int height = 7;

        [Header("Visual Backdrop")]
        public Sprite backdropSprite;

        [Header("ASCII Tile Layout")]
        [TextArea(1, 3)]
        public string[] layout;
    }
}
