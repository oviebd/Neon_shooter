using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace NeonSurvivor
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerMovement : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float moveSpeed = 5f;

        [Header("Input")]
        [Tooltip("Assign the Fixed Joystick object or its FixedJoystick component — not the UI Image.")]
        [SerializeField] private Component joystick;

        [Tooltip("Keyboard fallback for editor testing when no joystick is assigned.")]
        [SerializeField] private bool enableKeyboardFallback = true;

        private Rigidbody2D _rigidbody;
        private Joystick _joystick;
        private Vector2 _lastFacingDirection = Vector2.up;
        private float _speedMultiplier = 1f;
        private float _burstSpeedMultiplier = 1f;

        public Vector2 LastFacingDirection => _lastFacingDirection.sqrMagnitude > 0.001f
            ? _lastFacingDirection
            : Vector2.up;

        public void SetSpeedMultiplier(float multiplier)
        {
            _speedMultiplier = Mathf.Max(multiplier, 0.01f);
        }

        public void SetBurstSpeedMultiplier(float multiplier)
        {
            _burstSpeedMultiplier = Mathf.Max(multiplier, 1f);
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _joystick = ResolveJoystick(joystick);
        }

        private static Joystick ResolveJoystick(Component source)
        {
            if (source == null)
            {
                return null;
            }

            if (source is Joystick joystick)
            {
                return joystick;
            }

            return source.GetComponent<Joystick>();
        }

        private void FixedUpdate()
        {
            if (!GameManager.IsGameplayActive)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 input = ReadInput();

            if (input.sqrMagnitude > 1f)
            {
                input.Normalize();
            }

            if (input.sqrMagnitude > 0.001f)
            {
                _lastFacingDirection = input;
            }

            _rigidbody.linearVelocity = input * moveSpeed * _speedMultiplier * _burstSpeedMultiplier;
        }

        private Vector2 ReadInput()
        {
            Vector2 joystickInput = ReadJoystickInput();
            if (joystickInput.sqrMagnitude > 0.001f)
            {
                return joystickInput;
            }

            if (!enableKeyboardFallback)
            {
                return Vector2.zero;
            }

            return ReadKeyboardInput();
        }

        private Vector2 ReadKeyboardInput()
        {
#if ENABLE_INPUT_SYSTEM
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            float x = 0f;
            float y = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            {
                x -= 1f;
            }

            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            {
                x += 1f;
            }

            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            {
                y -= 1f;
            }

            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            {
                y += 1f;
            }

            return new Vector2(x, y);
#else
            return new Vector2(
                Input.GetAxisRaw("Horizontal"),
                Input.GetAxisRaw("Vertical"));
#endif
        }

        private Vector2 ReadJoystickInput()
        {
            return _joystick != null ? _joystick.Direction : Vector2.zero;
        }
    }
}
