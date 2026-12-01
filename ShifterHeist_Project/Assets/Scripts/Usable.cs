using UnityEngine;

public class Usable : MonoBehaviour
{
    public string inCodeTag;
    public AudioSource audioSource;
    public AudioClip sound;
    public bool destroy;
    public bool soundEffect;
    private GameManager gm;
    void Start()
    {
        if (soundEffect)
        {
            audioSource = GetComponent<AudioSource>();
        }
        gm = GameObject.Find("GameManager").GetComponent<GameManager>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void UseTriggered()
    {
        if (soundEffect)
        {
            audioSource.PlayOneShot(sound,0.5f);
        }
        if (gameObject.CompareTag("Item"))
        {
            gm.ActivateProgressPoint(gameObject);
            if (destroy)
            {
                Destroy(gameObject);
            }
            
        }
    }
}
