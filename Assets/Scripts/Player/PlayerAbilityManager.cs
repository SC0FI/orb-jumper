using UnityEngine;

public class PlayerAbilityManager : MonoBehaviour
{

    int asdlevel;
    /*
    FIX ME
    FIX ME
    FIX ME
    */
    void Awake()
    {
        asdlevel = PlayerPrefs.GetInt("level");
        print("ability level: " + asdlevel);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool canPlayerDash()
    {
        if (asdlevel > 1)
        {
            return true;
        } else
        {
            return false;
        }
    }

    public bool canPlayerDoubleJump()
    {
        if(asdlevel > 0)
        {
            return true;
        } else
        {
            return false;
        }
    }
}
