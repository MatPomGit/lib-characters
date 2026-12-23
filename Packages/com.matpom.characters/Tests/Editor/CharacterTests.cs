using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace MatPom.Characters.Editor.Tests
{
    public sealed class CharacterTests
    {
        [Test]
        public void RequiredBonesNeverGuessedFromTransformNames()
        {
            string[] missing = CharacterIntake.MissingRequiredBones(Array.Empty<HumanBone>());
            Assert.IsNotEmpty(missing);
            var mapping = new[] { new HumanBone { humanName = missing[0], boneName = "authored-bone" } };
            var supplied = CharacterIntake.MissingRequiredBones(mapping);
            Assert.AreEqual(missing.Length - 1, supplied.Length);
            CollectionAssert.DoesNotContain(supplied, missing[0]);
        }

        [Test]
        public void NeutralClipCatalogKeepsSourceAndRejectsChangedReceipt()
        {
            var folder = "Assets/CharacterTest-" + Guid.NewGuid().ToString("N");
            AssetDatabase.CreateFolder("Assets", Path.GetFileName(folder));
            var source = folder + "/Idle.anim";
            string guid = null;
            try
            {
                var clip = new AnimationClip { name = "Idle", frameRate = 30 };
                clip.SetCurve("", typeof(Transform), "localPosition.y", AnimationCurve.Linear(0, 0, 1, 0));
                AssetDatabase.CreateAsset(clip, source);
                guid = AssetDatabase.AssetPathToGUID(source);
                string hash = AssetDatabase.GetAssetDependencyHash(source).ToString();
                string output = CharacterIntake.Output + "/" + guid + "/" + hash;
                Assert.IsTrue(CharacterIntake.Prepare(source));
                Assert.IsFalse(CharacterIntake.Prepare(source));
                Assert.AreEqual(hash, AssetDatabase.GetAssetDependencyHash(source).ToString());
                var catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(output + "/Catalog.asset");
                Assert.IsNotNull(catalog);
                Assert.AreEqual(1, catalog.clips.Length);
                Assert.AreEqual(source, AssetDatabase.GetAssetPath(catalog.clips[0]));
                var report = JsonUtility.FromJson<CharacterIntake.Report>(File.ReadAllText(output + "/character.json"));
                Assert.IsFalse(report.clips[0].humanMotion);
                Assert.AreEqual("REVIEW_BINDINGS", report.clips[0].candidateStatus);
                report.catalogDependencyHash = "mismatch";
                File.WriteAllText(output + "/character.json", JsonUtility.ToJson(report));
                Assert.Throws<IOException>(() => CharacterIntake.Prepare(source));
            }
            finally
            {
                if (!string.IsNullOrEmpty(guid)) AssetDatabase.DeleteAsset(CharacterIntake.Output + "/" + guid);
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [Test]
        public void DemoGestureIsGenericAndCanBeSampled()
        {
            string folder = CharacterIntake.Inbox + "/Test-" + Guid.NewGuid().ToString("N");
            string guid = null;
            var scene = EditorSceneManager.NewPreviewScene();
            try
            {
                var prefabPath = CharacterIntake.PrepareDemoAsset(folder);
                var clipPath = Path.GetDirectoryName(prefabPath).Replace('\\', '/') + "/Gesture.anim";
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                var clip = AssetDatabase.LoadAssetAtPath<AnimationClip>(clipPath);
                Assert.IsNotNull(prefab);
                Assert.IsNotNull(clip);
                guid = AssetDatabase.AssetPathToGUID(clipPath);
                Assert.IsFalse(clip.humanMotion);
                Assert.IsFalse(prefab.GetComponent<Animator>().applyRootMotion);
                Assert.IsNull(prefab.GetComponent<Animator>().runtimeAnimatorController);
                Assert.IsEmpty(prefab.GetComponentsInChildren<Collider>(true));
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
                Assert.IsNotNull(instance);
                var pivot = instance.transform.Find("GesturePivot");
                Assert.IsNotNull(pivot);
                clip.SampleAnimation(instance, 0);
                var initial = pivot.localRotation;
                clip.SampleAnimation(instance, .6f);
                Assert.Greater(Quaternion.Angle(initial, pivot.localRotation), 30f);
                var hash = AssetDatabase.GetAssetDependencyHash(clipPath).ToString();
                var catalog = AssetDatabase.LoadAssetAtPath<CharacterCatalog>(
                    CharacterIntake.Output + "/" + guid + "/" + hash + "/Catalog.asset");
                Assert.IsNotNull(catalog);
                Assert.AreEqual(clip, catalog.clips[0]);
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
                if (!string.IsNullOrEmpty(guid)) AssetDatabase.DeleteAsset(CharacterIntake.Output + "/" + guid);
                AssetDatabase.DeleteAsset(folder);
            }
        }

        [Test]
        public void RejectsNonSourcePaths()
        {
            Assert.Throws<ArgumentException>(() => CharacterIntake.Prepare("Packages/non-model.anim"));
            Assert.Throws<ArgumentException>(() => CharacterIntake.Prepare("Assets/nonexistent.fbx"));
        }
    }
}
