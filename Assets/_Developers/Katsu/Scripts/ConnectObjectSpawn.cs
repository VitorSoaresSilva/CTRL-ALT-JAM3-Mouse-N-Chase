using UnityEngine;

namespace PathCreation.Examples
{

    //[ExecuteInEditMode]
    public class ConnectObjectSpawn : PathSceneTool
    {
        public GameObject prefab;
        public GameObject holder;
        [Range(0.1f, 10)] public float spacing = 3;
        public float lateralOffset = 1.0f;
        public float heightOffset = 0.0f;
        public Vector3 rotationOffset = Vector3.zero;
        public bool spawnOnBothSides = true;

        public PathGenerator pathGenerator;

        public void SetPathGenerator(PathGenerator pathGen)
        {
            pathGenerator = pathGen;
            pathCreator = pathGenerator.pathCreatorInstance;

            pathCreator.pathUpdated += Generate;
            Generate();
        }

        void Generate()
        {
            //Debug.Log("Activating ConnectObjectSpawn");
            if (pathCreator != null && holder != null)
            {
                DestroyObjects();

                VertexPath path = pathCreator.path;

                // spacing = Mathf.Max(minSpacing, spacing); // original
                // spacing = Random.Range(minSpacing, spacing); // aleat�rio by Romeu_, validar

                float dst = 0;

                while (dst < path.length)
                {
                    Vector3 point = path.GetPointAtDistance(dst);
                    Quaternion rot = path.GetRotationAtDistance(dst);
                    Vector3 normal = path.GetNormalAtDistance(dst);

                    if (!IsFinite(point) || !IsFinite(normal) || !IsFinite(rot))
                    {
                        dst += spacing;
                        continue;
                    }

                    Vector3 offset = normal * lateralOffset;

                    point.y += heightOffset;

                    Quaternion rotation = rot * Quaternion.Euler(rotationOffset);
                    Vector3 spawnA = point + offset;
                    Vector3 spawnB = point - offset;
                    if (!IsFinite(spawnA) || !IsFinite(spawnB))
                    {
                        dst += spacing;
                        continue;
                    }

                    //Debug.Log($"point: {point} | rot: {rot} | normal: {normal}");

                    GameObject obj = Instantiate(prefab, spawnA, rotation, holder.transform);
                    obj.transform.localScale = new Vector3(1, 1, 1);

                    if (spawnOnBothSides)
                    {
                        GameObject obj2 = Instantiate(prefab, spawnB, rotation, holder.transform);
                        obj2.transform.localScale = new Vector3(1, 1, 1);
                    }

                    dst += spacing;
                }
            }
        }

        static bool IsFinite(Vector3 value)
        {
            return !(float.IsNaN(value.x) || float.IsNaN(value.y) || float.IsNaN(value.z)
                || float.IsInfinity(value.x) || float.IsInfinity(value.y) || float.IsInfinity(value.z));
        }

        static bool IsFinite(Quaternion value)
        {
            return !(float.IsNaN(value.x) || float.IsNaN(value.y) || float.IsNaN(value.z) || float.IsNaN(value.w)
                || float.IsInfinity(value.x) || float.IsInfinity(value.y) || float.IsInfinity(value.z) || float.IsInfinity(value.w));
        }

        void DestroyObjects()
        {
            if (holder == null)
                return;

            int numChildren = holder.transform.childCount;
            for (int i = numChildren - 1; i >= 0; i--)
            {
                DestroyImmediate(holder.transform.GetChild(i).gameObject);
            }
        }

        //protected override void OnDestroy()
        //{
        //    base.OnDestroy();
        //    PathGenerator.instance.OnPathUpdated -= Activate;
        //}
 
        protected override void PathUpdated()
        {
            if (pathCreator != null && holder != null)
            {
                DestroyObjects();
                Generate();
            }
        }
    }
}