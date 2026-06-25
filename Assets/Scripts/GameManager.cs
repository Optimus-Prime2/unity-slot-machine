using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    // audio components for gameplay feedback
    public AudioSource audioSource;
    public AudioClip spinSound;
    public AudioClip stopSound;
    public AudioClip winSound;

    // UI references
    public GameObject winBanner;
    public TextMeshProUGUI resultText;
    public Button spinButton;

    // reference to all slot reels
    public Reel[] reels;
    
    // checks whether all three reels stopped on the same symbol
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
    //starts the slot machine spin
    public void StartSpin(){

        // play looping spin sound
        audioSource.clip = spinSound;
        audioSource.loop = true;
        audioSource.Play();

        // disable spin button while spinning
        spinButton.interactable = false;
        spinButton.image.color = Color.gray;

        // hide previous result
        winBanner.SetActive(false);
        StartCoroutine(SpinAll());
    }
        // starts each reel with a slight delay
    IEnumerator DelayedSpin(Reel reel, float delay, float duration){
        yield return new WaitForSeconds(delay);
        StartCoroutine(reel.Spin(duration));
    }
    // controls the spin sequence
    IEnumerator SpinAll(){
        StartCoroutine(DelayedSpin(reels[0],0f,3.0f));
        StartCoroutine(DelayedSpin(reels[1],0.15f, 3.3f));
        StartCoroutine(DelayedSpin(reels[2],0.30f,3.6f));
        
        // wait unitl all all reels finish spinning
        yield return new WaitForSeconds(4f);

        // stop spinning sound
        audioSource.Stop();

        // display result
        CheckWin();

        // re-enable spin button
        spinButton.interactable = true;
        spinButton.image.color = Color.white;
    }
}
