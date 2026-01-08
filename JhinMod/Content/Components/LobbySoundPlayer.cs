using JhinMod.Modules;
using System;
using System.Collections.Generic;
using System.Text;
using Unity;
using UnityEngine;

namespace JhinMod.Content.Components
{
    public class LobbySoundPlayer : MonoBehaviour
    {
        private uint soundUID;

        private void OnEnable()
        {
            Invoke("PlaySelectSound", 0.1f);
        }

        private void PlaySelectSound()
        {
            soundUID = Helpers.PlaySound("RecallOut", gameObject, skinName: "Jhin");
        }

        private void OnDestroy()
        {
            if ( soundUID != AkSoundEngine.AK_INVALID_PLAYING_ID )
            {
                AkSoundEngine.StopPlayingID( soundUID );
            }
        }
    }
}
