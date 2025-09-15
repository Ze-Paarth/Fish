// BabyFishCtrl

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.GraphicsBuffer;
using UnityEngine.SceneManagement;

public class BabyFishCtrl : MonoBehaviour
{
    
    public Vector3 target;
    public int fishPos;
    public float yPos;
    public float change;
    public GameObject mommyFish;
    public GameObject food;
    public int state;


    // Start is called before the first frame update
    void Start()
    {
        this.GetComponent<MeshRenderer>().material.color = mommyFish.GetComponent<MeshRenderer>().material.color;
        this.GetComponent<BoxCollider>().enabled = false;
        yPos = this.transform.position.y;
    }

    // Update is called once per frame  
    void Update()
    {
        if (state == 0 && mommyFish.GetComponent<FishCtrl>().state == 0)
        {
            target = mommyFish.GetComponent<FishCtrl>().fishList[fishPos - 1].transform.position;
            if (target - this.transform.position != new Vector3(0, 0, 0))
            {
                this.transform.rotation = Quaternion.LookRotation(target - this.transform.position);
            }
            if (Vector3.Distance(this.transform.position, target) > 1 || ((fishPos != 1) && (Vector3.Distance(this.transform.position, target) > 0.5f)))
            {
                this.transform.position = Vector3.MoveTowards(this.transform.position, target, 3 * Time.deltaTime);
            }
            this.transform.position = new Vector3(this.transform.position.x, yPos, this.transform.position.z);
            if (this.transform.position.y > 0.3f)
            {
                change = -Time.deltaTime;
            }
            else if (this.transform.position.y < -0.3f)
            {
                change = Time.deltaTime;
            }
            yPos += change;
            if (Vector3.Distance(this.transform.position, target) < 1 && this.GetComponent<BoxCollider>().enabled == false)
            {
                this.GetComponent<BoxCollider>().enabled = true;
            }
        }
    }
    public void die()
    {
        this.GetComponent<Rigidbody>().useGravity = true;
        this.GetComponent<Rigidbody>().velocity = new Vector3(Random.Range(-5f, 5f), 10f, Random.Range(-5f, 5f));
        this.GetComponent<AudioSource>().Play();
        state += 1;
        Destroy(this.gameObject, 3);
    }
    public void OnTriggerEnter(Collider collide)
    {
        if ((collide.tag == "SeaBed") && (state == 2))
        {
            GameObject.Find("Food Generator").GetComponent<FoodGenerator>().GenerateArg(this.transform.position.x, this.transform.position.z);
            Destroy(this.gameObject);
        }
    }
}
////////////////////////////////////////////////////////////////////////////
