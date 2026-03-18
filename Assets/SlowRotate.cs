using UnityEngine;

public class SlowRotate : MonoBehaviour
{
    public Vector3 rotationSpeed = new Vector3(15, 30, 45);
    private MeshRenderer meshRenderer;

    void Start()
    {

        meshRenderer = GetComponent<MeshRenderer>();
    }

    void Update()
    {
        // 1. Keep it spinning
        transform.Rotate(rotationSpeed * Time.deltaTime);


        float lerp = Mathf.PingPong(Time.time * 0.5f, 1.0f);

        // This fades between a deep blue and a bright cyan/gold
        Color color1 = new Color(0.1f, 0.1f, 0.3f); // Dark Blue
        Color color2 = new Color(0f, 1f, 1f);       // Bright Cyan (Glow)

        meshRenderer.material.color = Color.Lerp(color1, color2, lerp);
    }
}