using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine
{
	// Token: 0x020003EE RID: 1006
	public class MeshRenderer : Renderer
	{
		// Token: 0x0600128C RID: 4748 RVA: 0x00031A30 File Offset: 0x0002FC30
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DontStripMeshRenderer()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshRenderer.NativeMethodInfoPtr_DontStripMeshRenderer_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600128D RID: 4749 RVA: 0x00031A74 File Offset: 0x0002FC74
		// Note: this type is marked as 'beforefieldinit'.
		static MeshRenderer()
		{
			Il2CppClassPointerStore<MeshRenderer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "MeshRenderer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshRenderer>.NativeClassPtr);
			MeshRenderer.NativeMethodInfoPtr_DontStripMeshRenderer_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshRenderer>.NativeClassPtr, 100664328);
			MeshRenderer.get_additionalVertexStreamsDelegateField = IL2CPP.ResolveICall<MeshRenderer.get_additionalVertexStreamsDelegate>("UnityEngine.MeshRenderer::get_additionalVertexStreams");
			MeshRenderer.set_additionalVertexStreamsDelegateField = IL2CPP.ResolveICall<MeshRenderer.set_additionalVertexStreamsDelegate>("UnityEngine.MeshRenderer::set_additionalVertexStreams");
			MeshRenderer.get_enlightenVertexStreamDelegateField = IL2CPP.ResolveICall<MeshRenderer.get_enlightenVertexStreamDelegate>("UnityEngine.MeshRenderer::get_enlightenVertexStream");
			MeshRenderer.set_enlightenVertexStreamDelegateField = IL2CPP.ResolveICall<MeshRenderer.set_enlightenVertexStreamDelegate>("UnityEngine.MeshRenderer::set_enlightenVertexStream");
			MeshRenderer.get_subMeshStartIndexDelegateField = IL2CPP.ResolveICall<MeshRenderer.get_subMeshStartIndexDelegate>("UnityEngine.MeshRenderer::get_subMeshStartIndex");
		}

		// Token: 0x0600128E RID: 4750 RVA: 0x0003174B File Offset: 0x0002F94B
		public MeshRenderer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x00031B04 File Offset: 0x0002FD04
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x00031B39 File Offset: 0x0002FD39
		public Mesh additionalVertexStreams
		{
			get
			{
				IntPtr intPtr = MeshRenderer.get_additionalVertexStreamsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				MeshRenderer.set_additionalVertexStreamsDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x00031B54 File Offset: 0x0002FD54
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x00031B89 File Offset: 0x0002FD89
		public Mesh enlightenVertexStream
		{
			get
			{
				IntPtr intPtr = MeshRenderer.get_enlightenVertexStreamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Mesh>(intPtr2) : null;
			}
			set
			{
				MeshRenderer.set_enlightenVertexStreamDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x00031BA4 File Offset: 0x0002FDA4
		public int subMeshStartIndex
		{
			get
			{
				return MeshRenderer.get_subMeshStartIndexDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
		}

		// Token: 0x04000A63 RID: 2659
		private static readonly IntPtr NativeMethodInfoPtr_DontStripMeshRenderer_Private_Void_0;

		// Token: 0x04000A64 RID: 2660
		private static readonly MeshRenderer.get_additionalVertexStreamsDelegate get_additionalVertexStreamsDelegateField;

		// Token: 0x04000A65 RID: 2661
		private static readonly MeshRenderer.set_additionalVertexStreamsDelegate set_additionalVertexStreamsDelegateField;

		// Token: 0x04000A66 RID: 2662
		private static readonly MeshRenderer.get_enlightenVertexStreamDelegate get_enlightenVertexStreamDelegateField;

		// Token: 0x04000A67 RID: 2663
		private static readonly MeshRenderer.set_enlightenVertexStreamDelegate set_enlightenVertexStreamDelegateField;

		// Token: 0x04000A68 RID: 2664
		private static readonly MeshRenderer.get_subMeshStartIndexDelegate get_subMeshStartIndexDelegateField;

		// Token: 0x020003EF RID: 1007
		// (Invoke) Token: 0x06001295 RID: 4757
		private delegate IntPtr get_additionalVertexStreamsDelegate(IntPtr @this);

		// Token: 0x020003F0 RID: 1008
		// (Invoke) Token: 0x06001297 RID: 4759
		private delegate void set_additionalVertexStreamsDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020003F1 RID: 1009
		// (Invoke) Token: 0x06001299 RID: 4761
		private delegate IntPtr get_enlightenVertexStreamDelegate(IntPtr @this);

		// Token: 0x020003F2 RID: 1010
		// (Invoke) Token: 0x0600129B RID: 4763
		private delegate void set_enlightenVertexStreamDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020003F3 RID: 1011
		// (Invoke) Token: 0x0600129D RID: 4765
		private delegate int get_subMeshStartIndexDelegate(IntPtr @this);
	}
}
