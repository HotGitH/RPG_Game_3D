using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace RPG.Core
{
    public class FolowCamera : MonoBehaviour
    {
        // the target as a transform
        [Header("Target")]
        [SerializeField] Transform target;
        // the offset as a vector
        public Vector3 offset;

        void LateUpdate()
        {
            // position the camera at a offset from the player but follow him
            transform.position = target.position + offset;
        }
    }
}
