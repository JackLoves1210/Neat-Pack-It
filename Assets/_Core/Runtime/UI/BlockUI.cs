using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlockUI : Singleton<BlockUI>
{
    public GameObject blockUIobj;

    public bool IsBlocked => blockUIobj != null && blockUIobj.activeInHierarchy;

    public void Block()
    {
        if (!gameObject.activeSelf)
        {
            gameObject.SetActive(true);
        }

        blockUIobj.SetActive(true);
    }

    public void UnBlock()
    {
        blockUIobj.SetActive(false);
    }
}
