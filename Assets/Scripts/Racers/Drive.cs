using System;
using System.Collections;
using UnityEngine;
using FMODUnity;

public class Drive : MonoBehaviour
{
    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    public RacerController Racer { get; private set; }
    
    public Character character { get; private set; }

    private Kart kart;

    public float m_currentSpeed = 0.0f;
    public bool isGrounded { get; private set; }
    public bool hasTricked { get; private set; }
    private RaycastHit groundHitInfo;

    private float m_speedModifier = 1.0f;
    private Coroutine m_resetTimer;
    // private float m_turnSpeed = 0.0f;
    // private bool m_isDrifting = false;
    private int m_driftAngle = 0;
    public StudioEventEmitter drivingAudio;
    private Rigidbody rigidbody;
    private SphereCollider kartSphereCollider;
    public LayerMask ground;
    public int mode { get; private set; }
    private Animator animator;
    private GameObject _dust;

    public void AssignController(RacerController newRacerController)
    {
        Racer = newRacerController;
    }

    public void Initialize(Character newCharacter, Kart newKart)
    {
        character = newCharacter;
        kart = newKart;
        drivingAudio = AudioManager.instance.createEmitter(AudioEvents.instance.basicCarDrive, this.gameObject);
        drivingAudio.Play();
        rigidbody = gameObject.GetComponent<Rigidbody>();
        kartSphereCollider = kart.kartPrefab.GetComponent<SphereCollider>();
        ground = LayerMask.GetMask("GroundLayer");
        animator = character.characterObject.GetComponent<Animator>();

        _dust = transform.Find("DustVFX").gameObject;
        if (_dust == null)
        {
            Debug.LogError("Could not find kart dust.");
        }
    }

    public void Accelerate(float amplitude)
    {
        if (!isGrounded) return;
        
        float initialFrameSpeed = m_currentSpeed;
        m_currentSpeed += kart._maxAcceleration * amplitude * Time.fixedDeltaTime * m_speedModifier;

        if (m_currentSpeed > kart._maxSpeed * m_speedModifier)
        {
            m_currentSpeed = kart._maxSpeed * m_speedModifier;
            m_currentSpeed -= Time.fixedDeltaTime * m_speedModifier * kart._maxAcceleration;
            if (m_currentSpeed < kart._maxSpeed)
            {
                m_currentSpeed = kart._maxSpeed * m_speedModifier;
            }
        }

        if (m_currentSpeed < -kart._maxSpeed * m_speedModifier / 2)
            m_currentSpeed = -kart._maxSpeed * m_speedModifier / 2;

        //float velocityUpdate = (m_currentSpeed + initialFrameSpeed) / 2 * Time.fixedDeltaTime * m_speedModifier;
        //transform.position += transform.forward * velocityUpdate;
        float speed = (m_currentSpeed + initialFrameSpeed) / 2 * m_speedModifier;
        Vector3 forward = rigidbody.rotation * Vector3.forward;

        Vector3 velocity = speed * forward;
        velocity.y = rigidbody.linearVelocity.y;
        rigidbody.linearVelocity = velocity;

        UpdateSound(1);
        if (animator != null)
        {
            animator.SetFloat(SpeedHash, m_currentSpeed);
            animator.speed = m_currentSpeed / 40 + 1;
        }
    }

    public void Decelerate(float amplitude, float a)
    {
        float initialFrameSpeed = m_currentSpeed;
        m_currentSpeed += -a * amplitude * Time.fixedDeltaTime * m_speedModifier;

        if (m_currentSpeed < 0)
            m_currentSpeed = 0;

        //float velocityUpdate = (m_currentSpeed + initialFrameSpeed) / 2 * Time.fixedDeltaTime * m_speedModifier;
        //transform.position += transform.forward * velocityUpdate;
        float speed = (m_currentSpeed + initialFrameSpeed) / 2 * m_speedModifier;
        Vector3 forward = rigidbody.rotation * Vector3.forward;

        Vector3 velocity = speed * forward;
        velocity.y = rigidbody.linearVelocity.y;
        rigidbody.linearVelocity = velocity;
        UpdateSound(-1);
        if (animator != null)
        {
            animator.SetFloat(SpeedHash, m_currentSpeed);
            animator.speed = m_currentSpeed / 40 + 1;
        }
    }

    public void Turn(float turnDirection, float turnMultiplier = 1.0f)
    {
        if (!isGrounded) return;
        if (m_driftAngle != 0)
        {
            OrientTowardsVelocity();
        }

        if (turnDirection != 0)
        {

            //transform.position += Vector3.forward * kart._turnRadius * turnDirection * turnMultiplier * m_currentSpeed * Time.fixedDeltaTime / 100;

            //rigidbody.linearVelocity = kart._turnRadius * turnDirection * turnMultiplier * rigidbody.linearVelocity * Time.fixedDeltaTime / 100;

            float steerScaling = (kart._maxSpeed / 100) * Math.Abs(m_currentSpeed / kart._maxSpeed);

            // transform.Rotate(0, kart._turnRadius * turnDirection * turnMultiplier * m_currentSpeed * Time.fixedDeltaTime, 0, Space.Self);
            float turnAmount = turnDirection * ((kart._turnRadius - steerScaling) * turnMultiplier * m_currentSpeed * Time.fixedDeltaTime);
            rigidbody.MoveRotation(rigidbody.rotation * Quaternion.Euler(0, turnAmount, 0));

            Vector3 turnVelocity = Vector3.forward * kart._turnRadius * turnDirection * turnMultiplier * m_currentSpeed / 100f;
            rigidbody.linearVelocity += turnVelocity;
        }

        if (turnMultiplier != 1.0f)
        {
            OrientForDrift(turnDirection);
            Debug.Log("Drifting...");
        }
        else if (m_driftAngle != 0)
        {
            CenterOrientation();
        }
        // x = horizontal (- left + right) y = vertical (- down + up)   
    }

    public void SpinOut()
    {
        if (!isGrounded) return;

        float initialFrameSpeed = m_currentSpeed;
        float slowdownSpeed = 20;

        m_currentSpeed -= slowdownSpeed * Time.fixedDeltaTime;

        if (m_currentSpeed < 0)
            m_currentSpeed = 0;

        //float velocityUpdate = (m_currentSpeed + initialFrameSpeed) / 2 * Time.fixedDeltaTime;
        //transform.position += transform.forward * velocityUpdate;
        float speed = (m_currentSpeed + initialFrameSpeed) / 2;
        Vector3 forward = rigidbody.rotation * Vector3.forward;

        Vector3 velocity = speed * forward;
        velocity.y = rigidbody.linearVelocity.y;
        rigidbody.linearVelocity = velocity;

        AudioManager.instance.PlayOneShot(AudioEvents.instance.carSpinOut, transform.position);
    }

    // Just left or right for now.
    public void Trick(int dir = 0) {
        if (isGrounded) return;
        Debug.Log(dir);
        if (dir != 0 && transform.Find("Model").TryGetComponent<Animator>(out var animator)) {
            if (IsSpinning(animator)) return;
            Debug.Log("The if condition passes.");
            animator.CrossFade(dir > 0 ? "SpinOut" : "SpinOut_R", 0.1f, 0, 0f);
        }
        hasTricked = true;
    }

    private bool IsSpinning(Animator animator) {
        AnimatorStateInfo info = animator.IsInTransition(0) ? animator.GetNextAnimatorStateInfo(0) : animator.GetCurrentAnimatorStateInfo(0);

        return (info.IsName("SpinOut") || info.IsName("SpinOut_R")) && info.normalizedTime < 1f;
    }

    public void applyTrickMult(float timer, float multiplier)
    {
        hasTricked = false;
        ApplyMultiplier(timer, multiplier);
    }

    public void switchMode(int m) {
        mode = m;
    }

    public void PreventMovement()
    {
        if (!isGrounded) return;
        m_currentSpeed = 0;
    }

    // TODO: Grounded function is set for now at a set height.
    // Make it customizable for different karts at different heights.
    public void CheckGrounded()
    {
        Vector3 down = Vector3.down;
        Ray groundCheck;
        
        switch (mode)
        {
            case 1: // Snowball
                Transform sb = transform.Find("Snowball");
                // Treating all scale axis as the same length.
                float radius = sb.localScale.x;
                groundCheck = new Ray(sb.position + transform.up * radius, down);
                isGrounded = Physics.Raycast(groundCheck, out groundHitInfo, 2 * radius, ground);
                _dust.SetActive(false);
                break;
            
            default:
                Vector3 centerPos = transform.TransformPoint(kartSphereCollider.center);
                groundCheck = new Ray(centerPos, down);
                isGrounded = Physics.Raycast(groundCheck, out groundHitInfo, kartSphereCollider.radius * 2, ground);
                if (isGrounded)
                    _dust.SetActive(true);
                else
                    _dust.SetActive(false);
                break;
        }
    }

    public void setNormalRotation()
    {
        if (!isGrounded) return;
        Vector3 forward = Vector3.ProjectOnPlane(transform.forward, groundHitInfo.normal).normalized;
        Quaternion targetRotation = Quaternion.LookRotation(forward, groundHitInfo.normal);

        rigidbody.MoveRotation(
            Quaternion.Slerp(
                rigidbody.rotation,
                targetRotation,
                Time.fixedDeltaTime * 4f
            )
        );
    }

    public float GetCurrentSpeed()
    {
        return m_currentSpeed;
    }

    private void OrientTowardsVelocity()
    {
        // transform.Rotate(0, -m_driftAngle / 10.0f, 0, Space.Self);
        rigidbody.MoveRotation(rigidbody.rotation * Quaternion.Euler(0, -m_driftAngle / 10.0f, 0));
    }

    private void OrientForDrift(float turnDirection)
    {
        if (Math.Abs(m_driftAngle) < 300)
        {
            if (turnDirection > 0)
            {
                ++m_driftAngle;
            }
            else
            {
                --m_driftAngle;
            }
        }

        // transform.Rotate(0, m_driftAngle / 10.0f, 0, Space.Self);
        rigidbody.MoveRotation(rigidbody.rotation * Quaternion.Euler(0, m_driftAngle / 10.0f, 0));
    }

    private void CenterOrientation()
    {
        if (m_driftAngle > 0)
        {
            --m_driftAngle;
        }
        else
        {
            ++m_driftAngle;
        }

        // transform.Rotate(0, m_driftAngle / 10.0f, 0, Space.Self);
        rigidbody.MoveRotation(rigidbody.rotation * Quaternion.Euler(0, m_driftAngle / 10.0f, 0));
    }
    
    // Audio
    public void UpdateSound(int dir) 
    {
        drivingAudio.SetParameter("Driving", m_currentSpeed * dir);
    }

    public void ApplyMultiplier(float timer, float multiplier)
    {
        // If the speed modifier is already modified, determine's whether the effects should cancel each other, or overwrite
        // If the multiplier and speed modifier are opposite, cancel the effect
        // If the multiplier and speed modifier are the same, take the max/min in that dimension
        // Stops the coroutine timer if there was already one running and resets it
        if (m_speedModifier != 1.0f)
        {
            if((multiplier < 1.0f && m_speedModifier > 1.0f) || (multiplier > 1.0f && m_speedModifier < 1.0f))
            {
                m_speedModifier = 1.0f;
                return;
            } else if (m_speedModifier > 1.0f)
            {
                m_speedModifier = Math.Max(m_speedModifier, multiplier);
            } else
            {
                m_speedModifier = Math.Min(m_speedModifier, multiplier);
            }

        } else
        {
            m_speedModifier = multiplier;
        }

        if (m_resetTimer != null)
            StopCoroutine(m_resetTimer);
        
        StartCoroutine(ResetTimer(timer));
    }

    public void OverrideSlowdown(float multiplier)
    {
        m_speedModifier = multiplier;
        StopCoroutine(m_resetTimer);
    }

    public void ResetMultipliers()
    {
        m_speedModifier = 1.0f;
    }

    // Resets the speed modifier with a given timer
    public IEnumerator ResetTimer(float timer)
    {
        yield return new WaitForSeconds(timer);
        ResetMultipliers();
    }

    public int Multiplier()
    {
        if (m_speedModifier > 1.0)
            return 1;
        if (m_speedModifier < 1.0)
            return -1;
        return 0;
    }
}
