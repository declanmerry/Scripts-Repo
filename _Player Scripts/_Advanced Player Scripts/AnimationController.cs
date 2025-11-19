using UnityEngine;

public class AnimationController : MonoBehaviour
{
    [Header("Animator Variables")]
    //Animator variables
    //Probably want an equivalent enum here but anyway
    public Animator anim;
    //public bool disableController = false;
    public bool animationStateLock = false;
    public bool animationTurnLock = false; //used to lock turns during animations
    public float animSpeed = 0;
    public int attackCounter = 0;
    public bool nextAttackPressed = false;
    public bool isJumping;
    public bool canAttack = true;
    public int attackType = 0;
    public bool hasSword = false;
    public int swordCounter = 0;
    public int kickCounter = 0;
    public int punchCounter = 0;
    public int comboPressesCounter = 0;

    //Audio variables
    [Header("Audio Variables")]
    public bool DebugAudioOneshot = false;
    public AudioSource FootstepOneshot;
    public AudioClip[] ConcreteStepArray;
    public AudioClip[] MetalStepArray;
    public AudioClip[] LadderStepArray;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
