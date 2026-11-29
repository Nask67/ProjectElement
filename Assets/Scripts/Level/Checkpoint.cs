using System;
using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    public int checkpointIndex;
    [SerializeField] private GameObject collectedParticle;
    [SerializeField] private AudioClip collectedSound;
    public static event Action<int> OnCheckpointReached;

    void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            gameObject.SetActive(false);

            if(collectedParticle != null)
                Instantiate(collectedParticle, transform.position, transform.rotation);

            if (collectedSound != null)
                SoundFxManager.instance.PlaySoundEffect(collectedSound, transform, 0.5f);

            OnCheckpointReached?.Invoke(checkpointIndex);
            
        }
    }


    private void OnDrawGizmos()
    {
        BoxCollider col = GetComponent<BoxCollider>();
        if (col == null) return;

        Gizmos.color = new Color(0f, 1f, 0f, 0.3f);

        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawCube(col.center, col.size);       

        Gizmos.color = Gizmos.color * new Color(1, 1, 1, 5f); 
        Gizmos.DrawWireCube(col.center, col.size); 
    }
}
