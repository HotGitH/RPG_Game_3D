using System;
using System.Collections;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace RPG.SceneManagment
{
    public class Portal : MonoBehaviour
    {
        enum DestinationIdentifier
        {
            A,B,C,D,E
        }
        // a default value for the level
        [SerializeField] int sceneToLoad = -1;

        //So the player will turn out of the portal at the spawn point 
        [SerializeField] Transform spawnPoint;

        [SerializeField] DestinationIdentifier destination;

        [SerializeField] float fadeOutTime = 0.5f;
        [SerializeField] float fadeInTime = 1f; 
        [SerializeField] float fadeWaitTime = 0.5f;
        private void OnTriggerEnter(Collider other)
        {
            // so no one other than the player will go threw a portal
            if(other.tag == "Player")
            {
                StartCoroutine(Transition());
            }
        }
        private IEnumerator Transition()
        {
            if (sceneToLoad < 0)
            {
                Debug.LogError(" need to uplad scene");
                yield break;
            }
            // making the transfer to the other scene
            transform.parent = null;
            DontDestroyOnLoad(gameObject);
            
            Fader fader = FindObjectOfType<Fader>();

            yield return fader.FadeOut(fadeOutTime);
            yield return SceneManager.LoadSceneAsync(sceneToLoad);

            // when we wanted to print the jump
            //print("Scene loaded");

            Portal otherPortal = GetOtherPortal();
            updatePlayer(otherPortal);

            yield return new WaitForSeconds(fadeWaitTime);
            yield return fader.FadeIn(fadeInTime);
            
            Destroy(gameObject);
        }

        private void updatePlayer(Portal otherPortal)
        {
            GameObject player = GameObject.FindWithTag("Player");
            // option a for solution that the player won't be in a wrong place because of the nav agent
            // player.GetComponent<NavMeshAgent>().enabled = false;
            //option b for nav agent not to mess up player potision after transport
            player.GetComponent<NavMeshAgent>().Warp(otherPortal.spawnPoint.position);
            
            // not needed after the  after option B
            // player.transform.position = otherPortal.spawnPoint.position;

            //the rotation does not intefere the warp
            player.transform.rotation = otherPortal.spawnPoint.rotation;
            //second part of poption a
            //player.GetComponent<NavMeshAgent>().enabled = true;
        }

        private Portal GetOtherPortal()
        {
            foreach (Portal portal in FindObjectsOfType<Portal>())
            {
                if (portal == this) continue;
                Debug.Log(portal.destination + " , " + destination);
                if (portal.destination != destination) continue;
                
                return portal;
            }
            return null;
        }
    }

}
