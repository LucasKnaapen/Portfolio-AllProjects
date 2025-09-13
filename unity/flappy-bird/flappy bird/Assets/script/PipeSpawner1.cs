using UnityEngine;

public class MovingBackground : MonoBehaviour
{
    public GameObject backgroundPrefab; // prefab uit Assets
    public int numBackgrounds = 2;      // hoeveel tegelijk in scene
    public float speed = 2f;

    private GameObject[] backgrounds;
    private float backgroundWidth;

    void Start()
    {
        // breedte van prefab
        SpriteRenderer sr = backgroundPrefab.GetComponent<SpriteRenderer>();
        if (sr != null)
            backgroundWidth = sr.bounds.size.x;
        else
            Debug.LogError("Prefab heeft geen SpriteRenderer!");

        // instantieren van backgrounds
        backgrounds = new GameObject[numBackgrounds];
        for (int i = 0; i < numBackgrounds; i++)
        {
            Vector3 pos = new Vector3(i * backgroundWidth, 0, 0); // naast elkaar
            backgrounds[i] = Instantiate(backgroundPrefab, pos, Quaternion.identity);
        }
    }

    void Update()
    {
        foreach (GameObject bg in backgrounds)
        {
            bg.transform.Translate(Vector3.left * speed * Time.deltaTime);

            if (bg.transform.position.x <= -backgroundWidth)
            {
                float rightMostX = GetRightMostBackgroundX();
                bg.transform.position = new Vector3(rightMostX + backgroundWidth, bg.transform.position.y, bg.transform.position.z);
            }
        }
    }

    float GetRightMostBackgroundX()
    {
        float maxX = float.MinValue;
        foreach (GameObject bg in backgrounds)
        {
            if (bg.transform.position.x > maxX)
                maxX = bg.transform.position.x;
        }
        return maxX;
    }
}
