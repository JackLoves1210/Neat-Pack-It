using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class TextTitleArcAngle : MonoBehaviour
{
    [Title("Text Title ArcAngle")]
    [SerializeField] private TMP_Text _titleText;
    [SerializeField] private float _titleArcAngle = 18f;
    private void OnEnable()
    {
        if (_titleText != null)
        {
            _titleText.OnPreRenderText += WarpTitleText;
        }
        if (_titleText != null)
        {
            _titleText.ForceMeshUpdate();
        }
    }

    private void OnDisable()
    {
        if (_titleText != null)
        {
            _titleText.OnPreRenderText -= WarpTitleText;
        }
    }
    private void WarpTitleText(TMP_TextInfo textInfo)
    {
        if (textInfo == null || Mathf.Abs(_titleArcAngle) < 0.01f)
        {
            return;
        }

        int characterCount = textInfo.characterCount;
        if (characterCount == 0)
        {
            return;
        }

        float minX = float.MaxValue;
        float maxX = float.MinValue;
        for (int i = 0; i < characterCount; i++)
        {
            TMP_CharacterInfo character = textInfo.characterInfo[i];
            if (!character.isVisible)
            {
                continue;
            }

            minX = Mathf.Min(minX, character.bottomLeft.x);
            maxX = Mathf.Max(maxX, character.topRight.x);
        }

        float width = maxX - minX;
        if (width < 0.01f)
        {
            return;
        }

        float halfAngleRad = _titleArcAngle * 0.5f * Mathf.Deg2Rad;
        float radius = (width * 0.5f) / Mathf.Sin(halfAngleRad);
        float centerX = (minX + maxX) * 0.5f;

        for (int i = 0; i < characterCount; i++)
        {
            TMP_CharacterInfo character = textInfo.characterInfo[i];
            if (!character.isVisible)
            {
                continue;
            }

            int vertexIndex = character.vertexIndex;
            Vector3[] vertices = textInfo.meshInfo[character.materialReferenceIndex].vertices;
            Vector3 midBaseline = new Vector3(
                (vertices[vertexIndex + 0].x + vertices[vertexIndex + 2].x) * 0.5f,
                character.baseLine,
                0f);

            float angleRad = (midBaseline.x - centerX) / radius;
            float yOffset = radius * (Mathf.Cos(angleRad) - 1f);
            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(0f, yOffset, 0f),
                Quaternion.Euler(0f, 0f, -angleRad * Mathf.Rad2Deg),
                Vector3.one);

            for (int v = 0; v < 4; v++)
            {
                vertices[vertexIndex + v] -= midBaseline;
                vertices[vertexIndex + v] = matrix.MultiplyPoint3x4(vertices[vertexIndex + v]);
                vertices[vertexIndex + v] += midBaseline;
            }
        }
    }
}
