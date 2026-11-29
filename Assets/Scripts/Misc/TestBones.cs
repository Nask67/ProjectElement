using UnityEngine;

public class TestBones : MonoBehaviour
{

    [SerializeField] private SkinnedMeshRenderer skinnedMeshRendererPrefab;
    [SerializeField] private SkinnedMeshRenderer originalSkinnedMeshRenderer;
    [SerializeField] private Transform rootBone;
    void Start()
    {
        SkinnedMeshRenderer spawnedSkinMeshRenderer = Instantiate(skinnedMeshRendererPrefab, transform);
        spawnedSkinMeshRenderer.bones = originalSkinnedMeshRenderer.bones;
        spawnedSkinMeshRenderer.rootBone = rootBone;

        foreach (Transform bone in originalSkinnedMeshRenderer.bones)
            Debug.Log(bone);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
