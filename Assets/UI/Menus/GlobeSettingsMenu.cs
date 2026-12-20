using TMPro;
using UnityEngine;
using UnityEngine.UI;

//Controls the UI for choosing the settings used to generate the Globe. Source: GlobeGeneration.md
public class GlobeSettingsMenu : MenuParent
{
    public const int minSubdivides=0;
    public const int maxSubdivides=6;

    [SerializeField] Slider subdividesSlider;
    [SerializeField] TMP_Text subdividesLabel;
    [SerializeField] GlobeManager globeManager;

    //Show the current values whenever the menu opens
    void OnEnable()
    {
        subdividesSlider.SetValueWithoutNotify(GlobeManager.subdivides);
        UpdateSubdividesLabel();
    }

    //Clamps to 0-6: anything below 0 becomes 0, anything above 6 becomes 6.
    public void SetSubdivides(int num)
    {
        GlobeManager.subdivides=Mathf.Clamp(num, minSubdivides, maxSubdivides);
        UpdateSubdividesLabel();
    }

    //Sliders send a float, so the subdivides slider calls this rather than SetSubdivides directly.
    public void OnSubdividesSliderChanged(float value)
    {
        SetSubdivides(Mathf.RoundToInt(value));
    }

    //Builds a new planet from the current settings. Once seeds exist, this should pick a new random seed first.
    public void RerollPlanet()
    {
        globeManager.RegenerateGlobe();
    }

    public void SetSeed(int seed)
    {
        Debug.Log("Stub");
    }

    public void GoToBiomeSettings()
    {
        Debug.Log("Stub");
    }

    public void SetWaterLevels(int level)
    {
        Debug.Log("Stub");
    }

    private void UpdateSubdividesLabel()
    {
        subdividesLabel.text="Subdivides: "+GlobeManager.subdivides;
    }
}
