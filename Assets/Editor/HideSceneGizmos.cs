#if UNITY_EDITOR
using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace SoulOfTheRelic.EditorTools
{
    /// <summary>
    /// Hides intrusive 3D Sun (Light) and Speaker (AudioSource / AudioListener) billboard gizmo icons
    /// in Scene View and Game View while keeping Directional Light and AudioManager fully active.
    /// </summary>
    [InitializeOnLoad]
    public static class HideSceneGizmos
    {
        static HideSceneGizmos()
        {
            EditorApplication.delayCall += ApplyGizmoVisibility;
            EditorApplication.playModeStateChanged += _ => ApplyGizmoVisibility();
        }

        private static void ApplyGizmoVisibility()
        {
            TryDisableIcon(typeof(Light), 108);
            TryDisableIcon(typeof(AudioSource), 82);
            TryDisableIcon(typeof(AudioListener), 81);
        }

        private static void TryDisableIcon(Type componentType, int classId)
        {
            try
            {
                Type gizmoUtil = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.GizmoUtility");
                if (gizmoUtil != null)
                {
                    MethodInfo setIcon = gizmoUtil.GetMethod("SetIconEnabled", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type), typeof(bool) }, null);
                    setIcon?.Invoke(null, new object[] { componentType, false });
                    MethodInfo setGizmo = gizmoUtil.GetMethod("SetGizmoEnabled", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Type), typeof(bool) }, null);
                    setGizmo?.Invoke(null, new object[] { componentType, false });
                }

                Type annotUtil = typeof(UnityEditor.Editor).Assembly.GetType("UnityEditor.AnnotationUtility");
                if (annotUtil != null)
                {
                    MethodInfo setIcon = annotUtil.GetMethod("SetIconEnabled", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
                    setIcon?.Invoke(null, new object[] { classId, componentType.Name, 0 });
                    MethodInfo setGizmo = annotUtil.GetMethod("SetGizmoEnabled", BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static);
                    setGizmo?.Invoke(null, new object[] { classId, componentType.Name, 0, false });
                }
            }
            catch
            {
                // Ignore if Unity Editor internal annotation API differs cleanly
            }
        }
    }
}
#endif
