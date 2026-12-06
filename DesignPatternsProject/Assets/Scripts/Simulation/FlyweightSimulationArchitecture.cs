using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;

public sealed class FlyweightSimulationArchitecture : ISimulationArchitecture
{
    private struct EntityState
    {
        public Vector3 Position;
        public Vector3 Velocity;
        public Vector3 RotationAxis;
        public float RotationSpeed;
        public Quaternion Rotation;
    }

    private static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("Flyweight.Update");

    private readonly ISimulationRuntimeContext runtimeContext;
    private readonly float minSpeed;
    private readonly float maxSpeed;
    private readonly float minRotationSpeed;
    private readonly float maxRotationSpeed;
    private readonly Action onSpawn;
    private readonly Action onDespawn;
    private readonly List<EntityState> entities = new List<EntityState>();
    private readonly Matrix4x4[] instanceMatrices = new Matrix4x4[InstancedEntityRenderer.MaxInstancesPerDraw];
    private readonly InstancedEntityRenderer renderer;
    private readonly Vector3 entityScale;

    public string Name => "Flyweight";
    public bool IsInitialized { get; private set; }
    public int ActiveEntityCount => entities.Count;

    public FlyweightSimulationArchitecture(
        ISimulationRuntimeContext runtimeContext,
        GameObject entityPrefab,
        Transform entityParent,
        float minSpeed,
        float maxSpeed,
        float minRotationSpeed,
        float maxRotationSpeed,
        Action onSpawn,
        Action onDespawn)
    {
        this.runtimeContext = runtimeContext ?? throw new ArgumentNullException(nameof(runtimeContext));
        if (entityPrefab == null)
        {
            throw new ArgumentNullException(nameof(entityPrefab));
        }

        this.minSpeed = minSpeed;
        this.maxSpeed = maxSpeed;
        this.minRotationSpeed = minRotationSpeed;
        this.maxRotationSpeed = maxRotationSpeed;
        this.onSpawn = onSpawn;
        this.onDespawn = onDespawn;

        renderer = new InstancedEntityRenderer(entityPrefab, entityParent);
        entityScale = renderer.EntityScale;
    }

    public void Initialize()
    {
        if (IsInitialized)
        {
            return;
        }

        renderer.Initialize();
        IsInitialized = true;
    }

    public void UpdateSimulation(float deltaTime)
    {
        if (!IsInitialized)
        {
            return;
        }

        using (UpdateMarker.Auto())
        {
            Vector3 center = runtimeContext.SimulationCenter;
            Vector3 extents = runtimeContext.SimulationBoundsHalfExtents;
            float dt = Mathf.Max(0f, deltaTime);

            for (int i = 0; i < entities.Count; i++)
            {
                EntityState state = entities[i];
                state.Position += state.Velocity * dt;
                state.Rotation = Quaternion.Normalize(
                state.Rotation * Quaternion.AngleAxis(
                state.RotationSpeed * dt,
                state.RotationAxis));
                ApplyBoundsBounce(ref state, center, extents);
                entities[i] = state;
                int matrixIndex = i % InstancedEntityRenderer.MaxInstancesPerDraw;
                instanceMatrices[matrixIndex] = Matrix4x4.TRS(state.Position, state.Rotation, entityScale);

                if (matrixIndex == InstancedEntityRenderer.MaxInstancesPerDraw - 1 || i == entities.Count - 1)
                {
                    DrawInstances(matrixIndex + 1);
                }
            }
        }
    }

    public void SetEntityCount(int count)
    {
        if (!IsInitialized)
        {
            Initialize();
        }

        count = Mathf.Max(0, count);
        while (entities.Count < count)
        {
            entities.Add(CreateEntityState());
            onSpawn?.Invoke();
        }

        if (entities.Count > count)
        {
            int removedCount = entities.Count - count;
            entities.RemoveRange(count, entities.Count - count);
            for (int i = 0; i < removedCount; i++)
            {
                onDespawn?.Invoke();
            }
        }
    }

    public void Cleanup()
    {
        entities.Clear();
        renderer.Cleanup();
        IsInitialized = false;
    }

    private EntityState CreateEntityState()
    {
        Vector3 extents = runtimeContext.SimulationBoundsHalfExtents;
        Vector3 direction = UnityEngine.Random.onUnitSphere;
        direction.y *= 0.35f;
        if (direction.sqrMagnitude < 0.001f)
        {
            direction = Vector3.forward;
        }

        direction.Normalize();

        Vector3 rotationAxis = UnityEngine.Random.onUnitSphere;
        if (rotationAxis.sqrMagnitude < 0.0001f)
        {
            rotationAxis = Vector3.up;
        }

        return new EntityState
        {
            Position = runtimeContext.SimulationCenter + new Vector3(
                UnityEngine.Random.Range(-extents.x, extents.x),
                UnityEngine.Random.Range(-extents.y, extents.y),
                UnityEngine.Random.Range(-extents.z, extents.z)),
            Velocity = direction * UnityEngine.Random.Range(minSpeed, maxSpeed),
            RotationAxis = rotationAxis.normalized,
            RotationSpeed = UnityEngine.Random.Range(minRotationSpeed, maxRotationSpeed),
            Rotation = Quaternion.identity
        };
    }

    private void ApplyBoundsBounce(ref EntityState state, Vector3 center, Vector3 extents)
    {
        Vector3 local = state.Position - center;

        if (Mathf.Abs(local.x) > extents.x)
        {
            local.x = Mathf.Sign(local.x) * extents.x;
            state.Velocity.x *= -1f;
        }

        if (Mathf.Abs(local.y) > extents.y)
        {
            local.y = Mathf.Sign(local.y) * extents.y;
            state.Velocity.y *= -1f;
        }

        if (Mathf.Abs(local.z) > extents.z)
        {
            local.z = Mathf.Sign(local.z) * extents.z;
            state.Velocity.z *= -1f;
        }

        state.Position = center + local;
    }

    private void DrawInstances(int count)
    {
        renderer.Draw(instanceMatrices, count);
    }
}
