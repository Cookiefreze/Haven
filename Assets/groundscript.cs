using UnityEngine;
using UnityEngine.Tilemaps;

public class groundscript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TilemapCollider2D tilemapCollider2D;
    public Collider2D playerCol;
    public jumpScriptPlayer jumpScriptPlayer;


    void Update()
    {        Slime player = playerCol.gameObject.GetComponentInParent<Slime>();

        if (tilemapCollider2D.IsTouching(playerCol))
        {
                    if (player != null)
        {
            jumpScriptPlayer.touchGrass();
        }
            
        }
    }
    void OnCollisionEnter2D(Collision2D collision)
    {
    //     Slime player = collision.gameObject.GetComponentInParent<Slime>();
    //     if (player != null)
    //     {
    //         jumpScriptPlayer.touchGrass();
    //     }
    }
}
