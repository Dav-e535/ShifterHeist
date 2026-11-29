using System;
using UnityEngine;

public class Papers : MonoBehaviour
{
    private GameManager gameManager;
    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void PutPaperaOnTable()
    {
        GetComponent<SpriteRenderer>().color = new Color(1,1,1,1);
        gameManager.papersOnTable = true;
    }
}
