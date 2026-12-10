using UnityEditor;
using UnityEngine;

namespace AssetKits.ParticleImage.Editor
{
    [CustomPropertyDrawer(typeof(AssetKits.ParticleImage.SubEmitter))]
    public class SubEmitterDrawer : PropertyDrawer
    {
        private const float LineHeight = 18f;
        private const float Spacing = 2f;

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, property);

            var emitter = property.FindPropertyRelative("emitter");
            var type = property.FindPropertyRelative("type");
            var probability = property.FindPropertyRelative("probability");
            var count = property.FindPropertyRelative("count");
            var useEmitterShape = property.FindPropertyRelative("useEmitterShape");
            var inheritVelocity = property.FindPropertyRelative("inheritVelocity");
            var inheritVelocityMultiplier = property.FindPropertyRelative("inheritVelocityMultiplier");
            var inheritColor = property.FindPropertyRelative("inheritColor");
            var inheritSize = property.FindPropertyRelative("inheritSize");

            float y = position.y;
            float width = position.width;

            var foldoutRect = new Rect(position.x, y, width, LineHeight);
            property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, label, true);
            y += LineHeight + Spacing;

            if (!property.isExpanded)
            {
                EditorGUI.EndProperty();
                return;
            }

            EditorGUI.indentLevel++;

            DrawField(ref y, position.x, width, emitter, "Emitter");
            DrawField(ref y, position.x, width, type, "Type");
            DrawField(ref y, position.x, width, probability, "Probability");
            DrawField(ref y, position.x, width, count, "Count");
            DrawField(ref y, position.x, width, useEmitterShape, "Use Emitter Shape");

            y += Spacing;
            DrawField(ref y, position.x, width, inheritVelocity, "Inherit Velocity");
            if (inheritVelocity.boolValue)
            {
                DrawField(ref y, position.x, width, inheritVelocityMultiplier, "Velocity Multiplier");
            }

            DrawField(ref y, position.x, width, inheritColor, "Inherit Color");
            DrawField(ref y, position.x, width, inheritSize, "Inherit Size");

            EditorGUI.indentLevel--;
            EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            if (!property.isExpanded)
                return LineHeight;

            var inheritVelocity = property.FindPropertyRelative("inheritVelocity");
            int lines = 8 + (inheritVelocity.boolValue ? 1 : 0);
            return LineHeight + (LineHeight + Spacing) * lines + Spacing;
        }

        private static void DrawField(ref float y, float x, float width, SerializedProperty prop, string label)
        {
            var rect = new Rect(x, y, width, LineHeight);
            EditorGUI.PropertyField(rect, prop, new GUIContent(label));
            y += LineHeight + Spacing;
        }
    }
}
