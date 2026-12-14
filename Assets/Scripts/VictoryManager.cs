
using UnityEngine;
using TMPro;
using System.Collections;

public class VictoryManager : MonoBehaviour
{
    public Transform dog;
    public Transform doorPoint;
    public TMP_Text victoryText;
    public GameObject replayButton;
    public float dogMoveSpeed = 2f;

    private bool victoryStarted = false;

    private Animator dogAnimator;
    private SpriteRenderer dogSprite;
    private DogFollow dogFollow;

    void Start()
    {
        if (victoryText != null)
            victoryText.gameObject.SetActive(false);

        if (replayButton != null)
            replayButton.SetActive(false);

        if (dog != null)
        {
            dogAnimator = dog.GetComponent<Animator>();
            dogSprite = dog.GetComponent<SpriteRenderer>();
            dogFollow = dog.GetComponent<DogFollow>();
        }
    }

    public void BossDefeated()
    {
        if (victoryStarted) return;

        victoryStarted = true;
        StartCoroutine(GuideDogToDoor());
    }

    IEnumerator GuideDogToDoor()
    {
        if (dog == null || doorPoint == null)
        {
            Debug.LogError("Dog or DoorPoint is missing!");
            yield break;
        }

        if (dogFollow != null)
            dogFollow.enabled = false;

        while (Mathf.Abs(dog.position.x - doorPoint.position.x) > 0.05f)
        {
            float direction = Mathf.Sign(doorPoint.position.x - dog.position.x);

            if (dogSprite != null)
                dogSprite.flipX = direction < 0;

            Vector3 target = new Vector3(
                Mathf.MoveTowards(
                    dog.position.x,
                    doorPoint.position.x,
                    dogMoveSpeed * Time.deltaTime
                ),
                dog.position.y,
                dog.position.z
            );

            dog.position = target;

            if (dogAnimator != null)
                dogAnimator.SetBool("IsWalking", true);

            yield return null;
        }

        if (dogAnimator != null)
            dogAnimator.SetBool("IsWalking", false);

        if (victoryText != null)
            victoryText.gameObject.SetActive(true);

        if (replayButton != null)
            replayButton.SetActive(true);

        Debug.Log("VICTORY! Adventure completed!");
    }
}
