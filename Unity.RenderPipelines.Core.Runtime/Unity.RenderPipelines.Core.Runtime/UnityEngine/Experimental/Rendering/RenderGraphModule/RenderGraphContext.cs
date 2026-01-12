using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x0200003E RID: 62
	public class RenderGraphContext : Object
	{
		// Token: 0x0600033D RID: 829 RVA: 0x0000F6A0 File Offset: 0x0000D8A0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphContext()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphContext>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphContext.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000F6EC File Offset: 0x0000D8EC
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphContext()
		{
			Il2CppClassPointerStore<RenderGraphContext>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphContext");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphContext>.NativeClassPtr);
			RenderGraphContext.NativeFieldInfoPtr_renderContext = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphContext>.NativeClassPtr, "renderContext");
			RenderGraphContext.NativeFieldInfoPtr_cmd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphContext>.NativeClassPtr, "cmd");
			RenderGraphContext.NativeFieldInfoPtr_renderGraphPool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphContext>.NativeClassPtr, "renderGraphPool");
			RenderGraphContext.NativeFieldInfoPtr_defaultResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphContext>.NativeClassPtr, "defaultResources");
			RenderGraphContext.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphContext>.NativeClassPtr, 100663552);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public RenderGraphContext(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000340 RID: 832 RVA: 0x0000F780 File Offset: 0x0000D980
		// (set) Token: 0x06000341 RID: 833 RVA: 0x0000F7A8 File Offset: 0x0000D9A8
		public unsafe ScriptableRenderContext renderContext
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphContext.NativeFieldInfoPtr_renderContext);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphContext.NativeFieldInfoPtr_renderContext)) = value;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000342 RID: 834 RVA: 0x0000F7CC File Offset: 0x0000D9CC
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0000F800 File Offset: 0x0000DA00
		public unsafe CommandBuffer cmd
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphContext.NativeFieldInfoPtr_cmd);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CommandBuffer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphContext.NativeFieldInfoPtr_cmd), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x06000344 RID: 836 RVA: 0x0000F828 File Offset: 0x0000DA28
		// (set) Token: 0x06000345 RID: 837 RVA: 0x0000F85C File Offset: 0x0000DA5C
		public unsafe RenderGraphObjectPool renderGraphPool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphContext.NativeFieldInfoPtr_renderGraphPool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphObjectPool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphContext.NativeFieldInfoPtr_renderGraphPool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000F884 File Offset: 0x0000DA84
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000F8B8 File Offset: 0x0000DAB8
		public unsafe RenderGraphDefaultResources defaultResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphContext.NativeFieldInfoPtr_defaultResources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphDefaultResources>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphContext.NativeFieldInfoPtr_defaultResources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000262 RID: 610
		private static readonly IntPtr NativeFieldInfoPtr_renderContext;

		// Token: 0x04000263 RID: 611
		private static readonly IntPtr NativeFieldInfoPtr_cmd;

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeFieldInfoPtr_renderGraphPool;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeFieldInfoPtr_defaultResources;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
