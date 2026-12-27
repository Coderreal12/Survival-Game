

using Newtonsoft.Json.Bson;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;


public class AdjustGraphics : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Slider LenseSlider;
    [SerializeField] private Slider SenstivitySlider;
    [SerializeField] private Volume Globe;

    private ChromaticAberration abs;
    private LensDistortion lense;
    [SerializeField] private LookAround Mouse;


    private void Start()
    {
        Globe.profile.TryGet<ChromaticAberration>(out abs);
        Globe.profile.TryGet<LensDistortion>(out lense);
    }

   


    public void AdjustChromaticAbbaration()
    {
        abs.intensity.value =  slider.value;
    }

    public void adjustLenseDistortion()
    {
        lense.intensity.value = LenseSlider.value;
    }

    public void AdjustSenstivity()
    {
        Mouse.AdjustSenstivity(SenstivitySlider.value);
    }

}
