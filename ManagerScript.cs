// ManagerScript

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ManagerScript : MonoBehaviour
{

    public int score = 0;
    public int highScore;
    public GameObject scoreText;
    public GameObject highScoreText;
    public string gameMode;
    public GameObject AIFish;
    public float spawnX;
    public float spawnZ;
    public float originDistance;
    public GameObject MommyFish;
    public List<Color> Colors;
    public List<Color> AllColors;
    public int fishLeft;
    public GameObject VictoryScene;
    public int colorChoice;
    public List<GameObject> BabyFishes;
    public GameObject AIFish1;
    public GameObject AIFish2;
    public GameObject AIFish3;
    public int length;
    public GameObject currentBaby;

    // Start is called before the first frame update
    void Start()
    {  
        if (SceneManager.GetActiveScene().name == "MenuScene")
        {
            PlayerPrefs.SetString("gameMode", "SinglePlayer");
        }
        highScore = PlayerPrefs.GetInt("highScore", 0); 
        GameObject.Find("MommyFish").GetComponent<MeshRenderer>().material.color = Colors[PlayerPrefs.GetInt("chosen", 0)];
        Colors.RemoveAt(PlayerPrefs.GetInt("chosen", 0));
        if (SceneManager.GetActiveScene().name == "SinglePlayer")
        {
            highScoreText.GetComponent<Text>().text = "High Score: " + highScore.ToString();
        }
        else if (SceneManager.GetActiveScene().name == "MultiPlayer")
        {
            fishLeft = 10;
            for (int i = 1; i < 10; i++)
            {
                findRandomSpawn();
                AIFish = Instantiate(MommyFish, new Vector3(spawnX, 0, spawnZ), this.transform.rotation);
                AIFish.transform.Find("RangeDetector").GetComponent<RangeDetectorScript>().Fish = AIFish;
                AIFish.GetComponent<FishCtrl>().ID = i;
                colorChoice = Random.Range(0, Colors.Count);
                AIFish.GetComponent<MeshRenderer>().material.color = Colors[colorChoice];
                Colors.RemoveAt(colorChoice);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (fishLeft == 1)
        {
            VictoryScene.SetActive(true);
            Time.timeScale = 0;
        }
    }


    public void SinglePlayer()
    {
        
        if (PlayerPrefs.GetString("gameMode") == "MultiPlayer")
        {
            //Destroy all babyfish and mother fish of AI1
            length = AIFish1.GetComponent<FishCtrl>().fishList.Count;
            if (length > 1)
            {
                for (int a = length - 1; a > 0; a--)  //Destroy all fish on the map before switching to single player mode on menu
                {
                    currentBaby = AIFish1.GetComponent<FishCtrl>().fishList[a];
                    AIFish1.GetComponent<FishCtrl>().fishList.RemoveAt(a);
                    Destroy(currentBaby);
                }
            }
            Destroy(AIFish1);

            //Destroy all babyfish and mother fish of AI2
            length = AIFish2.GetComponent<FishCtrl>().fishList.Count;
            if (length > 1)
            {
                for (int a = length - 1; a > 0; a--)
                {
                    currentBaby = AIFish2.GetComponent<FishCtrl>().fishList[a];
                    AIFish2.GetComponent<FishCtrl>().fishList.RemoveAt(a);
                    Destroy(currentBaby);
                }
            }
            Destroy(AIFish2);

            //Destroy all babyfish and mother fish of AI3
            length = AIFish3.GetComponent<FishCtrl>().fishList.Count;
            if (length > 1)
            {
                for (int a = length - 1; a > 0; a--)
                {
                    currentBaby = AIFish3.GetComponent<FishCtrl>().fishList[a];
                    AIFish3.GetComponent<FishCtrl>().fishList.RemoveAt(a);
                    Destroy(currentBaby);
                }
            }
            Destroy(AIFish3);
            AIFish = Instantiate(MommyFish, new Vector3(0, 0, 0), this.transform.rotation);
            AIFish.transform.Find("RangeDetector").GetComponent<RangeDetectorScript>().Fish = AIFish;
        }
        GameObject.Find("PlayButton").GetComponent<Button>().interactable = true;
        PlayerPrefs.SetString("gameMode", "SinglePlayer");
    }

    public void MultiPlayer()
    {
        if (PlayerPrefs.GetString("gameMode") != "MultiPlayer")
        {
            GameObject.Find("PlayButton").GetComponent<Button>().interactable = true;
            PlayerPrefs.SetString("gameMode", "MultiPlayer");
            length = AIFish.GetComponent<FishCtrl>().fishList.Count;
            if (length > 1)
            {
                for (int a = length - 1; a > 0; a--)
                {   
                    currentBaby = AIFish.GetComponent<FishCtrl>().fishList[a];
                    AIFish.GetComponent<FishCtrl>().fishList.RemoveAt(a);
                    Destroy(currentBaby);
                }
            }
            Destroy(AIFish);
            Colors = new List<Color>(AllColors);
            findRandomSpawn();
            AIFish1 = Instantiate(MommyFish, new Vector3(spawnX, 0, spawnZ), this.transform.rotation);
            AIFish1.transform.Find("RangeDetector").GetComponent<RangeDetectorScript>().Fish = AIFish1;
            AIFish1.GetComponent<FishCtrl>().ID = 1;
            colorChoice = Random.Range(0, Colors.Count);
            AIFish1.GetComponent<MeshRenderer>().material.color = Colors[colorChoice];
            Colors.RemoveAt(colorChoice);
            findRandomSpawn();
            AIFish2 = Instantiate(MommyFish, new Vector3(spawnX, 0, spawnZ), this.transform.rotation);
            AIFish2.transform.Find("RangeDetector").GetComponent<RangeDetectorScript>().Fish = AIFish2;
            AIFish2.GetComponent<FishCtrl>().ID = 2;
            colorChoice = Random.Range(0, Colors.Count);
            AIFish2.GetComponent<MeshRenderer>().material.color = Colors[colorChoice];
            Colors.RemoveAt(colorChoice);
            findRandomSpawn();
            AIFish3 = Instantiate(MommyFish, new Vector3(spawnX, 0, spawnZ), this.transform.rotation);
            AIFish3.transform.Find("RangeDetector").GetComponent<RangeDetectorScript>().Fish = AIFish3;
            AIFish3.GetComponent<FishCtrl>().ID = 3;
            colorChoice = Random.Range(0, Colors.Count);
            AIFish3.GetComponent<MeshRenderer>().material.color = Colors[colorChoice];
            Colors.RemoveAt(colorChoice);
        }
    }
    
    public void Replay()
    {
        fishLeft = 10;
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void MainMenu()
    {
        fishLeft = 10;
        Time.timeScale = 1;
        SceneManager.LoadScene("MenuScene");
    }

    public void increaseScore()
    {
        score += 1;
        if (SceneManager.GetActiveScene().name == "SinglePlayer")
        {
            scoreText.GetComponent<Text>().text = "Score: " + score.ToString();
            if (score > highScore && SceneManager.GetActiveScene().name == "SinglePlayer")
            {
                PlayerPrefs.SetInt("highScore", score);
            }
        }
    }

    public void findRandomSpawn()
    {
        if (SceneManager.GetActiveScene().name == "MultiPlayer")
        {
            originDistance = Random.Range(5f, 30f);    
        }
        else
        {
            originDistance = Random.Range(5f, 6f);
        }
        spawnX = Random.Range(originDistance * -1f, originDistance);
        if (Random.Range(1, 3) == 1)
        {
            spawnZ = Mathf.Sqrt(Mathf.Pow(originDistance, 2) - Mathf.Pow(spawnX, 2));
        }
        else
        {
            spawnZ = Mathf.Sqrt(Mathf.Pow(originDistance, 2) - Mathf.Pow(spawnX, 2)) * -1f;
        }
    }
}
////////////////////////////////////////////////////////////////////////////
