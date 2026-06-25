using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Reel : MonoBehaviour
{
    public int finalIndex;
    public Sprite[] Symbols;
    public Image[] reelImages;
    public RectTransform reelContent;


    void Start()
    {
        foreach (Image img in reelImages)
        {
            img.sprite = Symbols[Random.Range(0, Symbols.Length)];
        }
    }
   
    public IEnumerator Spin(float duration)
{
    float timer = 0f;
    float speed =0f;
    float maxSpeed = 700f;
    float spacing = 50f; // Distance between symbols

    while (timer < duration)
    {
        // Gradually increase reel speed
        speed = Mathf.MoveTowards(speed, maxSpeed, 2000f * Time.deltaTime);

        // Gradually slow down before stopping
        if(timer> duration - 0.4f){
            speed = Mathf.MoveTowards(speed, 0, 900 * Time.deltaTime);
        }

        // move the entire reel downward
        reelContent.anchoredPosition += Vector2.down * speed * Time.deltaTime;

        foreach (Image img in reelImages)
        {
            RectTransform rt = img.rectTransform;

            // recycle symbol that ove below the visible area
            if (rt.anchoredPosition.y + reelContent.anchoredPosition.y < -150f)
            {
                // Find highest symbol
                float highestY = rt.anchoredPosition.y;

                foreach (Image other in reelImages)
                {
                    if (other.rectTransform.anchoredPosition.y > highestY)
                        highestY = other.rectTransform.anchoredPosition.y;
                }

                // Move recycled symbol to top
                rt.anchoredPosition = new Vector2(
                    rt.anchoredPosition.x,
                    highestY + spacing
                );

                // assign a new random symbol
                img.sprite = Symbols[Random.Range(0, Symbols.Length)];
            }
        }

        timer += Time.deltaTime;
        yield return null;

    
    }
    // snap the reel to the nearest symbol position
    float y = reelContent.anchoredPosition.y;
    float target = Mathf.Round(y/spacing)* spacing;
    reelContent.anchoredPosition = new Vector2(
        reelContent.anchoredPosition.x,
        target
    );

    // find the symbol closest to the center of the viewport
    Image centerImage = reelImages[0];
    float minDistance = Mathf.Infinity;
    float centerY = reelContent.parent.position.y;
    foreach (Image img in reelImages){
        float distance = Mathf.Abs(img.transform.position.y- centerY);
        if (distance<minDistance){
            minDistance = distance;
            centerImage = img;
        }
    }
    //store the index of the centered symbol
    for(int i =0; i < Symbols.Length; i++){
        if(centerImage.sprite == Symbols[i]){
            finalIndex =i;
            break;
        }
    }
    
    // play reel stop sound
    GameManager gm = FindFirstObjectByType<GameManager>();
    if (gm != null)
    {
        gm.audioSource.PlayOneShot(gm.stopSound);
    }
}
    
}
