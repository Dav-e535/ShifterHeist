using UnityEngine;
using UnityEngine.UI;
public class ShiftOption : MonoBehaviour
{
    public PlayerController playerController;
    public Sprite originalSprite;
    void Awake()
    {
        playerController = GameObject.Find("Player").GetComponent<PlayerController>();
        originalSprite = GetComponent<SpriteRenderer>().sprite;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("PlayerTrigger"))
        {
            AddToList();
        }
    }
    public void AddToList()
    {
        bool isAlreadyInList = false;
        foreach (GameObject shiftObject in playerController.shiftList)
        {
            if (shiftObject == gameObject)
            {
                isAlreadyInList = true;
                break;
            }
        }
        if (!isAlreadyInList)
        {
            System.Array.Resize(ref playerController.shiftList, playerController.shiftList.Length + 1);
            playerController.shiftList[playerController.shiftList.Length - 1] = gameObject;
            playerController.ShiftOptionUI(gameObject);
            UnityEngine.UI.Image image = GameObject.Find("GameManager").GetComponent<GameManager>().shiftbuttons[playerController.shiftList.Length - 1].transform.GetChild(0).GetComponent<Image>();
            image.sprite = originalSprite;
            float targetWidth = image.rectTransform.sizeDelta.x;
            if (gameObject.tag == "Human")
            {
    targetWidth /= 2f;
}

Vector2 size = image.rectTransform.sizeDelta;
size.x = targetWidth;
image.rectTransform.sizeDelta = size;
        }
    }
}

