using UnityEngine;
using System;
using Unity.Cinemachine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.Playables;

[Serializable]
public class CameraOrbitData
{
    public string OrbitName;
    public Transform targetTrans;
    public Vector2 radius;
    public Vector2 horizontalRange;
    public Vector2 verticleRange;
    public bool isLockMovement;
    public List<GameObject> disableObjects = new List<GameObject>();
}

public class CameraController : MonoBehaviour
{
    [SerializeField] private CameraOrbitData[] cameraOrbitDatas;
    [SerializeField] private CinemachineOrbitalFollow orbitalFollowCamera;
    [SerializeField] private float zoomSpeed = 5f;

    private CinemachineCamera cam;
    private CinemachineInputAxisController inputAxisController;
    private CameraOrbitData currentData = new CameraOrbitData();
    private int currentDataIndex;
    [SerializeField] private PlayableDirector[] director;


    private void OnEnable()
    {
        cam = orbitalFollowCamera.GetComponent<CinemachineCamera>();
        inputAxisController = orbitalFollowCamera.GetComponent<CinemachineInputAxisController>();
    }

    // Update is called once per frame
    void Update()
    {
        float scroll = Mouse.current.scroll.ReadValue().y;

        if (scroll != 0 && !currentData.isLockMovement)
        {
            orbitalFollowCamera.Radius += scroll * zoomSpeed * Time.deltaTime;

            orbitalFollowCamera.Radius = Mathf.Clamp(
                orbitalFollowCamera.Radius,
                currentData.radius[0],
                currentData.radius[1]
            );
        }
    }

   

    public void SetOrbitData(int index)
    {
        if (currentData != null && currentData.disableObjects.Count > 0)
        {
            for (int i = 0; i < currentData.disableObjects.Count; i++)
            {
                var item = currentData.disableObjects[i];
                if (item)
                    item.gameObject.SetActive(true);
            }
        }
        if(index == 1 && currentDataIndex != 1)
        {
            director[0].Play();
            director[1].Stop();
        }
        else
        {
            if(index != 1 && currentDataIndex == 1)
            {
                director[1].Play();
                director[0].Stop();
            }
        }
        currentDataIndex = index;
        string orbitname = cameraOrbitDatas[index].OrbitName;
        Vector2 rad = new Vector2(cameraOrbitDatas[index].radius[0], cameraOrbitDatas[index].radius[1]);
        Vector2 horizontalrange = new Vector2(cameraOrbitDatas[index].horizontalRange[0], cameraOrbitDatas[index].horizontalRange[1]);
        Vector2 verticlerange = new Vector2(cameraOrbitDatas[index].verticleRange[0], cameraOrbitDatas[index].verticleRange[1]);
        bool isLockmovement = cameraOrbitDatas[index].isLockMovement;
        CameraOrbitData data = new CameraOrbitData()
        {
            OrbitName = orbitname,
            radius = rad,
            horizontalRange = horizontalrange,
            verticleRange = verticlerange,
            isLockMovement = isLockmovement,
            disableObjects = cameraOrbitDatas[index].disableObjects
        };
        currentData = data;
        cam.Target.TrackingTarget = cameraOrbitDatas[index].targetTrans;
        orbitalFollowCamera.Radius = rad[1];
        orbitalFollowCamera.HorizontalAxis.Value = horizontalrange[0];
        orbitalFollowCamera.HorizontalAxis.Range = horizontalrange;
        orbitalFollowCamera.VerticalAxis.Value = verticlerange[0];
        orbitalFollowCamera.VerticalAxis.Range = verticlerange;
        for (int i = 0; i < currentData.disableObjects.Count; i++)
        {
            var item = currentData.disableObjects[i];
            if (item)
                item.gameObject.SetActive(false);
        }
        foreach (var controller in inputAxisController.Controllers)
        {
            // Disable the input reader
            controller.Enabled = !isLockmovement;
        }
    }

    public string OrbitHeading(int index)
    {
        string name = null;
        if(index >= 0 & index < cameraOrbitDatas.Length)
        {
            name = cameraOrbitDatas[index].OrbitName;
        }
        return name;
    }
}
