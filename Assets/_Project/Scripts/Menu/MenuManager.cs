using System;
using System.Collections;
using Unity.Cinemachine;
using UnityEngine;


public class MenuManager : MonoBehaviour
{
    [Serializable]
    public class MenuPage
    {
        public GameObject panel;
        public Animator anim;
        public CinemachineCamera virtualCam; // Camera của trang này
    }

    [Header("Menu Pages Configuration")]
    [SerializeField] private MenuPage mainPanel;
    [SerializeField] private MenuPage episodesPanel;
    [SerializeField] private MenuPage optionsPanel;
    [SerializeField] private MenuPage creditPanel;

    private static readonly int ParamC = Animator.StringToHash("C");
    private readonly float animWait = .644f;

    private MenuPage currentPage;
    private bool isTransitioning = false;

    public IEnumerator SwitchToPanel(MenuPage from, MenuPage to)
    {
        if (isTransitioning) yield break;
        isTransitioning = true;

        if (from.anim != null) from.anim.SetInteger(ParamC, 1);
        if (from.virtualCam != null) from.virtualCam.Priority = 5;
        if (to.virtualCam != null) to.virtualCam.Priority = 10;

        yield return new WaitForSeconds(animWait);

        from.panel.SetActive(false);
        to.panel.SetActive(true);

        if (to.anim != null)
            to.anim.SetInteger(ParamC, 0);

        currentPage = to;
        isTransitioning = false;
    }

    public void OnPlayClicked() => StartCoroutine(SwitchToPanel(mainPanel, episodesPanel));
    public void OnOptionsClicked() => StartCoroutine(SwitchToPanel(mainPanel, optionsPanel));
    public void OnCreditClicked() => StartCoroutine(SwitchToPanel(mainPanel, creditPanel));
    public void OnBackClicked() => StartCoroutine(SwitchToPanel(currentPage, mainPanel));
    public void OnQuitClicked() => Application.Quit();

}
