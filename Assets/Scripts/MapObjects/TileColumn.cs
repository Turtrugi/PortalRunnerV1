using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TileColumn : MonoBehaviour
{
    //Fill references in inspector
    #region References
    [SerializeField] private Rigidbody2D rb;
    #endregion

    #region Game Settings
    public float maximumFallDistanceFromPlayer;
    public float fallDuration;
    #endregion

    #region Fields
    public bool isFalling = false;
    #endregion

    private void OnEnable()
    {
        rb.bodyType = RigidbodyType2D.Static;
    }

    private void OnDisable()
    {
        CancelInvoke();
        isFalling = false;
    }

    private void RecycleTileImmediate()
    {
        GroundManager.instance.RecycleTile(this);
    }

    //This checks whether the tile is close to or within the camera view, then decide whether to fall down or recycle itself immediately
    //The normal way
    public void RecycleTile()
    {
        float playerXPos = Player.instance.transform.position.x;
        float distanceFromPlayer = playerXPos - transform.position.x;

        if (distanceFromPlayer < maximumFallDistanceFromPlayer)
        {
            isFalling = true;
            rb.bodyType = RigidbodyType2D.Dynamic;
            //After falling for a while, recycle itself
            Invoke(nameof(RecycleTileImmediate), fallDuration);
        }
        else //The tile is far away from the camera, so it is pointless to do the falling behaviour
        {
            RecycleTileImmediate();
        }
    }

    
}
