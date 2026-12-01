using System.Collections;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip padlockCorrect, padlockIncorrect, buttonpress;
    public bool keycardGet = false, serverPuzzleSolved = false, papersget = false, printedpapers = false, papersOnTable=false;
    public GameObject firstDoor, seconddoor, managerdoor, screen, player, managerCEO, finalDoor, keypadDoor, note;
    public GameObject[] servers; 
    public GameObject[] buttons; 
    public GameObject[] shiftbuttons; 
    public float[] buttonOrder;
    public GameObject[] deathscreen;
    public GameObject[] endscreen;
    public GameObject deathtext;
    public GameObject endText;
    public Sprite[] keypadNumbers;
    public int serverorder = 0, buttonnumber = 0;
    public int[] theOrder;
    public bool everythingCorrectServer, everythingCorrectKeypad;
    public bool showKeypad, showNote;
    public Sprite screenEmpty, screenLocked, screenUnlocked;
    void Start()
    {
        everythingCorrectServer = true;
        player = GameObject.Find("Player");
        audioSource = GetComponent<AudioSource>();
    }
    public bool showShiftOptions = false;
    // Update is called once per frame
    void Update()
    {
        buttons[0].GetComponent<Image>().sprite = keypadNumbers[buttonnumber];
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
            audioSource.PlayOneShot(padlockCorrect,0.5f);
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
            audioSource.PlayOneShot(padlockIncorrect);
            buttonnumber = 0;
            everythingCorrectKeypad = true;
        }
        else
        {
            audioSource.PlayOneShot(buttonpress,0.5f);
        }
    }
    public IEnumerator DeathScreen()
{
    yield return new WaitForSeconds(1f);
    foreach (GameObject deathElement in deathscreen)
    {
        Image image = deathElement.GetComponent<Image>();

        if (image == null)
            continue;

        Color deathColor = image.color;

        for (float elapsed = 0f; elapsed < 2f; elapsed += Time.deltaTime)
        {
            deathColor.a = Mathf.Lerp(0f, 1f, elapsed / 2f);
            image.color = deathColor;
            yield return null;
        }

        deathColor.a = 1f;
        image.color = deathColor;
    }
    deathtext.SetActive(true);
}
public IEnumerator EndScreen()
{
    yield return new WaitForSeconds(1f);
    foreach (GameObject deathElement in endscreen)
    {
        Image image = deathElement.GetComponent<Image>();

        if (image == null)
            continue;

        Color deathColor = image.color;

        for (float elapsed = 0f; elapsed < 2f; elapsed += Time.deltaTime)
        {
            deathColor.a = Mathf.Lerp(0f, 1f, elapsed / 2f);
            image.color = deathColor;
            yield return null;
        }

        deathColor.a = 1f;
        image.color = deathColor;
    }
    endText.SetActive(true);
}
}
