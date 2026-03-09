using UnityEngine;

public class ResetProgress : MonoBehaviour
{
    void Start()
    {
        PlayerPrefs.DeleteAll();
        Debug.Log("Progress Reset");
    }
}