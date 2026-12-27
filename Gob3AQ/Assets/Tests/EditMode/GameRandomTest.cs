using Gob3AQ.Libs.Random;
using NUnit.Framework;
using System.Collections.Generic;

namespace Gob3AQ.Tests.EditMode
{
    public class GameRandomTest
    {
        [Test]
        public void DomainCores_AreCompletelyIsolated()
        {
            const ulong seed = 0x123456789ABCDEF0UL;

            // Baseline sequence for Cards
            GameRandom.ReseedAll(seed);
            uint[] baselineCards = new uint[64];
            for (int i = 0; i < baselineCards.Length; i++)
            {
                baselineCards[i] = GameRandom.Cards.NextUInt();
            }

            // Reseed, heavily advance all OTHER domains, then sample Cards again
            GameRandom.ReseedAll(seed);
            for (int i = 0; i < 1000; i++)
            {
                _ = GameRandom.Safety.NextUInt();
                _ = GameRandom.Dialogs.NextUInt();
                _ = GameRandom.Animations.NextUInt();
                _ = GameRandom.Visuals.NextUInt();
                _ = GameRandom.Audio.NextUInt();
            }

            for (int i = 0; i < baselineCards.Length; i++)
            {
                Assert.AreEqual(baselineCards[i], GameRandom.Cards.NextUInt(), $"Cards core perturbed at step {i}");
            }
        }

        [Test]
        public void SameSeedAcrossDifferentDomains_ProducesDistinctStreams()
        {
            const ulong identicalSeed = 42UL;
            GameRandom.Reseed(RandomDomain.Cards, identicalSeed);
            GameRandom.Reseed(RandomDomain.Dialogs, identicalSeed);
            GameRandom.Reseed(RandomDomain.Safety, identicalSeed);

            int collisions = 0;
            for (int i = 0; i < 64; i++)
            {
                uint c = GameRandom.Cards.NextUInt();
                uint d = GameRandom.Dialogs.NextUInt();
                uint s = GameRandom.Safety.NextUInt();
                if (c == d || c == s || d == s)
                {
                    collisions++;
                }
            }

            Assert.AreEqual(0, collisions, "Distinct domains must use distinct stream IDs even when given identical seeds");
        }

        [Test]
        public void BoundsAndShuffle_AreValid()
        {
            RandomCore rng = GameRandom.CreateIsolatedCore(999UL, 7UL);

            for (int i = 0; i < 500; i++)
            {
                int val = rng.NextInt(-10, 15);
                Assert.GreaterOrEqual(val, -10);
                Assert.Less(val, 15);

                float f = rng.NextFloat();
                Assert.GreaterOrEqual(f, 0.0f);
                Assert.Less(f, 1.0f);

                Assert.AreNotEqual(0u, rng.NextNonZeroUInt());
            }

            List<int> deck = new List<int>(40);
            for (int i = 0; i < 40; i++) deck.Add(i);

            rng.Shuffle(deck);
            Assert.AreEqual(40, deck.Count);

            HashSet<int> unique = new HashSet<int>(deck);
            Assert.AreEqual(40, unique.Count);
        }
    }
}

