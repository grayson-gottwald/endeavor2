using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomSpriteAssigner : MonoBehaviour
{
    // Array to hold the sprites that can be assigned
    public Sprite[] sprites;

    // Reference to the SpriteRenderer component
    private SpriteRenderer spriteRenderer;

    private void Start()
    {
        // Get the SpriteRenderer component attached to the same GameObject
        spriteRenderer = GetComponent<SpriteRenderer>();

        // Check if the SpriteRenderer component exists and there are sprites in the array
        if (spriteRenderer != null && sprites.Length > 0)
        {
            // Choose a random sprite from the array
            Sprite randomSprite = sprites[Random.Range(0, sprites.Length)];

            // Assign the random sprite to the SpriteRenderer
            spriteRenderer.sprite = randomSprite;
        }
        else
        {
            // Log a warning if the SpriteRenderer component or sprites array is missing
            Debug.LogWarning("SpriteRenderer component or sprites array is missing!");
        }
    }
}
