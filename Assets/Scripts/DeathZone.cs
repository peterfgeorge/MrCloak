using System.Collections;
using MoreMountains.Feedbacks;
using MoreMountains.Tools;
using UnityEngine;

namespace MrCloak
{
    public class DeathZone : MonoBehaviour
    {
        public Transform player;
        public MMF_Player respawnFeedback;
        public MMF_Player deathFeedback;
        private Coroutine _deathCoroutine;
        private bool _deathAnimation;
    
        private void OnTriggerEnter2D(Collider2D other)
        {
            //Begin death sequence and death respawn timeout
            if (_deathAnimation) return;
            if (!deathFeedback.IsPlaying)
            {
                deathFeedback.PlayFeedbacks();
                _deathCoroutine = StartCoroutine(DeathTimer());
            }
        }

        private IEnumerator DeathTimer()
        {
            yield return new WaitForSeconds(2f);
            _deathAnimation = true;
            yield return new WaitForSeconds(0.4f);
            player.transform.position = Vector3.zero;
            yield return null;
            _deathAnimation = false;
            respawnFeedback.PlayFeedbacks(Vector3.zero);
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            //Prevent death if not dying, stop effects, stop death timeout, restore music
            if (_deathAnimation) return;
            StopCoroutine(_deathCoroutine);
            if (deathFeedback.IsPlaying)
            {
                deathFeedback.StopFeedbacks();
                MMSoundManager.Current.FadeTrack(MMSoundManager.MMSoundManagerTracks.Music, 0.5f);
            }
        }
    }
}
