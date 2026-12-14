using UnityEngine;

namespace BuildableItems;

public class BuildItem : MonoBehaviour
{
    public void Start()
    {
        if (TryGetComponent(out ZNetView nview) && 
            nview.GetZDO() is {} zdo)
        {
            if (zdo.GetBool(ZDOVars.s_piece))
            {
                MakePiece();
            }
        }
        else
        {
            MakePiece();
        }
    }


    public void MakePiece()
    {
        if (TryGetComponent(out ParticleSystem ps)) ps.Pause();
    }
}