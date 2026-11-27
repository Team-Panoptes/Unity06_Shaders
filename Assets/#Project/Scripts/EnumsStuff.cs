using UnityEditor.UIElements;
using UnityEngine;

[System.Flags]
public enum Categories {
    Scifi = 1,
    Romance = 2,
    Fantasy = 4
}

public class EnumsStuff : MonoBehaviour
{

    public Categories category;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
