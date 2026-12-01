using System.Collections;
using UnityEngine;

public class AgentReaction : MonoBehaviour
{
    public Animator agentAnimator;
    public AudioSource audioSource;
    public AudioClip gunshot;
    public bool noticedShifter = false, objectNoticePending = false, agentAlive, targetHuman = false;
    public float topbound = 0.5f, bottombound = -0.5f, leftbound = -0.5f, rightbound = 0.5f;
    private GameObject player;
    public GameObject humanReported;
    public bool runtowardsShifter=false;
    private PlayerController playerController;
    public float shifterNoticeDelay, humanNoticeDelay, objectNoticeDelay;
    private Coroutine noticingShifter, noticingObject, noticingHuman;
    private Vector3 originalPosition;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        topbound = GetComponent<Human_Reaction>().topbound;
        leftbound = GetComponent<Human_Reaction>().leftbound;
        bottombound = GetComponent<Human_Reaction>().bottombound;
        rightbound = GetComponent<Human_Reaction>().rightbound;
        shifterNoticeDelay = GetComponent<Human_Reaction>().shifterNoticeDelay;
        humanNoticeDelay = GetComponent<Human_Reaction>().humanNoticeDelay;
        objectNoticeDelay = GetComponent<Human_Reaction>().objectNoticeDelay;
        agentAlive = GetComponent<Human_Reaction>().alive;
        agentAnimator = GetComponent<Animator>();
        player = GameObject.Find("Player");
        agentAnimator.SetBool("noticed", false);
        playerController = player.GetComponent<PlayerController>();
        objectNoticePending = false;
        originalPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 position = transform.position;
        position.z = 0f;
        transform.position = position;
        //if (agentAlive)
        //{
        Vector3 playerPos = player.transform.position;
        if (!player.GetComponent<PlayerController>().safe&&GetComponent<Human_Reaction>().cannoticeshifter&&playerPos.x > gameObject.transform.position.x + leftbound && playerPos.x < gameObject.transform.position.x + rightbound && playerPos.y > gameObject.transform.position.y + bottombound && playerPos.y < gameObject.transform.position.y + topbound)
        {
            noticedShifter = true;
        }
        else
        {
            noticedShifter = false;
            if (noticingShifter != null)
            {
                StopCoroutine(noticingShifter);
                noticingShifter = null;
            }
            if (noticingHuman != null)
            {
                StopCoroutine(noticingHuman);
                noticingHuman = null;
            }
            if (noticingObject != null)
            {
                StopCoroutine(noticingObject);
                noticingObject = null;
            }
        }
        if (noticingShifter==null&&!player.GetComponent<PlayerController>().safe&&noticedShifter && player.GetComponent<PlayerController>().alive && agentAnimator.GetBool("noticed") == false && playerController.shiftedTag == "Shifter")
        {
            noticingShifter =StartCoroutine(TimeUntilNoticedS(shifterNoticeDelay));
        }
        if (noticingObject==null&&!player.GetComponent<PlayerController>().safe&&!objectNoticePending &&noticedShifter && player.GetComponent<PlayerController>().alive && agentAnimator.GetBool("noticed") == false && playerController.shiftedTag == "Object"&&playerController.moveInput!=new Vector2(0,0))
        {
            
            noticingObject = StartCoroutine(TimeUntilNoticedObject(objectNoticeDelay));
        }
        if(noticingHuman==null&&!player.GetComponent<PlayerController>().safe&&noticedShifter&&player.GetComponent<PlayerController>().alive&&agentAnimator.GetBool("noticed")==false&&playerController.shiftedTag=="Human")
        {
            noticingHuman = StartCoroutine(TimeUntilNoticedH(humanNoticeDelay));
        }
        
        if(player.GetComponent<PlayerController>().alive != true||GetComponent<Human_Reaction>().alive!=true)
        {
            if (noticingShifter != null)
            {
                StopCoroutine(noticingShifter);
                noticingShifter = null;
            }
            if (noticingHuman != null)
            {
                StopCoroutine(noticingHuman);
                noticingHuman = null;
            }
            if (noticingObject != null)
            {
                StopCoroutine(noticingObject);
                noticingObject = null;
            }
        }
        if (runtowardsShifter&&!GetComponent<Human_Reaction>().noticedShifter&&GetComponent<Human_Reaction>().suspectsShifter)
        {
            targetHuman = true;
            targetplayer = false;
        }
        else if (targetplayer&&runtowardsShifter)
        {
            GetComponent<PathFindPlayer>().target = player.transform.position;
            GetComponent<Human_Reaction>().topbound = 0.5f;
            GetComponent<Human_Reaction>().bottombound = -0.5f;
            GetComponent<Human_Reaction>().rightbound = 0.5f;
            GetComponent<Human_Reaction>().leftbound = -0.5f;
            topbound = 0.5f;
            bottombound = -0.5f;
            rightbound = 0.5f;
            leftbound = -0.5f;
        }
        if(targetHuman == true)
        {
            GetComponent<PathFindPlayer>().target = humanReported.transform.position;
        }
        if(transform.position == originalPosition)
        {
            runtowardsShifter = false;
        }
        
        
        //}
        
    }
    public bool targetplayer = true;
    public IEnumerator TimeUntilNoticedS(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            Vector3 playerPos = player.transform.position;
            if (playerPos.x > gameObject.transform.position.x + leftbound && playerPos.x < gameObject.transform.position.x + rightbound && playerPos.y > gameObject.transform.position.y + bottombound && playerPos.y < gameObject.transform.position.y + topbound)
            {
                agentAnimator.SetBool("noticed", true);
                
                StartCoroutine(WhileNoticed(3f));
            }
            else
            {
                agentAnimator.SetBool("noticed", false);
            }
            noticingShifter = null;
        }
    public IEnumerator TimeUntilNoticedH(float seconds)
        {
            yield return new WaitForSeconds(seconds);
            Vector3 playerPos = player.transform.position;
            if (playerPos.x > gameObject.transform.position.x + leftbound && playerPos.x < gameObject.transform.position.x + rightbound && playerPos.y > gameObject.transform.position.y + bottombound && playerPos.y < gameObject.transform.position.y + topbound)
            {
                agentAnimator.SetBool("noticed", true);
                
                StartCoroutine(WhileNoticed(3f));
            }
            else
            {
                agentAnimator.SetBool("noticed", false);
            }
            noticingHuman = null;
        }
public IEnumerator TimeUntilNoticedObject(float seconds)
        {
            objectNoticePending = true;
            yield return new WaitForSeconds(seconds);
            Vector3 playerPos = player.transform.position;
            if (playerPos.x > gameObject.transform.position.x + leftbound && playerPos.x < gameObject.transform.position.x + rightbound && playerPos.y > gameObject.transform.position.y + bottombound && playerPos.y < gameObject.transform.position.y + topbound&&playerController.moveInput!=new Vector2(0,0))
            {
                agentAnimator.SetBool("noticed", true);
                
                StartCoroutine(WhileNoticed(3f));
            }
            else
            {
                agentAnimator.SetBool("noticed", false);
                objectNoticePending = false;
            }
            noticingObject = null;
        }
        public IEnumerator WhileNoticed(float seconds)
        {
            audioSource.PlayOneShot(gunshot,0.5f);
            yield return new WaitForSeconds(0.05f);
            player.GetComponent<PlayerController>().alive = false;
            audioSource.PlayOneShot(gunshot,0.5f);
            yield return new WaitForSeconds(seconds);
            agentAnimator.SetBool("noticed", false);
            if(playerController.shiftedTag == "Object")
        {
            objectNoticePending = false;
        }
        }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Human"))
        {
            
            targetHuman = false;
            targetplayer = false;
            GetComponent<PathFindPlayer>().target = originalPosition;
        }
    }

}
