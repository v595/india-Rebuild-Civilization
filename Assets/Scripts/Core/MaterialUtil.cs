using UnityEngine;

// Standard-shader materials go pink under URP (and vice versa), so anything created
// at runtime via GameObject.CreatePrimitive needs an explicit material from this shader
// chain rather than relying on Unity's default.
public static class MaterialUtil
{
    static Shader cachedShader;

    public static Material CreateDefault(Color color)
    {
        if (cachedShader == null)
        {
            cachedShader = Shader.Find("Universal Render Pipeline/Lit")
                ?? Shader.Find("Standard")
                ?? Shader.Find("Legacy Shaders/Diffuse");
        }

        Material mat = new Material(cachedShader);
        mat.color = color;
        return mat;
    }
}
