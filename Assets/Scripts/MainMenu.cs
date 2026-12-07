using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string sceneToLoad;
    [SerializeField] private TextMeshProUGUI pressStartImage;

    [Header("Pulse Settings")]
    [SerializeField] private float pulseSpeed = 2f;
    [SerializeField] private float minScale = 0.9f;
    [SerializeField] private float maxScale = 1.1f;

    private Vector3 originalScale;

    private void Start()
    {
        if (pressStartImage != null)
        {
            originalScale = pressStartImage.transform.localScale;
        }

        if (InputController.Instance != null)
        {
            InputController.Instance.OnUISubmit += OnSubmit;
            InputController.Instance.OnSkipSubmit += OnSubmit;
        }
    }

    private void Update()
    {
        if (pressStartImage != null)
        {
            float scale = Mathf.Lerp(minScale, maxScale, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);
            pressStartImage.transform.localScale = originalScale * scale;
        }
    }

    private void OnDestroy()
    {
        if (InputController.Instance != null)
        {
            InputController.Instance.OnUISubmit -= OnSubmit;
            InputController.Instance.OnSkipSubmit -= OnSubmit;
        }
    }

    private void OnSubmit()
    {
        LoadScene();
    }

    private void LoadScene()
    {
        if (SceneManager.Instance != null)
        {
            SceneManager.Instance.LoadSceneByName(sceneToLoad);
        }
    }
}
