using UnityEngine;
using TMPro;


public class PlayerThings : HealthBar
{
    private HealthBar _barP;
    [SerializeField] private TextMeshProUGUI healthText;
    [SerializeField] private TextMeshProUGUI coinsText;
    [SerializeField] private int coins = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        coins += 250;
    }

    // Update is called once per frame
    void Update()
    {
        _barP = GetComponentInChildren<HealthBar>();
        healthText.text = _barP.Value.ToString();
        coinsText.text = coins.ToString();
        AddCoin();
        TakeDamage();
    }

    private void AddCoin()
    {
        if (Input.GetKeyDown(KeyCode.C)&& Input.GetKey(KeyCode.LeftShift))
        {
            coins += Mathf.RoundToInt(Random.Range(1, 100000));
        }

        if (Input.GetKeyDown(KeyCode.H) && Input.GetKey(KeyCode.LeftShift))
        {
           coins = 0;
        }
    }

    private void TakeDamage()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            _barP.TakeDamage(10);
        }
    }
}
