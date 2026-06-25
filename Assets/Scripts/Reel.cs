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
        // Move entire reel down
        speed = Mathf.MoveTowards(speed, maxSpeed, 2000f * Time.deltaTime);
        if(timer> duration - 0.4f){
            speed = Mathf.MoveTowards(speed, 0, 900 * Time.deltaTime);
        }
        reelContent.anchoredPosition += Vector2.down * speed * Time.deltaTime;

        foreach (Image img in reelImages)
        {
            RectTransform rt = img.rectTransform;

            // Symbol has gone below visible area
            if (rt.anchoredPosition.y + reelContent.anchoredPosition.y < -150f)
            {
                // Find highest symbol
                float highestY = rt.anchoredPosition.y;

                foreach (Image other in reelImages)
                {
                    if (other.rectTransform.anchoredPosition.y > highestY)
                        highestY = other.rectTransform.anchoredPosition.y;
                }

                // Move current symbol to top
                rt.anchoredPosition = new Vector2(
                    rt.anchoredPosition.x,
                    highestY + spacing
                );

                // Give it a random sprite
                img.sprite = Symbols[Random.Range(0, Symbols.Length)];
            }
        }

        timer += Time.deltaTime;
        yield return null;
    }
    float y = reelContent.anchoredPosition.y;
    float target = Mathf.Round(y/spacing)* spacing;
    reelContent.anchoredPosition = new Vector2(
        reelContent.anchoredPosition.x,
        target
    );

    Image centerImage = reelImages[0];
    float minDistance = Mathf.Infinity;
    float centerY = reelContent.parent.position.y;
    foreach (Image img in reelImages){
        float distance = Mathf.Abs(img.transform.position.y- centerY);
        if (distance<minDistance){
            minDistance = distance;
            centerImage = img;
        }
    Debug.Log(
    gameObject.name +
    " Center Image: " + centerImage.name +
    " Sprite: " + centerImage.sprite.name);
    }
    for(int i =0; i < Symbols.Length; i++){
        if(centerImage.sprite == Symbols[i]){
            finalIndex =i;
            break;
        }
    }
}
    
}
