using UnityEngine;

public class InstructionTrigger : MonoBehaviour
{
    [SerializeField] private InstructionMessage[] messages;
    [SerializeField] private GameObject collectedParticle;
    [SerializeField] private AudioClip collectedSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && InstructionPopup.Instance != null)
        {
            InstructionPopup.Instance.Show(messages);
            Destroy(gameObject);

            if (collectedParticle != null)
                Instantiate(collectedParticle, transform.position, transform.rotation);

            if (collectedSound != null)
                SoundFxManager.instance.PlaySoundEffect(collectedSound, transform, 0.5f, 1.5f);
        }
    }
}