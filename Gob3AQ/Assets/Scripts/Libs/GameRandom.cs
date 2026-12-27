using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

namespace Gob3AQ.Libs.Random
{
    /// <summary>
    /// Isolated PRNG domains so subsystems never interfere with each other's random sequences.
    /// </summary>
    public enum RandomDomain
    {
        Safety = 1,
        Cards = 2,
        Dialogs = 3,
        Animations = 4,
        Visuals = 5,
        Audio = 6
    }

    /// <summary>
    /// Zero-allocation, independent PCG32 (XSH-RR 64/32) PRNG core with dedicated stream selection.
    /// Two cores with different <c>streamId</c> values produce mathematically independent sequences even with the same seed.
    /// </summary>
    public struct RandomCore
    {
        private const ulong Multiplier = 6364136223846793005UL;
        private const float FloatScale = 1.0f / 16777216.0f; // 1 / 2^24

        private ulong _state;
        private ulong _inc;

        public RandomCore(ulong seed, ulong streamId = 1UL)
        {
            _state = 0UL;
            _inc = (streamId << 1) | 1UL;

            ulong mixedSeed = SplitMix64(seed ^ (_inc * 0x9E3779B97F4A7C15UL));
            Step();
            _state += mixedSeed;
            Step();
        }

        /// <summary>
        /// Re-initializes this core with a new seed while preserving its stream ID.
        /// </summary>
        public void Reseed(ulong seed)
        {
            ulong streamId = _inc >> 1;
            if (streamId == 0UL)
            {
                streamId = 1UL;
            }

            this = new RandomCore(seed, streamId);
        }

        /// <summary>
        /// Returns a uniformly distributed 32-bit unsigned integer in [0, uint.MaxValue].
        /// </summary>
        public uint NextUInt()
        {
            EnsureInitialized();
            ulong oldState = _state;
            Step();

            uint xorshifted = (uint)(((oldState >> 18) ^ oldState) >> 27);
            int rot = (int)(oldState >> 59);
            return (xorshifted >> rot) | (xorshifted << ((-rot) & 31));
        }

        /// <summary>
        /// Returns a uniformly distributed non-zero 32-bit unsigned integer in [1, uint.MaxValue].
        /// </summary>
        public uint NextNonZeroUInt()
        {
            uint val = NextUInt();
            return val == 0u ? 1u : val;
        }

        /// <summary>
        /// Returns an unbiased 32-bit unsigned integer in [0, maxExclusive).
        /// </summary>
        public uint NextUInt(uint maxExclusive)
        {
            if (maxExclusive <= 1u)
            {
                return 0u;
            }

            // Rejection threshold eliminates modulo bias
            uint threshold = (uint)(0u - maxExclusive) % maxExclusive;
            while (true)
            {
                uint r = NextUInt();
                if (r >= threshold)
                {
                    return r % maxExclusive;
                }
            }
        }

        /// <summary>
        /// Returns an unbiased 32-bit signed integer in [minInclusive, maxExclusive).
        /// </summary>
        public int NextInt(int minInclusive, int maxExclusive)
        {
            if (maxExclusive <= minInclusive)
            {
                return minInclusive;
            }

            uint range = (uint)((long)maxExclusive - (long)minInclusive);
            return (int)((long)minInclusive + NextUInt(range));
        }

        /// <summary>
        /// Returns a uniformly distributed float in [0.0f, 1.0f).
        /// </summary>
        public float NextFloat()
        {
            return (NextUInt() >> 8) * FloatScale;
        }

        /// <summary>
        /// Returns a uniformly distributed float in [minInclusive, maxExclusive).
        /// </summary>
        public float Range(float minInclusive, float maxExclusive)
        {
            return minInclusive + (NextFloat() * (maxExclusive - minInclusive));
        }

        /// <summary>
        /// Unbiased in-place Fisher-Yates shuffle with zero heap allocations.
        /// </summary>
        public void Shuffle<T>(IList<T> list)
        {
            if (list == null || list.Count <= 1)
            {
                return;
            }

            for (int i = list.Count - 1; i > 0; --i)
            {
                int j = (int)NextUInt((uint)(i + 1));
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        /// <summary>
        /// Unbiased in-place Fisher-Yates shuffle for spans with zero heap allocations.
        /// </summary>
        public void Shuffle<T>(Span<T> span)
        {
            for (int i = span.Length - 1; i > 0; --i)
            {
                int j = (int)NextUInt((uint)(i + 1));
                (span[i], span[j]) = (span[j], span[i]);
            }
        }

        private void Step()
        {
            _state = unchecked((_state * Multiplier) + _inc);
        }

        private void EnsureInitialized()
        {
            if (_inc == 0UL)
            {
                this = new RandomCore(GameRandom.GenerateEntropySeed(), 1UL);
            }
        }

        internal static ulong SplitMix64(ulong x)
        {
            x = unchecked(x + 0x9E3779B97F4A7C15UL);
            x = unchecked((x ^ (x >> 30)) * 0xBF58476D1CE4E5B9UL);
            x = unchecked((x ^ (x >> 27)) * 0x94D049BB133111EBUL);
            return x ^ (x >> 31);
        }
    }

    /// <summary>
    /// Central registry of independent PRNG cores per subsystem domain.
    /// Completely avoids Unity's global <see cref="UnityEngine.Random"/> state so subsystems never step on each other.
    /// </summary>
    public static class GameRandom
    {
        private static RandomCore _safety;
        private static RandomCore _cards;
        private static RandomCore _dialogs;
        private static RandomCore _animations;
        private static RandomCore _visuals;
        private static RandomCore _audio;

        static GameRandom()
        {
            InitializeWithEntropy();
        }

        /// <summary>Independent core for VARMAP_Safe memory integrity and tick nonces.</summary>
        public static ref RandomCore Safety => ref _safety;

        /// <summary>Independent core for Brisca card game logic (shuffle, first turn, AI).</summary>
        public static ref RandomCore Cards => ref _cards;

        /// <summary>Independent core for randomized dialog phrase bags.</summary>
        public static ref RandomCore Dialogs => ref _dialogs;

        /// <summary>Independent core for ambient/programmed item animation timing offsets.</summary>
        public static ref RandomCore Animations => ref _animations;

        /// <summary>Independent core for cosmetic VFX/particles (e.g. rust particles).</summary>
        public static ref RandomCore Visuals => ref _visuals;

        /// <summary>Independent core for sound effect variation (isolated from gameplay RNG).</summary>
        public static ref RandomCore Audio => ref _audio;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void InitializeWithEntropy()
        {
            ReseedAll(GenerateEntropySeed());
        }

        /// <summary>
        /// Deterministically reseeds every domain core from a single master seed using distinct stream IDs.
        /// Ideal for reproducible tests or seeded runs.
        /// </summary>
        public static void ReseedAll(ulong masterSeed)
        {
            ulong s = masterSeed;
            s = RandomCore.SplitMix64(s); _safety = new RandomCore(s, (ulong)RandomDomain.Safety);
            s = RandomCore.SplitMix64(s); _cards = new RandomCore(s, (ulong)RandomDomain.Cards);
            s = RandomCore.SplitMix64(s); _dialogs = new RandomCore(s, (ulong)RandomDomain.Dialogs);
            s = RandomCore.SplitMix64(s); _animations = new RandomCore(s, (ulong)RandomDomain.Animations);
            s = RandomCore.SplitMix64(s); _visuals = new RandomCore(s, (ulong)RandomDomain.Visuals);
            s = RandomCore.SplitMix64(s); _audio = new RandomCore(s, (ulong)RandomDomain.Audio);
        }

        /// <summary>
        /// Reseeds only the specified domain core without affecting any other domain.
        /// </summary>
        public static void Reseed(RandomDomain domain, ulong seed)
        {
            switch (domain)
            {
                case RandomDomain.Safety:
                    _safety = new RandomCore(seed, (ulong)RandomDomain.Safety);
                    break;
                case RandomDomain.Cards:
                    _cards = new RandomCore(seed, (ulong)RandomDomain.Cards);
                    break;
                case RandomDomain.Dialogs:
                    _dialogs = new RandomCore(seed, (ulong)RandomDomain.Dialogs);
                    break;
                case RandomDomain.Animations:
                    _animations = new RandomCore(seed, (ulong)RandomDomain.Animations);
                    break;
                case RandomDomain.Visuals:
                    _visuals = new RandomCore(seed, (ulong)RandomDomain.Visuals);
                    break;
                case RandomDomain.Audio:
                    _audio = new RandomCore(seed, (ulong)RandomDomain.Audio);
                    break;
            }
        }

        /// <summary>
        /// Reseeds only the specified domain core with fresh system entropy.
        /// </summary>
        public static void ReseedWithEntropy(RandomDomain domain)
        {
            Reseed(domain, GenerateEntropySeed());
        }

        /// <summary>
        /// Creates a standalone, private PRNG core for a component or minigame that wants its own isolated instance.
        /// </summary>
        public static RandomCore CreateIsolatedCore(ulong seed, ulong streamId = 1UL)
        {
            return new RandomCore(seed, streamId);
        }

        /// <summary>
        /// Creates a standalone PRNG core seeded with fresh system entropy.
        /// </summary>
        public static RandomCore CreateEntropyCore(ulong streamId = 1UL)
        {
            return new RandomCore(GenerateEntropySeed(), streamId);
        }

        internal static ulong GenerateEntropySeed()
        {
            ulong t1 = (ulong)DateTime.UtcNow.Ticks;
            ulong t2 = (ulong)Stopwatch.GetTimestamp();
            ulong g = (ulong)Guid.NewGuid().GetHashCode() << 32 | (uint)Guid.NewGuid().GetHashCode();
            return RandomCore.SplitMix64(t1 ^ (t2 << 13) ^ (t2 >> 7) ^ g);
        }
    }
}

