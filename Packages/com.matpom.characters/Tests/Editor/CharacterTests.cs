using System;
using System.IO;
using NUnit.Framework;
using UnityEditor;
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
        public void RejectsNonSourcePaths()
        {
            Assert.Throws<ArgumentException>(() => CharacterIntake.Prepare("Packages/non-model.anim"));
            Assert.Throws<ArgumentException>(() => CharacterIntake.Prepare("Assets/nonexistent.fbx"));
        }
    }
}
