using UnityEngine;

public class Player : MonoBehaviour
{
    private Animator animator;
    Rigidbody _Rigidbody;
    // PlayerMovement movement;
    Transform camera;


    [SerializeField] private float _speed = 5000;
    public float speed
    {
        get { return _speed; }
        set
        {
            _speed = value;
            //movement.baseSpeed = _speed;
        }
    }


    private void Awake()
    {
        _Rigidbody = GetComponent<Rigidbody>();
        //movement = GetComponent<PlayerMovement>();
    }

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();


    }

    // Update is called once per frame
    void Update()
    {

    }
}
