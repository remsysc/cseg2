using System.Collections;
using Clearance.Core;
using Clearance.Runtime;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Clearance.Tests.PlayMode
{
    public sealed class FoundationsPlayModeTests
    {
        private GameObject root;
        private GameSession session;
        private PlayerMotor motor;
        private PlayerInteractor interactor;

        [SetUp]
        public void SetUp()
        {
            root = new GameObject("PlayModeTestRoot");

            var sessionObject = new GameObject("GameSession");
            sessionObject.transform.SetParent(root.transform);
            session = sessionObject.AddComponent<GameSession>();
            session.Initialize(new RunState());

            var playerObject = new GameObject("Player");
            playerObject.transform.SetParent(root.transform);
            var playerCollider = playerObject.AddComponent<BoxCollider2D>();
            playerCollider.size = new Vector2(0.8f, 0.8f);
            motor = playerObject.AddComponent<PlayerMotor>();
            motor.Configure(session, null);

            var sensorObject = new GameObject("InteractionSensor");
            sensorObject.transform.SetParent(playerObject.transform);
            sensorObject.transform.localPosition = new Vector3(0f, -0.65f, 0f);
            var sensorCollider = sensorObject.AddComponent<CircleCollider2D>();
            sensorCollider.isTrigger = true;
            sensorCollider.radius = 0.55f;
            interactor = sensorObject.AddComponent<PlayerInteractor>();
            interactor.Configure(session, motor, null);
        }

        [TearDown]
        public void TearDown()
        {
            if (root != null)
            {
                Object.Destroy(root);
            }
        }

        [UnityTest]
        public IEnumerator DiagonalSpeedEqualsCardinalSpeed()
        {
            yield return new WaitForFixedUpdate();

            Vector3 startRight = motor.transform.position;
            motor.SetInputOverride(Vector2.right, false);
            for (int i = 0; i < 10; i++)
            {
                yield return new WaitForFixedUpdate();
            }

            float rightDistance = IsometricDistance(startRight, motor.transform.position);

            motor.SetInputOverride(Vector2.zero, false);
            yield return new WaitForFixedUpdate();
            motor.transform.position = Vector3.zero;
            Physics2D.SyncTransforms();

            Vector3 startUp = motor.transform.position;
            motor.SetInputOverride(Vector2.up, false);
            for (int i = 0; i < 10; i++)
            {
                yield return new WaitForFixedUpdate();
            }

            float upDistance = IsometricDistance(startUp, motor.transform.position);

            motor.SetInputOverride(Vector2.zero, false);
            yield return new WaitForFixedUpdate();
            motor.transform.position = Vector3.zero;
            Physics2D.SyncTransforms();

            Vector3 startDiagonal = motor.transform.position;
            motor.SetInputOverride(new Vector2(1f, 1f), false);
            for (int i = 0; i < 10; i++)
            {
                yield return new WaitForFixedUpdate();
            }

            float diagonalDistance = IsometricDistance(startDiagonal, motor.transform.position);

            Assert.That(rightDistance, Is.GreaterThan(0.1f));
            Assert.That(upDistance, Is.EqualTo(rightDistance).Within(0.05f));
            Assert.That(diagonalDistance, Is.EqualTo(rightDistance).Within(0.05f));
        }

        private static float IsometricDistance(Vector3 a, Vector3 b)
        {
            float dx = b.x - a.x;
            float dy = (b.y - a.y) / PlayerMotor.IsometricYScale;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        [UnityTest]
        public IEnumerator WalkingIntoWallStopsWithoutTunneling()
        {
            var wallObject = new GameObject("Wall");
            wallObject.transform.SetParent(root.transform);
            wallObject.transform.position = new Vector3(1.5f, 0f, 0f);
            var wallCollider = wallObject.AddComponent<BoxCollider2D>();
            wallCollider.size = new Vector2(1f, 4f);

            yield return new WaitForFixedUpdate();

            motor.SetInputOverride(Vector2.right, false);
            for (int i = 0; i < 40; i++)
            {
                yield return new WaitForFixedUpdate();
            }

            Assert.That(motor.transform.position.x, Is.LessThan(0.8f));
        }

        [UnityTest]
        public IEnumerator SprintUnlocksOnlyAfterStampTwo()
        {
            yield return new WaitForFixedUpdate();

            Vector3 walkStart = motor.transform.position;
            motor.SetInputOverride(Vector2.right, true);
            for (int i = 0; i < 10; i++)
            {
                yield return new WaitForFixedUpdate();
            }

            float lockedSprintDistance = Vector3.Distance(walkStart, motor.transform.position);

            session.State.EarnStamp();
            session.State.EarnStamp();
            Assert.That(session.State.IsSprintUnlocked, Is.True);

            Vector3 sprintStart = motor.transform.position;
            for (int i = 0; i < 10; i++)
            {
                yield return new WaitForFixedUpdate();
            }

            float unlockedSprintDistance = Vector3.Distance(sprintStart, motor.transform.position);

            Assert.That(unlockedSprintDistance, Is.GreaterThan(lockedSprintDistance * 1.5f));
        }

        [UnityTest]
        public IEnumerator InteractingWithNpcEarnsStampAndOpensDoor()
        {
            var doorObject = new GameObject("Stamp1Door");
            doorObject.transform.SetParent(root.transform);
            doorObject.transform.position = new Vector3(1.5f, 0f, 0f);
            var doorCollider = doorObject.AddComponent<BoxCollider2D>();
            doorCollider.size = new Vector2(0.8f, 1.4f);
            var doorRenderer = doorObject.AddComponent<SpriteRenderer>();
            var door = doorObject.AddComponent<DoorInteractable>();
            door.Configure(session, 1, doorCollider, doorRenderer);

            var npcObject = new GameObject("PlaceholderNpc");
            npcObject.transform.SetParent(root.transform);
            npcObject.transform.position = new Vector3(0f, -1.4f, 0f);
            var npcCollider = npcObject.AddComponent<BoxCollider2D>();
            npcCollider.size = new Vector2(0.8f, 0.8f);
            var npc = npcObject.AddComponent<NpcInteractable>();
            npc.Configure("Registrar", "Here is Stamp 1.", "Already stamped.", true, 0);

            yield return new WaitForFixedUpdate();

            Assert.That(door.IsOpen, Is.False);
            Assert.That(doorCollider.enabled, Is.True);

            motor.transform.position = new Vector3(0.4f, 0f, 0f);
            motor.SetInputOverride(Vector2.right, false);
            yield return new WaitForFixedUpdate();
            motor.SetInputOverride(Vector2.zero, false);
            yield return new WaitForFixedUpdate();

            Assert.That(interactor.TryInteract(), Is.True);
            Assert.That(interactor.LastFeedback, Does.Contain("Locked"));
            Assert.That(door.IsOpen, Is.False);

            motor.transform.position = new Vector3(0f, -0.35f, 0f);
            motor.SetInputOverride(Vector2.down, false);
            yield return new WaitForFixedUpdate();
            motor.SetInputOverride(Vector2.zero, false);
            yield return new WaitForFixedUpdate();

            Assert.That(interactor.TryInteract(), Is.True);
            Assert.That(session.State.Stamps, Is.EqualTo(1));
            Assert.That(door.IsOpen, Is.True);
            Assert.That(doorCollider.enabled, Is.False);
        }
    }
}
