using UnityEngine;

public interface IClickable
{
    void OnClicked() {
        Debug.Log("Object was clicked - ");
    }
}
