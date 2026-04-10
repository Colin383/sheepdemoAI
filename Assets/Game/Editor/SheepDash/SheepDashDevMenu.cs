#if UNITY_EDITOR
using Game.SheepDash;
using UnityEditor;
using UnityEngine;

namespace Game.Editor.SheepDash
{
    /// <summary>
    /// 一键在当前场景放置 Sheep Dash 原型（相机、灯光、地面、运行时）。
    /// </summary>
    public static class SheepDashDevMenu
    {
        [MenuItem("Tools/SheepDash/Setup Dev Scene")]
        private static void SetupDevScene()
        {
            var root = GameObject.Find("SheepDash_Dev");
            if (root == null)
            {
                root = new GameObject("SheepDash_Dev");
            }

            var cam = Camera.main;
            if (cam == null)
            {
                var camGo = new GameObject("SheepDash_Camera");
                cam = camGo.AddComponent<Camera>();
                camGo.tag = "MainCamera";
                cam.orthographic = true;
                cam.orthographicSize = 11f;
                cam.transform.SetPositionAndRotation(new Vector3(7f, 20f, 10f), Quaternion.Euler(55f, 0f, 0f));
                cam.clearFlags = CameraClearFlags.Skybox;
            }

            if (Object.FindFirstObjectByType<Light>(FindObjectsInactive.Exclude) == null)
            {
                var lightGo = new GameObject("Directional Light");
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Directional;
                light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }

            var runtime = root.GetComponent<SheepDashLevelRuntime>();
            if (runtime == null)
            {
                runtime = root.AddComponent<SheepDashLevelRuntime>();
            }

            var serialized = new SerializedObject(runtime);
            var prop = serialized.FindProperty("targetCamera");
            if (prop != null)
            {
                prop.objectReferenceValue = cam;
                serialized.ApplyModifiedPropertiesWithoutUndo();
            }

            Selection.activeGameObject = root;
            EditorUtility.SetDirty(runtime);
            UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(
                UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene());

            Debug.Log("[SheepDash] 已创建/更新 SheepDash_Dev：相机、灯光、SheepDashLevelRuntime（地面由运行时生成）。[ / ] 切换内置关，R/S/F 道具。");
        }
    }
}
#endif
