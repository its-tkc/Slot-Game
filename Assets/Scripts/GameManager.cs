using UnityEngine;
using SlotGameLib;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("------------------- Symbol Section ----------------")]
    public List<SpriteRenderer> reel1 = new();
    public List<SpriteRenderer> reel2 = new();
    public List<SpriteRenderer> reel3 = new();

    public int availableGold { get; private set; }
    public int betAmount { get; set; }
    
    [Header("------------------- GameObject Section ----------------")]
    public GameObject betPanel;
    public GameObject popupPanel;
    public GameObject stickPressed;

    [Header("------------------- Button Section ----------------")]
    public GameObject startBTN;
    public Button yesBTN;
    public Button noBTN;
    public Button okBTN;

    public Button stick;

    [Header("------------------- TextBox Section ----------------")]
    public TMP_Text goldBarText;
    public TMP_Text infoTitleText;
    public TMP_Text infoMsgText;

    [Header("------------------- AudioSource Section ----------------")]
    public AudioSource sfxSource;
    public AudioSource mainAud;
    public AudioSource girlSource;


    public List<Sprite> symbolSprites = new();

    bool stopReel1, stopReel2, stopReel3;

    int r1ID, r2ID, r3ID;
    int magicNumber = -1;
    int obtainedGold;

    public int initialGold = 2000;
    public AudioSource reel1Aud, reel2Aud, reel3Aud;
    public AudioClip runningClip, stopedClip, winClip;
    public AudioClip yayClip, giggleClip;

    public GameObject vfx;
    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;
    }

    int n, o, p;
    void Start()
    {
        availableGold = initialGold;
        UpdateGoldBar();
        stick.interactable = false;
        stickPressed.SetActive(false);

        magicNumber = Random.Range(5, 8);
    }
   
    void RotateReel1()
    {
        if (stopReel1)
        {
            print(r1ID);
            reel1Aud.clip = stopedClip;
            reel1Aud.volume = 1;
            reel1Aud.Play();
            return;
        }

        if (!reel1Aud.isPlaying)
        {
            reel1Aud.clip = runningClip;
            reel1Aud.volume = 0.25f;
            reel1Aud.Play();
        }

        for (int i = reel1.Count - 1; i >= 0; i--)
        {
            if (n < 0)
            {
                n = symbolSprites.Count - 1;
            }
            reel1[i].sprite = symbolSprites[n];
            if (i == 2)
                r1ID = n;
            n--;
        }
        if (n < 0)
        {
            n = symbolSprites.Count - 1;
        }
        Invoke(nameof(RotateReel1), 0.1f);
        n--;
    }

    void RotateReel2()
    {
        if (stopReel2)
        {
            print(r2ID);
            reel2Aud.clip = stopedClip;
            reel2Aud.volume = 1;
            reel2Aud.Play();
            return;
        }

        if (!reel2Aud.isPlaying)
        {
            reel2Aud.clip = runningClip;
            reel2Aud.volume = 0.25f;
            reel2Aud.Play();
        }

        for (int i = reel2.Count - 1; i >= 0; i--)
        {
            if (o < 0)
            {
                o = symbolSprites.Count - 1;
            }
            reel2[i].sprite = symbolSprites[o];
            if (i == 2)
                r2ID = o;
            o--;
        }
        if (o < 0)
        {
            o = symbolSprites.Count - 1;
        }
        Invoke(nameof(RotateReel2), 0.1f);
        o--;
    }

    void RotateReel3()
    {
        if (stopReel3)
        {
            print(r3ID);
            reel3Aud.clip = stopedClip;
            reel3Aud.volume = 1;
            reel3Aud.Play();
            Invoke(nameof(ShowResultopUP), stopedClip.length + 0.5f);
            return;
        }

        if (!reel3Aud.isPlaying)
        {
            reel3Aud.clip = runningClip;
            reel3Aud.volume = 0.25f;
            reel3Aud.Play();
        }

        for (int i = reel3.Count - 1; i >= 0; i--)
        {
            if (p < 0)
            {
                p = symbolSprites.Count - 1;
            }
            reel3[i].sprite = symbolSprites[p];
            if (i == 2)
                r3ID = p;
            p--;
        }
        if (p < 0)
        {
            p = symbolSprites.Count - 1;
        }
        Invoke(nameof(RotateReel3), 0.1f);
        p--;
    }

    void Update()
    {
        
    }

    public void OnStartClick()
    {
        startBTN.SetActive(false);
        ActivateObject(betPanel);
    }

    public void OnExitClick()
    {
        betPanel.SetActive(false);
        ActivateObject(startBTN);
    }

    public void ShowBettingPopUP(int betValue)
    {
        ActivateObject(popupPanel);
        if(betValue <= availableGold)
        {
            infoMsgText.text = $"Do you really want to bet <color=yellow>{betValue} G</color> ?";
            infoTitleText.text = "Confirmation";

            yesBTN.gameObject.SetActive(true);
            noBTN.gameObject.SetActive(true);

            betAmount = betValue;
        }
        else
        {
            infoMsgText.text = $"You do not have enough Gold to bet !";
            infoTitleText.text = "Notice";

            okBTN.gameObject.SetActive(true);
        }
    }

    public void ShowResultopUP()
    {
        ActivateObject(popupPanel);
        if (r1ID == r2ID && r1ID == r3ID)
        {
            infoMsgText.text = $"Congratulations you have won the <color=yellow>{RewardMultiplier(r1ID)}x </color>bet!";
            infoTitleText.text = "You win";

            okBTN.gameObject.SetActive(true);
            magicNumber = Random.Range(5, 8);

            obtainedGold = RewardMultiplier(r1ID) * betAmount;

            var t = availableGold + obtainedGold;
            StartCoroutine(UpdateGoldCR(t));

            girlSource.clip = yayClip;
            girlSource.Play();
            vfx.SetActive(true);
        }
        else
        {
            infoMsgText.text = $"You lost the bet! Better Luck next time!";
            infoTitleText.text = "Bet Lost";
            girlSource.clip = giggleClip;
            girlSource.Play();

            okBTN.gameObject.SetActive(true);
            magicNumber--;
        }

        stopReel1 = false;
        stopReel2 = false;
        stopReel3 = false;

        stick.gameObject.SetActive(true);
        stickPressed.SetActive(false);
        startBTN.GetComponent<Button>().interactable = true;
    }

    public void OnBetConfirm()
    {
        DeactivateObject(popupPanel);

        var t = availableGold - betAmount;
        StartCoroutine(DeductGoldCR(t));
        EnableStick();

        yesBTN.gameObject.SetActive(false);
        noBTN.gameObject.SetActive(false);

        OnExitClick();
        startBTN.GetComponent<Button>().interactable = false;
    }

    public void OnBetCanceled()
    {
        DeactivateObject(popupPanel);
        betAmount = 0;

        yesBTN.gameObject.SetActive(false);
        noBTN.gameObject.SetActive(false);
    }

    void UpdateGoldBar()
    {
        goldBarText.text = $"{availableGold}";
    }

    public void EnableStick()
    {
        stick.interactable = true;
    }

    public void OnStickPress()
    {
        stick.interactable = false;
        stick.gameObject.SetActive(false);
        stickPressed.SetActive(true);

        n = Random.Range(0, symbolSprites.Count);
        o = Random.Range(0, symbolSprites.Count);
        p = Random.Range(0, symbolSprites.Count);

        if(magicNumber == 0)
        {
            n = o = p;
        }
        
        RotateReel1();
        RotateReel2();
        RotateReel3();

        Invoke(nameof(Stop1), 4f);
        Invoke(nameof(Stop2), 5f);
        Invoke(nameof(Stop3), 6f);
    }

    void Stop1() { stopReel1 = true; }
    void Stop2() { stopReel2 = true; }
    void Stop3() { stopReel3 = true; }

    public int RewardMultiplier(int id)
    {
        switch (id)
        {
            case 0: return 10;
            case 1: return 5;
            case 2: return 4;
            case 3: return 3;
            case 4: return 2;
        }
        return 0;
    }


   
    IEnumerator UpdateGoldCR(int total)
    {
        print("Increase");
        mainAud.Play();
        if (availableGold >= total)
        {
            yield break;
        }

        for(int i = availableGold; i < total; i++)
        {
            availableGold++;
            UpdateGoldBar();
            yield return new WaitForSeconds(0.01f);
        }

        StopCoroutine(nameof(UpdateGoldCR));
    }

    IEnumerator DeductGoldCR(int total)
    {
        print("Deduct");
        mainAud.Play();
        if (availableGold <= total)
        {
            yield break;
        }

        for (int i = availableGold; i > total; i--)
        {
            availableGold--;
            UpdateGoldBar();
            yield return new WaitForSeconds(0.01f);
        }

        StopCoroutine(nameof(DeductGoldCR));
    }

    public void DeactivateObject(GameObject obj)
    {
        obj.SetActive(false);
        sfxSource.Play();
    }
    public void ActivateObject(GameObject obj)
    {
        obj.SetActive(true);
        sfxSource.Play();
    }
}
