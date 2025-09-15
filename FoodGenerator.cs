// FoodGenerator

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FoodGenerator : MonoBehaviour
{
	public int starting;
	public GameObject food;
	public float interval;
	public List<GameObject> positions;
	public float xPosition;
	public float zPosition;

	// Start is called before the first frame update
	void Start()
	{
		if (SceneManager.GetActiveScene().name == "MultiPlayer")
		{
			starting = 25;
			interval = 0.1f;
		}
		for (int i = 0; i < starting; i++)
		{
			Generate();
		}
		InvokeRepeating("Generate", interval, interval);
	}

	// Update is called once per frame
	void Update()
	{
		
	}

	public void Generate()
	{
		if (SceneManager.GetActiveScene().name == "MultiPlayer")
		{
			xPosition = Random.Range(-30f, 30f);
			zPosition = Random.Range(-30f, 30f);
		}
		else
		{
			xPosition = Random.Range(-6f, 6f);
			zPosition = Random.Range(-6f, 6f);
		}		
		GenerateArg(xPosition, zPosition);
	}

	public void GenerateArg(float xPos, float zPos)
	{
		positions.Add(Instantiate(food, new Vector3(xPos, -1, zPos), this.transform.rotation));
	}
}
////////////////////////////////////////////////////////////////////////////
