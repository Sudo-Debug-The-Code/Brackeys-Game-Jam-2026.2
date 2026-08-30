using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public class MeshChunker : EditorWindow
{
    [SerializeField] private GameObject source;
    [SerializeField] private float chunkSize = 10f;

    [MenuItem("Tools/Mesh Chunker")]
    public static void Open() => GetWindow<MeshChunker>("Mesh Chunker");

    private void OnGUI()
    {
        source = (GameObject)EditorGUILayout.ObjectField("Maze", source, typeof(GameObject), true);
        chunkSize = EditorGUILayout.FloatField("Chunk Size", chunkSize);

        GUILayout.Space(10);

        if (GUILayout.Button("Split Into Chunks"))
            Split();
    }

    private void Split()
    {
        if (source == null)
        {
            Debug.LogError("Assign the maze GameObject.");
            return;
        }

        MeshFilter filter = source.GetComponent<MeshFilter>();
        MeshRenderer renderer = source.GetComponent<MeshRenderer>();

        if (filter == null || renderer == null || filter.sharedMesh == null)
        {
            Debug.LogError("The maze needs a MeshFilter and MeshRenderer.");
            return;
        }

        Mesh original = filter.sharedMesh;

        if (!original.isReadable)
        {
            Debug.LogError("The mesh must have Read/Write enabled.");
            return;
        }

        Vector3[] vertices = original.vertices;
        Vector3[] normals = original.normals;
        Vector2[] uv = original.uv;

        Dictionary<Vector2Int, Chunk> chunks = new();

        for (int sub = 0; sub < original.subMeshCount; sub++)
        {
            int[] triangles = original.GetTriangles(sub);

            for (int i = 0; i < triangles.Length; i += 3)
            {
                int a = triangles[i];
                int b = triangles[i + 1];
                int c = triangles[i + 2];

                Vector3 center = (vertices[a] + vertices[b] + vertices[c]) / 3f;

                Vector2Int key = new(
                    Mathf.FloorToInt(center.x / chunkSize),
                    Mathf.FloorToInt(center.z / chunkSize)
                );

                if (!chunks.TryGetValue(key, out Chunk chunk))
                {
                    chunk = new Chunk(original.subMeshCount);
                    chunks.Add(key, chunk);
                }

                int na = chunk.AddVertex(a, vertices, normals, uv);
                int nb = chunk.AddVertex(b, vertices, normals, uv);
                int nc = chunk.AddVertex(c, vertices, normals, uv);

                chunk.triangles[sub].Add(na);
                chunk.triangles[sub].Add(nb);
                chunk.triangles[sub].Add(nc);
            }
        }

        GameObject root = new(source.name + "_Chunks");
        root.transform.SetParent(source.transform);
        root.transform.localPosition = Vector3.zero;
        root.transform.localRotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;

        string folder = "Assets/GeneratedMazeChunks";

        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "GeneratedMazeChunks");

        StaticEditorFlags staticFlags = GameObjectUtility.GetStaticEditorFlags(source);

        foreach (var pair in chunks)
        {
            Mesh mesh = new();
            mesh.name = $"Chunk_{pair.Key.x}_{pair.Key.y}";

            Chunk data = pair.Value;

            if (data.vertices.Count > 65535)
                mesh.indexFormat = IndexFormat.UInt32;

            mesh.SetVertices(data.vertices);

            if (data.normals.Count == data.vertices.Count)
                mesh.SetNormals(data.normals);
            else
                mesh.RecalculateNormals();

            if (data.uv.Count == data.vertices.Count)
                mesh.SetUVs(0, data.uv);

            mesh.subMeshCount = original.subMeshCount;

            for (int i = 0; i < original.subMeshCount; i++)
                mesh.SetTriangles(data.triangles[i], i);

            mesh.RecalculateBounds();

            string path = AssetDatabase.GenerateUniqueAssetPath($"{folder}/{mesh.name}.asset");
            AssetDatabase.CreateAsset(mesh, path);

            GameObject obj = new(mesh.name);
            obj.transform.SetParent(root.transform);
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            obj.transform.localScale = Vector3.one;
            obj.layer = source.layer;

            MeshFilter mf = obj.AddComponent<MeshFilter>();
            MeshRenderer mr = obj.AddComponent<MeshRenderer>();

            mf.sharedMesh = mesh;
            mr.sharedMaterials = renderer.sharedMaterials;
            mr.shadowCastingMode = renderer.shadowCastingMode;
            mr.receiveShadows = renderer.receiveShadows;

            GameObjectUtility.SetStaticEditorFlags(obj, staticFlags);
        }

        renderer.enabled = false;

        AssetDatabase.SaveAssets();
        Selection.activeGameObject = root;

        Debug.Log($"Finished: created {chunks.Count} chunks.");
    }

    private class Chunk
    {
        public List<Vector3> vertices = new();
        public List<Vector3> normals = new();
        public List<Vector2> uv = new();

        public List<int>[] triangles;

        private Dictionary<int, int> vertexMap = new();

        public Chunk(int subMeshCount)
        {
            triangles = new List<int>[subMeshCount];

            for (int i = 0; i < subMeshCount; i++)
                triangles[i] = new List<int>();
        }

        public int AddVertex(int originalIndex, Vector3[] sourceVertices, Vector3[] sourceNormals, Vector2[] sourceUV)
        {
            if (vertexMap.TryGetValue(originalIndex, out int existing))
                return existing;

            int index = vertices.Count;
            vertexMap.Add(originalIndex, index);

            vertices.Add(sourceVertices[originalIndex]);

            if (sourceNormals.Length == sourceVertices.Length)
                normals.Add(sourceNormals[originalIndex]);

            if (sourceUV.Length == sourceVertices.Length)
                uv.Add(sourceUV[originalIndex]);

            return index;
        }
    }
}