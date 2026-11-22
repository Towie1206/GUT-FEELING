using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingMenu : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI FpsText;

    private int frameCount = 0;
    private float timePast = 0f;

    [Header("Quality")]
    [SerializeField] private Slider qualitySlider;
    [SerializeField] private TextMeshProUGUI qualityLabel_Text;

    [Header("Texture_Res")]
    [SerializeField] private TextMeshProUGUI textureLabel_Text;


    public void OnToggleFPS(bool isOn) => FpsText.gameObject.SetActive(isOn);

    public void OnToggleVsync(bool isOn)
    {
        if(isOn)
            QualitySettings.vSyncCount = 1;   
        else
            QualitySettings.vSyncCount = 0;   
    } 

    public void ToggleWindow(bool isOn) => Screen.fullScreen = !isOn;

    public void QualityContronller(float sliderValue)
    {
        int qualityIndex = Mathf.RoundToInt(sliderValue);

        QualitySettings.SetQualityLevel(qualityIndex, true); // true là instanly đổi đồ họa luôn

        qualityLabel_Text.text = QualitySettings.names[qualityIndex].ToUpper();
    }

    public void TextureController(float sliderValue)
    {
        int resIndex = Mathf.RoundToInt(sliderValue);

        int mapLimit = 3 - resIndex; // 0 is the highest, so if slide value = 3 its equal to 0 ( hightest)

        QualitySettings.globalTextureMipmapLimit = mapLimit;

        switch (resIndex)
        {
            case 3:
                textureLabel_Text.text = "Texture full res";
                break;
            case 2:
                textureLabel_Text.text = "Texture half res";
                break;
            case 1:
                textureLabel_Text.text = "Texture quarter res";
                break;
            case 0:
                textureLabel_Text.text = "Texture eight res";
                break;
        }    
    }    

    private void Start()
    {
        qualityLabel_Text.text = QualitySettings.names[QualitySettings.GetQualityLevel()].ToUpper();
    }

    private void Update()
    {
        if (!FpsText.gameObject.activeSelf)
            return;
        else
        {
            frameCount++;
            timePast += Time.unscaledDeltaTime;
            if (timePast >= .5f)
            {
                int fps = Mathf.RoundToInt(frameCount / timePast);
                FpsText.text = $"Fps: {fps}";

                frameCount = 0;
                timePast = 0f;
            }
        }
    }

}
