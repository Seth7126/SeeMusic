using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.Rendering;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000050 RID: 80
	public sealed class RenderGraphProfilingScope : ValueType
	{
		// Token: 0x0600048D RID: 1165 RVA: 0x000150E8 File Offset: 0x000132E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925840, XrefRangeEnd = 925844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphProfilingScope(RenderGraph renderGraph, ProfilingSampler sampler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(renderGraph);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sampler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphProfilingScope.NativeMethodInfoPtr__ctor_Public_Void_RenderGraph_ProfilingSampler_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x00015168 File Offset: 0x00013368
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925844, XrefRangeEnd = 925845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphProfilingScope.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x000151B0 File Offset: 0x000133B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 925845, XrefRangeEnd = 925846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphProfilingScope.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0001520C File Offset: 0x0001340C
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphProfilingScope()
		{
			Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphProfilingScope");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr);
			RenderGraphProfilingScope.NativeFieldInfoPtr_m_Disposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr, "m_Disposed");
			RenderGraphProfilingScope.NativeFieldInfoPtr_m_Sampler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr, "m_Sampler");
			RenderGraphProfilingScope.NativeFieldInfoPtr_m_RenderGraph = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr, "m_RenderGraph");
			RenderGraphProfilingScope.NativeMethodInfoPtr__ctor_Public_Void_RenderGraph_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr, 100663668);
			RenderGraphProfilingScope.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr, 100663669);
			RenderGraphProfilingScope.NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr, 100663670);
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000415B File Offset: 0x0000235B
		public RenderGraphProfilingScope(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x000152B4 File Offset: 0x000134B4
		public RenderGraphProfilingScope()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphProfilingScope>.NativeClassPtr))
		{
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x000152C8 File Offset: 0x000134C8
		// (set) Token: 0x06000494 RID: 1172 RVA: 0x000152F0 File Offset: 0x000134F0
		public unsafe bool m_Disposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphProfilingScope.NativeFieldInfoPtr_m_Disposed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphProfilingScope.NativeFieldInfoPtr_m_Disposed)) = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00015314 File Offset: 0x00013514
		// (set) Token: 0x06000496 RID: 1174 RVA: 0x00015348 File Offset: 0x00013548
		public unsafe ProfilingSampler m_Sampler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphProfilingScope.NativeFieldInfoPtr_m_Sampler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ProfilingSampler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphProfilingScope.NativeFieldInfoPtr_m_Sampler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x00015370 File Offset: 0x00013570
		// (set) Token: 0x06000498 RID: 1176 RVA: 0x000153A4 File Offset: 0x000135A4
		public unsafe RenderGraph m_RenderGraph
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphProfilingScope.NativeFieldInfoPtr_m_RenderGraph);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraph>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphProfilingScope.NativeFieldInfoPtr_m_RenderGraph), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400032C RID: 812
		private static readonly IntPtr NativeFieldInfoPtr_m_Disposed;

		// Token: 0x0400032D RID: 813
		private static readonly IntPtr NativeFieldInfoPtr_m_Sampler;

		// Token: 0x0400032E RID: 814
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderGraph;

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderGraph_ProfilingSampler_0;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Private_Void_Boolean_0;
	}
}
