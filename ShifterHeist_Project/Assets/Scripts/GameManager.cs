using UnityEngine;

public class GameManager : MonoBehaviour
{
    public bool keycardGet = false, serverPuzzleSolved = false, papersget = false, printedpapers = false, papersOnTable=false;
    public GameObject firstDoor, seconddoor, managerdoor, screen, player, managerCEO, finalDoor;
    public GameObject[] servers; 
    public int serverorder = 0;
    public int[] theOrder;
    public bool everythingCorrectServer;
    public Sprite screenEmpty, screenLocked, screenUnlocked;
    void Start()
    {
        everythingCorrectServer = true;
        player = GameObject.Find("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if(keycardGet == true)
        {
            firstDoor.GetComponent<BoxCollider2D>().isTrigger = true;
        }
        if (player.GetComponent<PlayerController>().isAgentHuman)
        {
            managerdoor.GetComponent<BoxCollider2D>().isTrigger = true;
        }
        else
        {
            managerdoor.GetComponent<BoxCollider2D>().isTrigger = false;
        }
        if (player.GetComponent<PlayerController>().isCEOHuman)
        {
            finalDoor.GetComponent<BoxCollider2D>().isTrigger = true;
        }
        else
        {
            finalDoor.GetComponent<BoxCollider2D>().isTrigger = false;
        }
        if(papersOnTable == true)
        {
            managerCEO.GetComponent<CEOmanagerNPC>().completedTask=true;
        }
    }
    public void ActivateProgressPoint(GameObject gObject)
    {
        if(gObject.GetComponent<Usable>().inCodeTag == "KeyCard")
        {
            keycardGet = true;
        }
        if(gObject.GetComponent<Usable>().inCodeTag == "Papers")
        {
            papersget = true;
        }
        if(gObject.GetComponent<Usable>().inCodeTag == "Printer"&&papersget)
        {
            papersget = false;
            printedpapers = true;
        }
    }
    public void ServerActivated(GameObject serv)
    {
        serverorder++;
        System.Array.Resize(ref servers, servers.Length + 1);
        servers[serverorder - 1] = serv;
        if (servers[serverorder - 1].GetComponent<ServerScript>().servernumber != theOrder[serverorder - 1])
        {
            everythingCorrectServer = false;
        }
        if(serverorder == 6 && everythingCorrectServer)
        {
            serverPuzzleSolved = true;
            seconddoor.GetComponent<BoxCollider2D>().isTrigger = true;
            screen.GetComponent<SpriteRenderer>().sprite = screenUnlocked;
        }
        else if(serverorder == 6)
        {
            foreach(GameObject server in servers)
            {
                server.GetComponent<ServerScript>().isOn = false;
            }
            System.Array.Resize(ref servers, 0);
            serverorder = 0;
            everythingCorrectServer = true;
        }
    }
}
