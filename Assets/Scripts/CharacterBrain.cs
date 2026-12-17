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
        timeLeft = Random.Range(2f, 5f);
    }

    void Update()
    {
        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0)
        {
            switch (currentState)
            {
                case CharacterState.Idle:
                    currentState = CharacterState.Wander;
                    Debug.Log("Wandering");
                    break;
                case CharacterState.Wander:
                    currentState = CharacterState.Idle;
                    Debug.Log("Idling");
                    break;
            }

            timeLeft = Random.Range(2f, 5f);
        }
    }
}
