using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class GameManager : MonoBehaviour
{
    #region Variables
    public static GameManager Instance;

    [Header("------------------- Collections Section ----------------")]
    public List<SpriteRenderer> reel1 = new();
    public List<SpriteRenderer> reel2 = new();
    public List<SpriteRenderer> reel3 = new();
    public List<Sprite> symbolSprites = new();

    [Header("------------------- Value Section ----------------")]
    public int availableGold { get; private set; }

    int betAmount;
    int r1ID, r2ID, r3ID;
    int magicNumber = -1;
    int obtainedGold;
    int n, o, p;
    [SerializeField] int initialGold = 2000;

    [Header("------------------- GameObject Section ----------------")]
    [SerializeField] GameObject betPanel;
    [SerializeField] GameObject popupPanel;
    [SerializeField] GameObject stickPressed;
    [SerializeField] GameObject startBTN;
    [SerializeField] GameObject vfx;

    [Header("------------------- Button Section ----------------")]
    [SerializeField] Button yesBTN;
    [SerializeField] Button noBTN;
    [SerializeField] Button okBTN;

    [SerializeField] Button stick;

    [Header("------------------- TextBox Section ----------------")]
    [SerializeField] TMP_Text goldBarText;
    [SerializeField] TMP_Text infoTitleText;
    [SerializeField] TMP_Text infoMsgText;

    [Header("------------------- Audio Section ----------------")]
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource mainAud;
    [SerializeField] AudioSource girlSource;
    [SerializeField] AudioSource reel1Aud, reel2Aud, reel3Aud;
    [SerializeField] AudioClip runningClip, stopedClip, winClip;
    [SerializeField] AudioClip yayClip, giggleClip;

    [Header("------------------- Others ----------------")]
    bool stopReel1 = false, stopReel2 = false, stopReel3 = false;

    #endregion

    // Creating Singleton for GameManager
    private void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(Instance);
        Instance = this;
    }

    void Start()
    {
        InitializeGame();
    }

    //Initializing Game Data
    void InitializeGame()
    {
        availableGold = initialGold;
        UpdateGoldBar();
        stick.interactable = false;
        stickPressed.SetActive(false);

        magicNumber = Random.Range(5, 8);
    }
   
    // RotateReel 1 is called to rotate symbols/animate reel1 until stopped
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

    // RotateReel 2 is called to rotate symbols/animate reel2 until stopped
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

    // RotateReel 3 is called to rotate symbols/animate reel3 until stopped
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

    //Activates bet panel on bet click
    public void OnStartClick()
    {
        startBTN.SetActive(false);
        ActivateObject(betPanel);
    }

    // Closes bet panel on exit click
    public void OnExitClick()
    {
        betPanel.SetActive(false);
        ActivateObject(startBTN);
    }

    // Creates a pop up for bet confirmation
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

            girlSource.clip = giggleClip;
            girlSource.Play();

            okBTN.gameObject.SetActive(true);
        }
    }

    // Opens pop up and Displays bet result
    public void ShowResultopUP()
    {
        ActivateObject(popupPanel);

        //On User win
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
        // On user lose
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

    // Deducts availableGold on bet confirmation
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

    // closes pop up when bet canceled
    public void OnBetCanceled()
    {
        DeactivateObject(popupPanel);
        betAmount = 0;

        yesBTN.gameObject.SetActive(false);
        noBTN.gameObject.SetActive(false);
    }

    // Updates availableGold on Gold Display bar
    void UpdateGoldBar()
    {
        goldBarText.text = $"{availableGold}";
    }

    // Enables Machine Stick Interactivity
    public void EnableStick()
    {
        stick.interactable = true;
    }

    // Generates Random number per reel and Rotates them for certain number of seconds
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

    // Reel Stopper Helper
    void Stop1() { stopReel1 = true; }
    void Stop2() { stopReel2 = true; }
    void Stop3() { stopReel3 = true; }

    // Returns Reward Multiplier based on the symbol id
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

    // updates available gold on bet win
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

    // Deducts Gold from availableGold on bet confirm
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

    // Deactivate helper
    public void DeactivateObject(GameObject obj)
    {
        obj.SetActive(false);
        sfxSource.Play();
    }

    // Activate Helper
    public void ActivateObject(GameObject obj)
    {
        obj.SetActive(true);
        sfxSource.Play();
    }
}
