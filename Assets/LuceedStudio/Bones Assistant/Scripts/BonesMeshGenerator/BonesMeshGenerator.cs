// Bones Mesh Generator from Luceed Studio - https://luceed.studio
// Documentation - https://luceed.studio/bones-mesh-generator

using System.Collections.Generic;
using UnityEngine;

namespace LuceedStudio_BonesAssistant
{
    [RequireComponent(typeof(SkinnedMeshRenderer))]
    public class BonesMeshGenerator : MonoBehaviour
    {
        [SerializeField] private Material mat;
        [SerializeField, Range(0f, 0.1f)] private float radius = 0.02f;

        [SerializeField, HideInInspector] private List<GameObject> generatedObjects = new List<GameObject>();
        private SkinnedMeshRenderer smr = null;
        private float lastRadius = 0f;
        private List<Transform> currentBones = new List<Transform>();

        public bool HasGenerated { get { return generatedObjects.Count > 0; } }
        public int GeneratedCount { get { return generatedObjects.Count; } }

        private void GetSmr()
        {
            smr = GetComponent<SkinnedMeshRenderer>();
        }

        public void DestroyExisting()
        {
            if (generatedObjects.Count > 0)
            {
                for (int i = 0; i < generatedObjects.Count; i++)
                {
                    if (Application.isPlaying)
                    {
                        Destroy(generatedObjects[i]);
                    }
                    else
                    {
                        DestroyImmediate(generatedObjects[i]);
                    }
                }
            }

            generatedObjects.Clear();

#if UNITY_EDITOR
            //Make current scene dirty
            if (!Application.isPlaying)
            {
                UnityEditor.EditorUtility.SetDirty(this);
            }
#endif

        }

        public void GenerateAllBones()
        {
            DestroyExisting();

            if (smr == null)
            {
                GetSmr();
            }

            //Add each bone to the list
            for (int i = 0; i < smr.bones.Length; i++)
            {
                Transform bone = smr.bones[i];

                if (!currentBones.Contains(bone))
                {
                    currentBones.Add(bone);
                }
            }

            //Generate each bone
            for (int i = 0; i < currentBones.Count; i++)
            {
                Transform bone = currentBones[i];

                if (bone == null)
                {
                    continue;
                }

                GenerateBone(bone);
            }

#if UNITY_EDITOR
            //Make current scene dirty
            if (!Application.isPlaying)
            {
                UnityEditor.EditorUtility.SetDirty(this);
            }
#endif

        }

        private void GenerateBone(Transform bone)
        {
            if (!bone.gameObject.activeSelf)
            {
                return;
            }

            //Sphere
            if (bone.childCount <= 0)
            {
                GameObject boneSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                boneSphere.name = "Bone Sphere";
                generatedObjects.Add(boneSphere);
                boneSphere.transform.SetParent(bone, false);

                boneSphere.GetComponent<MeshRenderer>().material = mat;
                boneSphere.transform.localScale = Vector3.one * lastRadius;

                return;
            }

            int boneChildCount = bone.childCount;
            boneChildCount = Mathf.Clamp(boneChildCount, 0, 6);

            //Every child of the bone
            for (int c = 0; c < boneChildCount; c++)
            {
                Transform boneChild = bone.GetChild(c);

                if (boneChild == null)
                {
                    continue;
                }

                Vector3 bonePosition = bone.position;
                Vector3 direction = (boneChild.position - bone.position).normalized;
                Vector3 referenceUp = direction == bone.up ? bone.forward : bone.up;
                referenceUp = direction == -bone.up ? bone.forward : referenceUp;
                Vector3 directionUp = Vector3.Cross(direction, referenceUp).normalized;
                Vector3 directionRight = Vector3.Cross(directionUp, direction).normalized;

                float distance = Vector3.Distance(bonePosition, boneChild.position);
                float lerpValue = Mathf.InverseLerp(0, 1, distance);
                float relativeRadius = radius * smr.bounds.extents.magnitude;
                float jointRadius = Mathf.Lerp(relativeRadius / 5, relativeRadius * 2, lerpValue);
                lastRadius = jointRadius * 2;
                bonePosition += direction * jointRadius;

                //Sphere
                if (c == 0)
                {
                    GameObject boneSphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    boneSphere.name = "Bone Sphere";
                    generatedObjects.Add(boneSphere);
                    boneSphere.transform.SetParent(bone, false);

                    boneSphere.GetComponent<MeshRenderer>().material = mat;
                    boneSphere.transform.localScale = Vector3.one * lastRadius;

                    lastRadius = jointRadius * 2;
                }

                /*
                if (!boneChild.gameObject.activeSelf || !currentBones.Contains(boneChild))
                {
                    GenerateBone(boneChild);
                }
                */

                GameObject newBoneObject = new GameObject("Bone Mesh");
                generatedObjects.Add(newBoneObject);
                newBoneObject.transform.SetParent(bone, true);
                newBoneObject.transform.position = bonePosition;

                MeshFilter boneFilter = newBoneObject.AddComponent<MeshFilter>();
                Mesh boneMesh = new Mesh();
                boneFilter.mesh = boneMesh;

                MeshRenderer boneRenderer = newBoneObject.AddComponent<MeshRenderer>();
                boneRenderer.material = mat;

                Vector3 boneChildPosition = boneChild.position - bonePosition;

                Vector3 vertice0 = (directionUp * jointRadius) + (directionRight * jointRadius);
                Vector3 vertice1 = (-directionUp * jointRadius) + (directionRight * jointRadius);
                Vector3 vertice2 = (-directionUp * jointRadius) + (-directionRight * jointRadius);
                Vector3 vertice3 = (directionUp * jointRadius) + (-directionRight * jointRadius);

                Vector3[] verts = new Vector3[18];
                int[] tris = new int[18];

                //Sides
                verts[0] = boneChildPosition;
                verts[1] = vertice1;
                verts[2] = vertice0;

                verts[3] = boneChildPosition;
                verts[4] = vertice2;
                verts[5] = vertice1;

                verts[6] = boneChildPosition;
                verts[7] = vertice3;
                verts[8] = vertice2;

                verts[9] = boneChildPosition;
                verts[10] = vertice0;
                verts[11] = vertice3;

                //Base
                verts[12] = vertice0;
                verts[13] = vertice1;
                verts[14] = vertice2;

                verts[15] = vertice2;
                verts[16] = vertice3;
                verts[17] = vertice0;

                //Tris
                for (int i = 0; i < 18; i++) tris[i] = i;

                boneMesh.Clear();
                boneMesh.vertices = verts;
                boneMesh.triangles = tris;
                boneMesh.RecalculateNormals();
            }
        }
    }
}

