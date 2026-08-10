using UnityEngine;

public static class SfxPlayer
{
    public static void Play(AudioClip clip, float volume = 1f)
    {
        if (clip == null) return;

        GameObject tempObject = new GameObject("OneShotSFX");
        AudioSource source = tempObject.AddComponent<AudioSource>();

        source.clip = clip;
        source.volume = volume;
        source.spatialBlend = 0f;
        source.playOnAwake = false;
        source.loop = false;

        source.Play();

        Object.Destroy(tempObject, clip.length);
    }
}