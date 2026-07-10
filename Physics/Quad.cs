using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

namespace Physics
{
    public class Quad
    {
        private int _vertexBufferObject;
        private int _vertexArrayObject;
        private int _elementBufferObject;
        private uint[] _indices;
        private Vector2 _position;
        private Vector2 _velocity;
        private float _mass;

        public void Square()
        {
            float[] vertices2 =
            {
                -0.5f, 0.5f, 0.0f, //Top-left vertex 0
                0.5f, 0.5f, 0.0f, //Top-right vertex 1
                0.5f, -0.5f, 0.0f, //Bottom-right vertex 2
                -0.5f, -0.5f, 0.0f, //Bottom-left vertex 3
            };

            _indices = new uint[]
            {
                0, 1, 2,
                2, 3, 0
            };
            
            _vertexBufferObject = GL.GenBuffer();
            _vertexArrayObject = GL.GenVertexArray();
            _elementBufferObject = GL.GenBuffer();

            GL.BindVertexArray(_vertexArrayObject);

            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);

            GL.BufferData(BufferTarget.ArrayBuffer, vertices2.Length * sizeof(float), vertices2,
                BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            //EBO BUFFER SETUP
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _elementBufferObject);
            GL.BufferData(BufferTarget.ElementArrayBuffer, _indices.Length * sizeof(uint), _indices,
                BufferUsageHint.StaticDraw);
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, 0);
            //////

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }

        public void Triangle()
        {
            float[] vertices =
            {
                -0.5f, -0.5f, 0.0f, //Bottom-left vertex
                0.5f, -0.5f, 0.0f, //Bottom-right vertex
                0.0f, 0.5f, 0.0f, //Top vertex
            };

            _vertexBufferObject = GL.GenBuffer();
            _vertexArrayObject = GL.GenVertexArray();

            GL.BindVertexArray(_vertexArrayObject);

            GL.BindBuffer(BufferTarget.ArrayBuffer, _vertexBufferObject);

            GL.BufferData(BufferTarget.ArrayBuffer, vertices.Length * sizeof(float), vertices,
                BufferUsageHint.StaticDraw);

            GL.VertexAttribPointer(0, 3, VertexAttribPointerType.Float, false, 3 * sizeof(float), 0);
            GL.EnableVertexAttribArray(0);

            GL.BindBuffer(BufferTarget.ArrayBuffer, 0);
        }

        public float Mass { get; set; } = 1.0f;

        public int GetBufferObject() => _vertexBufferObject;

        public int GetVertexArrayObject() => _vertexArrayObject;

        public int GetElementArrayObject() => _elementBufferObject;

        public float[] GetCurrentVertices()
        {
            return new float[]
            {
                -0.5f + Position.X, 0.5f + Position.Y, 0.0f,
                0.5f + Position.X, 0.5f + Position.Y, 0.0f,
                0.5f + Position.X, -0.5f + Position.Y, 0.0f,
                -0.5f + Position.X, -0.5f + Position.Y, 0.0f,
            };
        }

        //Trying these out and see how it goes
        public Vector2 Position { get; set; } = new Vector2(0.0f, 0.0f);
        
        public Vector2 Velocity { get; set; } = new Vector2(0.0f, 0.0f);
    }
}