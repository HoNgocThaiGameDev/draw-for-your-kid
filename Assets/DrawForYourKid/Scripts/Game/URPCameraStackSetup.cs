using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.Universal;

///Fix for URP Camera Stacking + Drawing Area Clipping.
///In URP, Overlay cameras ignore Viewport Rect.
///Solution: MiddleCamera (Base) renders to a RenderTexture, maintaining its Viewport Rect.
///The RenderTexture is displayed on a RawImage in the UI, sized exactly to match that Viewport Rect.

namespace NebulaSoft.DrawingAndColoring.Logic
{
    [DisallowMultipleComponent]
    public class URPCameraStackSetup : MonoBehaviour
    {
        private RenderTexture drawRenderTexture;

        void Awake()
        {
            SetupCameraStack();
        }

        void OnDestroy()
        {
            if (drawRenderTexture != null)
            {
                drawRenderTexture.Release();
                Destroy(drawRenderTexture);
            }
        }

        private void SetupCameraStack()
        {
            Camera mainCamera = Camera.main;
            if (mainCamera == null)
            {
                GameObject mainCamObj = GameObject.Find("MainCamera");
                if (mainCamObj != null) mainCamera = mainCamObj.GetComponent<Camera>();
            }

            if (mainCamera == null)
            {
                Debug.LogError("URPCameraStackSetup: MainCamera not found!");
                return;
            }

            // === Set MainCamera as Base ===
            var baseCameraData = mainCamera.GetUniversalAdditionalCameraData();
            if (baseCameraData != null)
            {
                baseCameraData.renderType = CameraRenderType.Base;
                baseCameraData.cameraStack.Clear();
            }
            mainCamera.clearFlags = CameraClearFlags.SolidColor;
            mainCamera.backgroundColor = Color.white;

            // === Fix UICanvas to ScreenSpace-Overlay ===
            Canvas uiCanvas = null;
            GameObject uiCanvasObj = GameObject.Find("UICanvas");
            if (uiCanvasObj != null)
            {
                uiCanvas = uiCanvasObj.GetComponent<Canvas>();
                if (uiCanvas != null)
                {
                    uiCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                    uiCanvas.sortingOrder = 100;
                }
            }

            // === MiddleCamera renders to RenderTexture ===
            Camera middleCam = null;
            GameObject middleCamObj = GameObject.Find("MiddleCamera");
            if (middleCamObj != null)
            {
                middleCam = middleCamObj.GetComponent<Camera>();
            }

            if (middleCam != null && uiCanvas != null)
            {
                // Create RT with screen resolution
                drawRenderTexture = new RenderTexture(Screen.width, Screen.height, 24, RenderTextureFormat.ARGB32);
                drawRenderTexture.Create();

                // MiddleCamera renders to RT
                middleCam.targetTexture = drawRenderTexture;
                middleCam.clearFlags = CameraClearFlags.SolidColor;
                middleCam.backgroundColor = new Color(0, 0, 0, 0); // transparent background

                var middleCamData = middleCam.GetUniversalAdditionalCameraData();
                if (middleCamData != null)
                {
                    middleCamData.renderType = CameraRenderType.Base;
                }

                // Create UI element to display RT, matching MiddleCamera's viewport rect
                CreateDrawingOutput(uiCanvas.transform, drawRenderTexture, middleCam.rect);
            }

            // === Disable LowCamera ===
            GameObject lowCamObj = GameObject.Find("LowCamera");
            if (lowCamObj != null)
            {
                Camera lowCam = lowCamObj.GetComponent<Camera>();
                if (lowCam != null) lowCam.enabled = false;
            }

            Debug.Log("URPCameraStackSetup: Camera stack and UI clipping configured.");
        }

        /// <summary>
        /// Creates a RawImage displaying the RenderTexture.
        /// Scales and positions it to exactly match the camera's Viewport Rect.
        /// </summary>
        private void CreateDrawingOutput(Transform canvasTransform, RenderTexture rt, Rect viewportRect)
        {
            GameObject drawOutput = new GameObject("DrawingArea_Clipped");
            drawOutput.transform.SetParent(canvasTransform, false);
            drawOutput.transform.SetAsFirstSibling(); // Behind other UI

            RawImage rawImg = drawOutput.AddComponent<RawImage>();
            rawImg.texture = rt;
            rawImg.raycastTarget = false; // Don't block clicks

            RectTransform rectTransform = drawOutput.GetComponent<RectTransform>();
            
            // Viewport rect is normalized (0 to 1). We can map this directly to UI Anchors.
            // Example: viewportRect (x: 0.2, y: 0.1, w: 0.6, h: 0.8)
            // anchorMin = (0.2, 0.1), anchorMax = (0.2+0.6, 0.1+0.8)
            rectTransform.anchorMin = new Vector2(viewportRect.x, viewportRect.y);
            rectTransform.anchorMax = new Vector2(viewportRect.x + viewportRect.width, viewportRect.y + viewportRect.height);
            
            // Reset offsets to perfectly match the anchors
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            
            // Because the camera rendered its OWN viewport rect into the RT, 
            // the RT contains the camera's view mapping to the RT's full size.
            // So we display the full RT texture inside this bounded RectTransform.
            rawImg.uvRect = new Rect(0, 0, 1, 1);
        }
    }
}
