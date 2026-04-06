using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace SingleHistory.Tools
{
    public sealed class ShadowCasterOptimizer : EditorWindow
    {
        private float _maxBoundsSize = 1.5f;
        private bool _includeInactive;
        private Vector2 _scrollPosition;
        private List<RendererEntry> _scannedEntries = new();
        private int _totalRenderers;
        private int _currentShadowCasters;
        private int _affectedCount;
        private bool _hasScanned;
        private SortMode _sortMode = SortMode.SizeAscending;

        [MenuItem("Tools/Optimization/ShadowCasterOptimizer")]
        private static void ShowWindow()
        {
            var window = GetWindow<ShadowCasterOptimizer>();
            window.titleContent = new GUIContent("Shadow Optimizer");
            window.minSize = new Vector2(450, 400);
            window.Show();
        }

        private void OnGUI()
        {
            DrawHeader();
            DrawSettings();
            DrawActions();

            if (_hasScanned)
            {
                DrawStatistics();
                DrawRendererList();
            }
        }

        private void DrawHeader()
        {
            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Shadow Caster Optimizer", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Сканирует сцену и отключает Cast Shadows на объектах меньше заданного размера. " +
                "Поддерживает Undo (Ctrl+Z).",
                MessageType.Info);
            EditorGUILayout.Space(4);
        }

        private void DrawSettings()
        {
            EditorGUILayout.LabelField("Настройки", EditorStyles.boldLabel);

            _maxBoundsSize = EditorGUILayout.Slider(
                new GUIContent("Макс. размер (bounds)", "Объекты с bounds.size.magnitude меньше этого значения потеряют тени"),
                _maxBoundsSize, 0.1f, 10f);

            _includeInactive = EditorGUILayout.Toggle(
                new GUIContent("Включая неактивные", "Обрабатывать также неактивные GameObject"),
                _includeInactive);

            _sortMode = (SortMode)EditorGUILayout.EnumPopup("Сортировка", _sortMode);

            EditorGUILayout.Space(4);
        }

        private void DrawActions()
        {
            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Сканировать сцену", GUILayout.Height(30)))
            {
                ScanScene();
            }

            EditorGUI.BeginDisabledGroup(!_hasScanned || _affectedCount == 0);
            if (GUILayout.Button($"Отключить тени ({_affectedCount} шт.)", GUILayout.Height(30)))
            {
                DisableShadowsOnAffected();
            }
            EditorGUI.EndDisabledGroup();

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(2);

            EditorGUILayout.BeginHorizontal();

            if (GUILayout.Button("Выделить затронутые", GUILayout.Height(24)))
            {
                SelectAffected();
            }

            if (GUILayout.Button("Отключить ВСЕ тени на сцене", GUILayout.Height(24)))
            {
                if (EditorUtility.DisplayDialog(
                        "Подтверждение",
                        $"Отключить Cast Shadows на ВСЕХ {_currentShadowCasters} рендерерах?\nДействие можно отменить через Ctrl+Z.",
                        "Да, отключить",
                        "Отмена"))
                {
                    DisableShadowsOnAll();
                }
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);
        }

        private void DrawStatistics()
        {
            EditorGUILayout.LabelField("Статистика сцены", EditorStyles.boldLabel);

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);

            EditorGUILayout.LabelField($"Всего рендереров: {_totalRenderers}");
            EditorGUILayout.LabelField($"Shadow Casters сейчас: {_currentShadowCasters}");

            var style = new GUIStyle(EditorStyles.label);
            style.normal.textColor = _affectedCount > 0 ? new Color(1f, 0.6f, 0.2f) : Color.green;
            EditorGUILayout.LabelField($"Будут отключены (< {_maxBoundsSize:F1}m): {_affectedCount}", style);

            var remaining = _currentShadowCasters - _affectedCount;
            EditorGUILayout.LabelField($"Останется Shadow Casters: {remaining}");
            EditorGUILayout.LabelField($"Примерная экономия батчей: ~{_affectedCount} (×cascades)");

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(4);
        }

        private void DrawRendererList()
        {
            EditorGUILayout.LabelField(
                $"Объекты с тенями ниже порога ({_affectedCount})",
                EditorStyles.boldLabel);

            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition);

            foreach (var entry in _scannedEntries.Where(e => e.IsAffected))
            {
                EditorGUILayout.BeginHorizontal(EditorStyles.helpBox);

                if (GUILayout.Button("●", GUILayout.Width(20)))
                {
                    EditorGUIUtility.PingObject(entry.Renderer);
                    Selection.activeGameObject = entry.Renderer.gameObject;
                }

                EditorGUILayout.LabelField(entry.Path, GUILayout.MinWidth(200));
                EditorGUILayout.LabelField($"{entry.BoundsSize:F2}m", GUILayout.Width(60));
                EditorGUILayout.LabelField(entry.ShadowMode.ToString(), GUILayout.Width(80));

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.EndScrollView();
        }

        private void ScanScene()
        {
            var renderers = _includeInactive
                ? Resources.FindObjectsOfTypeAll<Renderer>()
                    .Where(r => !EditorUtility.IsPersistent(r))
                    .ToArray()
                : Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);

            _scannedEntries.Clear();
            _totalRenderers = renderers.Length;
            _currentShadowCasters = 0;

            foreach (var renderer in renderers)
            {
                if (renderer is not (MeshRenderer or SkinnedMeshRenderer))
                    continue;

                var isCaster = renderer.shadowCastingMode != ShadowCastingMode.Off;
                if (isCaster)
                    _currentShadowCasters++;

                var boundsSize = renderer.bounds.size.magnitude;
                var isAffected = isCaster && boundsSize < _maxBoundsSize;

                _scannedEntries.Add(new RendererEntry
                {
                    Renderer = renderer,
                    Path = GetHierarchyPath(renderer.transform),
                    BoundsSize = boundsSize,
                    ShadowMode = renderer.shadowCastingMode,
                    IsAffected = isAffected
                });
            }

            ApplySort();

            _affectedCount = _scannedEntries.Count(e => e.IsAffected);
            _hasScanned = true;

            Repaint();
        }

        private void DisableShadowsOnAffected()
        {
            var affected = _scannedEntries
                .Where(e => e.IsAffected)
                .Select(e => e.Renderer)
                .ToArray();

            Undo.RecordObjects(affected, "Disable Shadow Casters (Small Objects)");

            foreach (var renderer in affected)
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }

            EditorUtility.DisplayDialog(
                "Готово",
                $"Тени отключены на {affected.Length} объектах.\nCtrl+Z для отмены.",
                "OK");

            ScanScene();
        }

        private void DisableShadowsOnAll()
        {
            var allCasters = _scannedEntries
                .Where(e => e.ShadowMode != ShadowCastingMode.Off)
                .Select(e => e.Renderer)
                .ToArray();

            Undo.RecordObjects(allCasters, "Disable ALL Shadow Casters");

            foreach (var renderer in allCasters)
            {
                renderer.shadowCastingMode = ShadowCastingMode.Off;
            }

            ScanScene();
        }

        private void SelectAffected()
        {
            var objects = _scannedEntries
                .Where(e => e.IsAffected)
                .Select(e => e.Renderer.gameObject)
                .ToArray();

            Selection.objects = objects;
        }

        private void ApplySort()
        {
            _scannedEntries = _sortMode switch
            {
                SortMode.SizeAscending => _scannedEntries.OrderBy(e => e.BoundsSize).ToList(),
                SortMode.SizeDescending => _scannedEntries.OrderByDescending(e => e.BoundsSize).ToList(),
                SortMode.NameAscending => _scannedEntries.OrderBy(e => e.Path).ToList(),
                _ => _scannedEntries
            };
        }

        private static string GetHierarchyPath(Transform transform)
        {
            var path = transform.name;
            var parent = transform.parent;
            var depth = 0;

            while (parent != null && depth < 3)
            {
                path = parent.name + "/" + path;
                parent = parent.parent;
                depth++;
            }

            if (parent != null)
                path = ".../" + path;

            return path;
        }

        private enum SortMode
        {
            SizeAscending,
            SizeDescending,
            NameAscending
        }

        private sealed class RendererEntry
        {
            public Renderer Renderer;
            public string Path;
            public float BoundsSize;
            public ShadowCastingMode ShadowMode;
            public bool IsAffected;
        }
    }
}