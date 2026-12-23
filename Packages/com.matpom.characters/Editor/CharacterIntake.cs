using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace MatPom.Characters.Editor
{
    public static class CharacterIntake
    {
        public const string Inbox = "Assets/CharacterInbox";
        public const string Output = "Assets/PreparedCharacters";

        [Serializable]
        public sealed class AvatarInfo
        {
            public string name, assetGuid;
            public long localId;
            public bool valid, human;
            public string[] missingRequiredBones, mappedRequiredBones;
            public string candidateStatus;
        }

        [Serializable]
        public sealed class ClipInfo
        {
            public string name, assetGuid;
            public long localId;
            public float durationSeconds, framesPerSecond;
            public bool humanMotion, legacy, looping;
            public string candidateStatus;
        }

        [Serializable]
        public sealed class Report
        {
            public int schema = 1;
            public string sourcePath, sourceGuid, dependencyHash, catalogPath, catalogDependencyHash;
            public string importerAnimationType, importerAvatarSetup;
            public bool isModel, usesFileScale;
            public float configuredScale;
            public int animatorCount, skinnedMeshCount;
            public AvatarInfo[] avatars;
            public ClipInfo[] clips;
            public string[] warnings;
        }

        public static string[] MissingRequiredBones(HumanBone[] mapping)
        {
            var mapped = new HashSet<string>((mapping ?? Array.Empty<HumanBone>())
                .Where(x => !string.IsNullOrWhiteSpace(x.boneName)).Select(x => x.humanName), StringComparer.Ordinal);
            return HumanTrait.BoneName.Where((name, i) => HumanTrait.RequiredBone(i) && !mapped.Contains(name)).ToArray();
        }

        static bool IsSource(string path)
        {
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/", StringComparison.Ordinal) ||
                path.Split('/').Any(x => x == ".." || x == ".")) return false;
            if (AssetImporter.GetAtPath(path) is ModelImporter) return true;
            return string.Equals(Path.GetExtension(path), ".anim", StringComparison.OrdinalIgnoreCase) &&
                AssetDatabase.LoadAssetAtPath<AnimationClip>(path) != null;
        }

        public static string[] FindSources(string folder)
        {
            if (string.IsNullOrEmpty(folder) || !folder.StartsWith("Assets/", StringComparison.Ordinal) ||
                !AssetDatabase.IsValidFolder(folder)) return Array.Empty<string>();
            return AssetDatabase.FindAssets("t:GameObject", new[] { folder })
                .Concat(AssetDatabase.FindAssets("t:AnimationClip", new[] { folder }))
                .Distinct().Select(AssetDatabase.GUIDToAssetPath)
                .Where(IsSource).OrderBy(x => x, StringComparer.Ordinal).ToArray();
        }

        [MenuItem("Tools/Characters/Prepare Inbox")]
        public static void PrepareInbox()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Inspect characters in Edit Mode.");
            EnsureFolder(Inbox);
            int created = 0, skipped = 0, failed = 0;
            foreach (var path in FindSources(Inbox))
            {
                try { if (Prepare(path)) created++; else skipped++; }
                catch (Exception ex) { failed++; Debug.LogError("[Character Intake] " + path + ": " + ex.Message); }
            }
            Debug.Log($"[Character Intake] Prepared: {created}; existing: {skipped}; failed: {failed}; output: {Output}");
            if (failed > 0 && Application.isBatchMode)
                throw new InvalidOperationException("One or more character sources failed.");
        }

        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            var parent = Path.GetDirectoryName(path).Replace('\\', '/');
            EnsureFolder(parent);
            if (string.IsNullOrEmpty(AssetDatabase.CreateFolder(parent, Path.GetFileName(path))))
                throw new IOException("Cannot create asset folder " + path);
        }

        static Avatar[] GetAvatars(string sourcePath, GameObject model)
        {
            var avatars = AssetDatabase.LoadAllAssetsAtPath(sourcePath).OfType<Avatar>();
            if (model) avatars = avatars.Concat(model.GetComponentsInChildren<Animator>(true)
                .Select(x => x.avatar).Where(x => x));
            return avatars.Distinct().OrderBy(x => x.name, StringComparer.Ordinal).ToArray();
        }

        static AnimationClip[] GetClips(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .Where(x => !x.name.StartsWith("__preview__", StringComparison.Ordinal))
            .OrderBy(x => x.name, StringComparer.Ordinal).ToArray();

        static AvatarInfo InspectAvatar(Avatar avatar)
        {
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(avatar, out string guid, out long id))
                throw new InvalidDataException("Avatar is not a persistent asset.");
            var required = HumanTrait.BoneName.Where((name, i) => HumanTrait.RequiredBone(i)).ToArray();
            var missing = avatar.isHuman && avatar.isValid ? MissingRequiredBones(avatar.humanDescription.human) : required;
            return new AvatarInfo
            {
                name = avatar.name, assetGuid = guid, localId = id,
                valid = avatar.isValid, human = avatar.isHuman,
                missingRequiredBones = missing,
                mappedRequiredBones = required.Except(missing, StringComparer.Ordinal).ToArray(),
                candidateStatus = avatar.isValid && avatar.isHuman && missing.Length == 0
                    ? "HUMANOID_CANDIDATE" : "REVIEW"
            };
        }

        static ClipInfo InspectClip(AnimationClip clip)
        {
            if (!AssetDatabase.TryGetGUIDAndLocalFileIdentifier(clip, out string guid, out long id))
                throw new InvalidDataException("Clip is not a persistent asset.");
            return new ClipInfo
            {
                name = clip.name, assetGuid = guid, localId = id,
                durationSeconds = clip.length, framesPerSecond = clip.frameRate,
                humanMotion = clip.humanMotion, legacy = clip.legacy, looping = clip.isLooping,
                candidateStatus = clip.humanMotion && !clip.legacy ? "HUMANOID_CLIP_CANDIDATE" : "REVIEW_BINDINGS"
            };
        }

        public static bool Prepare(string sourcePath)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || !IsSource(sourcePath))
                throw new ArgumentException("Select an imported model or .anim asset under Assets in Edit Mode.");
            string guid = AssetDatabase.AssetPathToGUID(sourcePath);
            string hash = AssetDatabase.GetAssetDependencyHash(sourcePath).ToString();
            if (string.IsNullOrEmpty(guid)) throw new InvalidDataException("Source has no asset GUID.");
            string folder = Output + "/" + guid + "/" + hash;
            string catalogPath = folder + "/Catalog.asset";
            string reportPath = folder + "/character.json";
            bool catalogExists = File.Exists(catalogPath), reportExists = File.Exists(reportPath);
            if (catalogExists || reportExists)
            {
                var old = catalogExists ? AssetDatabase.LoadAssetAtPath<CharacterCatalog>(catalogPath) : null;
                if (old && reportExists)
                {
                    var existing = JsonUtility.FromJson<Report>(File.ReadAllText(reportPath));
                    if (existing != null && existing.schema == 1 && existing.sourceGuid == guid &&
                        existing.dependencyHash == hash && existing.sourcePath == sourcePath && existing.catalogPath == catalogPath &&
                        existing.catalogDependencyHash == AssetDatabase.GetAssetDependencyHash(catalogPath).ToString() &&
                        old.sourceGuid == guid && old.sourcePath == sourcePath && old.dependencyHash == hash)
                        return false;
                }
                throw new IOException("Partial or modified result; inspect without overwriting: " + folder);
            }

            var importer = AssetImporter.GetAtPath(sourcePath) as ModelImporter;
            var model = importer ? AssetDatabase.LoadAssetAtPath<GameObject>(sourcePath) : null;
            var avatars = GetAvatars(sourcePath, model);
            var clips = GetClips(sourcePath);
            var report = new Report
            {
                sourcePath = sourcePath, sourceGuid = guid, dependencyHash = hash, catalogPath = catalogPath,
                isModel = importer != null, importerAnimationType = importer ? importer.animationType.ToString() : "NOT_APPLICABLE",
                importerAvatarSetup = importer ? importer.avatarSetup.ToString() : "NOT_APPLICABLE",
                usesFileScale = importer && importer.useFileScale, configuredScale = importer ? importer.globalScale : 0,
                animatorCount = model ? model.GetComponentsInChildren<Animator>(true).Length : 0,
                skinnedMeshCount = model ? model.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length : 0,
                avatars = avatars.Select(InspectAvatar).ToArray(),
                clips = clips.Select(InspectClip).ToArray(),
                warnings = new[] {
                    "Avatar validity and required mappings are preliminary metadata checks; preview retargeting on the actual character.",
                    "Verify physical scale, rest pose, binding paths, clip motion and asset rights manually.",
                    "Clip roles are not inferred from filenames; assign idle, walk, run or gesture in your own authored Timeline."
                }
            };
            EnsureFolder(folder);
            if (File.Exists(catalogPath) || File.Exists(reportPath))
                throw new IOException("Output appeared while preparing the source.");
            var catalog = ScriptableObject.CreateInstance<CharacterCatalog>();
            catalog.sourcePath = sourcePath; catalog.sourceGuid = guid; catalog.dependencyHash = hash;
            catalog.avatars = avatars; catalog.clips = clips;
            try
            {
                AssetDatabase.CreateAsset(catalog, catalogPath);
                report.catalogDependencyHash = AssetDatabase.GetAssetDependencyHash(catalogPath).ToString();
                using (var stream = new FileStream(reportPath, FileMode.CreateNew, FileAccess.Write))
                using (var writer = new StreamWriter(stream)) writer.WriteLine(JsonUtility.ToJson(report, true));
                AssetDatabase.ImportAsset(reportPath);
            }
            finally
            {
                if (catalog && !AssetDatabase.Contains(catalog)) UnityEngine.Object.DestroyImmediate(catalog);
            }
            return true;
        }
    }
}
