using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class Minigame : MonoBehaviour
{
    public enum MinigameState
    {
        Idle,
        Running,
        Result
    }
    
    
    [Header("References")]
    public RectTransform trackArea;
    public RectTransform marker;
    public RectTransform successZone;
    public TMP_Text resultText;
    public Transform playerTransform;

    
    [Header("Settings")]
    [SerializeField] private float baseMarkerSpeed = 50f;
    [SerializeField] private bool randomizeZone = true;
    [SerializeField] private Vector2 zoneSizeRange = new Vector2(0.18f, 0.35f);
    [SerializeField] private Vector2 zoneCenterClamp = new Vector2(0.15f, 0.85f);
    [SerializeField] private bool autoStartOnEnable = false;
    [SerializeField] private float resultDisplayTime = 1.5f;
    private float resultTimer;  
    public float successZoneMultiplier = 1f; // Multiplier for success zone size (for powerups)
    public InputAction stopAction;
    public float speedStacks = 4; // Number of active speed boost stacks

    [Header("Events")]
    public UnityEvent onMinigameStart;
    public UnityEvent onMinigameSuccess;
    public UnityEvent onMinigameFail;

    [HideInInspector] public MinigameState state = MinigameState.Idle;
    private float markerDirection = 1f;
    private float markerPosition;

    [SerializeField] private Vector3 barPosOffset = new Vector3(200f, 200f, 0f);
    private void OnEnable()
    {
        stopAction.Enable();
        if (autoStartOnEnable)
        {
            StartMinigame();   
        }
    }
    
    private void OnDisable()
    {
        stopAction.Disable();
    }
    
    private void Update()
    {
        FollowPlayer();
        UpdateVisibility();
        switch (state)
        {

            case MinigameState.Running:
                UpdateMarkerMovement();
                
                // Check for stop input
                if (stopAction.triggered) CheckResult();
                break;

            case MinigameState.Result:
                state = MinigameState.Idle;
                break;

            case MinigameState.Idle:
                resultTimer -= Time.deltaTime;
                if (resultTimer <= 0f && resultText) resultText.text = "";
                break;
        }
    }
    private void OnStopAction(InputAction.CallbackContext context)
    {
        if (state == MinigameState.Running) CheckResult();
        
    }
    
    public void StartMinigame()
    {
        if (!ValidateReferences()) return;
        if (resultText) resultText.text = "";
        if (randomizeZone) RandomizeSuccessZone();

        resultTimer = resultDisplayTime; // Reset result timer
        onMinigameStart?.Invoke();

        markerPosition = Random.Range(0.05f, 0.95f);
        markerDirection = Random.value < 0.5f ? 1f : -1f;
        ApplyMarkerPosition();

        state = MinigameState.Running;
    }
    
    public void CancelFishing()
    {
        //Cancel the minigame and reset state
        state = MinigameState.Idle;
        if (resultText) resultText.text = "";
    }
    
    private void UpdateMarkerMovement()
    {
        float markerSpeed = baseMarkerSpeed + (speedStacks * 50f);
        float trackHeight = trackArea.rect.height;
        markerPosition += markerDirection * markerSpeed / trackHeight * Time.deltaTime;

        if (markerPosition >= 1f)
        {
            markerPosition = 1f;
            markerDirection = -1f;
        }
        else if (markerPosition <= 0f)
        {
            markerPosition = 0f;
            markerDirection = 1f;
        }
        
        ApplyMarkerPosition();
    }

    private void ApplyMarkerPosition()
    {
        if (!trackArea || !marker) return;
        float targetY = Mathf.Lerp(GetTrackBottom(), GetTrackTop(), markerPosition);
        var pos = marker.anchoredPosition;
        pos.y = targetY;
        marker.anchoredPosition = pos;
    }
    
    private void CheckResult()
    {
        state = MinigameState.Result;
        bool success = IsMarkerInSuccessZone();
        if (success)
        {
            if (resultText) resultText.text = "Success!";
            onMinigameSuccess?.Invoke();
        }
        else
        {
            if (resultText) resultText.text = "The Fish got away...";
            onMinigameFail?.Invoke();
        }
    }
    
    private bool IsMarkerInSuccessZone()
    {
        if (!marker || !successZone) return false;
        float markerY = marker.anchoredPosition.y;
        float zoneHalf = successZone.rect.height / 2f;
        float zoneCenter = successZone.anchoredPosition.y;
        float zoneMin = zoneCenter - zoneHalf;
        float zoneMax = zoneCenter + zoneHalf;
        return markerY >= zoneMin && markerY <= zoneMax;
    }
    
    private void RandomizeSuccessZone()
    {
        if (!trackArea || !successZone) return;
        // Determine zone size
        float trackHeight = trackArea.rect.height;
        float zoneSize = Random.Range(zoneSizeRange.x, zoneSizeRange.y) * successZoneMultiplier;
        float zoneHeight = Mathf.Clamp(zoneSize, 0.05f, 0.9f) * trackHeight;

        // Determine center position within clamped range
        float minCenter = Mathf.Lerp(GetTrackBottom(), GetTrackTop(), zoneCenterClamp.x);
        float maxCenter = Mathf.Lerp(GetTrackBottom(), GetTrackTop(), zoneCenterClamp.y);
        float centerY = Random.Range(minCenter, maxCenter);

        var size = successZone.sizeDelta;
        size.y = zoneHeight;
        successZone.sizeDelta = size;

        var pos = successZone.anchoredPosition;
        pos.y = Mathf.Clamp(centerY, GetTrackBottom() + zoneHeight / 2f, GetTrackTop() - zoneHeight / 2f);
        successZone.anchoredPosition = pos;
    }

    private float GetTrackTop() => trackArea.rect.height / 2f;
    private float GetTrackBottom() => -trackArea.rect.height / 2f;

    private bool ValidateReferences()
    {
        if (!trackArea)
        {
            Debug.LogWarning("Minigame: Track Area reference is missing.");
            return false;
        }
        if (!marker)
        {
            Debug.LogWarning("Minigame: Marker reference is missing.");
            return false;
        }
        if (!successZone)
        {
            Debug.LogWarning("Minigame: Success Zone reference is missing.");
            return false;
        }
        return true;
    }

    public void PressStop() // Debugging - If stop needed 
    {
        if (state == MinigameState.Running)
        {
            CheckResult();
        }
    }
    
    public void Retry() => StartMinigame(); // Debugging - If retry needed

    private void UpdateVisibility()
    {
        if (!ValidateReferences()) return;

        trackArea.gameObject.SetActive(state == MinigameState.Running);
        marker.gameObject.SetActive(state == MinigameState.Running);
        successZone.gameObject.SetActive(state == MinigameState.Running);
    }


    private void FollowPlayer()
    {
     if (!playerTransform || !trackArea) return;
    
     // Convert player world position to screen position, then to canvas position
     Vector3 screenPos = Camera.main.WorldToScreenPoint(playerTransform.position);
    
        // Add offset (e.g., 100 pixels to the left)
        screenPos += (Vector3)barPosOffset;

     // Convert to canvas position
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            trackArea.parent as RectTransform,
            screenPos,
            Camera.main,
            out Vector2 localPos
        );

    trackArea.anchoredPosition = localPos;
    }
    public void AddSpeedStack()
    {
        speedStacks++;
       
    }
    public void RemoveSpeedStack()
    {
        speedStacks = Mathf.Max(0, speedStacks - 1);
    }
}