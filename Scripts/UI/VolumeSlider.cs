using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    [SerializeField] Slider slider;
    [SerializeField] string volumeParameter;

    void OnEnable()
    {
        slider.SetValueWithoutNotify(VolumeManager.Instance.GetVolume(volumeParameter));
        slider.onValueChanged.AddListener(OnSliderChanged);
    }

    void OnDisable()
    {
        slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    void OnSliderChanged(float value)
    {
        VolumeManager.Instance.SetVolume(volumeParameter, value);
    }
}
