using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    //No explanation as this stuff can be copied from elsewhere
    private float startPos, length;
    public GameObject cam;
    public float parallaxEffect;
    public SpriteRenderer middleSprite;

    private void Start()
    {
        startPos = transform.position.x;
        length = middleSprite.bounds.size.x;
    }

    private void Update()
    {
        float distance = cam.transform.position.x * parallaxEffect;
        float movement = cam.transform.position.x * (1 - parallaxEffect);

        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);

        if (movement > startPos + length) startPos += length;
        else if (movement < startPos - length) startPos -= length;
    }
}
