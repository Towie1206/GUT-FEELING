using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class PhoneChargingPuzzleUI : MonoBehaviour
{
    [SerializeField] private GameObject phoneRoot;
    [SerializeField] private GameObject phoneScreenDead;
    [SerializeField] private GameObject phoneScreenCharging;
    [SerializeField] private GameObject phoneScreenLockscreen;
    [SerializeField] private GameObject phoneScreenDraftMessage;
    [SerializeField] private Volume blurVolume;
    [SerializeField] private Image[] dots;
    [SerializeField] private Sprite dot;
    [SerializeField] private Sprite dotEmpty;
    [SerializeField] private Image sliderLine;
    [SerializeField] private Image sliderRad;
    [SerializeField] private RectTransform passcodeDots;


    private Vector2 origin;
    private Coroutine wrongCo;

    [SerializeField] private PhoneChargingPuzzle phonePuzzle;


    private void OnEnable()
    {
        phonePuzzle.OnStateChanged += HandleOnStateChanged;
        phonePuzzle.OnPanelChanged += HandleOnPanelChanged;
        phonePuzzle.OnInputChanged += HandleOnInputChanged;
        phonePuzzle.OnPowerChanged += HandleOnPowerChanged;
        phonePuzzle.OnWrongPassword += HandleOnWrongPassword;
        phonePuzzle.OnPuzzleSolved += HandleOnPuzzleSolved;
    }

    private void OnDisable()
    {
        phonePuzzle.OnStateChanged -= HandleOnStateChanged;
        phonePuzzle.OnPanelChanged -= HandleOnPanelChanged;
        phonePuzzle.OnInputChanged -= HandleOnInputChanged;
        phonePuzzle.OnPowerChanged -= HandleOnPowerChanged;
        phonePuzzle.OnWrongPassword -= HandleOnWrongPassword;
        phonePuzzle.OnPuzzleSolved -= HandleOnPuzzleSolved;
    }

    private void Awake()
    {
        phoneRoot.SetActive(false);
        phoneScreenDead.SetActive(false);
        phoneScreenCharging.SetActive(false);
        phoneScreenLockscreen.SetActive(false);
        phoneScreenDraftMessage.SetActive(false);

        origin = passcodeDots.anchoredPosition;
    }

    private void HandleOnStateChanged(PhoneState state)
    {
        phoneScreenDead.SetActive(PhoneState.Dead == state);
        phoneScreenCharging.SetActive(PhoneState.Charging == state);
        phoneScreenLockscreen.SetActive(PhoneState.LockScreen == state);
        phoneScreenDraftMessage.SetActive(PhoneState.DraftMessage == state);
    }

    private void HandleOnPanelChanged(bool isOn)
    {
        blurVolume.weight = isOn ? 1f : 0f;
        phoneRoot.SetActive(isOn);
        if (!isOn) CheckCo();
    }

    private void HandleOnInputChanged(int digit)
    {
        CheckCo();
        for (int i = 0; i < dots.Length; i++)
        {
            if (i < digit)
                dots[i].sprite = dot;
            else
                dots[i].sprite = dotEmpty;
        }
    }

    private void HandleOnPowerChanged(float power)
    {
        if (power < 5)
            sliderRad.fillAmount = power / 5f;
        else
            sliderLine.fillAmount = power / 100;
    }

    private void HandleOnWrongPassword()
    {
        CheckCo();
        wrongCo = StartCoroutine(WrongCo());
    }

    private void HandleOnPuzzleSolved(IPuzzle puzzle)
    {

    }

    private void CheckCo()
    {
        if (wrongCo != null)
        {
            StopCoroutine(wrongCo);
            passcodeDots.anchoredPosition = origin;
            for (int i = 0; i < dots.Length; i++)
            {
                dots[i].sprite = dotEmpty;
            }

            wrongCo = null;
        }

    }

    private IEnumerator WrongCo()
    {
        float elapsed = 0;

        while (elapsed < .5f)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / .5f;
            //frequency là tốc độ lắc (tầm 40f–55f để rung dứt khoát khoảng 2–3 nhịp trong 0.3s–0.4s).
            //Nhân thêm (1 - t) để lúc đầu rung gắt rồi tắt dần rất mượt.
            float offsetX = Mathf.Sin(elapsed * 50) * 12f * (1 - t); //Sin dao động trái/phải (-1 → +1) amplitude là biên độ tính bằng pixel
            passcodeDots.anchoredPosition = new Vector2(origin.x + offsetX, origin.y);
            yield return null;
        }
        passcodeDots.anchoredPosition = origin;
        for (int i = 0; i < dots.Length; i++)
        {
            dots[i].sprite = dotEmpty;
        }

        wrongCo = null;
    }
}
