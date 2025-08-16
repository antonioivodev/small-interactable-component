using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExampleDebugMessageInteractable : SmallInteractableAbstraction
{
    public string Message = string.Empty;

    public override void Interact(GameObject interactor)
    {
        if (Message == string.Empty)
        {
            Debug.Log(interactor.name);
        }
        else
        {
            Debug.Log(Message);
        }
    }
}
