using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SecondCube : MonoBehaviour
{
    public MeshRenderer Renderer;

    private Material material;
    private float colorSpeed = 2.0f;

    void Start()
    {
        transform.position = new Vector3(2, 9, 1);

        transform.localScale = Vector3.one * 1.3f;

        // Random starting color (all values must be 0–1, so clamped)
        material = Renderer.material;
        material.color = new Color(
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            Random.Range(0f, 1f),
            1.0f  // fully opaque
        );
    }

    void Update()
    {
        transform.Rotate(3.0f * Time.deltaTime, 0.0f, 1.0f);

        // Smoothly cycle the color over time using Mathf.Sin
        float r = Mathf.Abs(Mathf.Sin(Time.time * colorSpeed));
        float g = Mathf.Abs(Mathf.Sin(Time.time * colorSpeed + 2f));
        float b = Mathf.Abs(Mathf.Sin(Time.time * colorSpeed + 4f));
        material.color = new Color(r, g, b, 1.0f);
    }
}