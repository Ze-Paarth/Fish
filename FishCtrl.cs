// FishCtrl

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class FishCtrl : MonoBehaviour
{

    public float forward;
    public float turn;
    public List<GameObject> fishList;
    public GameObject babyFish;
    public int state;  // 0 = Alive, 1 = Just killed, 2 = All of the baby fish started getting killed, 3 = all of the baby fish are killed
    public GameObject target;
    public AudioClip deathClip;
    public AudioClip eatClip;
    public int ID;
    public float targetDistance;
    public GameObject possibleTarget;
    public int length;
    public float turnLength;
    public GameObject currentBaby;
    public GameObject GameOverScene;


    // Start is called before the first frame update
    void Start()
    {
        fishList.Add(this.gameObject);
    }

    // Update is called once per frame
    void Update()   
    {
        if (state == 0)
        {
            FishMovement();
        }
        if (state == 1)
        {
            state = 2;
            StartCoroutine(FishDeath());
        }
    }

    public void FishMovement()
    {
        this.GetComponent<Rigidbody>().velocity = transform.forward * forward;
        if (SceneManager.GetActiveScene().name != "MenuScene" && ID == 0)
        {
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                this.transform.localEulerAngles = new Vector3(0, this.transform.localEulerAngles.y - turn * Time.deltaTime, 0);
            }
            else if (Input.GetKey(KeyCode.RightArrow))
            {
                this.transform.localEulerAngles = new Vector3(0, this.transform.localEulerAngles.y + turn * Time.deltaTime, 0);
            }
            if (Input.GetKeyDown(KeyCode.Space) && fishList.Count > 1)
            {
                StartCoroutine(SpeedBoost());
                fishList[fishList.Count - 1].GetComponent<BabyFishCtrl>().die();
                fishList[fishList.Count - 1].GetComponent<BabyFishCtrl>().state += 1;
                fishList.RemoveAt(fishList.Count - 1);
            }
        }
        else
        {
            AutoNavigate();
        }
    }
    public void AutoNavigate()
    {
        if ((this.transform.Find("RangeDetector").GetComponent<RangeDetectorScript>().inRange) & (turnLength < 10f))
        {
            transform.Rotate(0f, Time.deltaTime * 200, 0f);
            turnLength += Time.deltaTime;
        }
        else if (GameObject.Find("Food Generator").GetComponent<FoodGenerator>().positions.Contains(target)) 
        {
            this.transform.rotation = Quaternion.RotateTowards(this.transform.rotation, Quaternion.LookRotation(target.transform.position - this.transform.position), Time.deltaTime * 200);
        }
        else if (GameObject.Find("Food Generator").GetComponent<FoodGenerator>().positions.Count > 0)
        {
            target = GameObject.Find("Food Generator").GetComponent<FoodGenerator>().positions[0];
            for (int i = 0; i < GameObject.Find("Food Generator").GetComponent<FoodGenerator>().positions.Count; i++)
            {
                targetDistance = Vector3.Distance(target.transform.position, this.transform.position);
                possibleTarget = GameObject.Find("Food Generator").GetComponent<FoodGenerator>().positions[i];
                if (Vector3.Distance(possibleTarget.transform.position, this.transform.position) > targetDistance && SceneManager.GetActiveScene().name == "MenuScene")
                {
                    target = possibleTarget;
                }
                if (Vector3.Distance(possibleTarget.transform.position, this.transform.position) < targetDistance && Vector3.Distance(possibleTarget.transform.position, this.transform.position) >= 2.5f && SceneManager.GetActiveScene().name == "MultiPlayer")
                {
                    target = possibleTarget;
                }
            }
            turnLength = 0f;
        }
    }
    

    public void OnTriggerEnter(Collider collide)
    {
        if ((collide.tag == "Food") && (state == 0))
        {
            GameObject.Find("Food Generator").GetComponent<FoodGenerator>().positions.Remove(collide.gameObject);
            Destroy(collide.gameObject);
            GameObject.Find("Manager").GetComponent<ManagerScript>().increaseScore();
            if (SceneManager.GetActiveScene().name == "MultiPlayer")
            {
                fishList.Add(Instantiate(babyFish, new Vector3(this.transform.position.x, 2, this.transform.position.z), this.transform.rotation));
                fishList[fishList.Count - 1].GetComponent<BabyFishCtrl>().fishPos = fishList.Count - 1;
                fishList[fishList.Count - 1].GetComponent<BabyFishCtrl>().mommyFish = this.gameObject;
            }
            else
            {
                fishList.Add(Instantiate(babyFish, new Vector3(0, 0, 0), this.transform.rotation));
                fishList[fishList.Count - 1].GetComponent<BabyFishCtrl>().fishPos = fishList.Count - 1;
                fishList[fishList.Count - 1].GetComponent<BabyFishCtrl>().mommyFish = this.gameObject;
            }
            if (ID == 0)
            {
                GetComponent<AudioSource>().PlayOneShot(eatClip);
            }

        }
        if (collide.tag == "Death")
        {
            UpdateState();
        }
        if (collide.tag == "BabyFish")
        {
            if (PlayerPrefs.GetString("gameMode") == "SinglePlayer" || (collide.gameObject.GetComponent<BabyFishCtrl>().mommyFish != this.gameObject) && (collide.gameObject.GetComponent<BabyFishCtrl>().mommyFish.GetComponent<FishCtrl>().state == 0))
            {
                UpdateState();
            }
        }
        if (collide.tag == "MommyFish")
        {
            if (collide.gameObject.GetComponent<FishCtrl>().state == 0) // Check if the enemy fish is dead or not
            {
                UpdateState();
            }
        }
    }

    public void UpdateState()
    {
        
        if (state == 0)
        {    
            if (ID == 0)
            {
                GetComponent<AudioSource>().PlayOneShot(deathClip);
            }
            state = 1;
        }
    }
    IEnumerator Respawn()
    {
        //ID == 0 : this is player fish
        if (ID == 0 || SceneManager.GetActiveScene().name == "MenuScene")
        {
            yield return new WaitForSeconds(3);
            if (SceneManager.GetActiveScene().name != "MenuScene")
            {
                GameOverScene.SetActive(true);
                Time.timeScale = 0;
            }

            //respawn back to the middle
            this.transform.position = new Vector3(0, 0, 0);
            state = 0;
        }
        //AI fish
        else
        {
            yield return new WaitForSeconds(3);
            GameObject.Find("Food Generator").GetComponent<FoodGenerator>().GenerateArg(this.transform.position.x, this.transform.position.z);
            Destroy(this.gameObject);
            GameObject.Find("Manager").GetComponent<ManagerScript>().fishLeft -= 1;
        }
        
    }

    IEnumerator FishDeath()
    {
        this.GetComponent<Rigidbody>().velocity = new Vector3(0, 0, 0);   
        length = fishList.Count; 
        for (int i = 1; i < length; i++)
        {
            currentBaby = fishList[1];
            currentBaby.GetComponent<BabyFishCtrl>().die();
            fishList.RemoveAt(1);
            currentBaby.GetComponent<BabyFishCtrl>().state += 1;
            yield return new WaitForSeconds(0.05f);
        }
        GameObject.Find("Manager").GetComponent<ManagerScript>().score = 0;
        StartCoroutine(Respawn());
    }

    IEnumerator SpeedBoost()
    {
        forward = 6;
        yield return new WaitForSeconds(1f);
        forward = 3;
    }
} 
////////////////////////////////////////////////////////////////////////////
