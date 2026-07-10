using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using OpenTK.Mathematics;

namespace Physics
{
    public static class Physics
    {
        static private Vector2 gravity = new Vector2(0.0f, -9.8f);
        
        static public Vector2 normalForce {get; private set;}
        
        public static void MoveLeft(Quad obj, float moveSpeed)
        {
            
        }

        public static void AppliedForce(Quad obj, Vector2 force, float dt)
        {
            Vector2 acceleration = force / obj.Mass;
            obj.Velocity += acceleration * dt;
            obj.Position += obj.Velocity * dt;
        }
        
        public static void AppliedNormalForce(Quad obj, Vector2 force, float dt, float ground)
        {
            Vector2 Position = obj.Position;
            
            Vector2 acceleration = force / obj.Mass;
            obj.Velocity += acceleration * dt;
            obj.Position += obj.Velocity * dt;

            bool OnGround = obj.Position.Y - 0.5f <= ground;
            
            if (OnGround)
            {
                Position.Y = ground + 0.5f;
            }
            else
            {
                
            }
        }


        public static void BasicGravity(Quad obj, Vector2 force, float dt)
        {
            Vector2 newPos = obj.Position;
            Vector2 acceleration = force / obj.Mass;
            obj.Velocity += acceleration * dt;
            newPos.Y += obj.Velocity.Y * obj.Mass;
        }

        public static void Collision(Vector2 position, Vector2 normal, Vector2 point, Quad obj, float size)
        {
            var distance = Vector2.Dot(point, normal);
            //idk
        }
    }
}