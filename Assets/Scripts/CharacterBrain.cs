using UnityEngine;

public class CharacterBrain : MonoBehaviour
{
    // ===== States =====

    enum CharacterState{
        Idle,
        Wander,
    }

    // ===== Variables =====

    CharacterState currentState = CharacterState.Idle;
    SpriteRenderer sprite;
    float timeLeft;

    // ===== Unity Methods =====

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        ChangeState(CharacterState.Idle);
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;

        // ===== Transitions =====

        if (timeLeft <= 0)
        {
            switch (currentState)
            {
                case CharacterState.Idle:
                    ChangeState(CharacterState.Wander);
                    Debug.Log("Wandering");
                    break;
                case CharacterState.Wander:
                    ChangeState(CharacterState.Idle);
                    Debug.Log("Idling");
                    break;
            }
        }
    }

    // ===== State Changes =====

    void ChangeState(CharacterState newState)
    {
        currentState = newState;
        timeLeft = Random.Range(2f, 5f);

        // One-time setup when entering a state
        switch (newState)
        {
            case CharacterState.Idle:
                sprite.color = Color.blue;
                Debug.Log("Blue");
                break;
            case CharacterState.Wander:
                sprite.color = Color.yellow;
                Debug.Log("Yellow");
                break;
        }
    }
}