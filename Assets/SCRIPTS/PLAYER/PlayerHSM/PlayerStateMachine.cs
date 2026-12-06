using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum AttackType
{
    sword, gun
}
public class PlayerStateMachine : MonoBehaviour
{
    private InputManager inputManager;
    private Rigidbody rb;
    private GroundChecker checker;

    [SerializeField] private Animator p_Animator;
    [SerializeField] private Transform Camera;

    int _isWalkingHash;
    int _isAttackingHash;
    int _isJumpHash;
    int _isRunningHash;

    [Header("Movement")]
    [SerializeField] private float _walkSpeed;
    [SerializeField] private float _runSpeed;
    private float _actualSpeed;

    [Header("Jump")]
    [SerializeField] private float _jumpForce;
    [SerializeField] private bool _jumpRequested;

    [Header("Stats")]
    [SerializeField] private int _damage;

    private EnemySelection enemySelection;
    public bool JumpRequested { get { return _jumpRequested; } set { _jumpRequested = value; } }
    public float JumpForce { get { return _jumpForce; } }
    public float WalkSpeed { get { return _walkSpeed; } }
    public float RunSpeed { get { return _runSpeed; } }
    public float ActualSpeed { get { return _actualSpeed; } set { _actualSpeed = value; } }

    public int Damage { get { return _damage; } }

    public Rigidbody Rb { get { return rb; } }
    public Animator PAnimator { get { return p_Animator; } }
    public GroundChecker GroundChecker { get { return checker; } }
    public InputManager InputManager { get { return inputManager; } }
    public Transform Transform { get { return transform; } }

    public int IsWalkingHash { get { return _isWalkingHash; } }
    public int IsAttackingHash { get { return _isAttackingHash; } }
    public int IsJumpHash { get { return _isJumpHash; } }
    public int IsRunningHash { get { return _isRunningHash; } }

    PlayerBaseState _currentState;
    PlayerStateFactory _stateFactory;

    public PlayerBaseState CurrentState { get { return _currentState; } set { _currentState = value; } }
    public EnemySelection EnemySelector { get { return enemySelection; } }

    public bool isWalking;
    public bool canAttack;

    public GameObject temporalDamageCollider;

    public bool canShoot;
    public bool isAiming;
    public AttackType attackMode;
    public CameraController cameraController;

    public GameObject crosshair;

    public LayerMask damageMasks;

    public GameObject shootParticles;
    public GameObject gunGO;
    public GameObject swordGO;

    [SerializeField] private float coyoteTime = 0.15f;
    private float coyoteTimeCounter;
    private void Awake()
    {
        inputManager = InputManager.Instance;
        _stateFactory = new PlayerStateFactory(this);
        _currentState = _stateFactory.Grounded();
        _currentState.EnterState();
        rb = GetComponent<Rigidbody>();
        checker = GetComponent<GroundChecker>();
        enemySelection = GetComponent<EnemySelection>();

        _isWalkingHash = Animator.StringToHash("IsWalking");
        _isAttackingHash = Animator.StringToHash("Hit");
        _isJumpHash = Animator.StringToHash("Jump");
        _isRunningHash = Animator.StringToHash("Run");
    }

    private void OnEnable()
    {

        if (inputManager != null)
        {
            inputManager.OnJumpPerformed += RequestJump;
            //inputManager.OnInteractPerformed += HandleInteraction;
            inputManager.OnInventoryPerformed += HandleInteraction;
            inputManager.OnWheelPerformed += ChangeAttackType;
        }

    }

    private void OnDisable()
    {
        if (inputManager != null)
        {
            inputManager.OnJumpPerformed -= RequestJump;
            //inputManager.OnInteractPerformed -= HandleInteraction;
            inputManager.OnInventoryPerformed -= HandleInteraction;
            inputManager.OnWheelPerformed -= ChangeAttackType;


        }
    }
    private void Start()
    {
        inputManager = InputManager.Instance;
        if (inputManager != null)
        {
            inputManager.OnJumpPerformed += RequestJump;
            //inputManager.OnInteractPerformed += HandleInteraction;
            inputManager.OnInventoryPerformed += HandleInteraction;
            inputManager.OnWheelPerformed += ChangeAttackType;

        }
        if (GameManager.Instance.islaSeleccionada != null && SceneManager.GetActiveScene().name == "Islas")
        {
            transform.position = GameManager.Instance.islaSeleccionada.posicionDeSpawn;

        }
        cameraController = FindAnyObjectByType<CameraController>();
        Cursor.lockState = CursorLockMode.Locked;
    }
    private void OnDestroy()
    {
        if (inputManager != null)
        {
            inputManager.OnJumpPerformed -= RequestJump;
            //inputManager.OnInteractPerformed -= HandleInteraction;
            inputManager.OnInventoryPerformed -= HandleInteraction;
            inputManager.OnWheelPerformed -= ChangeAttackType;


        }
    }

    private void RequestJump()
    {
        if (coyoteTimeCounter > 0f)
        {
            _jumpRequested = true;
            coyoteTimeCounter = 0f;
        }

    }

    private void HandleInteraction()
    {
        //SceneManager.LoadScene("MapaIslas");
    }

    private void FixedUpdate()
    {
        _currentState.UpdateStates();

        HandleRotation();
        CoyoteTime();
        Movement();
    }

    public bool CanEnterState(PlayerBaseState target)
    {
        if (_currentState is PlayerJumpState && target is PlayerInCombatState)
            return false;

        return true;
    }
    private void Movement()
    {
        if (canAttack == false) return;
        Vector3 direction = CameraDirection();
        bool blockedBySteepWall = false;
        if (direction.sqrMagnitude > 0.01f)
        {
            Vector3 velocity = CameraDirection() * Speed();

            if (Physics.Raycast(new Vector3(transform.position.x, transform.position.y - .4f, transform.position.z), direction, out RaycastHit hit, 0.3f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                float wallAngle = Vector3.Angle(Vector3.up, hit.normal);

                if (wallAngle > 35f)
                {
                    Vector3 wallNormal = hit.normal;
                    wallNormal.y = 0f;
                    wallNormal.Normalize();

                    float intoWall = Vector3.Dot(velocity, wallNormal);

                    if (intoWall < 0f)
                    {
                        velocity -= wallNormal * intoWall;
                    }
                    if (velocity.y > 0f)
                    {
                        velocity.y = 0f;
                    }

                    if (checker.IsGrounded())
                    {
                        blockedBySteepWall = true;
                    }
                }
            }
            if (!blockedBySteepWall && !checker.IsGrounded())
            {
                velocity.y = rb.linearVelocity.y;
            }
            rb.linearVelocity = velocity;

            rb.useGravity = true;
        }
        else
        {
            if (checker.IsGrounded())
            {
                rb.linearVelocity = Vector3.zero;
                rb.useGravity = false;
            }
            else
            {
                rb.linearVelocity = new Vector3(0, rb.linearVelocity.y, 0);
                rb.useGravity = true;
            }
        }
    }

    private float Speed()
    {

        return _actualSpeed * Time.deltaTime * 100f;
    }

    public void CoyoteTime()
    {
        if (checker.IsGrounded())
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.deltaTime;
        }
    }

    private Quaternion targetRotation;
    private void HandleRotation()
    {
        if (isAiming)
        {
            RotateTowardsDirection(Camera.transform.forward);
            return;
        }
        if (inputManager.MoveDirection().sqrMagnitude > 0.01f)
        {
            RotateTowardsDirection(CameraDirection());

        }

    }
    private void RotateTowardsDirection(Vector3 direction)
    {
        Vector3 flatDirection = direction;
        flatDirection.y = 0f;

        if (flatDirection.sqrMagnitude < 0.0001f)
            flatDirection = Camera.transform.up;

        flatDirection.Normalize();

        Quaternion targetRotation = Quaternion.LookRotation(flatDirection);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            540f * Time.deltaTime
        );
    }

    private Vector3 CameraDirection()
    {
        Vector2 input = inputManager.MoveDirection();
        Vector3 frwd = Camera.forward;
        Vector3 right = Camera.right;

        frwd.y = 0;
        right.y = 0;

        frwd.Normalize();
        right.Normalize();

        Vector3 direction = frwd * input.y + right * input.x;
        if (direction.sqrMagnitude < 0.01f) return Vector3.zero;
        return direction.normalized;
    }

    public IEnumerator Launch(EnemyStateMachine target, float duration)
    {
        canAttack = false;

        Vector3 direccion = target.transform.position - transform.position;
        direccion.y = 0f;

        if (direccion.sqrMagnitude > 0.01f)
        {
            transform.forward = direccion.normalized;
        }

        float distanciaFinal = .5f;

        Vector3 direccionDesdeTarget = transform.position - target.transform.position;
        direccionDesdeTarget.y = 0f;
        direccionDesdeTarget.Normalize();

        Vector3 puntoFinal = target.transform.position + direccionDesdeTarget * distanciaFinal;

        float tiempoPasado = 0f;

        while (tiempoPasado < duration)
        {
            transform.position = Vector3.MoveTowards(transform.position, puntoFinal, 0.07f);

            tiempoPasado += Time.deltaTime;
            yield return null;
        }

        transform.position = puntoFinal;

        yield return new WaitForSeconds(.2f);

        canAttack = true;
    }

    public void MoveToTarget(EnemyStateMachine target, float duration)
    {
        StartCoroutine(Launch(target, duration));
    }
    bool change = false;
    Coroutine changer;
    public void ChangeAttackType()
    {
        if (isAiming == true) return;
        if(change == false)
        {
            Weaponer();
            GameManager.Instance.OnWeaponChange();
            change = true;
            if(changer == null)
            {
                changer = StartCoroutine(Changer());
            }
        }
        
    }

    private void Weaponer()
    {
        attackMode = attackMode == AttackType.gun ? AttackType.sword : AttackType.gun;
        if(attackMode == AttackType.gun)
        {
            if(gunGO != null) gunGO.SetActive(true);
            if(swordGO != null) swordGO.SetActive(false);
        }
        if (attackMode == AttackType.sword)
        {
            if (gunGO != null) gunGO.SetActive(false);
            if (swordGO != null) swordGO.SetActive(true);
        }

        cameraController.canAim = attackMode == AttackType.gun;
    }

    private IEnumerator Changer()
    {
        yield return new WaitForSeconds(0.5f);
        change = false;
        changer = null;
    }
}
