using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000040 RID: 64
	public sealed class RenderGraphExecution : ValueType
	{
		// Token: 0x06000355 RID: 853 RVA: 0x0000FB18 File Offset: 0x0000DD18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphExecution(RenderGraph renderGraph)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphExecution>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderGraph);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphExecution.NativeMethodInfoPtr__ctor_Internal_Void_RenderGraph_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0000FB80 File Offset: 0x0000DD80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 924235, XrefRangeEnd = 924237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphExecution.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0000FBC8 File Offset: 0x0000DDC8
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphExecution()
		{
			Il2CppClassPointerStore<RenderGraphExecution>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphExecution");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphExecution>.NativeClassPtr);
			RenderGraphExecution.NativeFieldInfoPtr_renderGraph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphExecution>.NativeClassPtr, "renderGraph");
			RenderGraphExecution.NativeMethodInfoPtr__ctor_Internal_Void_RenderGraph_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphExecution>.NativeClassPtr, 100663553);
			RenderGraphExecution.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphExecution>.NativeClassPtr, 100663554);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000415B File Offset: 0x0000235B
		public RenderGraphExecution(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000FC34 File Offset: 0x0000DE34
		public RenderGraphExecution()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphExecution>.NativeClassPtr))
		{
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000FC48 File Offset: 0x0000DE48
		// (set) Token: 0x0600035B RID: 859 RVA: 0x0000FC7C File Offset: 0x0000DE7C
		public unsafe RenderGraph renderGraph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphExecution.NativeFieldInfoPtr_renderGraph);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraph>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphExecution.NativeFieldInfoPtr_renderGraph), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeFieldInfoPtr_renderGraph;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_RenderGraph_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
