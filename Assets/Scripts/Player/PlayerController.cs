using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        private const string SPEED = "Speed";
        
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Animator animator;
        
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float joystickRadius = 150f;
        [SerializeField] private float deadZone = 0.2f;
        
        private Rigidbody2D rb;
        
        private Vector2 movement;
        private Vector2 lastMovement;
        private Vector2 touchStartPosition;
        private bool isTouching;
        private int currentTouchId = -1;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        private void Update()
        {
            HandleTouchInput();
            UpdateSprite();
        }

        private void HandleTouchInput()
        {
            Touchscreen touchscreen = Touchscreen.current;
            if (touchscreen == null) return;
            
            for (int i = 0; i < touchscreen.touches.Count; i++)
            {
                var touch = touchscreen.touches[i];
                int touchId = touch.touchId.ReadValue();
                
                if (touch.press.wasPressedThisFrame && !isTouching)
                {
                    currentTouchId = touchId;
                    touchStartPosition = touch.position.ReadValue();
                    isTouching = true;
                }
                
                if (isTouching && touchId == currentTouchId)
                {
                    if (touch.press.isPressed)
                    {
                        Vector2 currentPosition = touch.position.ReadValue();
                        Vector2 delta = currentPosition - touchStartPosition;
                        
                        float distance = delta.magnitude;
                        if (distance > joystickRadius) delta = delta.normalized * joystickRadius;
                        
                        Vector2 normalizedInput = delta / joystickRadius;
                        
                        if (normalizedInput.magnitude < deadZone)
                        {
                            movement = Vector2.zero;
                        }
                        else
                        {
                            float magnitude = (normalizedInput.magnitude - deadZone) / (1f - deadZone);
                            movement = normalizedInput.normalized * magnitude;
                        }
                    }
                    else
                    {
                        isTouching = false;
                        currentTouchId = -1;
                        movement = Vector2.zero;
                    }
                    break;
                }
            }
        }

        private void UpdateSprite()
        {
            if (movement.sqrMagnitude > 0.01f) lastMovement = movement;
            
            animator.SetFloat("moveX", lastMovement.x);
            animator.SetFloat("moveY", lastMovement.y);
            animator.SetFloat("speed", movement.magnitude);
        }

        public void SpeedBoostPickup(float speedMultiplier, float duration)
        {
            moveSpeed *= speedMultiplier;
            StartCoroutine(SpeedBoostStop(speedMultiplier, duration));
        }

        private IEnumerator SpeedBoostStop(float moveSpeedMultiplier, float duration)
        {
            yield return new WaitForSeconds(duration);
            
            moveSpeed /= moveSpeedMultiplier;
        }

        public void GottaGoFast(float moveSpeedMultiplier)
        {
            moveSpeed *= moveSpeedMultiplier;
        }
        
        public void GottaGoFastRemove(float moveSpeedMultiplier)
        {
            moveSpeed /= moveSpeedMultiplier;
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = movement * moveSpeed;
        }
    }
}
