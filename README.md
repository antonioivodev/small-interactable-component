# Small Interactable Component

A simple and small component to make interaction scripts.

## Installation

1. Open Unity and go to `Window` > `Package Manager`.
2. Click on the `+` button in the top left corner.
3. Select `Add package from git URL...`.
4. Enter the URL of the package repository.
5. Click `Add` to install the package.

## Usage

After installing the package, follow these steps:

1. Create a script and make make it inherit from `SmallInteractableAbstraction`;
2. Implement your own interaction... Pretty simple, right?;
3. Now, you can call the implementation as your desire... (TODO: Make some ways to call it as demonstration);
4. Remember, even if you don't use the interactor, you need to pass it.

> SmallInteractableAbstraction cannot be added to a GameObject directly just because it is an abstract class.

### Example
This code really exist inside the package so you can get it and put in your game object to test.

```csharp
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

```
