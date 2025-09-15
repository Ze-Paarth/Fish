// RangeDetectorScript

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RangeDetectorScript : MonoBehaviour
{
    public GameObject Fish;
    public bool inRange = false;
    public GameObject otherFish;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnTriggerStay(Collider collide)
    {
        if (collide.tag == "MommyFish")
        {
            if ((collide.gameObject != Fish) && (Fish != null) && (collide.gameObject.GetComponent<FishCtrl>().state == 0))
            {
                otherFish = collide.gameObject;
                inRange = true;
            }
        }
        else if (collide.tag == "BabyFish")
        {
            if ((collide.GetComponent<BabyFishCtrl>().mommyFish != Fish) && (collide.gameObject.GetComponent<BabyFishCtrl>().mommyFish.GetComponent<FishCtrl>().state == 0))
            {
                otherFish = collide.gameObject;
                inRange = true;
            }
        }
    }

    public void OnTriggerExit(Collider collide)
    {
        if (collide.tag == "MommyFish")
        {
            if (collide.gameObject != Fish)
            {
                inRange = false;
            }
        }
        else if (collide.tag == "BabyFish")
        {
            if (collide.GetComponent<BabyFishCtrl>().mommyFish != Fish)
            {
                inRange = false;
            }
        }
    }
}
////////////////////////////////////////////////////////////////////////////
