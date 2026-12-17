using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(PlayerController))]
public class HealthBar : MonoBehaviour
{
    [SerializeField] private PlayerController playerController;
    Slider slider;

    void Awake()
    {
        playerController = GetComponent<PlayerController>();
        slider = GetComponent<Slider>();
        slider.maxValue = 100;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        slider.value = playerController.Health;
    }
}
