using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class SafeKeypadUI : MonoBehaviour
{
    // Vai trò (SRP - View / UI): Chỉ chịu trách nhiệm hiển thị bảng phím két sắt 2D và chuyển tiếp nút bấm sang SafeKeypadPuzzle.
    // Lưu ý Lifecycle: Gắn script này lên object cha luôn Active (như UIManager), KHÔNG gắn trực tiếp lên Panel bị SetActive(false).
    // Yêu cầu:
    // - Lắng nghe (Subscribe / Unsubscribe) các Event từ SafeKeypadPuzzle.
    // - Bật/tắt Panel bảng phím (và Blur Volume nếu dùng) theo trạng thái mở/đóng từ Logic.
    // - Cập nhật chữ số lên màn hình LCD (vd: "0 4 0 _"), đổi đèn LED Đỏ/Xanh và hiệu ứng báo lỗi ("ERR") / thành công ("OPEN").
    // - Nối các nút bấm 0-9, X (Clear), OK (Submit), Close [X] gọi vào hàm tương ứng của SafeKeypadPuzzle.

    [SerializeField] private GameObject keypadPanel;
    [SerializeField] private Volume blurVolume;
    [SerializeField] private SafeKeypadPuzzle safeKeypadPuzzle;
    [SerializeField] private TextMeshProUGUI lcdDisplay;
    [SerializeField] private AudioSource buttonAudio;
    [SerializeField] private AudioSource errorAudio;
    [SerializeField] private AudioSource correctAudio; // tiếng cạch khi mở khóa thành công
    [SerializeField] private Image ledRed;
    [SerializeField] private Image ledGreen;
    [SerializeField] private Sprite ledOffSprite;
    [SerializeField] private Sprite ledRedSprite;
    [SerializeField] private Sprite ledGreenSprite;

    private string origintext;
    private Color orgincolor;
    private Coroutine wrongCo;
    private StringBuilder inputBuilder = new StringBuilder(16);

    private void OnEnable()
    {
        safeKeypadPuzzle.OnKeypadChanged += HandleKeypadChanged;
        safeKeypadPuzzle.OnInputChanged += HandleInputChanged;
        safeKeypadPuzzle.OnWrongCode += HandleWrongCode;
        safeKeypadPuzzle.OnPuzzleSolved += HandlePuzzleSolved;
    }

    private void OnDisable()
    {
        safeKeypadPuzzle.OnKeypadChanged -= HandleKeypadChanged;
        safeKeypadPuzzle.OnInputChanged -= HandleInputChanged;
        safeKeypadPuzzle.OnWrongCode -= HandleWrongCode;
        safeKeypadPuzzle.OnPuzzleSolved -= HandlePuzzleSolved;

    }

    private void Awake()
    {
        keypadPanel.SetActive(false);
        origintext = lcdDisplay.text;
        orgincolor = lcdDisplay.color;
    }

    private void HandlePuzzleSolved(IPuzzle puzzle)
    {
        if (wrongCo != null)
            HandleCoroutine();

        if (correctAudio != null)
            correctAudio.Play();
        lcdDisplay.text = "OPEN";
        ledGreen.sprite = ledGreenSprite;

    }

    private void HandleWrongCode()
    {
        if (wrongCo != null)
            HandleCoroutine();

        wrongCo = StartCoroutine(WrongDelay());
    }

    private void HandleInputChanged(string obj) // obj == currentInput bên logic
    {
        if (wrongCo != null)
            HandleCoroutine();

        inputBuilder.Clear();
        for (int i = 0; i < 4; i++)
        {
            if (i < obj.Length) // nếu chuỗi nhập hiện tại có ký tự ở vị trí i, append ký tự đó vào StringBuilder
            {
                inputBuilder.Append(obj[i]);
            }
            else
            {
                inputBuilder.Append("_");
            }
        }
        lcdDisplay.text = inputBuilder.ToString();
        if (buttonAudio != null)
            buttonAudio.Play();

    }

    private void HandleKeypadChanged(bool obj)
    {
        if (wrongCo != null)
            HandleCoroutine();

        keypadPanel.SetActive(obj);
        blurVolume.weight = obj ? 1f : 0f;
        ledRed.sprite = ledOffSprite;
        ledGreen.sprite = ledOffSprite;
    }

    private IEnumerator WrongDelay()
    {
        lcdDisplay.text = "ERRR";
        lcdDisplay.color = Color.red;
        ledRed.sprite = ledRedSprite;
        if (errorAudio != null)
            errorAudio.Play();
        yield return new WaitForSeconds(1f);
        lcdDisplay.text = origintext;
        lcdDisplay.color = orgincolor;
        ledRed.sprite = ledOffSprite;
        wrongCo = null;
    }

    private void HandleCoroutine()
    {
        StopCoroutine(wrongCo);
        lcdDisplay.text = origintext;
        lcdDisplay.color = orgincolor;
        wrongCo = null;
    }
}
