using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Sound")]
    [SerializeField] private AudioSource walkSound;
    [SerializeField] private AudioSource runningSound;
    [SerializeField] private AudioClip jumpSound;
    [SerializeField] private AudioClip landSound;
    [SerializeField] private float minFallSpeed = 2f;

    [Header("Footstep Smoothing")]
    [SerializeField] private float soundStopDelay = 0.15f; // how long the condition must stay false before stopping
    [SerializeField] private float startSpeedSqr = 0.4f;   // speed needed to start
    [SerializeField] private float stopSpeedSqr = 0.1f;    // speed below which it may stop

    private bool isMovingOnGround;
    private float soundStopTimer;



    public float walkSpeed = 3.5f;
    public float sprintSpeed = 6f;
    public float rotationSpeed = 12f;



    [SerializeField] private float maxGroundAngle = 45f;

    private Vector3 groundNormal;
    private Vector3 bestNormal;
    private bool touchingGround;

    // All wall-like contacts (steeper than maxGroundAngle) collected during the last physics step.
    // Kept separate from the ground normal so a wall touching while standing on the floor is still detected.
    private readonly List<Vector3> wallNormals = new List<Vector3>(8);
    private const int MaxWallContacts = 8;

    private PhysicsMaterial playerMaterial;
    private bool frictionEnabled = true;



    public bool canJump;
    public bool isGrounded;
    public float jumpForce = 6f;
    public float fallMultiplier = 2.5f;
    public float jumpCutOffTreshold = 1.2f;

    private Rigidbody rb;
    private Vector3 moveDir;


    private bool isRunning;
    private bool wasGrounded = true;
    private float lastFallSpeed;

    [SerializeField] private bool isOnSteepSurface;
    [SerializeField] private Transform cameraTransform;


    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        SetupFrictionMaterial();
    }


    private void SetupFrictionMaterial()
    {
        playerMaterial = new PhysicsMaterial("PlayerMaterial");
        playerMaterial.frictionCombine = PhysicsMaterialCombine.Minimum;
        SetFriction(true);

        foreach (Collider col in GetComponentsInChildren<Collider>())
        {
            if (!col.isTrigger)
                col.sharedMaterial = playerMaterial;
        }
    }

    private void SetFriction(bool enabled)
    {
        frictionEnabled = enabled;

        // 1 with Minimum combine means "use whatever friction the other surface has".
        float value = enabled ? 1f : 0f;
        playerMaterial.dynamicFriction = value;
        playerMaterial.staticFriction = value;
    }

    private void UpdateFriction()
    {
        if (isGrounded != frictionEnabled)
            SetFriction(isGrounded);
    }

    void LateUpdate()
    {
        if (GameManager.IsGameActive && !GameManager.IsGamePaused)
        {
            // Input
            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");

            // Camera-relative conversion
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            moveDir = (camForward * z + camRight * x).normalized;

            if (Input.GetKeyDown(KeyCode.Space) && isGrounded && canJump)
            {
                HandleJump();
            }


        }

        UpdateWalkSound();
    }

    void FixedUpdate()
    {
        UpdateGroundState();
        UpdateFriction();
        HandleLanding();


        if (!GameManager.isInventoryOpened)
        {
            HandleMovent();

            if (Input.GetKey(KeyCode.Mouse0) || Input.GetKey(KeyCode.Mouse1))
            {
                //FaceMousePosition();
                FaceCameraDirection();
            }
            else
            {
                HandleRotation();
            }
            ApplyExtraGravity();
        }
        else
        {
            Vector3 vel = rb.linearVelocity;
            vel.x = 0;
            vel.z = 0;
            rb.linearVelocity = vel;
        }

        // Wall contacts are refilled by OnCollision* during the next physics step.
        wallNormals.Clear();
    }

    void HandleMovent()
    {
        float currentSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentSpeed = sprintSpeed * PlayerStats.Instance.speedMultiplier;
            isRunning = true;
        }
        else
        {
            currentSpeed = walkSpeed;
            isRunning = false;
        }

        Vector3 velocity = moveDir * currentSpeed;

        // Remove the part of the movement that pushes into any wall / steep surface.
        // Sideways movement along the wall is kept, and with zero friction gravity slides the player down.
        for (int i = 0; i < wallNormals.Count; i++)
        {
            Vector3 flatNormal = new Vector3(wallNormals[i].x, 0f, wallNormals[i].z);

            if (flatNormal.sqrMagnitude < 0.0001f) continue;

            flatNormal.Normalize();

            float into = Vector3.Dot(velocity, flatNormal); // negative = moving into the wall
            if (into < 0f)
                velocity -= flatNormal * into;
        }

        velocity.y = rb.linearVelocity.y;
        rb.linearVelocity = velocity;
    }


    void HandleRotation()
    {
        if (moveDir.magnitude < 0.1f) return;

        Quaternion targetRot = Quaternion.LookRotation(moveDir);
        rb.rotation = Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
    }

    void HandleJump()
    {

        Vector3 jumpVelocity = rb.linearVelocity;

        jumpVelocity.y = jumpForce;

        rb.linearVelocity = jumpVelocity;

        isGrounded = false;

        canJump = false;

        if (jumpSound != null)
            SoundFxManager.instance.PlaySoundEffect(jumpSound, transform, 0.5f);

    }

    private void HandleLanding()
    {
        if (!isGrounded)
            lastFallSpeed = -rb.linearVelocity.y; // positive when falling

        if (!wasGrounded && isGrounded && lastFallSpeed >= minFallSpeed && landSound != null)
            SoundFxManager.instance.PlaySoundEffect(landSound, transform, 0.5f);

        wasGrounded = isGrounded;
    }
    void ApplyExtraGravity()
    {
        if (rb.linearVelocity.y < jumpCutOffTreshold) // falling
        {
            rb.linearVelocity += Vector3.up * Physics.gravity.y * fallMultiplier * Time.fixedDeltaTime;
        }
    }

    void FaceMousePosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);        //Converts the mouse position in screen coordinates to a ray in world space.
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero); // y=0 plane
        float rayDistance;

        if (groundPlane.Raycast(ray, out rayDistance))                      //Finds where the ray from the camera intersects the ground plane.
        {
            Vector3 pointToLook = ray.GetPoint(rayDistance);
            Vector3 lookDirection = pointToLook - transform.position;
            lookDirection.y = 0; // Keep rotation horizontal

            if (lookDirection != Vector3.zero)
            {
                Quaternion targetRot = Quaternion.LookRotation(lookDirection);

                rb.rotation = Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime);
            }
        }
    }

    public void FaceCameraDirection()
    {
        Vector3 camForward = cameraTransform.forward;
        camForward.y = 0f;

        if (camForward.sqrMagnitude < 0.0001f) return; // camera looking straight down/up, no valid direction

        camForward.Normalize();
        Quaternion targetRot = Quaternion.LookRotation(camForward);
        rb.rotation = Quaternion.Slerp(rb.rotation, targetRot, rotationSpeed * Time.fixedDeltaTime * 3);
    }




    void UpdateWalkSound()
    {
        Vector3 flatVel = rb.linearVelocity;
        flatVel.y = 0f;

        // hysteresis: a higher bar to start than to keep going
        float threshold = isMovingOnGround ? stopSpeedSqr : startSpeedSqr;
        bool shouldPlay = isGrounded && !isOnSteepSurface && flatVel.sqrMagnitude > threshold;

        if (shouldPlay)
        {
            isMovingOnGround = true;
            soundStopTimer = soundStopDelay;
        }
        else
        {
            soundStopTimer -= Time.deltaTime;
            if (soundStopTimer <= 0f)
                isMovingOnGround = false;
        }

        if (GameManager.IsGamePaused || !GameManager.IsGameActive)
        {
            if (walkSound != null)
                walkSound.enabled = false;

            if (runningSound != null)
                runningSound.enabled = false;
        }

        if (walkSound != null)
            walkSound.enabled = isMovingOnGround && !isRunning;

        if (runningSound != null)
            runningSound.enabled = isMovingOnGround && isRunning;
    }


    // OnCollisionStay doesn't fire on the very first contact step, so Enter feeds the same logic.
    private void OnCollisionEnter(Collision collision)
    {
        OnCollisionStay(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Ground")) return;

        // A surface is a wall when its normal points up less than the max ground angle allows.
        float wallMaxNormalY = Mathf.Cos(maxGroundAngle * Mathf.Deg2Rad);

        for (int i = 0; i < collision.contactCount; i++)
        {
            Vector3 n = collision.GetContact(i).normal;

            if (!touchingGround || n.y > bestNormal.y)
            {
                bestNormal = n;
                touchingGround = true;
            }

            // n.y > -0.3f ignores ceilings
            if (n.y < wallMaxNormalY && n.y > -0.3f && wallNormals.Count < MaxWallContacts)
                wallNormals.Add(n);
        }
    }

    private void UpdateGroundState()
    {
        if (touchingGround)
        {
            bool steep = Vector3.Angle(bestNormal, Vector3.up) > maxGroundAngle;
            isOnSteepSurface = steep;
            isGrounded = !steep;
            canJump = !steep;
            if (steep) groundNormal = bestNormal;
        }
        else
        {
            isOnSteepSurface = false;
            isGrounded = false;
            canJump = false;
        }

        touchingGround = false;
    }

}