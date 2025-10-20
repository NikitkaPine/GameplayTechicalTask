using System.Collections;
using System.Collections.Generic;
using TMPro;
using TMPro.Examples;
using Unity.VisualScripting;
using UnityEngine;


public enum HoleType
{
    Good,
    Bad
}

public class Holes : MonoBehaviour
{
    [SerializeField] private HoleType initialType = HoleType.Good;
    [SerializeField] private float minChangeTime = 3f;
    [SerializeField] private float maxChangeTime = 6f;
    [SerializeField] private float warningDuration = 1f;

    [SerializeField] private Transform field;

    [SerializeField] private GameObject floatingTextPrefab;
    [SerializeField] private Canvas parentCanvas;
    [SerializeField] private string goodText;
    [SerializeField] private string badText;
    [SerializeField] private float textFloatSpeed;
    [SerializeField] private float textDuration;

    [SerializeField] private Renderer renderer;
    [SerializeField] private Color badColor;
    [SerializeField] private Color goodColor;
    [SerializeField] private Color warningColor = Color.white;

    private HoleType currentType;
    private Coroutine changeCoroutine;
    private Coroutine warningCoroutine;

    private void Start()
    {
        currentType = initialType;
        UpdateColor();
        StartChange();
    }

    private void UpdateColor()
    {
        if(renderer.material != null)
        {
            renderer.material.color = currentType == HoleType.Good ? goodColor : badColor;
        }
    }

    private void StartChange()
    {
        if (changeCoroutine != null)
        {
            StopCoroutine(changeCoroutine);
        }

        changeCoroutine = StartCoroutine(ChangeType());
    }

    private IEnumerator ChangeType()
    {

        while (GameManager.Instance?.isGameActive == true)
        {
            float waitTime = Random.Range(minChangeTime, maxChangeTime);
            yield return new WaitForSeconds(waitTime - warningDuration);

            if (warningCoroutine != null)
                StopCoroutine(warningCoroutine);
            warningCoroutine = StartCoroutine(WarningFlash());

            yield return new WaitForSeconds(warningDuration);

            currentType = currentType == HoleType.Good ? HoleType.Bad : HoleType.Good;
            UpdateColor();
        }
       
    }

    private IEnumerator WarningFlash()
    {
    
        Color originalColor = currentType == HoleType.Good ? goodColor : badColor;
        Color flashColor = warningColor;
        float flashSpeed = 2f;

        float elapsed = 0f;
        while (elapsed < warningDuration)
        {
            float t = Mathf.PingPong(elapsed * flashSpeed, 1f);
            renderer.material.color = Color.Lerp(originalColor, flashColor, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        

    }

    public void OnBallEntered()
    {
        if (GameManager.Instance == null || !GameManager.Instance.isGameActive) return;

        if (currentType == HoleType.Good)
        {
            GameManager.Instance.InGoodHole();
            ShowFloatingText(goodText, goodColor);
        }
        else
        {
            GameManager.Instance.InBadHole();
            ShowFloatingText(badText, badColor);
        }

        
        RandomPosition();
    }
    private void ShowFloatingText(string text,Color color)
    {
        GameObject floatingTextObject = Instantiate(floatingTextPrefab,parentCanvas.transform);
        TextMeshProUGUI textMeshPro = floatingTextObject.GetComponent<TextMeshProUGUI>(); 
        textMeshPro.text = text;
        textMeshPro.color = color;

        StartCoroutine(FloatingAnimation(floatingTextObject));
    }

    private IEnumerator FloatingAnimation(GameObject floatingTextObject)
    {
        float elapsed = 0f;
        Vector3 startPos = transform.position;

        while(elapsed < textDuration)
        {
            elapsed += Time.deltaTime;
            float duration = elapsed / textDuration;

            floatingTextObject.transform.position = startPos + Vector3.up * (elapsed * textFloatSpeed);

            float alpha;
            if (duration < 0.1f) 
            {
                alpha = duration / 0.3f;
            }
            else if (duration > 0.8f) 
            {
                alpha = 1f - ((duration - 0.7f) / 0.3f);
            }
            else 
            {
                alpha = 1f;
            }

            Color fading = floatingTextObject.GetComponent<TextMeshProUGUI>().color;
            fading.a = alpha;
            floatingTextObject.GetComponent<TextMeshProUGUI>().color = fading;

            yield return null;
        }

        Destroy(floatingTextObject);
        
    }
    public void RandomPosition()
    {
        if (changeCoroutine != null)
        {
            StopCoroutine(changeCoroutine);
            changeCoroutine = null;
        }
        if (warningCoroutine != null)
        {
            StopCoroutine(warningCoroutine);
            warningCoroutine = null;
        }

        Vector3 groundCenter = field != null ? field.position : Vector3.zero;
        Vector2 bounds = new Vector2(field.localScale.x * 10f, field.localScale.z * 10f);

        float minDistance = 2f; 
        int maxAttempts = 50;   

        float xRange = (bounds.x / 2f) - 1f;
        float zRange = (bounds.y / 2f) - 1f;

        Vector3 newPos = transform.position;
        bool validPosition = false;
        int attempts = 0;

        while (!validPosition && attempts < maxAttempts)
        {
            attempts++;

            float x = Random.Range(-xRange, xRange) + groundCenter.x;
            float z = Random.Range(-zRange, zRange) + groundCenter.z;
            newPos = new Vector3(x, transform.position.y, z);

            validPosition = true;

            
            GameObject[] holes = GameObject.FindGameObjectsWithTag("Hole");
            foreach (GameObject hole in holes)
            {
                if (hole == gameObject) continue; 

                float distance = Vector3.Distance(newPos, hole.transform.position);
                if (distance < minDistance)
                {
                    validPosition = false;
                    break;
                }
            }
        }

        transform.position = newPos;
        StartChange();
        UpdateColor();
    }





}
