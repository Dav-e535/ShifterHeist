using UnityEngine;
using UnityEngine.AI;

public class PathFindPlayer : MonoBehaviour
{
    private NavMeshAgent navAgent;
    public Vector3 target;
    private AgentReaction agRe;
    private Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (GetComponent<Animator>() != null)
        {
            animator = GetComponent<Animator>();
        }
        navAgent = GetComponent<NavMeshAgent>();
        navAgent.updateRotation = false;
        navAgent.updateUpAxis = false;
        agRe = GetComponent<AgentReaction>();
        target = GameObject.Find("Player").transform.position;
    }

    // Update is called once per frame
    void Update()
    {

        if (agRe.runtowardsShifter&&!GetComponent<Human_Reaction>().noticedShifter&&GameObject.Find("Player").GetComponent<PlayerController>().alive&&!GameObject.Find("Player").GetComponent<PlayerController>().safe)
        {
            navAgent.SetDestination(target);
            animator.SetBool("walk",true);
        }
        else if(agRe.runtowardsShifter)
        {
            navAgent.SetDestination(transform.position);
            animator.SetBool("walk",true);
        }
        else
        {
            animator.SetBool("walk",false);
        }
    }
}
