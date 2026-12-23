using System.Collections;
using TMPro;
using UnityEngine;

public class WobblyText : MonoBehaviour
{
    public TMP_Text textComponent;

    public bool enableWobble = false;

    public int wobbleFactor = 2;

    public float delay = 0.01f;

    // Update is called once per frame

    void Update()
    {   
        if (enableWobble && Shake() == null) { //need to fix -- the shake isn't appearing
            StartCoroutine(Shake());
        } else if (Shake() != null) {
            StopCoroutine(Shake());
        }
    }

    public IEnumerator Shake() {
        for (;;) {
            yield return new WaitForSeconds(delay);

            textComponent.ForceMeshUpdate();
            var textInfo = textComponent.textInfo;

            for (int i = 0; i < textInfo.characterCount; i++) {
                var charInfo = textInfo.characterInfo[i];

                if (!charInfo.isVisible) {
                    continue;
                }

                var verts = textInfo.meshInfo[charInfo.materialReferenceIndex].vertices;

                int r = Random.Range(-wobbleFactor,wobbleFactor);

                for (int j = 0;  j < 4L; j++) {
                   var orig = verts[charInfo.vertexIndex + j];
                    verts[charInfo.vertexIndex + j] = orig + new Vector3(0, r, 0);
                }
            }

            for (int i = 0; i < textInfo.meshInfo.Length; i++){
                var meshInfo = textInfo.meshInfo[i];
                meshInfo.mesh.vertices = meshInfo.vertices;
                textComponent.UpdateGeometry(meshInfo.mesh, i);
            }
        }
    }
}
