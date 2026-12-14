using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class UiManager : MonoBehaviour
{
    public Button[] mainButtons;
    public RectTransform zoneButtonTrans;
    public Button[] zoneButtons;
    public RectTransform overviewTrans;
    public Text overviewHeading;

    public CameraController controller;

    private int currentIndex = -1;
    void Start()
    {
        overviewTrans.DOAnchorPosX(-355f, 0);
        ZoneTrans(false, 0);
        mainButtons[0].onClick.AddListener(HomeView);
        mainButtons[1].onClick.AddListener(TopView);
        mainButtons[2].onClick.AddListener(ZoneView);

        zoneButtons[0].onClick.AddListener(LoadingArea);
        zoneButtons[1].onClick.AddListener(MakingArea);
        zoneButtons[2].onClick.AddListener(AssemblyArea);
        zoneButtons[3].onClick.AddListener(StorageArea);
        HomeView();
    }

    private void HomeView()
    {
        if (currentIndex != 0)
        {
            ZoneTrans(false, 0.3f);
            OvevrviewTrans(0.2f);
            currentIndex = 0;
            GetOrbitData();
        }
    }
    private void TopView()
    {
        if (currentIndex != 1)
        {
            ZoneTrans(false, 0.3f);
            OvevrviewTrans(0.2f);
            currentIndex = 1;
            GetOrbitData();
        }
    }
    private void ZoneView()
    {
        if (currentIndex != 2)
        {
            ZoneTrans(true, 0.3f);
            OvevrviewTrans(0.2f);
            currentIndex = 2;
            GetOrbitData();
        }
    }
    private void LoadingArea()
    {
        if (currentIndex != 3)
        {
            OvevrviewTrans(0.2f);
            currentIndex = 3;
            GetOrbitData();
        }
    }
    private void MakingArea()
    {
        if (currentIndex != 4)
        {
            OvevrviewTrans(0.2f);
            currentIndex = 4;
            GetOrbitData();
        }
    }
    private void AssemblyArea()
    {
        if (currentIndex != 5)
        {
            OvevrviewTrans(0.2f);
            currentIndex = 5;
            GetOrbitData();
        }
    }
    private void StorageArea()
    {
        if (currentIndex != 6)
        {
            OvevrviewTrans(0.2f);
            currentIndex = 6;
            GetOrbitData();
        }
    }

    private void ZoneTrans(bool active, float time)
    {
        Vector2 size = new Vector2(300, 0);
        if (active)
            size = new Vector2(300, 410);
        zoneButtonTrans.DOSizeDelta(size, time);
    }

    private void OvevrviewTrans(float time)
    {
        float xpos = 355f;
        overviewTrans.DOAnchorPosX(-xpos, time).SetEase(Ease.InOutSine)
            .OnComplete(() =>
            {
                overviewHeading.text = controller.OrbitHeading(currentIndex);
                overviewTrans.DOAnchorPosX(xpos, time * 2)
                     .SetEase(Ease.InOutSine);
            });
    }

    private void GetOrbitData()
    {
        controller.SetOrbitData(currentIndex);

    }
}
