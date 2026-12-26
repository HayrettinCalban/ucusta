using System.Linq;
using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

namespace ProjectBootstrap
{
    public static class VivoxInstaller
    {
        static readonly string[] PackagesToAdd = { "com.unity.services.vivox" };
        const double TimeoutSeconds = 600;
        static AddAndRemoveRequest _request;
        static double _deadline;

        public static void Install()
        {
            Debug.Log("[VivoxInstaller] Adding: com.unity.services.vivox");
            _request = Client.AddAndRemove(packagesToAdd: PackagesToAdd);
            _deadline = EditorApplication.timeSinceStartup + TimeoutSeconds;
            EditorApplication.update += Poll;
        }

        static void Poll()
        {
            if (_request == null) return;
            if (!_request.IsCompleted)
            {
                if (EditorApplication.timeSinceStartup > _deadline)
                {
                    EditorApplication.update -= Poll;
                    Debug.LogError("[VivoxInstaller] Timed out.");
                    EditorApplication.Exit(2);
                }
                return;
            }
            EditorApplication.update -= Poll;
            if (_request.Status == StatusCode.Success)
            {
                var v = _request.Result.FirstOrDefault(p => p.name == "com.unity.services.vivox");
                Debug.Log("[VivoxInstaller] Resolved: " + (v != null ? $"{v.name}@{v.version}" : "not found"));
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError("[VivoxInstaller] Failed: " + _request.Error?.message);
                EditorApplication.Exit(1);
            }
        }
    }
}
