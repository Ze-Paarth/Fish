    // FoodControl

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodControl : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    public void Update()
    {
        if (this.transform.position.y < 0)
        {
            this.transform.position = Vector3.MoveTowards(this.transform.position, new Vector3(this.transform.position.x, 0, this.transform.position.z), Time.deltaTime);
            this.transform.localScale = new Vector3(this.transform.localScale.x + Time.deltaTime / 2, this.transform.localScale.y + Time.deltaTime / 2, this.transform.localScale.z + Time.deltaTime / 2);
        }
    }
}
////////////////////////////////////////////////////////////////////////////
