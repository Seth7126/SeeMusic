using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x0200001C RID: 28
	public class IntersectNode : Object
	{
		// Token: 0x06000104 RID: 260 RVA: 0x000068E8 File Offset: 0x00004AE8
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IntersectNode()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IntersectNode>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IntersectNode.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00006934 File Offset: 0x00004B34
		// Note: this type is marked as 'beforefieldinit'.
		static IntersectNode()
		{
			Il2CppClassPointerStore<IntersectNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "IntersectNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IntersectNode>.NativeClassPtr);
			IntersectNode.NativeFieldInfoPtr_Edge1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectNode>.NativeClassPtr, "Edge1");
			IntersectNode.NativeFieldInfoPtr_Edge2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectNode>.NativeClassPtr, "Edge2");
			IntersectNode.NativeFieldInfoPtr_Pt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IntersectNode>.NativeClassPtr, "Pt");
			IntersectNode.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IntersectNode>.NativeClassPtr, 100663399);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00003CC3 File Offset: 0x00001EC3
		public IntersectNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000107 RID: 263 RVA: 0x000069B4 File Offset: 0x00004BB4
		// (set) Token: 0x06000108 RID: 264 RVA: 0x000069E8 File Offset: 0x00004BE8
		public unsafe TEdge Edge1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectNode.NativeFieldInfoPtr_Edge1);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TEdge>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectNode.NativeFieldInfoPtr_Edge1), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00006A10 File Offset: 0x00004C10
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00006A44 File Offset: 0x00004C44
		public unsafe TEdge Edge2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectNode.NativeFieldInfoPtr_Edge2);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TEdge>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectNode.NativeFieldInfoPtr_Edge2), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00006A6C File Offset: 0x00004C6C
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00006A94 File Offset: 0x00004C94
		public unsafe IntPoint Pt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectNode.NativeFieldInfoPtr_Pt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IntersectNode.NativeFieldInfoPtr_Pt)) = value;
			}
		}

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeFieldInfoPtr_Edge1;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeFieldInfoPtr_Edge2;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeFieldInfoPtr_Pt;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
