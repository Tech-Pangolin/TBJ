using UnityEngine;

namespace BigJoker.Data
{
    public class ProfileData
    {
        public static ProfileData Instance { get; private set; }

        public string Email { get; set; }
        public string UserName { get; set; }
        public string UserId { get; set; }
        public string PhoneNo { get; set; }
        public Sprite ProfilePic { get; set; }

        public static void Create()
        {
            Instance = new ProfileData();
        }

        public static void Delete()
        {
            Instance = null;
        }
    }
}