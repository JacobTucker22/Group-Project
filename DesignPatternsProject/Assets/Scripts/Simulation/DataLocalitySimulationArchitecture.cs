using System;
using Unity.Profiling;
using UnityEngine;

public sealed class DataLocalitySimulationArchitecture : ISimulationArchitecture
{
    private static readonly ProfilerMarker UpdateMarker = new ProfilerMarker("DataLocality.Update");

    private readonly ISimulationRuntimeContext runtimeContext;
    private readonly float minSpeed;
    private readonly float maxSpeed;
    private readonly float minRotationSpeed;
    private readonly float maxRotationSpeed;
    private readonly Action onSpawn;
    private readonly Action onDespawn;
    private readonly InstancedEntityRenderer renderer;
    private readonly Vector3 entityScale;
    private readonly Matrix4x4[] instanceMatrices =
        new Matrix4x4[InstancedEntityRenderer.MaxInstancesPerDraw];

    private Vector3[] positions = Array.Empty<Vector3>();
    private Vector3[] velocities = Array.Empty<Vector3>();
    private Vector3[] rotationAxes = Array.Empty<Vector3>();
    private float[] rotationSpeeds = Array.Empty<float>();
    private Quaternion[] rotations = Array.Empty<Quaternion>();
    private int activeEntityCount;

    public string Name => "DataLocality";
    public bool IsInitialized { get; private set; }
    public int ActiveEntityCount => activeEntityCount;

    public DataLocalitySimulationArchitecture(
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
        if (!IsInitialized || activeEntityCount == 0)
        {
            return;
        }

        using (UpdateMarker.Auto())
        {
            Vector3 center = runtimeContext.SimulationCenter;
            Vector3 extents = runtimeContext.SimulationBoundsHalfExtents;
            float dt = Mathf.Max(0f, deltaTime);

            for (int i = 0; i < activeEntityCount; i++)
            {
                Vector3 position = positions[i] + velocities[i] * dt;
                Vector3 velocity = velocities[i];
                ApplyBoundsBounce(ref position, ref velocity, center, extents);
                positions[i] = position;
                velocities[i] = velocity;
                rotations[i] = Quaternion.Normalize(
                rotations[i] *
                Quaternion.AngleAxis(rotationSpeeds[i] * dt, rotationAxes[i]));

                int matrixIndex = i % InstancedEntityRenderer.MaxInstancesPerDraw;
                instanceMatrices[matrixIndex] = Matrix4x4.TRS(position, rotations[i], entityScale);
                if (matrixIndex == InstancedEntityRenderer.MaxInstancesPerDraw - 1 ||
                    i == activeEntityCount - 1)
                {
                    renderer.Draw(instanceMatrices, matrixIndex + 1);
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
        if (count > activeEntityCount)
        {
            EnsureCapacity(count);
            for (int i = activeEntityCount; i < count; i++)
            {
                InitializeEntity(i);
                onSpawn?.Invoke();
            }
        }
        else
        {
            for (int i = count; i < activeEntityCount; i++)
            {
                onDespawn?.Invoke();
            }
        }

        activeEntityCount = count;
    }

    public void Cleanup()
    {
        renderer.Cleanup();
        positions = Array.Empty<Vector3>();
        velocities = Array.Empty<Vector3>();
        rotationAxes = Array.Empty<Vector3>();
        rotationSpeeds = Array.Empty<float>();
        rotations = Array.Empty<Quaternion>();
        activeEntityCount = 0;
        IsInitialized = false;
    }

    private void EnsureCapacity(int requiredCapacity)
    {
        if (positions.Length >= requiredCapacity)
        {
            return;
        }

        int newCapacity = positions.Length == 0 ? 4 : positions.Length;
        while (newCapacity < requiredCapacity)
        {
            newCapacity = newCapacity > int.MaxValue / 2
                ? requiredCapacity
                : newCapacity * 2;
        }

        Array.Resize(ref positions, newCapacity);
        Array.Resize(ref velocities, newCapacity);
        Array.Resize(ref rotationAxes, newCapacity);
        Array.Resize(ref rotationSpeeds, newCapacity);
        Array.Resize(ref rotations, newCapacity);
    }

    private void InitializeEntity(int index)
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

        positions[index] = runtimeContext.SimulationCenter + new Vector3(
            UnityEngine.Random.Range(-extents.x, extents.x),
            UnityEngine.Random.Range(-extents.y, extents.y),
            UnityEngine.Random.Range(-extents.z, extents.z));
        velocities[index] = direction * UnityEngine.Random.Range(minSpeed, maxSpeed);
        rotationAxes[index] = rotationAxis.normalized;
        rotationSpeeds[index] = UnityEngine.Random.Range(minRotationSpeed, maxRotationSpeed);
        rotations[index] = Quaternion.identity;
    }

    private static void ApplyBoundsBounce(
        ref Vector3 position,
        ref Vector3 velocity,
        Vector3 center,
        Vector3 extents)
    {
        Vector3 local = position - center;

        if (Mathf.Abs(local.x) > extents.x)
        {
            local.x = Mathf.Sign(local.x) * extents.x;
            velocity.x *= -1f;
        }

        if (Mathf.Abs(local.y) > extents.y)
        {
            local.y = Mathf.Sign(local.y) * extents.y;
            velocity.y *= -1f;
        }

        if (Mathf.Abs(local.z) > extents.z)
        {
            local.z = Mathf.Sign(local.z) * extents.z;
            velocity.z *= -1f;
        }

        position = center + local;
    }
}
