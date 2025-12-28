using RPG.Core;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AI;

namespace RPG.Movement
{
    public class Mover : MonoBehaviour ,IAction
    {
        //[Header("Target")]  //to use this you need to put the target object on this input
        //[SerializeField] Transform target;
        // Start is called before the first frame update
        // a ray that will be used to send the movement to the place you pointed at the terrain
        //Ray lastRay;

        //using the nav mesh agent to move the charchter
        NavMeshAgent navMeshAgent;
        Health health;
        [SerializeField] float maxSpeed = 6f;

        private void Start()
        {
            //connects the nav to this charecter
            navMeshAgent= GetComponent<NavMeshAgent>();
            health= GetComponent<Health>();
        }

        void Update()
        {
            navMeshAgent.enabled = !health.IsDead();
            // according to the movement the animator changes
            UpdateAnimator();
        }

        public void StartMoveAction(Vector3 destination, float speedFraction)
        {
            GetComponent<ActionSchedular>().StartAction(this);
            MoveTo(destination, speedFraction);
        }

        public void MoveTo(Vector3 destination, float speedFraction)
        {
            navMeshAgent.destination = destination;
            navMeshAgent.speed = maxSpeed * Mathf.Clamp01(speedFraction);
            navMeshAgent.isStopped = false;
        }
        //shows a white line from the camera to the point you choose with the left line    
        //lastRay = Camera.main.ScreenPointToRay(Input.mousePosition);
        //used for learning purpose - can be used as laser//Debug.DrawRay(lastRay.origin, lastRay.direction * 100);
        //GetComponent<NavMeshAgent>().destination = target.position;
        public void Cancel()
        {
            navMeshAgent.isStopped = true;
        }

        private void UpdateAnimator()
        {
            // the animator is operated by the velocity of the nav and translated to the animation forwardSpeed blend
            Vector3 velocity = navMeshAgent.velocity;
            Vector3 localVelocity = transform.InverseTransformDirection(velocity);
            float speed = localVelocity.z;
            GetComponent<Animator>().SetFloat("forwardSpeed", speed);
        }


    }

}