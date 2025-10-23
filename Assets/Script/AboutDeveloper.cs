/*
 * حقوق الطبع والنشر (c) 2025 أيمن توفيق
 * يحظر توزيع أو تعديل أو نسخ هذا المشروع دون إذن كتابي.
 */
using UnityEngine;

public class AboutDeveloper : MonoBehaviour
{
    public GameObject developerPanel; 


    public void ShowDeveloperPanel()
    {
        developerPanel.SetActive(true);
    }

    
    public void HideDeveloperPanel()
    {
        developerPanel.SetActive(false);
    }
}
