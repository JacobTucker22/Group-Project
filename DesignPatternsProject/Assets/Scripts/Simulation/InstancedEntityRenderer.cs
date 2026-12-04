using System;
using UnityEngine;
using UnityEngine.Rendering;

internal sealed class InstancedEntityRenderer
{
    public const int MaxInstancesPerDraw = 1023;

    private readonly Mesh mesh;
    private readonly Material[] sourceMaterials;
    private readonly ShadowCastingMode shadowCastingMode;
    private readonly bool receiveShadows;
    private readonly int layer;
    private Material[] instanceMaterials;

    public Vector3 EntityScale { get; }

    public InstancedEntityRenderer(GameObject entityPrefab, Transform entityParent)
    {
        if (entityPrefab == null)
        {
            throw new ArgumentNullException(nameof(entityPrefab));
        }

        MeshFilter meshFilter = entityPrefab.GetComponent<MeshFilter>();
        MeshRenderer meshRenderer = entityPrefab.GetComponent<MeshRenderer>();
        if (meshFilter == null || meshFilter.sharedMesh == null)
        {
            throw new InvalidOperationException("Instanced rendering requires the entity prefab to have a MeshFilter with a mesh.");
        }

        if (meshRenderer == null || !meshRenderer.enabled)
        {
            throw new InvalidOperationException("Instanced rendering requires the entity prefab to have an enabled MeshRenderer.");
        }

        mesh = meshFilter.sharedMesh;
        sourceMaterials = meshRenderer.sharedMaterials;
        if (mesh.subMeshCount == 0 || sourceMaterials.Length < mesh.subMeshCount)
        {
            throw new InvalidOperationException("Instanced rendering requires a shared material for every mesh submesh.");
        }

        for (int i = 0; i < mesh.subMeshCount; i++)
        {
            if (sourceMaterials[i] == null)
            {
                throw new InvalidOperationException("Instanced rendering cannot draw a mesh submesh with a missing material.");
            }
        }

        EntityScale = entityParent == null
            ? entityPrefab.transform.localScale
            : Vector3.Scale(entityPrefab.transform.localScale, entityParent.lossyScale);
        shadowCastingMode = meshRenderer.shadowCastingMode;
        receiveShadows = meshRenderer.receiveShadows;
        layer = entityPrefab.layer;
    }

    public void Initialize()
    {
        if (instanceMaterials != null)
        {
            return;
        }

        instanceMaterials = new Material[mesh.subMeshCount];
        for (int i = 0; i < instanceMaterials.Length; i++)
        {
            instanceMaterials[i] = new Material(sourceMaterials[i])
            {
                enableInstancing = true
            };
        }
    }

    public void Draw(Matrix4x4[] matrices, int count)
    {
        if (count <= 0)
        {
            return;
        }

        if (count > MaxInstancesPerDraw)
        {
            throw new ArgumentOutOfRangeException(nameof(count), "An instanced draw cannot exceed 1023 entities.");
        }

        if (instanceMaterials == null)
        {
            throw new InvalidOperationException("Instanced renderer must be initialized before drawing.");
        }

        for (int subMeshIndex = 0; subMeshIndex < mesh.subMeshCount; subMeshIndex++)
        {
            Graphics.DrawMeshInstanced(
                mesh,
                subMeshIndex,
                instanceMaterials[subMeshIndex],
                matrices,
                count,
                null,
                shadowCastingMode,
                receiveShadows,
                layer);
        }
    }

    public void Cleanup()
    {
        if (instanceMaterials == null)
        {
            return;
        }

        for (int i = 0; i < instanceMaterials.Length; i++)
        {
            if (instanceMaterials[i] != null)
            {
                UnityEngine.Object.Destroy(instanceMaterials[i]);
            }
        }

        instanceMaterials = null;
    }
}
