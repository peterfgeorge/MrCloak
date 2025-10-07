using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MrCloak.Journal
{
    public class Journal : MonoBehaviour
    {
        private static readonly int           CurrentPageData = Shader.PropertyToID("_CurrentPageData");
        private static readonly int           NextPageData    = Shader.PropertyToID("_NextPageData");
        public                  Image         journalImage;
        public                  RenderTexture journalCanvasRenderTexture;
        public                  float         animationDuration = 0.3f;
        private                 Material      _journalMaterial;
        private                 Animator      _animator;
        private                 Coroutine     _flipPageCoroutine;
        
        private void Awake()
        {
            _journalMaterial      = Instantiate(journalImage.material);
            journalImage.material = _journalMaterial;
            _animator             = GetComponent<Animator>();
        }

        public IEnumerator FlipPage(Texture2D nextPage)
        {
            _journalMaterial.SetTexture(NextPageData, nextPage);
            _animator.Play("Flip");
            yield return new WaitForSeconds(animationDuration);
            _journalMaterial.SetTexture(CurrentPageData, nextPage);
        }
    }
}