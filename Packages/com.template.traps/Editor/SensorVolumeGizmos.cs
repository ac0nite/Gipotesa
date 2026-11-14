using Template.Traps.Net;
using UnityEditor;
using UnityEngine;

namespace Template.Traps.Editor
{
    public static class SensorVolumeGizmos
    {
        private static readonly Color _idleColor = new Color(1f, 0.75f, 0.2f, 1f);
        private static readonly Color _occupiedColor = new Color(0.3f, 0.9f, 0.3f, 1f);

        [DrawGizmo(GizmoType.Selected | GizmoType.NonSelected)]
        private static void DrawZone(SensorVolume volume, GizmoType gizmoType)
        {
            var matrix = Gizmos.matrix;
            Gizmos.color = Application.isPlaying && volume.Occupied ? _occupiedColor : _idleColor;

            var box = volume.GetComponent<BoxCollider>();
            if (box != null)
            {
                Gizmos.matrix = volume.transform.localToWorldMatrix;
                Gizmos.DrawWireCube(box.center, box.size);
                Gizmos.matrix = matrix;
                return;
            }

            var sphere = volume.GetComponent<SphereCollider>();
            if (sphere == null)
            {
                return;
            }

            var scale = volume.transform.lossyScale;
            var radius = sphere.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.y), Mathf.Abs(scale.z));
            Gizmos.DrawWireSphere(volume.transform.TransformPoint(sphere.center), radius);
        }
    }
}
