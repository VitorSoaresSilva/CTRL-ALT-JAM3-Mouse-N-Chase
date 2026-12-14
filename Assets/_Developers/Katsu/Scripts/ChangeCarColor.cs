namespace TurnTheGameOn.SimpleTrafficSystem
{
    using System.Collections.Generic;
    using UnityEngine;

    public enum BodyMaterialType { Metal, Plastic }

    [DisallowMultipleComponent]
    public class ChangeCarColor : MonoBehaviour
    {
        [SerializeField] public Color[] newColors;
        [SerializeField] private CarBody carBody;
        [SerializeField] private BodyPart[] bodyParts;

        [HideInInspector] public Color carColor;
        readonly List<Material> ownedMaterials = new List<Material>();

        void Start()
        {
            if (newColors == null || newColors.Length == 0 || carBody == null || carBody.meshRenderers == null)
                return;

            // Sorteia uma cor aleatória
            int randomNumber = Random.Range(0, newColors.Length);
            carColor = newColors[randomNumber];

            // Muda a cor da lataria (carBody)
            foreach(MeshRenderer renderer in carBody.meshRenderers)
            {
                if (renderer == null)
                    continue;

                Material[] currentMaterials = renderer.materials;

                foreach (Material material in currentMaterials)
                {
                    if (material == null)
                        continue;
                    ownedMaterials.Add(material);
                    material.color = carColor;
                }
            }

            if (bodyParts == null)
                return;

            // Escolhe um material aleatório para cada parte
            foreach (BodyPart part in bodyParts)
            {
                if (part == null || part.meshRenderers == null || part.targetMaterials == null || part.targetMaterials.Length == 0)
                    continue;

                Material partMaterial;
                int variation = (!part.varyMateriais)
                    ? 0
                    : Random.Range(0, part.targetMaterials.Length);

                partMaterial = part.targetMaterials[variation];

                foreach (MeshRenderer renderer in part.meshRenderers)
                {
                    if (renderer == null)
                        continue;

                    renderer.material = partMaterial;
                    ownedMaterials.Add(renderer.material);
                    if (!part.varyMateriais || variation == 0)
                        renderer.material.color = carColor;
                }

            }
        }

        void OnDestroy()
        {
            for (int i = 0; i < ownedMaterials.Count; i++)
            {
                if (ownedMaterials[i] == null)
                    continue;
                if (Application.isPlaying)
                    Destroy(ownedMaterials[i]);
                else
                    DestroyImmediate(ownedMaterials[i]);
            }
            ownedMaterials.Clear();
        }
    }

    [System.Serializable]
    public class BodyPart : CarBody
    {
        [SerializeField] public bool varyMateriais = true;
    }

    [System.Serializable]
    public class CarBody
    {
        [SerializeField] public MeshRenderer[] meshRenderers;
        [Tooltip("Keep the body material in the first element")]
        [SerializeField] public Material[] targetMaterials;
    }
}
