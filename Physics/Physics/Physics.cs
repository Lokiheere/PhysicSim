using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;

namespace Physics
{
    public static class Physics
    {
        public static void MoveLeft(Quad obj, float moveSpeed)
        {
;
        }

        public static void AppliedForce(Quad obj, Vector2 force, float dt)
        {
            Vector2 acceleration = force / obj.Mass;
            obj.GetVelocity() += acceleration * dt;
            obj.GetPosition() += obj.GetVelocity() * dt;
        }

        public static void BasicGravity(Quad obj, Vector2 force, float dt)
        {
            Vector2 acceleration = force / obj.Mass;
            obj.GetVelocity() += acceleration * dt;
            obj.GetPosition().Y += obj.GetVelocity().Y * obj.Mass;
        }

        public static void Collision(Vector2 position, Vector2 normal, Vector2 point, Quad obj, float size)
        {
            var distance = Vector2.Dot(point, normal);
            //idk
        }
    }
}