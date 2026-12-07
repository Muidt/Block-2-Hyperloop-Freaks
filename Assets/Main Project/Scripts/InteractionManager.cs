using UnityEngine;
using UnityEngine.UI;

public class ConceptUI : MonoBehaviour
{
    public Slider slider;
    public Button redButton;
    public Button greenButton;

    void Start()
    {
        slider.onValueChanged.AddListener(v => Debug.Log("Slider: " + v));
        redButton.onClick.AddListener(() => Debug.Log("Red pressed"));
        greenButton.onClick.AddListener(() => Debug.Log("Green pressed"));
    }
}