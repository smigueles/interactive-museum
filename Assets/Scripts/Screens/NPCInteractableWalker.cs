using UnityEngine;
using UnityEngine.AI;

public class NPCInteractableWalker : MonoBehaviour
{
    [Header("Los dos puntos entre los que se mueve")]
    public Transform pointA;
    public Transform pointB;

    [Header("Texto para el prompt de interacción")]
    public string displayName = "Anubis";

    [Header("Duración aproximada del gesto de Power Up (segundos)")]
    public float powerUpDuration = 2f;

    private NavMeshAgent agent;
    private Animator animator;
    private bool isAtPointA = true;

    private enum State { Idle, Walking, PoweringUp }
    private State state = State.Idle;
    private float powerUpTimer = 0f;

    private static readonly int SpeedParam = Animator.StringToHash("Speed");
    private static readonly int PowerUpTrigger = Animator.StringToHash("PowerUp");

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        switch (state)
        {
            case State.Walking:
                float displaySpeed = (agent.hasPath && agent.remainingDistance > agent.stoppingDistance)
                    ? Mathf.Max(agent.velocity.magnitude, 0.5f)
                    : agent.velocity.magnitude;
                animator.SetFloat(SpeedParam, displaySpeed);

                if (agent.hasPath && !agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
                {
                    // Llegó al destino: dispara el gesto y pasa al siguiente estado
                    animator.SetFloat(SpeedParam, 0f);
                    animator.SetTrigger(PowerUpTrigger);
                    state = State.PoweringUp;
                    powerUpTimer = 0f;
                }
                break;

            case State.PoweringUp:
                powerUpTimer += Time.deltaTime;
                if (powerUpTimer >= powerUpDuration)
                {
                    state = State.Idle; // termina el gesto, vuelve a Idle y queda interactuable
                }
                break;

            case State.Idle:
                animator.SetFloat(SpeedParam, 0f);
                break;
        }
    }

    public string GetPrompt()
    {
        return state == State.Idle ? $"¿Interactuar con {displayName}? [E]" : "";
    }

    public bool CanInteract() => state == State.Idle;

    public void Interact()
    {
        if (state != State.Idle) return;

        Transform destination = isAtPointA ? pointB : pointA;
        isAtPointA = !isAtPointA;
        agent.SetDestination(destination.position);
        state = State.Walking;
    }
}