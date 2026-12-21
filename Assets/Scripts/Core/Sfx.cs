using System.Collections.Generic;
using UnityEngine;

public static class Sfx
{
    public enum Id { Jump, Pickup, Switch, Door, Hurt, Part, Error, Generator, Death, Click, Lift, LevelComplete, Type, PowerUp, Arrive }

    public static float Volume = 0.6f;

    private static AudioSource source;
    private static readonly Dictionary<Id, AudioClip> clips = new();
    private const int SampleRate = 44100;

    public static void Prewarm()
    {
        foreach (Id id in System.Enum.GetValues(typeof(Id)))
            GetClip(id);
    }

    public static void Play(Id id, float volume = 1f)
    {
        if (!Application.isPlaying) return;

        if (source == null)
        {
            var go = new GameObject("Sfx");
            Object.DontDestroyOnLoad(go);
            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
        }

        source.PlayOneShot(GetClip(id), volume * Volume);
    }

    private static AudioClip GetClip(Id id)
    {
        if (clips.TryGetValue(id, out AudioClip clip) && clip != null)
            return clip;

        clip = id switch
        {
            Id.Jump => Sweep(0.12f, 320f, 640f, 0.35f, 0f),
            Id.Pickup => Arp(new[] { 660f, 880f, 1320f }, 0.06f, 0.35f),
            Id.Switch => Sweep(0.08f, 900f, 500f, 0.4f, 0.1f),
            Id.Door => Sweep(0.45f, 120f, 70f, 0.5f, 0.35f),
            Id.Hurt => Sweep(0.22f, 300f, 90f, 0.5f, 0.45f),
            Id.Part => Arp(new[] { 523f, 659f, 784f, 1047f }, 0.09f, 0.4f),
            Id.Error => Arp(new[] { 220f, 180f }, 0.11f, 0.4f),
            Id.Generator => Sweep(1.6f, 60f, 440f, 0.55f, 0.15f),
            Id.Death => Sweep(0.9f, 440f, 40f, 0.55f, 0.2f),
            Id.Lift => Sweep(0.7f, 90f, 200f, 0.45f, 0.5f),
            Id.LevelComplete => Arp(new[] { 392f, 523f, 659f, 784f, 1047f, 1319f }, 0.08f, 0.4f),
            Id.Type => Sweep(0.02f, 1800f, 1600f, 0.15f, 0.3f),
            Id.PowerUp => Sweep(2.4f, 40f, 880f, 0.5f, 0.25f),
            Id.Arrive => Sweep(0.5f, 200f, 90f, 0.4f, 0.45f),
            _ => Sweep(0.04f, 1200f, 1000f, 0.3f, 0f),
        };

        clip.name = "Sfx_" + id;
        clips[id] = clip;
        return clip;
    }

    private static AudioClip Sweep(float duration, float fromHz, float toHz, float gain, float noise)
    {
        int count = Mathf.CeilToInt(duration * SampleRate);
        var data = new float[count];
        float phase = 0f;
        var random = new System.Random(count);

        for (int i = 0; i < count; i++)
        {
            float t = i / (float)count;
            float freq = Mathf.Lerp(fromHz, toHz, t);
            phase += freq / SampleRate;
            float square = Mathf.Sin(phase * Mathf.PI * 2f) > 0f ? 1f : -1f;
            float sine = Mathf.Sin(phase * Mathf.PI * 2f);
            float n = (float)(random.NextDouble() * 2.0 - 1.0);
            float envelope = Mathf.Min(1f, t * 40f) * (1f - t) * (1f - t);
            data[i] = (Mathf.Lerp(sine, square, 0.35f) * (1f - noise) + n * noise) * envelope * gain;
        }

        var clip = AudioClip.Create("sfx", count, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip Arp(float[] notes, float noteLength, float gain)
    {
        int perNote = Mathf.CeilToInt(noteLength * SampleRate);
        var data = new float[perNote * notes.Length];

        for (int n = 0; n < notes.Length; n++)
        {
            float phase = 0f;
            for (int i = 0; i < perNote; i++)
            {
                float t = i / (float)perNote;
                phase += notes[n] / SampleRate;
                float wave = Mathf.Sin(phase * Mathf.PI * 2f) > 0f ? 1f : -1f;
                float envelope = Mathf.Min(1f, t * 30f) * (1f - t);
                data[n * perNote + i] = wave * envelope * gain * 0.5f;
            }
        }

        var clip = AudioClip.Create("sfx", data.Length, 1, SampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
