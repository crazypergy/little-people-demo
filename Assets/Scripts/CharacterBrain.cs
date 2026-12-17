using UnityEngine;

public class CharacterBrain : MonoBehaviour
{
    enum CharacterState{
        Idle,
        Wander,
    }

    CharacterState currentState = CharacterState.Idle;

    float timeLeft;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        ChangeState(CharacterState.Idle);
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;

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
    
    SpriteRenderer sprite;

    void ChangeState(CharacterState newState)
    {
        currentState = newState;
        timeLeft = Random.Range(2f, 5f);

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
