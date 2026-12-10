using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class Maths
{
    public static float Magnitude(Vector2 a)
    {
        //magnitude
        float Mag = Mathf.Sqrt((a.x * a.x) + (a.y * a.y));
        return Mag;
    }

    public static Vector2 Normalise(Vector2 a)
    {
        //create units for vector        
        float mag = Magnitude(a);
        if (mag > 0.0f)
        {
            float x = a.x/mag;
            float y = a.y/mag;
            Vector2 Norm = new Vector2(x, y);
            return Norm;
        }
        return Vector2.zero;
    }

    public static float Dot(Vector2 lhs, Vector2 rhs)
    {
        //normalise values
        Normalise(lhs);
        Normalise(rhs);

        //dot prod
        float dot = (lhs.x * rhs.x) + (lhs.y * rhs.y);

        return dot;
    }

    /// <summary>
    /// Returns the radians of the angle between two vectors
    /// </summary>
    public static float Angle(Vector2 lhs, Vector2 rhs)
    {
        //replace with correct formula 
        float angle = Mathf.Acos(Dot(lhs,rhs));
        return angle;
    }

    /// <summary>
    /// Translates a vector by X angle in degrees
    /// </summary>
    public static Vector2 RotateVector(Vector2 vector, float degrees)
    {
        //replace with correct formula
        float Rads = Mathf.Rad2Deg * degrees;
        float Cosine = Mathf.Cos(Rads);
        float Sin = Mathf.Sin(Rads);

        float newPosX = vector.x * Cosine - vector.y * Sin;
        float newPosY = vector.y * Sin + vector.x * Cosine;
        Vector2 Rotate= new Vector2(newPosX, newPosY);
        
        return Rotate;
    }
}
