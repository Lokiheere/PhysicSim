using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace Physics
{
    public class Quad
    {
        private int VertexBufferObject;
        private int VertexArrayObject;
        private int ElementBufferObject;
        private uint[] indices;
        private float[] squareVerts;
        private Vector2 position;
        private Vector2 velocity;
        private float mass;

        public void Square()
        {
            position = new Vector2(0, 0);
            velocity = new Vector2(0, 0);

            float[] vertices2 =
            {
                -0.5f, 0.5f, 0.0f, //Top-left vertex 0
                0.5f, 0.5f, 0.0f, //Top-right vertex 1
                0.5f, -0.5f, 0.0f, //Bottom-right vertex 2
                -0.5f, -0.5f, 0.0f, //Bottom-left vertex 3
            };

            indices = new uint[]
            {
                0, 1, 2,
                2, 3, 0
            };
            
            VertexBufferObject = GL.GenBuffer();
            VertexArrayObject = GL.GenVertexArray();
            ElementBufferObject = GL.GenBuffer();

            GL.BindVertexArray(VertexArrayObject);

            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            GL.BufferData(BufferTarget.ArrayBuffer, vertices2.Length * sizeof(float), vertices2,
                BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            //EBO BUFFER SETUP
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, ElementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, indices.Length * sizeof(uint), indices,
                BufferUsageHint.StaticDraw);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
            //////

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }

        public void Triangle()
        {
            position = new Vector2(0, 0);
            velocity = new Vector2(0, 0);
            
            float[] vertices =
            {
                -0.5f, -0.5f, 0.0f, //Bottom-left vertex
                0.5f, -0.5f, 0.0f, //Bottom-right vertex
                0.0f, 0.5f, 0.0f, //Top vertex
            };

            VertexBufferObject = GL.GenBuffer();
            VertexArrayObject = GL.GenVertexArray();

            GL.BindVertexArray(VertexArrayObject);

            GL.BindBuffer(BufferTarget.ArrayBuffer, VertexBufferObject);

            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices,
                BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }

        public float Mass { get; set; } = 1.0f;

        public int GetBufferObject() => VertexBufferObject;

        public int GetVertexArrayObject() => VertexArrayObject;

        public int GetElementArrayObject() => ElementBufferObject;

        public float[] GetCurrentVertices()
        {
            return new float[]
            {
                -0.5f + GetPosition().X, 0.5f + GetPosition().Y, 0.0f,
                0.5f + GetPosition().X, 0.5f + GetPosition().Y, 0.0f,
                0.5f + GetPosition().X, -0.5f + GetPosition().Y, 0.0f,
                -0.5f + GetPosition().X, -0.5f + GetPosition().Y, 0.0f,
            };
        }
        
        public ref Vector2 GetPosition() => ref position;

        public ref Vector2 GetVelocity() => ref velocity;
    }
}