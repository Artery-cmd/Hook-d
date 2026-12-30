using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    private Animator animator;
    public InputAction fishControls;
    private MoveBoat boat;
    public GameObject MinigameController;
    private Minigame minigame;
    private bool isFishing = false;
    private bool meetSpeedLimit = false;
    private float speedLimit = 2f;
    private float delay = 0f;

    private bool catchingStarted;
    private bool minigameActive;
    public AudioSource fishingAudio;
    public AudioClip successClip;
    public AudioClip failClip;
    public AudioClip reelClip;

    void Awake()
    {
        animator = GetComponent<Animator>();
        boat = GetComponentInParent<MoveBoat>();
        minigame = MinigameController.GetComponent<Minigame>();
        //Using Events to handle minigame results
        minigame.onMinigameSuccess.AddListener(OnSuccess);
        minigame.onMinigameFail.AddListener(OnFail);
        minigame.onMinigameStart.AddListener(OnStart);
    }

    void OnDestroy()
    {
        minigame.onMinigameSuccess.RemoveListener(OnSuccess);
        minigame.onMinigameFail.RemoveListener(OnFail);
        minigame.onMinigameStart.RemoveListener(OnStart);
    }

    void OnEnable()
    {
        fishControls.Enable();
    }
    void OnDisable()
    {
        fishControls.Disable();
    }
    // Update is called once per frame
    void Update()
    {
        //Ensure boat is below speed limit to fish
        if (boat.rb.linearVelocity.magnitude <= speedLimit) meetSpeedLimit = true;
        else meetSpeedLimit = false;
        
        if (minigameActive) return; //Skip if minigame is active

        isFishing = fishControls.ReadValue<float>() > 0;
        animator.SetBool("isFishing", isFishing);

        if (!meetSpeedLimit && fishControls.enabled)
        {
            fishControls.Disable();
            isFishing = false;
        }
        else if (meetSpeedLimit && !fishControls.enabled)
        {
            fishControls.Enable();
        }
        //Animation Logic
        if (isFishing && !catchingStarted && meetSpeedLimit)
        {
            //Random delay between 2 and 4 seconds
            delay = Random.Range(2f, 4f);
            catchingStarted = true;
            boat.moveControls.Disable();
            Invoke(nameof(StartMinigame), delay);

        }
        if (!isFishing && catchingStarted && !minigameActive)
        {
            CancelInvoke(nameof(StartMinigame));
            catchingStarted = false;
            boat.moveControls.Enable();
        }

    }
    // Minigame Handling
    private void StartMinigame()
    {
        //Play Catch Animation
        isFishing = false;
        animator.SetTrigger("Catch");
        
        minigame.StartMinigame(); // Start the minigame
        fishingAudio.loop = true;
        fishingAudio.PlayOneShot(reelClip);
        
    }
    private void OnSuccess() //Minigame Success
    {
        minigameActive = false;
        catchingStarted = false;
        // Re-enable controls
        fishControls.Enable();
        boat.moveControls.Enable();
        fishingAudio.Stop();
        fishingAudio.PlayOneShot(successClip);
        fishingAudio.loop = false;
        
        // Unfreeze the animation on current frame
        animator.speed = 1f;
    }

    private void OnFail() //Minigame Fail
    {
        minigameActive = false;
        Debug.Log("Failed to catch a fish.");
        catchingStarted = false;
        // Re-enable controls
        fishControls.Enable();
        boat.moveControls.Enable();
        fishingAudio.Stop();
        fishingAudio.PlayOneShot(failClip);
        fishingAudio.loop = false;
        
        // Unfreeze the animation on current frame
        animator.speed = 1f;
    }

    private void OnStart() //Minigame Start
    {
        minigameActive = true;
        fishControls.Disable();
        boat.moveControls.Disable();
        
        // Freeze the animation on current frame
        animator.speed = 0f;
    }
}