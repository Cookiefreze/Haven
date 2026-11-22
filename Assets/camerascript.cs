using JetBrains.Annotations;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class camerascript : MonoBehaviour
{
    public float camMaxY;
    public float camMinY;
    public float camMaxX;
    public float camMinX;

    public Transform playerTransform;
    public Vector3 offset = new Vector3(0f, 0f, -10f);





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {


    }
    void LateUpdate()
    {
        if (playerTransform != null)
        {

            Vector3 camP = playerTransform.position + offset;
        
            camP.x = Mathf.Clamp(camP.x,camMinX,camMaxX);
            camP.y = Mathf.Clamp(camP.y,camMinY,camMaxY);
            transform.position = camP;


            
        
    }
    }

    // Update is called once per frame
    void Update()
    {

        
          }
    }