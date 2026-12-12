using UnityEngine;

public class PathwayManager : MonoBehaviour
{
    public Transform player;

    public Transform[] pathwaySegments;

    public float segmentLength = 20f;

    private void Update()
    {
        if (player == null)
            return;

        foreach (Transform segment in pathwaySegments)
        {
            if (segment.position.z + segmentLength / 2 < player.position.z)
            {
                MoveSegmentToFront(segment);
            }
        }
    }

    private void MoveSegmentToFront(Transform segment)
    {
        float farthestZ = GetFarthestSegmentZ();

        segment.position = new Vector3(
            segment.position.x,
            segment.position.y,
            farthestZ + segmentLength
        );
    }

    private float GetFarthestSegmentZ()
    {
        float farthestZ = float.MinValue;

        foreach (Transform segment in pathwaySegments)
        {
            if (segment.position.z > farthestZ)
            {
                farthestZ = segment.position.z;
            }
        }

        return farthestZ;
    }
}