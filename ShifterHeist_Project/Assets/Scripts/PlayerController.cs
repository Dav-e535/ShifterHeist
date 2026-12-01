 using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{

public InputAction exit;
    public InputAction moveAction;
    public GameObject Smoke, bar;
    public Sprite emptySlotSprite;
    public InputAction shiftInput;
    public float moveSpeed = 5f;
    public Vector2 moveInput;
    public Rigidbody2D playerRb;
    public SpriteRenderer playerSprite;
    public GameObject[] shiftList;
    public InputAction[] shapeshiftActions;
    public GameObject shiftOptionUI;
    public string shiftedTag = "Shifter";
    public float shiftNumber = 0;
    public bool alive = true, canUse = false, safe;
    public bool canTurnBack = true, canTurnOnServer = false, isAgentHuman, isCEOHuman;
    public Animator animator;
    public InputAction attack, restart, use;
    public float atkcooldown = 1f, ShiftCoolDown;
    private bool canEnterVent = false;
    public Vector3 secondVentPosition;
    private bool isVenting= false;
    private Coroutine maxShiftCoroutine;
    private Coroutine shiftCooldownCoroutine;
    public AudioClip kill, shift;
    public AudioSource audioPlayer;
    private float timerFullWidth;
    void Start()
    {
        if (timer != null)
{
    timerFullWidth = timer.GetComponent<Image>().rectTransform.sizeDelta.x;
}
        shiftInput.Enable();
        moveAction.Enable();
        audioPlayer = GetComponent<AudioSource>();
        playerRb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        foreach (InputAction shapeshiftAction in shapeshiftActions)
        {
            shapeshiftAction.Enable();
        }
        attack.Enable();
        restart.Disable();
        use.Enable();
        exit.Enable();
    }

    // Update is called once per frame
    void Update()
    {
        if (exit.triggered)
        {
            Application.Quit();
        }
        AudioSource cameraTheme = GameObject.Find("Main Camera").GetComponent<AudioSource>();
        UnityEngine.UI.Image image = GameObject.Find("GameManager").GetComponent<GameManager>().shiftbuttons[0].transform.GetChild(0).GetComponent<Image>();
        image.sprite = shiftList[0].GetComponent<SpriteRenderer>().sprite;
        if (!alive&&cameraTheme.pitch>0)
        {
            cameraTheme.pitch -=0.1f*Time.deltaTime;
        }
        if (restart.triggered)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        animator.SetFloat("WalkDirX", moveInput.x);
        moveInput = moveAction.ReadValue<Vector2>();
        transform.Translate(moveInput * moveSpeed * Time.deltaTime);
        if(moveInput != new Vector2(0, 0))
        {
            animator.SetFloat("Speed",1);
        }
        else
        {
            animator.SetFloat("Speed",0);
        }
        if (attack.triggered)
        {
            
            moveAction.Disable();
            animator.SetTrigger("attack");
            StartCoroutine(Attackperiod(0.9f));
            attack.Disable();
            StartCoroutine(Attackcooldown(atkcooldown));
            if(canEnterVent == true)
            {
                GameObject vent = GameObject.FindGameObjectWithTag("Vent");
                
                VentEnter(vent);

                
            }
        }
        foreach (InputAction shapeshiftAction in shapeshiftActions)
        {
            if (shapeshiftAction.triggered&&canTurnBack)
            {
                int index = System.Array.IndexOf(shapeshiftActions, shapeshiftAction);
                ShapeShift(index);
            }
        }
        if (!alive && !deathSequenceStarted)
{
    deathSequenceStarted = true;
    DeathSequence();
}
        if (canUse && use.triggered&&usableObject!=null)
        {
            if(usableObject.name == "CountertopPapers"&&canPutPapers&&GameObject.Find("GameManager").GetComponent<GameManager>().printedpapers)
            {
                usableObject.GetComponent<Papers>().PutPaperaOnTable();
                canPutPapers = false;
            }
            else if(usableObject.name != "CountertopPapers")
            {
                usableObject.GetComponent<Usable>().UseTriggered();
            }
            
        }

    }
    private bool deathSequenceStarted;
    public GameObject usableObject;
    public bool canPutPapers = true;
    public void ShiftOptionUI(GameObject shiftOption)
    {
        Instantiate(shiftOptionUI, shiftOption.transform.position, shiftOptionUI.transform.rotation,shiftOption.transform);
    }
    public GameObject timer;
    private void RestoreTimerWidth()
{
    if (timer == null)
    {
        return;
    }

    RectTransform timerRect = timer.GetComponent<Image>().rectTransform;
    Vector2 size = timerRect.sizeDelta;
    size.x = timerFullWidth;
    timerRect.sizeDelta = size;
}
    public IEnumerator MaxShiftTime(float seconds)
{
    Image timerImage = timer.GetComponent<Image>();
    RectTransform timerRect = timerImage.rectTransform;
    float startingWidth = timerRect.sizeDelta.x;
    float elapsed = 0f;

while (elapsed < seconds)
{
    elapsed += Time.deltaTime;

    float progress = Mathf.Clamp01(elapsed / seconds);
    Vector2 size = timerRect.sizeDelta;
    size.x = Mathf.Lerp(timerFullWidth, 0f, progress);
    timerRect.sizeDelta = size;

    yield return null;
}

    Vector2 finalSize = timerRect.sizeDelta;
    finalSize.x = 0f;
    timerRect.sizeDelta = finalSize;

    maxShiftCoroutine = null;
    ShapeShift(0);
    canTurnBack = false;
    shiftCooldownCoroutine = StartCoroutine(ShiftCooldown(15f));
}
    public IEnumerator ShiftCooldown(float seconds)
{
    RectTransform timerRect = timer.GetComponent<Image>().rectTransform;
    Vector2 size = timerRect.sizeDelta;
    size.x = 0f;
    timerRect.sizeDelta = size;

    float elapsed = 0f;

    while (elapsed < seconds)
    {
        elapsed += Time.deltaTime;

        size = timerRect.sizeDelta;
        size.x = Mathf.Lerp(0f, timerFullWidth, Mathf.Clamp01(elapsed / seconds));
        timerRect.sizeDelta = size;

        yield return null;
    }

    size = timerRect.sizeDelta;
    size.x = timerFullWidth;
    timerRect.sizeDelta = size;

    shiftCooldownCoroutine = null;
    canTurnBack = true;
}
    public IEnumerator Attackperiod(float seconds)
    {
        yield return new WaitForSeconds(0.01f);
        ShapeShift(0);
        yield return new WaitForSeconds(seconds-0.01f);
        if (!isVenting)
        {
            moveAction.Enable();
        }
        
    }
    public IEnumerator Attackcooldown(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        attack.Enable();
    }
    public void ShapeShift(int index)
    {
        
        if(index<shiftList.Length&&index!=shiftNumber){
            audioPlayer.PlayOneShot(shift,0.7f);
            Instantiate(Smoke, transform.position, Smoke.transform.rotation);
        if (index != 0 && shiftNumber == 0)
{
    RestoreTimerWidth();

    animator.enabled = false;
    if (maxShiftCoroutine != null)
    {
        StopCoroutine(maxShiftCoroutine);
        maxShiftCoroutine = null;
    }
    maxShiftCoroutine = StartCoroutine(MaxShiftTime(30f));
}
else if (index == 0)
{
    animator.enabled = true;
    if (maxShiftCoroutine != null)
    {
        StopCoroutine(maxShiftCoroutine);
        maxShiftCoroutine = null;
    }
    RestoreTimerWidth();
}
            if (shiftList[index].GetComponent<AgentReaction>() != null)
            {
                isAgentHuman = true;
            }
            else
            {
                isAgentHuman = false;
            }
            if (shiftList[index].GetComponent<CEOmanagerNPC>() != null)
            {
                isCEOHuman = true;
            }
            else
            {
                isCEOHuman = false;
            }
            //TO DO: CHECK IF THIS ACTUALLY WORKS WITHOUT USING THE OTHER CONDITIONS
            if (index != 0)
            {
                playerSprite.sprite = shiftList[index].GetComponent<ShiftOption>().originalSprite;
                shiftedTag = shiftList[index].tag;
                shiftNumber = index;
            }
            else
            {
                playerSprite.sprite = shiftList[index].GetComponent<SpriteRenderer>().sprite;
                shiftedTag = shiftList[index].tag;
                shiftNumber = index;
            }
        }
        else if (index >= shiftList.Length)
        {
            UnityEngine.UI.Image image = GameObject.Find("GameManager").GetComponent<GameManager>().shiftbuttons[shiftList.Length].transform.GetChild(0).GetComponent<Image>();
            image.sprite = emptySlotSprite;
        }
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Vent"))
        {
            canEnterVent = true;
        }
        if (collision.TryGetComponent<SpriteRenderer>(out SpriteRenderer renderer))
{
    canUse = true;
    usableObject = collision.gameObject;
    renderer.color = new Color(
        renderer.color.r - 0.03f,
        renderer.color.g - 0.03f,
        renderer.color.b - 0.03f,
        renderer.color.a
    );
}
        if (collision.CompareTag("Door"))
        {
            collision.gameObject.GetComponent<DoorScript>().OpenDoor();
        }
        if (collision.CompareTag("DarkSpot"))
        {
            StartCoroutine(collision.GetComponent<DarkSpot>().FadeOut());
            if (collision.GetComponent<DarkSpot>().safeSpot)
            {
                safe = true;
            }
            
        }
        if (collision.CompareTag("Server"))
        {
            canTurnOnServer = true;
            collision.GetComponent<ServerScript>().canTurnOn = true;
        }

    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Vent"))
        {
            canEnterVent = false;
            
        }
        if (collision.CompareTag("Item"))
{
    canUse = false;

    if (collision.TryGetComponent<SpriteRenderer>(out SpriteRenderer renderer))
    {
        renderer.color = new Color(
            renderer.color.r + 0.03f,
            renderer.color.g + 0.03f,
            renderer.color.b + 0.03f,
            renderer.color.a
        );
    }

    usableObject = null;
}
        if (collision.CompareTag("DarkSpot"))
        {
            StartCoroutine(collision.GetComponent<DarkSpot>().FadeIn());
            safe = false;
        }
        if (collision.CompareTag("Door"))
        {
            collision.gameObject.GetComponent<DoorScript>().CloseDoor();
        }
        if (collision.CompareTag("Server"))
        {
            canTurnOnServer = false;
            collision.GetComponent<ServerScript>().canTurnOn = false;
        }

    }
    public void VentEnter(GameObject vent)
    {
        Vector3 ventPosition = vent.transform.position;
        Destroy(vent);
        StartCoroutine(VentAnimation(0.9f, ventPosition));
        
        
    }
    public IEnumerator VentAnimation(float seconds, Vector3 ventPosition)
    {
        isVenting = true;
        yield return new WaitForSeconds(seconds);
        animator.SetTrigger("attack");
        StartCoroutine(VentAnimation2(0.5f, ventPosition));
    }
    public IEnumerator VentAnimation2(float seconds, Vector3 ventPosition)
    {
        
        moveAction.Disable();
        yield return new WaitForSeconds(seconds);
        float moveS = moveSpeed;
        while(transform.position != ventPosition+new Vector3(0, -0.1f, 0))
        {
            yield return new WaitForSeconds(0.01f);
            transform.position = Vector3.MoveTowards(transform.position, ventPosition+new Vector3(0, -0.1f, 0), moveS * Time.deltaTime);
            transform.localScale = transform.localScale - new Vector3(0.01f, 0.01f, 0);
            moveS*=1.1f;
        }
        if(!afterfirstvent)
        {
            transform.position = secondVentPosition;
            transform.localScale = new Vector3(1, 1, 1);
            ShapeShift(0);
            System.Array.Resize(ref shiftList, 1);
            moveAction.Enable();
            afterfirstvent = true;
            
        }
        else
        {
            StartCoroutine(GameObject.Find("GameManager").GetComponent<GameManager>().EndScreen());
            GetComponent<SpriteRenderer>().color = new Color(1, 1, 1, 0);
            ShapeShift(0);
            restart.Enable();
            System.Array.Resize(ref shiftList, 1);
        }
        isVenting = false;
    }
    public bool afterfirstvent = false;
    public void DeathSequence()
    {
        moveAction.Disable();
        ShapeShift(0);
        animator.SetBool("dead",true);
        foreach (InputAction shapeshiftAction in shapeshiftActions)
        {
            shapeshiftAction.Disable();
        }
        attack.Disable();
        restart.Enable();
        StartCoroutine(GameObject.Find("GameManager").GetComponent<GameManager>().DeathScreen());
    }
    
}
