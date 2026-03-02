using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Utility
{
    public class StartUpController : MonoBehaviour
    {
        IStartUpObject[] startUpObjects;

        // Use this for initialization
        void Start()
        {
            startUpObjects = GetComponentsInChildren<IStartUpObject>();

            foreach(IStartUpObject obj in startUpObjects)
            {
                obj.OnStartUp();
            }
        } 

        
    }
}