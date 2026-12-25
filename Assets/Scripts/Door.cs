using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] private LevelManager levelManager;
    public bool isLocked;
    public bool isUnlock;
    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    public void Setup(bool islocked)
    {
        isLocked = islocked;
        isUnlock = false;
        anim.Rebind();
        anim.SetBool("locked", isLocked);
        anim.SetBool("unlock", isUnlock);
        anim.Update(0f);
    }
    public void Unlock()
    {
        isUnlock = true;
        anim.SetBool("unlock", isUnlock);
    }
    public bool Validation()
    {
        if(isUnlock || !isLocked) return true;
        return false;
    }

}
