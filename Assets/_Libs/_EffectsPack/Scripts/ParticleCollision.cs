

using UnityEngine;

namespace EffectPack
{

    public class ParticleCollision : MonoBehaviour
    {
        void Awake()
        {
            Debug.Log($"ParticleCollision.Awake: {name}");
        }

        void OnParticleCollision(GameObject other)
        {
            Debug.Log("ParticleCollision.Collision");
        }
    }
}

