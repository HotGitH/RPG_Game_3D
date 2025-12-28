using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace RPG.SceneManagment
{
    public class Fader : MonoBehaviour
    {
        CanvasGroup canvasGroup;

        private void Start()
        {
            canvasGroup= GetComponent<CanvasGroup>();
            //called fadeoutin that was used to show the fader 
           // StartCoroutine(FadeOutIn());
            
        }
        // fadeoutin was used to show the fader 
        /*IEnumerator FadeOutIn()
        {
            yield return FadeOut(3f);
            print("faded out");
            StartCoroutine(FadeIn(1f));
            print("faded in");
        }
        */
        public IEnumerator FadeOut(float time)
        {
            while (canvasGroup.alpha < 1) // alpa is not 1
            {
                //movig alpha towards 1
                canvasGroup.alpha += Time.deltaTime/time;
                yield return null;
            }
        }

        public IEnumerator FadeIn(float time)
        {
            while (canvasGroup.alpha > 0) // alpa is not 1
            {
                //movig alpha towards 1
                canvasGroup.alpha -= Time.deltaTime / time;
                yield return null;
            }
        }
    }
}
