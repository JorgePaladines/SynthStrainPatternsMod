using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class IntroMovement : MonoBehaviour
{
    PlayerController player;
    [SerializeField] private Image earbudsSprite;
    [SerializeField] private float imageStaysForSeconds = 1f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] float movementSpeed = 2f;
    [SerializeField] float movementSeconds = 3f;
    [SerializeField] float jumpForceX = 5f;
    [SerializeField] float jumpForceY = 18f;
    [SerializeField] float jumpTime = 0.2f;
    [SerializeField] float timeAfterJump = 2f;
    [SerializeField] float beforeSceneChange = 1f;

    [SerializeField] private UnityEvent onSceneEnd;

    private void Awake()
    {
        player = FindFirstObjectByType<PlayerController>();
    }

    private void Start()
    {
        earbudsSprite.color = new Color(255, 255, 255, 0f);

        if (InputController.Instance != null)
        {
            InputController.Instance.PauseEvent += SkipCutscene;
        }

    }

    private void OnDestroy()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.PauseEvent -= SkipCutscene;
        }
    }

    public void StartSceneMovement()
    {
        StartCoroutine(MoveAndJumpSequence());
    }

    /// <summary>
    /// Shows the earbuds image, moves the player, makes them jump, and then ends the scene
    /// </summary>
    private IEnumerator MoveAndJumpSequence()
    {
        if (earbudsSprite != null)
        {
            float fadeDuration = 0.5f;
            float elapsed = 0f;
            Color startColor = earbudsSprite.color;
            Color targetColor = new Color(1f, 1f, 1f, 1f);

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                earbudsSprite.color = Color.Lerp(startColor, targetColor, elapsed / fadeDuration);
                yield return null;
            }

            earbudsSprite.color = targetColor;
        }

        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }

        yield return new WaitForSeconds(imageStaysForSeconds);

        if (earbudsSprite != null)
        {
            float fadeDuration = 0.5f;
            float elapsed = 0f;
            Color startColor = earbudsSprite.color;
            Color targetColor = new Color(1.000f, 1.000f, 1.000f, 0.000f);

            while (elapsed < fadeDuration)
            {
                elapsed += Time.deltaTime;
                earbudsSprite.color = Color.Lerp(startColor, targetColor, elapsed / fadeDuration);
                yield return null;
            }

            earbudsSprite.color = targetColor;
        }

        // Move the player move right for movementSeconds
        float elapsedTime = 0f;
        while (elapsedTime < movementSeconds)
        {
            player.SetVelocityDirectly(new Vector2(movementSpeed, 0));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Make the player jump
        elapsedTime = 0f;
        while (elapsedTime < jumpTime)
        {
            player.SetVelocityDirectly(new Vector2(jumpForceX, jumpForceY));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Continue moving right for timeAfterJump
        elapsedTime = 0f;
        while (elapsedTime < timeAfterJump)
        {
            player.SetVelocityDirectly(new Vector2(movementSpeed, player.rigidBody.linearVelocityY));
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Wait for beforeSceneChange seconds
        yield return new WaitForSeconds(beforeSceneChange);

        onSceneEnd?.Invoke();
    }

    /// <summary>
    /// Skips the cutscene entirely
    /// </summary>
    public void SkipCutscene(object sender, System.EventArgs e)
    {
        StopAllCoroutines();
        onSceneEnd?.Invoke();
    }
}
