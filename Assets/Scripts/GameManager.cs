using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip spinSound;
    public AudioClip stopSound;
    public AudioClip winSound;
    public GameObject winBanner;
    public TextMeshProUGUI resultText;
    public Button spinButton;
    public Reel[] reels;
    
    void CheckWin(){
        int a = reels[0].finalIndex;
        int b = reels[1].finalIndex;
        int c = reels[2].finalIndex;

        if (a==b && b ==c){
            resultText.text = "YOU WIN!";
            winBanner.SetActive(true);
            audioSource.PlayOneShot(winSound);
        }
        else{
            resultText.text = "TRY AGAIN";
            winBanner.SetActive(true);
        }
    }
    public void StartSpin(){
        audioSource.clip = spinSound;
        audioSource.loop = true;
        audioSource.Play();
        spinButton.interactable = false;
        spinButton.image.color = Color.gray;
        winBanner.SetActive(false);
        StartCoroutine(SpinAll());
    }

    IEnumerator DelayedSpin(Reel reel, float delay, float duration){
        yield return new WaitForSeconds(delay);
        StartCoroutine(reel.Spin(duration));
    }

    IEnumerator SpinAll(){
        StartCoroutine(DelayedSpin(reels[0],0f,3.0f));
        StartCoroutine(DelayedSpin(reels[1],0.15f, 3.3f));
        StartCoroutine(DelayedSpin(reels[2],0.30f,3.6f));

        yield return new WaitForSeconds(4f);
        audioSource.Stop();
        CheckWin();
        spinButton.interactable = true;
        spinButton.image.color = Color.white;
    }
}
