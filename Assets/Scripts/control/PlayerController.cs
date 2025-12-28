using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using RPG.Movement;
using System;
using RPG.Combat;
using RPG.Core;

namespace RPG.Control
{
    public class PlayerController : MonoBehaviour
    {
        Health health;
        private void Start()
        {
            health = GetComponent<Health>();
        }
        private void Update()
        {
            if (health.IsDead()) return;
            // fights if it you pressed on a target that has a combat target on it
            if (InteractWithCombat()) return;
            // if you did not fight and pressed not out of bounce you move 
            if (InteractWithMovement()) return;
        }

        private bool InteractWithCombat()
        {
            // what the ray hits gets stored in the array
            RaycastHit[] hits = Physics.RaycastAll(GetMouseRay());
            //for each hit it checks if it is a target
            
            foreach (RaycastHit hit in hits)
            {
                print(hit);
                // it knows that it is a target if it finds a combat target
                //GameObject target = hit.transform.GetComponent<GameObject>();

                CombatTarget target = hit.transform.GetComponent<CombatTarget>();
                print(target);
                //make sure it is not empty
                if (target == null) continue;
                
                // if get can't attack is true, it
                if (!GetComponent<Fighter>().CanAttack(target.gameObject))
                { 
                    //continue goes immediatly to the next foreach
                    continue;
                }

                //if it did not go out it checks if the mouse is pressed
                if (Input.GetMouseButton(0) )
                {
                    //it attacks the target from the fighter
                    GetComponent<Fighter>().Attack(target);
                }
                return true;
                   
            }
            return false;
        }

        private bool InteractWithMovement()
        {
            RaycastHit hit;
            //if what it hits is not out
            bool hasHit = Physics.Raycast(GetMouseRay(), out hit);
            if (hasHit)
            {
                if (Input.GetMouseButton(0))
                {
                    // moving without attack using the mover
                    GetComponent<Mover>().StartMoveAction(hit.point,1f);
                }
                return true;  
            }
            return false;
        }

        private static Ray GetMouseRay()
        {
            return Camera.main.ScreenPointToRay(Input.mousePosition);
        }
    }
}
