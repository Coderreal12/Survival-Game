
using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;


public class AdjustGraphics : MonoBehaviour
{
    [SerializeField] private Slider slider;
    [SerializeField] private Slider LenseSlider;
    [SerializeField] private Volume Globe;

    private ChromaticAberration abs;
    private LensDistortion lense;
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
}
