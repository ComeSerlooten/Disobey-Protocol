using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public static class ControlValues
{
    public static KeyCode up = KeyCode.Z;
    public static KeyCode down = KeyCode.S;
    public static KeyCode left = KeyCode.Q;
    public static KeyCode right = KeyCode.D;
    [Space]
    public static KeyCode interact = KeyCode.E;


    /*private void Update()
    {
        if (up != _up) up = _up;
        if (down != _down) down = _down;
        if (left != _left) left = _left;
        if (right != _right) right = _right;
        if (interact != _interact) interact = _interact;
    }*/

}
