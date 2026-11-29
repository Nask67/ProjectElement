using UnityEngine;
using UnityEngine.UI;

public class FloatingHealthBar : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset;

    void Update()
    {
        if(target != null)
        {
            transform.parent.rotation = Camera.main.transform.rotation;
            transform.position = target.position + offset;
        }
        else
        {
            Debug.LogWarning("The healthbar has no target assigned");
        }    
    }

    public void UpdateHealthBar(float currentValue, float maxValue)
    {
        slider.value = currentValue/maxValue;
    }


}
