// T74: every sound of the game, made from numbers at the start (no sound files needed).
// Sfx.Play(Sfx.Coin) from anywhere; loops are handed out with Loop().
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DuneGlider.Sound
{
    public class Sfx : MonoBehaviour
    {
        public const string Coin = "coin", Hop = "hop", Land = "land", Boost = "boost", Bad = "bad", Good = "good",
            Roar = "roar", Engine = "engine", Wind = "wind", Sand = "sand", Step = "step",
            Tick = "tick", Open = "open",      // T81: menus
            Town = "town", Crickets = "crickets", Water = "water";    // P4: places

        const int Rate = 22050;
        static Sfx instance;
        static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        AudioSource[] voices;
        int next;

        static Sfx Get()
        {
            if (instance != null) return instance;
            var go = new GameObject("Sfx");
            instance = go.AddComponent<Sfx>();
            instance.voices = new AudioSource[6];
            for (int i = 0; i < 6; i++)
            {
                instance.voices[i] = go.AddComponent<AudioSource>();
                instance.voices[i].playOnAwake = false;
                instance.voices[i].spatialBlend = 0f;
            }
            return instance;
        }

        public static void Play(string name, float volume = 1f, float pitch = 1f)
        {
            var me = Get();
            var v = me.voices[me.next = (me.next + 1) % me.voices.Length];
            v.clip = Clip(name);
            v.volume = Mathf.Clamp01(volume);
            v.pitch = pitch;
            v.Play();
        }

        public static AudioSource Loop(GameObject owner, string name)
        {
            var v = owner.AddComponent<AudioSource>();
            v.clip = Clip(name);
            v.loop = true;
            v.playOnAwake = false;
            v.spatialBlend = 0f;
            v.volume = 0f;
            v.Play();
            return v;
        }

        static AudioClip Clip(string name)
        {
            if (clips.TryGetValue(name, out var c) && c != null) return c;
            float seconds = name == Coin ? 0.35f : name == Hop ? 0.3f : name == Land ? 0.35f : name == Boost ? 0.9f :
                name == Bad ? 0.5f : name == Good ? 0.9f : name == Roar ? 2.6f : name == Step ? 0.14f : name == Tick ? 0.05f : name == Open ? 0.32f : 2f;
            c = AudioClip.Create("sfx_" + name, (int)(Rate * seconds), 1, Rate, false);
            c.SetData(Wave(name, (int)(Rate * seconds)), 0);
            clips[name] = c;
            return c;
        }

        // Samples -1..1. Public so a test can check that nothing is silent or too loud.
        public static float[] Wave(string name, int count)
        {
            var data = new float[count];
            var rng = new System.Random(name.Length * 977 + name[0]);
            float low = 0f, lower = 0f, phase = 0f;
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)Rate, k = i / (float)count;
                float noise = (float)(rng.NextDouble() * 2.0 - 1.0);
                float s = 0f;
                switch (name)
                {
                    case Coin:
                        s = (Sin(1320f, t) + 0.5f * Sin(1980f, t) + 0.25f * Sin(3960f, t)) * Mathf.Exp(-9f * t) * 0.4f;
                        break;
                    case Good:
                    {
                        float[] notes = { 523f, 659f, 784f, 1047f };
                        int n = Mathf.Min(3, (int)(k * 6f));
                        float local = t - n * count / (6f * Rate);
                        s = (Sin(notes[n], t) + 0.3f * Sin(notes[n] * 2f, t)) * Mathf.Exp(-4f * local) * 0.4f;
                        break;
                    }
                    case Bad: s = Mathf.Sign(Sin(150f - 70f * k, t)) * 0.22f * (1f - k); break;
                    case Hop:
                        phase += (180f + 420f * k) / Rate;
                        s = Mathf.Sin(phase * 6.2832f) * 0.35f * (1f - k) + noise * 0.08f * (1f - k);
                        break;
                    case Land:
                        low += (noise - low) * 0.12f;
                        s = (Sin(70f - 25f * k, t) * 0.7f + low * 1.6f) * Mathf.Exp(-11f * t);
                        break;
                    case Step:
                        low += (noise - low) * 0.25f;
                        s = low * 0.9f * Mathf.Sin(Mathf.PI * k);
                        break;
                    case Tick:
                        s = (Sin(980f, t) * 0.5f + Sin(1960f, t) * 0.25f) * (1f - k) * (1f - k);   // a wooden bead
                        break;
                    case Open:                                                                    // two plucked strings
                        s = (Sin(294f, t) + 0.5f * Sin(588f, t)) * Mathf.Exp(-13f * t) * 0.35f +
                            (t > 0.07f ? (Sin(440f, t) + 0.5f * Sin(880f, t)) * Mathf.Exp(-13f * (t - 0.07f)) * 0.35f * Mathf.Min(1f, (t - 0.07f) * 400f) : 0f);
                        break;
                    case Boost:
                        low += (noise - low) * (0.05f + 0.35f * k);
                        phase += (90f + 260f * k) / Rate;
                        s = (low * 1.1f + Mathf.Sin(phase * 6.2832f) * 0.25f) * Mathf.Min(1f, k * 8f) * (1f - k);
                        break;
                    case Roar:
                    {
                        phase += (62f - 24f * k + 9f * Sin(5.5f, t)) / Rate;
                        float growl = Mathf.Abs(Mathf.Repeat(phase, 1f) * 2f - 1f) * 2f - 1f;
                        low += (noise - low) * 0.09f;
                        s = (growl * 0.6f + low * 1.5f * (0.6f + 0.4f * Sin(23f, t))) * Mathf.Min(1f, k * 7f) * (1f - k) * 0.95f;
                        break;
                    }
                    case Engine:
                    {
                        // Two barrels slightly out of step; whole turns in the clip, so the loop has no click.
                        float a = Mathf.Repeat(t * 84f, 1f) * 2f - 1f, b = Mathf.Repeat(t * 126f + 0.3f, 1f) * 2f - 1f;
                        float beat = 0.8f + 0.2f * Sin(21f, t);
                        lower += ((a * 0.5f + b * 0.3f) * beat - lower) * 0.22f;
                        s = lower * 0.75f + 0.25f * Sin(42f, t);
                        break;
                    }
                    case Sand:
                        low += (noise - low) * 0.5f;
                        s = (noise - low) * 0.5f;
                        break;
                    case Town:                                   // many far voices, none of them words
                        low += (noise - low) * 0.09f;
                        lower += (low - lower) * 0.03f;
                        s = (low - lower) * 1.8f * Mathf.Max(0f, 0.55f + 0.3f * Sin(1.5f, t) + 0.25f * Sin(3.5f, t));
                        break;
                    case Crickets:
                        s = Sin(4200f, t) * Mathf.Max(0f, Sin(17f, t)) * (Mathf.Repeat(t, 0.5f) < 0.22f ? 0.16f : 0f);
                        break;
                    case Water:
                        low += (noise - low) * 0.3f;
                        lower += (low - lower) * 0.08f;
                        s = (low - lower) * (0.5f + 0.5f * Mathf.Abs(Sin(2.5f, t) * Sin(4f, t))) * 0.9f;
                        break;
                    default:   // Wind
                        low += (noise - low) * 0.035f;
                        lower += (low - lower) * 0.2f;
                        s = lower * 4.2f * (0.75f + 0.25f * Sin(0.5f, t));
                        break;
                }
                data[i] = Mathf.Clamp(s, -1f, 1f);
            }
            return data;
        }

        static float Sin(float hertz, float t) { return Mathf.Sin(6.2831853f * hertz * t); }
    }
}
