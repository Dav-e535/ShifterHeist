using System.Collections;
using NUnit.Framework;
using Unity.VisualScripting;
using UnityEngine;

public class Human_Reaction : MonoBehaviour
{
    public bool chair;
    public GameObject suspiciousIcon;
    public GameObject noticedIcon;
    public GameObject player;
    public PlayerController playerController;
    public GameObject myAgent;
    public bool suspectsShifter = false, noticedShifter=false, stopchecking=false, cannoticeshifter = false;
    public float topbound = 0.5f, bottombound = -0.5f, leftbound = -0.5f, rightbound = 0.5f, speed = 0.5f;
    public bool alive=true, hasSetTarget = false;
    public float startNoticeDelay, shifterNoticeDelay, humanNoticeDelay, objectNoticeDelay;
    public Vector3 playerPos;
    private Coroutine noticingHuman;
    private Coroutine noticingObject;
    private Coroutine canNoticeCoroutine;
    public Animator animator;
    void Start()
    {
        if (GetComponent<AgentReaction>() == null&& GetComponent<Animator>() != null&&GetComponent<CEOmanagerNPC>() == null)
        {
            animator = GetComponent<Animator>();
        }
        originalSpeed = speed;
        cannoticeshifter = false;
        alive = true;
        player = GameObject.Find("Player");
        playerController = player.GetComponent<PlayerController>();
        canNoticeCoroutine = StartCoroutine(canNoticeWait());
    }
    void Update()
    {
        playerPos = player.transform.position;
        if(alive&&playerPos.x > gameObject.transform.position.x + -0.5 && playerPos.x < gameObject.transform.position.x + 0.5 && playerPos.y > gameObject.transform.position.y + -0.5 && playerPos.y < gameObject.transform.position.y + 0.5)
        {
            if (playerController.attack.triggered)
            {
                alive = false;
                playerController.audioPlayer.PlayOneShot(playerController.kill);
                transform.rotation = new Quaternion(0,0,90,90);
            }
        }
        if (alive == false)
        {
            if (transform.childCount > 0)
            {
                if (transform.GetChild(0).gameObject.CompareTag("SelectionUI")&&transform.childCount > 1)
            {
                Destroy(transform.GetChild(1).gameObject);
            }
            else if(transform.GetChild(0).gameObject.CompareTag("SelectionUI")==false)
            {
                Destroy(transform.GetChild(0).gameObject);
            }
            }
            
        }
        if (!suspectsShifter && !noticedShifter)
        {
            if (transform.childCount > 0)
            {
                if (transform.GetChild(0).gameObject.CompareTag("SelectionUI")&&transform.childCount > 1)
            {
                Destroy(transform.GetChild(1).gameObject);
            }
            else if(transform.GetChild(0).gameObject.CompareTag("SelectionUI")==false)
            {
                Destroy(transform.GetChild(0).gameObject);
            }
            }
        }
        if (suspectsShifter && !noticedShifter&&alive)
        {
            if (transform.childCount > 0)
            {
                if (transform.GetChild(0).gameObject.CompareTag("SelectionUI")&&transform.childCount > 1)
            {
                Destroy(transform.GetChild(1).gameObject);
            }
            else if(transform.GetChild(0).gameObject.CompareTag("SelectionUI")==false)
            {
                Destroy(transform.GetChild(0).gameObject);
            }
            }
            Instantiate(suspiciousIcon,transform.position+new Vector3(0,0.2f,0),suspiciousIcon.transform.rotation,transform);
        }
        if (noticedShifter&&!stopchecking&&alive)
        {
            if (transform.childCount > 0)
            {
                if (transform.GetChild(0).gameObject.CompareTag("SelectionUI")&&transform.childCount > 1)
            {
                Destroy(transform.GetChild(1).gameObject);
            }
            else if(transform.GetChild(0).gameObject.CompareTag("SelectionUI")==false)
            {
                Destroy(transform.GetChild(0).gameObject);
            }
            }
            Instantiate(noticedIcon, transform.position+new Vector3(0,0.2f,0), noticedIcon.transform.rotation, transform);
            stopchecking = true;
        }
        if (noticedShifter&&alive)
        {
            transform.Translate((transform.position-player.transform.position).normalized*Time.deltaTime*speed);
            if (myAgent != null&&hasSetTarget == false)
            {
                myAgent.GetComponent<AgentReaction>().runtowardsShifter = true;
                myAgent.GetComponent<AgentReaction>().targetplayer = true;
                myAgent.GetComponent<AgentReaction>().humanReported = gameObject;
                hasSetTarget = true;
            }
            
            
        }
        
        if (!player.GetComponent<PlayerController>().safe&&alive&&playerPos.x > gameObject.transform.position.x + leftbound && playerPos.x < gameObject.transform.position.x + rightbound && playerPos.y > gameObject.transform.position.y + bottombound && playerPos.y < gameObject.transform.position.y + topbound)
        {
           suspectsShifter = true;
            if (playerController.shiftedTag == "Human"&&noticingHuman == null)
            {
                
                noticingHuman = StartCoroutine(NoticingHuman(humanNoticeDelay,playerPos));
            }
            if (playerController.shiftedTag == "Object" && playerController.moveInput != new Vector2(0, 0)&&noticingObject == null)
            {
                noticingObject = StartCoroutine(NoticingObject(objectNoticeDelay));
            }
            if (playerController.shiftedTag == "Shifter")
            {
                noticedShifter = true;
            }
        }
        else if(alive)
        {
            suspectsShifter = false;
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
        if (player.GetComponent<PlayerController>().safe)
        {
            suspectsShifter = false;
        }
        if (alive)
        {
            transform.rotation = new Quaternion(0,0,0,90);
        }
        if (noticedShifter && GetComponent<FollowTrack>() != null)
        {
            Destroy(GetComponent<FollowTrack>());
        }
        if (alive && noticedShifter&&animator!=null&&animator!=null)
        {
            animator.SetBool("walk", true);
        }
        else if(animator!=null)
        {
            if (GetComponent<FollowTrack>() != null)
            {
                if(GetComponent<FollowTrack>().iswalking == false)
                {
                    animator.SetBool("walk", false);
                }
            }
            else
            {
                animator.SetBool("walk", false);
            }
            
        }
        if (noticedShifter&&alive&&!chair)
        {
            if (player.transform.position.x > transform.position.x)
            {
                GetComponent<SpriteRenderer>().flipX = true;
            }
            else
            {
                GetComponent<SpriteRenderer>().flipX = false;
            }
        }
        if (suspectsShifter&&alive&&!noticedShifter&&!chair)
        {
            if (player.transform.position.x > transform.position.x)
            {
                GetComponent<SpriteRenderer>().flipX = false;
            }
            else
            {
                GetComponent<SpriteRenderer>().flipX = true;
            }
        }
        
    }
    public IEnumerator NoticingHuman(float seconds, Vector3 playerPos)
    {
        yield return new WaitForSeconds(seconds);
        Vector3 currentPlayerPos = player.transform.position;
        if (!player.GetComponent<PlayerController>().safe&&currentPlayerPos.x > gameObject.transform.position.x + leftbound && currentPlayerPos.x < gameObject.transform.position.x + rightbound && currentPlayerPos.y > gameObject.transform.position.y + bottombound && currentPlayerPos.y < gameObject.transform.position.y + topbound)
        {
            noticedShifter = true;
        }
        else
        {
            if (transform.childCount > 0)
            {
                if (transform.GetChild(0).gameObject.CompareTag("SelectionUI")&&transform.childCount > 1)
            {
                Destroy(transform.GetChild(1).gameObject);
            }
            else if(transform.GetChild(0).gameObject.CompareTag("SelectionUI")==false)
            {
                Destroy(transform.GetChild(0).gameObject);
            }
            }
            suspectsShifter = false;
        }
        noticingHuman = null;
        
    }
    public IEnumerator NoticingObject(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        if(!player.GetComponent<PlayerController>().safe&&playerController.moveInput != new Vector2(0, 0)&&playerPos.x > gameObject.transform.position.x + leftbound && playerPos.x < gameObject.transform.position.x + rightbound && playerPos.y > gameObject.transform.position.y + bottombound && playerPos.y < gameObject.transform.position.y + topbound)
        {
            noticedShifter = true;
        }
        else
        {
            if (transform.childCount > 0)
            {
                if (transform.GetChild(0).gameObject.CompareTag("SelectionUI")&&transform.childCount > 1)
            {
                Destroy(transform.GetChild(1).gameObject);
            }
            else if(transform.GetChild(0).gameObject.CompareTag("SelectionUI")==false)
            {
                Destroy(transform.GetChild(0).gameObject);
            }
            }
            suspectsShifter = false;
        }
        noticingObject = null;
    }
    IEnumerator canNoticeWait()
    {
        yield return new WaitForSeconds(startNoticeDelay);
        cannoticeshifter = true;
        canNoticeCoroutine = null;
    }
    private float originalSpeed;
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Human")
        {
            noticedShifter = false;
            suspectsShifter = false;
        }
        
        
        speed = originalSpeed/3f;
        
    }
    void OnCollisionExit2D(Collision2D collision)
    {
        
        
        speed = originalSpeed;
        
    }
}
