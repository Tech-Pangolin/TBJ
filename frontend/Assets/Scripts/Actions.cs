using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BigJoker
{
    namespace Actions
    {
        public static class Act
        {
            public static Action BotPlayAction;
            public static Action<int> BotBetAction;
            public static Action GoingToGamePlay;
        }
    }

    namespace Store
    {
        public static class Memory
        {
            public static bool isPlayWithBot;
            public static bool isOrder; 
            public static List<int> botIndexList = new List<int>();
        }
    }
}
