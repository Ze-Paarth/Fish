// SelectionCtrl

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectionCtrl : MonoBehaviour
{

    public List<Color> Colors;
    public int ColorChoice;
    public Sprite three;
    public Sprite two;
    public Sprite one;
    public GameObject countdown;
    public AudioClip threeClip;
    public AudioClip twoClip;
    public AudioClip oneClip;
    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, 40f * Time.deltaTime, 0f);
        this.GetComponent<MeshRenderer>().material.color = Colors[ColorChoice];
    }

    public void Left()
    {
        if (ColorChoice > 0)
        {
            ColorChoice -= 1;
        }
        else
        {
            ColorChoice = 9;
        }
    }

    public void Right()
    {
        if (ColorChoice < 9)
        {
            ColorChoice += 1;
        }
        else
        {
            ColorChoice = 0;
        }
    }

    public void StartCall()
    {
        StartCoroutine("StartButton");
    }
    public IEnumerator StartButton()
    {
        GameObject.Find("Left Arrow").GetComponent<Button>().interactable = false;
        GameObject.Find("Right Arrow").GetComponent<Button>().interactable = false;
        GameObject.Find("Start").GetComponent<Button>().interactable = false;
        countdown.SetActive(true);
        countdown.GetComponent<Image>().sprite = three;
        GetComponent<AudioSource>().PlayOneShot(threeClip);
        yield return new WaitForSeconds(1f);
        countdown.GetComponent<Image>().sprite = two;
        GetComponent<AudioSource>().PlayOneShot(twoClip);
        yield return new WaitForSeconds(1f);
        countdown.GetComponent<Image>().sprite = one;
        GetComponent<AudioSource>().PlayOneShot(oneClip);
        yield return new WaitForSeconds(1f);
        PlayerPrefs.SetInt("chosen", ColorChoice);
        SceneManager.LoadScene(PlayerPrefs.GetString("gameMode"));
    }
}
////////////////////////////////////////////////////////////////////////////
