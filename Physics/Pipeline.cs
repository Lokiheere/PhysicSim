using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using Vector2 = OpenTK.Mathematics.Vector2;

namespace Physics
{
    public class Pipeline : GameWindow
    { 
        Shader _shader;
        
        Quad Object = new Quad { };
        
        Quad Object2 = new Quad { };

        public Pipeline(int width, int height, string title) : base(new GameWindowSettings { Win32SuspendTimerOnDrag = true },
            new NativeWindowSettings() { Size = (width, height), Title = title })
        {
            
        }

        //General Input Area
        protected override void OnUpdateFrame(FrameEventArgs e)
        {
            base.OnUpdateFrame(e);
            
            float deltaTime = (float)e.Time;

            Object.Mass = 1.0f;
            
            if (Object.GetPosition().Y < -0.5f)
            {
                Physics.AppliedForce(Object, new Vector2(0.0f, 1.0f), deltaTime);
            }
            else
            {
                Physics.AppliedForce(Object, new Vector2(0.0f, -1.0f), deltaTime);
            }
            
            if (KeyboardState.IsKeyDown(Keys.Escape))
            {
                Close();
            }
        }
        
        protected override void OnLoad()
        {
            base.OnLoad();

            Object2.Triangle();
            Object.Square();
            
            _shader = new Shader("Shader/shader.vert", "Shader/shader.frag");
            
            _shader.Use();
        } 
        
        protected override void OnUnload()
        {
            base.OnUnload();
            
            GL.DeleteVertexArray(Object2.GetBufferObject());
            GL.DeleteVertexArray(Object.GetBufferObject());
            _shader.Dispose();   
        }

        protected override void OnRenderFrame(FrameEventArgs e)
        {
            base.OnRenderFrame(e);
            
            GL.Clear(ClearBufferMask.ColorBufferBit);

            _shader.Use();

            float[] squareVerts = Object.GetCurrentVertices();
            
            //Triangle 
            GL.BindVertexArray(Object2.GetBufferObject());
            GL.DrawArrays(PrimitiveType.Triangles, 0, 3);
            
            //Object
            GL.BindBuffer(BufferTarget.ArrayBuffer, Object.GetBufferObject());
            GL.BufferData(BufferTarget.ArrayBuffer, squareVerts.Length * sizeof(float), squareVerts, BufferUsageHint.DynamicDraw);
            
            GL.BindVertexArray(Object.GetVertexArrayObject());
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, Object.GetElementArrayObject());
            GL.DrawElements(PrimitiveType.Triangles, squareVerts.Length, DrawElementsType.UnsignedInt, 0);
            
            SwapBuffers();
        }

        protected override void OnFramebufferResize(FramebufferResizeEventArgs e)
        {
            base.OnFramebufferResize(e);
            
            GL.Viewport(0, 0, e.Width, e.Height);
        }
        
    }
    
    public class Shader
    {
        int _handle;

        public Shader(string vertexPath, string fragmentPath)
        {
            string vertexShaderSource = File.ReadAllText(vertexPath);
            string fragmentShaderSource = File.ReadAllText(fragmentPath);
            
            int vertexShader = GL.CreateShader(ShaderType.VertexShader);
            GL.ShaderSource(vertexShader, vertexShaderSource);
            
            int fragmentShader = GL.CreateShader(ShaderType.FragmentShader);
            GL.ShaderSource(fragmentShader, fragmentShaderSource);
            
            GL.CompileShader(vertexShader);
            GL.CompileShader(fragmentShader);
            
            _handle = GL.CreateProgram();
            
            GL.AttachShader(_handle, vertexShader);
            GL.AttachShader(_handle, fragmentShader);
                
            GL.LinkProgram(_handle);
            
            GL.GetProgram(_handle, GetProgramParameterName.LinkStatus, out int success);
            if (success == 0)
            {
                string infoLog = GL.GetProgramInfoLog(_handle);
                Console.WriteLine(infoLog);
            }
        }

        public void Use()
        {
            GL.UseProgram(_handle);
        }
            
        private bool _disposedValue = false;

        //If I were to do "".dispose it'll help delete the shaderProgram 
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                GL.DeleteProgram(_handle);

                _disposedValue = true;
            }
        }

        ~Shader()
        {
            if (_disposedValue == false)
            {
                Console.WriteLine("GPU Resource leak! Did you forget to call Dispose()?");
            }
        }
            
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}