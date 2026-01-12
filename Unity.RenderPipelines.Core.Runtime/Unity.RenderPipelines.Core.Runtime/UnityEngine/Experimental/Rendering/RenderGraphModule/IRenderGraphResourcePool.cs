using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000064 RID: 100
	public class IRenderGraphResourcePool : Object
	{
		// Token: 0x060005AF RID: 1455 RVA: 0x0001A9F4 File Offset: 0x00018BF4
		[CallerCount(0)]
		public unsafe virtual void PurgeUnusedResources(int currentFrameIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref currentFrameIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResourcePool.NativeMethodInfoPtr_PurgeUnusedResources_Public_Abstract_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001AA54 File Offset: 0x00018C54
		[CallerCount(0)]
		public unsafe virtual void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResourcePool.NativeMethodInfoPtr_Cleanup_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001AAA4 File Offset: 0x00018CA4
		[CallerCount(0)]
		public unsafe virtual void CheckFrameAllocation(bool onException, int frameIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref onException;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frameIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResourcePool.NativeMethodInfoPtr_CheckFrameAllocation_Public_Abstract_Virtual_New_Void_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001AB18 File Offset: 0x00018D18
		[CallerCount(0)]
		public unsafe virtual void LogResources(RenderGraphLogger logger)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResourcePool.NativeMethodInfoPtr_LogResources_Public_Abstract_Virtual_New_Void_RenderGraphLogger_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001AB7C File Offset: 0x00018D7C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IRenderGraphResourcePool()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IRenderGraphResourcePool>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IRenderGraphResourcePool.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001ABC8 File Offset: 0x00018DC8
		// Note: this type is marked as 'beforefieldinit'.
		static IRenderGraphResourcePool()
		{
			Il2CppClassPointerStore<IRenderGraphResourcePool>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "IRenderGraphResourcePool");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IRenderGraphResourcePool>.NativeClassPtr);
			IRenderGraphResourcePool.NativeMethodInfoPtr_PurgeUnusedResources_Public_Abstract_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResourcePool>.NativeClassPtr, 100663811);
			IRenderGraphResourcePool.NativeMethodInfoPtr_Cleanup_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResourcePool>.NativeClassPtr, 100663812);
			IRenderGraphResourcePool.NativeMethodInfoPtr_CheckFrameAllocation_Public_Abstract_Virtual_New_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResourcePool>.NativeClassPtr, 100663813);
			IRenderGraphResourcePool.NativeMethodInfoPtr_LogResources_Public_Abstract_Virtual_New_Void_RenderGraphLogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResourcePool>.NativeClassPtr, 100663814);
			IRenderGraphResourcePool.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResourcePool>.NativeClassPtr, 100663815);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public IRenderGraphResourcePool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003FC RID: 1020
		private static readonly IntPtr NativeMethodInfoPtr_PurgeUnusedResources_Public_Abstract_Virtual_New_Void_Int32_0;

		// Token: 0x040003FD RID: 1021
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040003FE RID: 1022
		private static readonly IntPtr NativeMethodInfoPtr_CheckFrameAllocation_Public_Abstract_Virtual_New_Void_Boolean_Int32_0;

		// Token: 0x040003FF RID: 1023
		private static readonly IntPtr NativeMethodInfoPtr_LogResources_Public_Abstract_Virtual_New_Void_RenderGraphLogger_0;

		// Token: 0x04000400 RID: 1024
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
