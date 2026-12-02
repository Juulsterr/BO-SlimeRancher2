using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HealthBar : MonoBehaviour
{
    [field: SerializeField]
    public int MaxValue { get; private set; } = 100;

    [field: SerializeField]
    public int Value { get; private set; } = 100;

    [SerializeField]
    private RectTransform _topHealthBar;

    [SerializeField]
    private RectTransform _bottomHealthBar;

    [SerializeField]
    private float _animationSpeed = 10f;

    private float _fullWidth;
    private float TargetWidth => MaxValue > 0 ? (Value / (float)MaxValue) * _fullWidth : 0f;

    private Coroutine _adjustBarWidthCoroutine;

    private void Start()
    {
        _fullWidth = _topHealthBar.rect.width;
        Value = MaxValue;

        SetWidth(_topHealthBar, TargetWidth);
        SetWidth(_bottomHealthBar, TargetWidth);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TakeDamage(10);
        }

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Heal(10);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy1") ||
            collision.gameObject.CompareTag("Enemy2") ||
            collision.gameObject.CompareTag("Enemy3"))
        {
            TakeDamage(10);
            Debug.Log("Speler geraakt");
        }
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;

        Change(-damage);

        if (Value <= 0)
        {
            PlayerDie();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;

        Change(amount);
    }

    public void Change(int amount)
    {
        int previousValue = Value;
        Value = Mathf.Clamp(Value + amount, 0, MaxValue);

        if (Value == previousValue) return;

        bool tookDamage = Value < previousValue;

        if (_adjustBarWidthCoroutine != null)
        {
            StopCoroutine(_adjustBarWidthCoroutine);
        }

        _adjustBarWidthCoroutine = StartCoroutine(AdjustBarWidth(tookDamage));
    }

    private IEnumerator AdjustBarWidth(bool tookDamage)
    {
        RectTransform suddenBar = tookDamage ? _bottomHealthBar : _topHealthBar;
        RectTransform slowBar = tookDamage ? _topHealthBar : _bottomHealthBar;

        float target = TargetWidth;
        SetWidth(suddenBar, target);

        while (Mathf.Abs(slowBar.rect.width - target) > 0.05f)
        {
            float currentWidth = slowBar.rect.width;
            float nextWidth = Mathf.Lerp(currentWidth, target, Time.deltaTime * _animationSpeed);
            SetWidth(slowBar, nextWidth);

            yield return null;
        }

        SetWidth(slowBar, target);
        _adjustBarWidthCoroutine = null;
    }

    private void SetWidth(RectTransform rectTransform, float width)
    {
        rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, Mathf.Max(0f, width));
    }

    private void PlayerDie()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.name);
    }
}