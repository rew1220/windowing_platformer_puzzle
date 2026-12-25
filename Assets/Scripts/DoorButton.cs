using UnityEngine;

public class DoorButton : MonoBehaviour
{
    [SerializeField]private Sprite off;
    [SerializeField]private Sprite on;
    [SerializeField]private bool isActivated = false;
    private SpriteRenderer sr;
    [SerializeField]private GameObject connectedobj;
    void Awake()
    {
        sr = gameObject.GetComponent<SpriteRenderer>();
        sr.sprite = off;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player")){
            sr.sprite = on;
            isActivated = true;
            if (connectedobj.CompareTag("ExitDoor"))
            {
                connectedobj.GetComponent<Door>().Unlock();
            }
            if (connectedobj.CompareTag("ActivativeTile"))
            {
                connectedobj.SetActive(true);
            }
        }
    }
}
