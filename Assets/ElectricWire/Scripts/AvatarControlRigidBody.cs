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

        void Start()
        {
            rb = GetComponent<Rigidbody>();
            capsuleCollider = GetComponentInChildren<CapsuleCollider>();

            if (cameraHolder == null)
                cameraHolder = transform.GetChild(0);

            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        void Update()
        {
            HandleCursorLock();

            if (EventSystem.current.currentSelectedGameObject != null)
                return;

            HandleLook();
            HandleModeToggles();
            HandleZoomScroll();

            spacePressed = Input.GetKey(KeyCode.Space);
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

            xRotation += Input.GetAxis("Mouse X") * lookSensitivity;
            transform.rotation = Quaternion.Euler(0f, xRotation, 0f);

            yRotation -= Input.GetAxis("Mouse Y") * lookSensitivity;
            yRotation = Mathf.Clamp(yRotation, -90f, 90f);
            cameraHolder.localRotation = Quaternion.Euler(yRotation, 0f, 0f);
        }

        void HandleMovement()
        {
            Vector3 input = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical")).normalized;

            Vector3 moveDir = transform.TransformDirection(input);
            float speed = Input.GetKey(KeyCode.LeftShift) ? runSpeed : walkSpeed;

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
            isGrounded = Physics.CheckCapsule(capsuleCollider.bounds.center,
                new Vector3(capsuleCollider.bounds.center.x, capsuleCollider.bounds.min.y, capsuleCollider.bounds.center.z),
                0.1f);

            if (spacePressed && isGrounded && !flightMode)
            {
                rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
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
                rb.useGravity = !rb.useGravity;

            if (Input.GetKeyDown(KeyCode.Z))
                flightMode = !flightMode;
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
