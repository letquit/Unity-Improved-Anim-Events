// Character Lab from Luceed Studio - https://luceed.studio
// Documentation - https://luceed.studio/character-lab

using LuceedStudio_Utils;
using UnityEditor;
using UnityEngine;

namespace LuceedStudio_BonesAssistant
{
    [CustomEditor(typeof(BonesMeshGenerator))]
    public class BonesMeshGeneratorEditor : UnityEditor.Editor
    {
        private SerializedObject so = null;
        private BonesMeshGenerator bonesMeshGenerator = null;

        private SerializedProperty propMaterial = null;
        private SerializedProperty propRadius = null;

        private void OnEnable()
        {
            so = serializedObject;
            bonesMeshGenerator = (BonesMeshGenerator)target;

            propMaterial = so.FindProperty("mat");
            propRadius = so.FindProperty("radius");
        }

        public override void OnInspectorGUI()
        {
            GUIStyle helpBoxStyle = new GUIStyle(EditorStyles.helpBox);
            helpBoxStyle.alignment = TextAnchor.MiddleCenter;
            helpBoxStyle.fontSize = 13;
            helpBoxStyle.richText = true;

            GUIStyle buttonStyle = new GUIStyle(GUI.skin.button);
            buttonStyle.alignment = TextAnchor.MiddleCenter;
            buttonStyle.fontSize = 14;
            buttonStyle.fontStyle = FontStyle.Bold;

            so.Update();

            EditorGUILayout.LabelField("Bones Mesh Generator", EditorStyles.boldLabel);

            if (bonesMeshGenerator == null)
            {
                EditorGUILayout.HelpBox("No Bones Mesh Generator found!", MessageType.Error);
                return;
            }

            EditorGUILayout.PropertyField(propMaterial, new GUIContent("Material"));
            EditorGUILayout.PropertyField(propRadius, new GUIContent("Radius"));

            GUIUtils.DrawUILine();

            bool hasExistingGenerated = bonesMeshGenerator.HasGenerated;

            if (hasExistingGenerated)
            {
                EditorGUILayout.LabelField("Existing Generated Bones Found: <b>" + bonesMeshGenerator.GeneratedCount + "</b>", helpBoxStyle, GUILayout.Height(30));

                if (GUILayout.Button("Destroy Existing", buttonStyle, GUILayout.Height(30)))
                {
                    bonesMeshGenerator.DestroyExisting();
                }
            }
            else
            {
                bool hasMaterial = propMaterial.objectReferenceValue != null;

                string helpString = "<b>Click below</b> to generate bones meshes for this skinned mesh renderer";
                if (!hasMaterial)
                {
                    helpString = "Please <b>assign a material</b> before generating";
                }

                EditorGUILayout.LabelField(helpString, helpBoxStyle, GUILayout.Height(30));

                if (!hasMaterial)
                {
                    GUI.enabled = false;
                }

                if (GUILayout.Button("Generate Bones", buttonStyle, GUILayout.Height(30)))
                {
                    bonesMeshGenerator.GenerateAllBones();
                }

                GUI.enabled = true;
            }

            GUIUtils.DrawUILine();

            so.ApplyModifiedProperties();
        }
    }
}

