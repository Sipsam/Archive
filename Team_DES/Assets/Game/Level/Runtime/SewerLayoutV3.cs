using UnityEngine;

namespace TwinEdge.Levels
{
    [DisallowMultipleComponent]
    public sealed class SewerLayoutV3 : MonoBehaviour
    {
        public const float WetSpeedScale = .85f;
        const float WetHysteresis = .035f;

        public BoxCollider[] gates;
        public Transform entry;
        public Transform endpoint;
        public Transform panel;
        public Bounds interior;
        public Rect channel;
        public float bedHeight;
        public float waterHeight;

        public bool Contains(Vector3 feet) => interior.Contains(feet);

        public bool IsWet(Vector3 feet, bool alreadyWet)
        {
            // Resolve the feet over the channel, including airborne feet below the waterline.
            // Keep the exit threshold below the dry walk surface.
            float margin = alreadyWet ? WetHysteresis : 0;
            return Contains(feet) && feet.x >= channel.xMin - margin && feet.x < channel.xMax + margin &&
                feet.z >= channel.yMin - margin && feet.z < channel.yMax + margin &&
                feet.y >= bedHeight - .08f && feet.y <= waterHeight + margin;
        }
    }
}
