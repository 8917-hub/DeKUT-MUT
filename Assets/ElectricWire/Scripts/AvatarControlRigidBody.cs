using UnityEngine;
using UnityEngine.EventSystems;

namespace ElectricWire
{
    public class AvatarControlRigidBody : MonoBehaviour
    {
        [Header("Movement Settings")]
        public float walkSpeed = 5f;
        public float runSpeed = 8f;
        public float jumpForce = 6f;
        public float lookSensitivity = 2f;

        [Header("Camera Settings")]
        public Transform cameraHolder;
        private Vector3 cameraThird = new Vector3(0f, 2.5f, 0.5f);
        private Vector3 cameraFirst = new Vector3(0f, 1.9f, 0.4f);

        private Rigidbody rb;
        private CapsuleCollider capsuleCollider;

        private float xRotation;
        private float yRotation;
        private bool isGrounded;
        private bool isCrouching;
        private bool flightMode = false;
        private bool spacePressed = false;

        private InputManager inputManager;

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            capsuleCollider = GetComponentInChildren<CapsuleCollider>();

            if (cameraHolder == null)
                cameraHolder = transform.GetChild(0);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            inputManager = FindObjectOfType<InputManager>();
            if (inputManager == null)
            {
                Debug.LogError("InputManager not found. Please ensure InputManager is present in the scene.");
            }
        }

        void Update()
        {
            HandleCursorLock();

            if (EventSystem.current.currentSelectedGameObject != null)
                return;

            HandleLook();
            HandleModeToggles();
            HandleZoomScroll();

            if (Input.GetKey(KeyCode.Space))
                spacePressed = true;
            else
                spacePressed = false;
        }

        void FixedUpdate()
        {
            if (EventSystem.current.currentSelectedGameObject != null)
                return;

            HandleMovement();
            HandleJump();
            HandleCrouch();
        }

        void HandleCursorLock()
        {
            if (Input.GetKeyDown(KeyCode.Tab))
            {
                if (Cursor.lockState == CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                else
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }
        }

        void HandleLook()
        {
            if (Cursor.lockState != CursorLockMode.Locked) return;

            if (inputManager == null)
            {
                Debug.LogWarning("No InputManager available for look.");
                return;
            }

            var inputHandler = inputManager.GetInputHandler();
            Vector2 lookInput = inputHandler.GetLook();
            xRotation += lookInput.x * lookSensitivity;
            transform.rotation = Quaternion.Euler(0f, xRotation, 0f);

            yRotation -= lookInput.y * lookSensitivity;
            yRotation = Mathf.Clamp(yRotation, -90f, 90f);
            cameraHolder.localRotation = Quaternion.Euler(yRotation, 0f, 0f);
        }

        void HandleMovement()
        {
            if (inputManager == null)
            {
                Debug.LogWarning("No InputManager available for movement.");
                return;
            }

            var inputHandler = inputManager.GetInputHandler();
            Vector2 movementInput = inputHandler.GetMovement();
            Vector3 input = new Vector3(movementInput.x, 0, movementInput.y).normalized;

            Vector3 moveDir = transform.TransformDirection(input);

            bool isRunning = Input.GetKey(KeyCode.LeftShift);
            float speed = isRunning ? runSpeed : walkSpeed;

            Vector3 move = moveDir * speed * Time.fixedDeltaTime;

            if (flightMode)
            {
                if (spacePressed)
                    move += Vector3.up * speed * Time.fixedDeltaTime;

                if (Input.GetKey(KeyCode.C))
                    move -= Vector3.up * speed * Time.fixedDeltaTime;

                rb.linearVelocity = move;
            }
            else
            {
                Vector3 velocity = rb.linearVelocity;
                velocity.x = move.x / Time.fixedDeltaTime;
                velocity.z = move.z / Time.fixedDeltaTime;
                rb.linearVelocity = velocity;
            }
        }

        void HandleJump()
        {
            isGrounded = Physics.CheckCapsule(
                capsuleCollider.bounds.center,
                new Vector3(capsuleCollider.bounds.center.x, capsuleCollider.bounds.min.y, capsuleCollider.bounds.center.z),
                0.1f);

            if (spacePressed && isGrounded && !flightMode)
            {
                Vector3 v = rb.linearVelocity;
                v.y = jumpForce;
                rb.linearVelocity = v;
            }
        }

        void HandleCrouch()
        {
            if (Input.GetKey(KeyCode.C) && !flightMode)
            {
                if (!isCrouching)
                {
                    transform.GetChild(1).localScale = new Vector3(1f, 0.5f, 1f);
                    isCrouching = true;
                }
            }
            else if (isCrouching)
            {
                transform.GetChild(1).localScale = new Vector3(1f, 1f, 1f);
                isCrouching = false;
            }
        }

        void HandleModeToggles()
        {
            if (Input.GetKeyDown(KeyCode.G))
            {
                rb.useGravity = !rb.useGravity;
                Debug.Log($"Gravity toggled: {rb.useGravity}");
            }

            if (Input.GetKeyDown(KeyCode.Z))
            {
                flightMode = !flightMode;
                Debug.Log($"Flight mode toggled: {flightMode}");
            }
        }

        void HandleZoomScroll()
        {
            if (!ElectricManager.electricManager.CanTriggerComponent()) return;

            float scroll = Input.mouseScrollDelta.y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                Vector3 localPos = Camera.main.transform.localPosition;
                float newZ = Mathf.Clamp(localPos.z + scroll, -50f, 0f);
                Camera.main.transform.localPosition = new Vector3(localPos.x, localPos.y, newZ);

                cameraHolder.localPosition = newZ == 0 ? cameraFirst : cameraThird;
            }
        }
    }
}
