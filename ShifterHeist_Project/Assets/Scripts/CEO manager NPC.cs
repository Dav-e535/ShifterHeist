using System.Collections;
using UnityEngine;

public class CEOmanagerNPC : MonoBehaviour
{
    private Human_Reaction humanReaction;
    public GameObject popupMessage;
    public bool noticed=false, stopsEverything = false, completedTask = false;
    public float animationLength = 0.5f;
    private Coroutine acknowlegeAnimation;
    void Start()
    {
        humanReaction = GetComponent<Human_Reaction>();
    }

    
    void Update()
    {
        humanReaction.alive=true;
        stopsEverything = humanReaction.noticedShifter;
        noticed = humanReaction.suspectsShifter;
        if (!stopsEverything)
        {
            if (!completedTask && noticed&&transform.childCount==0)
            {
                Instantiate(popupMessage,popupMessage.transform.position,popupMessage.transform.rotation,transform);
            }
            if (completedTask&&acknowlegeAnimation==null)
            {
                acknowlegeAnimation = StartCoroutine(TaskcompleteAnimation(animationLength));
            }
        }
    }
    public IEnumerator TaskcompleteAnimation(float seconds)
    {
        yield return new WaitForSeconds(seconds);
        gameObject.AddComponent<ShiftOption>();
        GetComponent<ShiftOption>().originalSprite = GetComponent<SpriteRenderer>().sprite;
        GetComponent<ShiftOption>().AddToList();
    }
}
