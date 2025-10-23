using UnityEngine;
using System.Collections;

public class AmbientSoundController : MonoBehaviour
{
    public AudioSource ambientAudio;
    public float fadeDuration = 3f;  // المدة التي يزيد فيها الصوت تدريجيًا
    public float targetVolume = 0.4f; // الحد الأقصى للصوت

    void Start()
    {
        if (ambientAudio != null)
        {
            ambientAudio.volume = 0f;
            StartCoroutine(FadeIn());
        }
    }

    IEnumerator FadeIn()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            ambientAudio.volume = Mathf.Lerp(0f, targetVolume, elapsed / fadeDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        ambientAudio.volume = targetVolume;
    }
}
