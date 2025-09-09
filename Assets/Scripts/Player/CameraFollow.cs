using UnityEngine;

namespace MrCloak.Player
{
    public class CameraFollow : MonoBehaviour
    {
        public GameObject target;
        public Vector3 offset = new Vector3(0,0,-1);
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            transform.position = target.transform.position + offset;
        }
    }
}
