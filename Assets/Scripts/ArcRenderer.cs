using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class ArcRenderer : MonoBehaviour
{
    public GameObject arrowPrefab; // The arrow head
    public GameObject dotPrefab; // The dots
    public int poolSize = 50; // The size of our dot pool
    private List<GameObject> dotPool = new List<GameObject>(); // The dot pool
    private GameObject arrowInstance; // Holds a referencec to the arrow head

    public float spacing = 50; // The spacing of the dots
    public float arrowAngleAdjustment = 0; // Angle correction for the arrow head
    public int dotsToSkip = 1; // Number of dots to skip, to give the arrow head space
    private Vector3 arrowDirection; // Holds the position the arrow needs to point from

    void Start()
    {
        arrowInstance = Instantiate(arrowPrefab,transform);
        arrowInstance.transform.localPosition = Vector3.zero;
        InitializeDotPool(poolSize);
    }

    void Update()
    {
        Vector3 mousePos = Input.mousePosition;

        mousePos.z = 0;

        Vector3 startPos = transform.position;
        Vector3 midPoint = CalculateMidPoint(startPos, mousePos);

        UpdateArc(startPos, midPoint, mousePos);
        PositionAndRotateArrow(mousePos);
    }

    void UpdateArc(Vector3 start, Vector3 mid, Vector3 end)
    {
        int numDots = Mathf.CeilToInt(Vector3.Distance(start, end) / spacing);

        for (int i = 0; i < numDots && i < dotPool.Count; i++)
        {
            float t = i / (float)numDots;
            t = Mathf.Clamp(t, 0f, 1f); // Ensure t stays within the range [0, 1]

            Vector3 position = QuadraticBezierPoint(start, mid, end, t);

            if (i != numDots - dotsToSkip)
            {
                dotPool[i].transform.position = position;
                dotPool[i].gameObject.SetActive(true);
            }
            if (i == numDots - (dotsToSkip + 1) && i - dotsToSkip +1 >= 0)
            {
                arrowDirection = dotPool[i].transform.position;
            }
        }

        // Deactivate unused dots
        for (int i = numDots - dotsToSkip; i < dotPool.Count; i++)
        {
            if (i > 0)
            {
                dotPool[i].SetActive(false);
            }
        }
    }

    void PositionAndRotateArrow(Vector3 position)
    {
        arrowInstance.transform.position = position; // Sets position of arrow instance
        Vector3 direction = arrowDirection - position; // Get direction, by subtracting 2 vector 2's.
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // This confirms x and y of a point into radians, can return a value between y and negative y, when multiplied by Mathf, it converts the number from radians to degrees.
        angle += arrowAngleAdjustment; // Adjust the angle
        arrowInstance.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward); // Take the rotation of arrow instance, takes 2 inputs, angle and the axis we want to change. Any axis that has a 1, thats going to be the axis we're changing on.
    }

    Vector3 CalculateMidPoint(Vector3 start, Vector3 end)
    {
        Vector3 midpoint = (start + end) / 2;
        float arcHeight = Vector3.Distance(start, end) / 3f;
        midpoint.y += arcHeight;
        return midpoint;
    }

    Vector3 QuadraticBezierPoint(Vector3 start, Vector3 control, Vector3 end, float t)
    {
        float u = 1 - t;
        float tt = t * t;
        float uu = u * u;

        Vector3 point = uu * start;
        point += 2 * u * t * control;
        point += tt * end;
        return point;
    }

    void InitializeDotPool(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject dot = Instantiate(dotPrefab, Vector3.zero, Quaternion.identity, transform);
            dot.SetActive(false);
            dotPool.Add(dot);
        }
    }
}
