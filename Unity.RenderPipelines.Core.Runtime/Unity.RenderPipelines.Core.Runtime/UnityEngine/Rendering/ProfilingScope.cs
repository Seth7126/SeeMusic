using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020000F8 RID: 248
	[StructLayout(2)]
	public struct ProfilingScope
	{
		// Token: 0x06000BC4 RID: 3012 RVA: 0x00037FD8 File Offset: 0x000361D8
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ProfilingScope(CommandBuffer cmd, ProfilingSampler sampler)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sampler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingScope.NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_ProfilingSampler_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0003803C File Offset: 0x0003623C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ProfilingScope.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x00038070 File Offset: 0x00036270
		// Note: this type is marked as 'beforefieldinit'.
		static ProfilingScope()
		{
			Il2CppClassPointerStore<ProfilingScope>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "ProfilingScope");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ProfilingScope>.NativeClassPtr);
			ProfilingScope.NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_ProfilingSampler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingScope>.NativeClassPtr, 100664504);
			ProfilingScope.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ProfilingScope>.NativeClassPtr, 100664505);
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x000380C8 File Offset: 0x000362C8
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ProfilingScope>.NativeClassPtr, ref this));
		}

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CommandBuffer_ProfilingSampler_0;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;
	}
}
