using UnityEngine;

namespace RPG.Core
{
    public class Health : MonoBehaviour
    {
        //defualt healthpoint for anyone using health 
        [SerializeField] float healthPoints = 100f;

        // you start as not dead
        bool isDead= false;
        
        public bool IsDead()
        {
            return isDead;
        }

        public void TakeDamage(float damage)
        {
            //takes this charecter healthpoint  
            healthPoints = Mathf.Max(healthPoints - damage, 0);
            print(healthPoints);

            // checks when charecter using the healthpoints has run oput of them and is not allready dead
            if (healthPoints == 0)
            {
                // activate the die animation
                Die();
            }
        }

        private void Die()
        {
            if (isDead) return;

            GetComponent<Animator>().SetTrigger("die");
            //once you die isdead is true
            isDead = true;
            GetComponent<ActionSchedular>().CancelCurrentAction();
        }
    }
}
