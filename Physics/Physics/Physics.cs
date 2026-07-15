using System.Numerics;
using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Vector2 = OpenTK.Mathematics.Vector2;

namespace Physics;

public static class Physics
{
    private static Vector2 _gravity = new(0.0f, -9.8f);

    public static Vector2 SetCurrentNormalForce { get; private set; }
    
    public static void MoveLeft(Quad obj, float moveSpeed)
    {
    }

    public static void AppliedForce(Quad obj, Vector2 force, float dt)
    {
        var acceleration = force / obj.Mass;
        obj.Velocity += acceleration * dt;
        obj.Position += obj.Velocity * dt;
    }

    //I should've really used Vector2.dot() for the normal force functions
    public static void CalculateNormalForce(Quad obj, Vector2 force, float dt, float ground)
    {
        var position = obj.Position;
        var velocity = obj.Velocity;

        velocity += _gravity * dt;

        var onGround = obj.Position.Y - 0.5f <= ground;

        if (onGround)
        {
            position.Y = ground + 0.5f;

            if (velocity.Y < 0)
            {
                velocity.Y = 0;
                SetCurrentNormalForce = _gravity * obj.Mass;
            }
        }
        else
        {
            SetCurrentNormalForce = Vector2.Zero;
        }
        
        position += velocity * dt;
        obj.Position = position;
        obj.Velocity = velocity;
    }

    public static void ApplyNormalForce(Quad obj, float ground)
    {
        // 0.5f is the size of the obj
        // Need to refactor as a variable in the future but first need an implementation of obj resize
        if (obj.Position.Y <= ground + 0.5f && obj.Velocity.Y < 0.0f) {
            Vector2 normalForce = new Vector2(0, -_gravity.Y * obj.Mass);
            obj.Velocity += normalForce * 0.016f;
        }
    }
    
    public static void Collision(Quad obj, float size)
    {
        Vector2 _normal = new Vector2(1.0f, -1.0f);
        _normal.Normalize();
        
        Vector2 objectSpeed = obj.Velocity; 
        Vector2 objectPosition = obj.Position;
        
        float distanceFromLine = Vector2.Dot(objectPosition, _normal);
        
        if (distanceFromLine < 0.5f + size/2)
        {
            float speedAlongNormal = Vector2.Dot(objectSpeed,_normal);
            float speedAlongPoint = Vector2.Dot(objectSpeed, -(_normal));

            if (speedAlongNormal <= 0)
            {
            }
        }        
    }
}