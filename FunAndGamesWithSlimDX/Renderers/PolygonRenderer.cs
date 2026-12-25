using System;
using System.Collections.Generic;
using DungeonHack.DataDictionaries;
using DungeonHack.DirectX;
using DungeonHack.Entities;
using FunAndGamesWithSharpDX.DirectX;
using FunAndGamesWithSharpDX.Engine;
using FunAndGamesWithSharpDX.Entities;
using SharpDX;
using SharpDX.Direct3D11;
using SharpDX.DXGI;

namespace DungeonHack.Renderers
{
    public class PolygonRenderer
    {
        private readonly MaterialDictionary _materialDictionary;
        private readonly TextureDictionary _textureDictionary;
        private readonly TextureDictionary _spriteTextureDictionary;
        private readonly DeviceContext _immediateContext;
        private readonly DeviceContext[] _deferredContexts;
        private CommandList[] _commandLists;
        private readonly ICamera _camera;
        private readonly LightShader _shader;
        private readonly object _lock = new object() ;
        private readonly Renderer _renderer;

        public PolygonRenderer(MaterialDictionary materialDictionary,
                            TextureDictionary textureDictionary,
                            DeviceContext deviceContext,
                            DeviceContext[] deferredContexts,
                            CommandList[] commandLists,
                            ICamera camera,
                            LightShader shader,
                            TextureDictionary spriteTextures = null,
                            Renderer renderer = null)
        {
            _materialDictionary = materialDictionary;
            _textureDictionary = textureDictionary;
            _immediateContext = deviceContext;
            _deferredContexts = deferredContexts;
            _commandLists = commandLists;
            _camera = camera;
            _shader = shader;
            _spriteTextureDictionary = spriteTextures;
            _renderer = renderer;
        }

        private static readonly Comparison<Polygon> RenderOrder = (a, b) =>
        {
            // Tessellated (displaced) surfaces last so the pipeline mode flips at most once per list,
            // then texture (4 SRV binds) and finally material. All of these polygons are opaque, so draw order does not affect output.
            var byMode = (a.PolygonType != PolygonType.Wall).CompareTo(b.PolygonType != PolygonType.Wall);
            if (byMode != 0) return byMode;
            var byTexture = a.TextureIndex.CompareTo(b.TextureIndex);
            return byTexture != 0 ? byTexture : a.MaterialIndex.CompareTo(b.MaterialIndex);
        };

        public static void SortForRendering(List<Polygon> polygons)
        {
            polygons.Sort(RenderOrder);
        }

        public void UpdateFrameConstantBuffers(ICamera camera)
        {
            _shader.UpdateFrameConstantBuffers(camera);
        }

        public void FinalizeRender(int threadNumber)
        {
            _commandLists[threadNumber] = _deferredContexts[threadNumber].FinishCommandList(true);
        }

        public void RenderAll()
        {
            for (int i = 0; i < _deferredContexts.Length; i++)
            {
                var commandList = _commandLists[i];

                if (commandList == null)
                    continue;

                // Execute the deferred command list on the immediate context
                _immediateContext.ExecuteCommandList(commandList, false);

                // Release the command list
                commandList.Dispose();
                _commandLists[i] = null;
            }
        }

        public void Render(int threadNumber, Polygon polygon, ref int polygonRenderedCount)
        {
            polygonRenderedCount++;

            //lock (_lock)
            {
                _deferredContexts[threadNumber].InputAssembler.SetVertexBuffers(0, new VertexBufferBinding(polygon.VertexBuffer, Vertex.SizeOf, 0));
                _deferredContexts[threadNumber].InputAssembler.SetIndexBuffer(polygon.IndexBuffer, Format.R16_UInt, 0);
            }

            _shader.Render(threadNumber,
                            polygon.IndexData.Length,
                            polygon.WorldMatrix,
                            _camera.ViewMatrix,
                            _camera.RenderViewProjectionMatrix,
                            _textureDictionary.GetTexture(polygon.TextureIndex),
                            _camera.GetPosition(),
                            _materialDictionary.GetMaterial(polygon.MaterialIndex),
                            0.0f,
                            polygon.PolygonType != PolygonType.Wall);
        }

        public void RenderWithSpriteTextures(int threadNumber, Polygon polygon, ref int polygonRenderedCount)
        {
            polygonRenderedCount++;

            //lock (_lock)
            {
                _deferredContexts[threadNumber].InputAssembler.SetVertexBuffers(0, new VertexBufferBinding(polygon.VertexBuffer, Vertex.SizeOf, 0));
                _deferredContexts[threadNumber].InputAssembler.SetIndexBuffer(polygon.IndexBuffer, Format.R16_UInt, 0);
            }

            _shader.Render(threadNumber,
                            polygon.IndexData.Length,
                            polygon.WorldMatrix,
                            _camera.ViewMatrix,
                            _camera.RenderViewProjectionMatrix,
                            _spriteTextureDictionary.GetTexture(polygon.TextureIndex),
                            _camera.GetPosition(),
                            _materialDictionary.GetMaterial(polygon.MaterialIndex),
                            1.0f);
        }

        public void TurnOnBlendState() => _renderer.TurnOnBlendState();
        public void TurnOffBlendState() => _renderer.TurnOffBlendState();

        public void RenderImmediateContext(Polygon polygon)
        {
            //lock (_lock)
            {
                _immediateContext.InputAssembler.SetVertexBuffers(0, new VertexBufferBinding(polygon.VertexBuffer, Vertex.SizeOf, 0));
                _immediateContext.InputAssembler.SetIndexBuffer(polygon.IndexBuffer, Format.R16_UInt, 0);
            }

            _shader.RenderImmediateContext(
                            polygon.IndexData.Length,
                            polygon.WorldMatrix,
                            _camera.ViewMatrix,
                            _camera.RenderViewProjectionMatrix,
                            _spriteTextureDictionary.GetTexture(polygon.TextureIndex),
                            _camera.GetPosition(),
                            _materialDictionary.GetMaterial(polygon.MaterialIndex));
        }

        public void RenderBoundingBox(int threadNumber, AABoundingBox boundingBox, Matrix worldMatrix, Matrix viewProjectionMatrix, int textureIndex, int materialIndex)
        {
            lock (_lock)
            {
                _deferredContexts[threadNumber].InputAssembler.SetVertexBuffers(0, new VertexBufferBinding(boundingBox.BoundingBoxVertexBuffer, Vertex.SizeOf, 0));
                _deferredContexts[threadNumber].InputAssembler.SetIndexBuffer(boundingBox.BoundingBoxIndexBuffer, Format.R16_UInt, 0);

                _shader.Render(threadNumber,
                                boundingBox.Indexes.Length,
                                worldMatrix,
                                _camera.ViewMatrix,
                                viewProjectionMatrix,
                                _textureDictionary.GetTexture(textureIndex),
                                _camera.GetPosition(),
                                _materialDictionary.GetMaterial(materialIndex));
            }
        }

        public void ItemRenderer(Item item)
        {

        }
    }
}
