using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RendererUtils;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

/// <summary>Draws the outlines of all figures and then the painted shadows, each kind in one go after the other opaque things. In the usual list the passes of Toon.shader took turns part by part,
/// and the engine had to change over at every one. The picture is the same: the depth buffer keeps what lies in front, and the figures' shadows still come before those of the garden's things
/// (where they overlap the first one counts, Cast.shader).</summary>
public class Figures : ScriptableRenderPass
{
    static readonly ShaderTagId[] Kinds = { new("FighterOutline"), new("FighterCast"), new("SceneCast") };          // in this order
    static readonly Figures pass = new() { renderPassEvent = RenderPassEvent.AfterRenderingOpaques };

    class Data { public readonly RendererListHandle[] lists = new RendererListHandle[3]; }

#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoadMethod]          // also for pictures made without playing
#endif
    [RuntimeInitializeOnLoadMethod]
    static void Hook() { RenderPipelineManager.beginCameraRendering -= Add; RenderPipelineManager.beginCameraRendering += Add; }

    static void Add(ScriptableRenderContext context, Camera cam)
    {
        if (cam.cameraType is CameraType.Preview or CameraType.Reflection) return;
        cam.GetUniversalAdditionalCameraData().scriptableRenderer?.EnqueuePass(pass);
    }

    public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
    {
        var rendering = frame.Get<UniversalRenderingData>(); var view = frame.Get<UniversalCameraData>(); var target = frame.Get<UniversalResourceData>();
        using var builder = graph.AddRasterRenderPass<Data>("Outlines and painted shadows", out var data);
        for (int i = 0; i < Kinds.Length; i++)
        {
            data.lists[i] = graph.CreateRendererList(new RendererListDesc(Kinds[i], rendering.cullResults, view.camera) { sortingCriteria = view.defaultOpaqueSortFlags, renderQueueRange = RenderQueueRange.opaque });
            builder.UseRendererList(data.lists[i]);
        }
        builder.SetRenderAttachment(target.activeColorTexture, 0); builder.SetRenderAttachmentDepth(target.activeDepthTexture, AccessFlags.ReadWrite);
        builder.SetRenderFunc(static (Data d, RasterGraphContext c) => { foreach (var list in d.lists) c.cmd.DrawRendererList(list); });
    }
}
