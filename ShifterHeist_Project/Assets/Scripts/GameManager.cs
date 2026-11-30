using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public bool keycardGet = false, serverPuzzleSolved = false, papersget = false, printedpapers = false, papersOnTable=false;
    public GameObject firstDoor, seconddoor, managerdoor, screen, player, managerCEO, finalDoor, keypadDoor, note;
    public GameObject[] servers; 
    public GameObject[] buttons; 
    public GameObject[] shiftbuttons; 
    public float[] buttonOrder;
    public int serverorder = 0, buttonnumber = 0;
    public int[] theOrder;
    public bool everythingCorrectServer, everythingCorrectKeypad;
    public bool showKeypad, showNote;
    public Sprite screenEmpty, screenLocked, screenUnlocked;
    void Start()
    {
        everythingCorrectServer = true;
        player = GameObject.Find("Player");
    }
    public bool showShiftOptions = false;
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
        if (player.GetComponent<PlayerController>().shiftInput.triggered)
        {
            if (!showShiftOptions)
            {
                showShiftOptions = true;
                
                foreach(GameObject button in shiftbuttons)
                {
                    button.SetActive(true);
                }
            }
            else 
            {
                showShiftOptions = false;
                
                foreach(GameObject button in shiftbuttons)
                {
                    button.SetActive(false);
                }
            }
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
        if(gObject.GetComponent<Usable>().inCodeTag == "Keypad")
        {
            if (!showKeypad&&!keypadSolved)
            {
                showKeypad = true;
                player.GetComponent<PlayerController>().moveAction.Disable();
                foreach(GameObject button in buttons)
                {
                    button.SetActive(true);
                }
            }
            else if(!keypadSolved)
            {
                showKeypad = false;
                player.GetComponent<PlayerController>().moveAction.Enable();
                foreach(GameObject button in buttons)
                {
                    button.SetActive(false);
                }
                buttonnumber = 0;
                everythingCorrectKeypad = true;

            }
            
            
        }
        if(gObject.GetComponent<Usable>().inCodeTag == "Note")
        {
            if (!showNote)
            {
                showNote = true;
                player.GetComponent<PlayerController>().moveAction.Disable();
                note.SetActive(true);
            }
            else 
            {
                showNote = false;
                player.GetComponent<PlayerController>().moveAction.Enable();
                note.SetActive(false);
            }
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
    public bool keypadSolved;
    public void KeypadButton(int value)
    {
        buttonnumber++;
        if (value != buttonOrder[buttonnumber - 1])
        {
            everythingCorrectKeypad = false;
        }
        if (buttonnumber == 4&&everythingCorrectKeypad)
        {
            keypadSolved = true;
            keypadDoor.GetComponent<BoxCollider2D>().isTrigger = true;
            foreach(GameObject button in buttons)
            {
                button.SetActive(false);
            }
            player.GetComponent<PlayerController>().moveAction.Enable();
        }
        else if(buttonnumber == 4)
        {
            buttonnumber = 0;
            everythingCorrectKeypad = true;
        }
    }
}
