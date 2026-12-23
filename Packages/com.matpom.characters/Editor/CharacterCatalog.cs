using UnityEngine;

namespace MatPom.Characters.Editor
{
    // References only; clips and Avatars remain owned by the original imported asset.
    public sealed class CharacterCatalog : ScriptableObject
    {
        public string sourcePath, sourceGuid, dependencyHash;
        public Avatar[] avatars = System.Array.Empty<Avatar>();
        public AnimationClip[] clips = System.Array.Empty<AnimationClip>();
    }
}
