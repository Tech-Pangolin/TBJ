using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BigJoker
{
    public class BotPlayer : MonoBehaviour
    {
        [SerializeField] int mPlaceBid;
        public int PlaceBid => mPlaceBid;

        public void SetBid(int val) { mPlaceBid = val; }
    }
}
