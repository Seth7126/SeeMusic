using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000070 RID: 112
	public class IRenderGraphResource : Object
	{
		// Token: 0x0600066A RID: 1642 RVA: 0x0001E808 File Offset: 0x0001CA08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927516, RefRangeEnd = 927517, XrefRangeStart = 927515, XrefRangeEnd = 927516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Reset(IRenderGraphResourcePool pool)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pool);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_IRenderGraphResourcePool_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0001E86C File Offset: 0x0001CA6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927517, XrefRangeEnd = 927519, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual string GetName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_GetName_Public_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x0001E8C4 File Offset: 0x0001CAC4
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsCreated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_IsCreated_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0001E920 File Offset: 0x0001CB20
		[CallerCount(0)]
		public unsafe virtual void IncrementWriteCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_IncrementWriteCount_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x0001E970 File Offset: 0x0001CB70
		[CallerCount(0)]
		public unsafe virtual bool NeedsFallBack()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_NeedsFallBack_Public_Virtual_New_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x0001E9CC File Offset: 0x0001CBCC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CreatePooledGraphicsResource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_CreatePooledGraphicsResource_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x0001EA1C File Offset: 0x0001CC1C
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void CreateGraphicsResource(string name = "")
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_CreateGraphicsResource_Public_Virtual_New_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0001EA80 File Offset: 0x0001CC80
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ReleasePooledGraphicsResource(int frameIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref frameIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_ReleasePooledGraphicsResource_Public_Virtual_New_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x0001EAE0 File Offset: 0x0001CCE0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ReleaseGraphicsResource()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_ReleaseGraphicsResource_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x0001EB30 File Offset: 0x0001CD30
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void LogCreation(RenderGraphLogger logger)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_LogCreation_Public_Virtual_New_Void_RenderGraphLogger_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x0001EB94 File Offset: 0x0001CD94
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void LogRelease(RenderGraphLogger logger)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_LogRelease_Public_Virtual_New_Void_RenderGraphLogger_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x0001EBF8 File Offset: 0x0001CDF8
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int GetSortIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IRenderGraphResource.NativeMethodInfoPtr_GetSortIndex_Public_Virtual_New_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x0001EC54 File Offset: 0x0001CE54
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IRenderGraphResource()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IRenderGraphResource.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x0001ECA0 File Offset: 0x0001CEA0
		// Note: this type is marked as 'beforefieldinit'.
		static IRenderGraphResource()
		{
			Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "IRenderGraphResource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr);
			IRenderGraphResource.NativeFieldInfoPtr_imported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "imported");
			IRenderGraphResource.NativeFieldInfoPtr_shared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "shared");
			IRenderGraphResource.NativeFieldInfoPtr_sharedExplicitRelease = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "sharedExplicitRelease");
			IRenderGraphResource.NativeFieldInfoPtr_requestFallBack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "requestFallBack");
			IRenderGraphResource.NativeFieldInfoPtr_writeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "writeCount");
			IRenderGraphResource.NativeFieldInfoPtr_cachedHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "cachedHash");
			IRenderGraphResource.NativeFieldInfoPtr_transientPassIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "transientPassIndex");
			IRenderGraphResource.NativeFieldInfoPtr_sharedResourceLastFrameUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "sharedResourceLastFrameUsed");
			IRenderGraphResource.NativeFieldInfoPtr_m_Pool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, "m_Pool");
			IRenderGraphResource.NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_IRenderGraphResourcePool_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663910);
			IRenderGraphResource.NativeMethodInfoPtr_GetName_Public_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663911);
			IRenderGraphResource.NativeMethodInfoPtr_IsCreated_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663912);
			IRenderGraphResource.NativeMethodInfoPtr_IncrementWriteCount_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663913);
			IRenderGraphResource.NativeMethodInfoPtr_NeedsFallBack_Public_Virtual_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663914);
			IRenderGraphResource.NativeMethodInfoPtr_CreatePooledGraphicsResource_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663915);
			IRenderGraphResource.NativeMethodInfoPtr_CreateGraphicsResource_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663916);
			IRenderGraphResource.NativeMethodInfoPtr_ReleasePooledGraphicsResource_Public_Virtual_New_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663917);
			IRenderGraphResource.NativeMethodInfoPtr_ReleaseGraphicsResource_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663918);
			IRenderGraphResource.NativeMethodInfoPtr_LogCreation_Public_Virtual_New_Void_RenderGraphLogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663919);
			IRenderGraphResource.NativeMethodInfoPtr_LogRelease_Public_Virtual_New_Void_RenderGraphLogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663920);
			IRenderGraphResource.NativeMethodInfoPtr_GetSortIndex_Public_Virtual_New_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663921);
			IRenderGraphResource.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IRenderGraphResource>.NativeClassPtr, 100663922);
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public IRenderGraphResource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x06000679 RID: 1657 RVA: 0x0001EE88 File Offset: 0x0001D088
		// (set) Token: 0x0600067A RID: 1658 RVA: 0x0001EEB0 File Offset: 0x0001D0B0
		public unsafe bool imported
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_imported);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_imported)) = value;
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600067B RID: 1659 RVA: 0x0001EED4 File Offset: 0x0001D0D4
		// (set) Token: 0x0600067C RID: 1660 RVA: 0x0001EEFC File Offset: 0x0001D0FC
		public unsafe bool shared
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_shared);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_shared)) = value;
			}
		}

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0001EF20 File Offset: 0x0001D120
		// (set) Token: 0x0600067E RID: 1662 RVA: 0x0001EF48 File Offset: 0x0001D148
		public unsafe bool sharedExplicitRelease
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_sharedExplicitRelease);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_sharedExplicitRelease)) = value;
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0001EF6C File Offset: 0x0001D16C
		// (set) Token: 0x06000680 RID: 1664 RVA: 0x0001EF94 File Offset: 0x0001D194
		public unsafe bool requestFallBack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_requestFallBack);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_requestFallBack)) = value;
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0001EFB8 File Offset: 0x0001D1B8
		// (set) Token: 0x06000682 RID: 1666 RVA: 0x0001EFE0 File Offset: 0x0001D1E0
		public unsafe uint writeCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_writeCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_writeCount)) = value;
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0001F004 File Offset: 0x0001D204
		// (set) Token: 0x06000684 RID: 1668 RVA: 0x0001F02C File Offset: 0x0001D22C
		public unsafe int cachedHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_cachedHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_cachedHash)) = value;
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0001F050 File Offset: 0x0001D250
		// (set) Token: 0x06000686 RID: 1670 RVA: 0x0001F078 File Offset: 0x0001D278
		public unsafe int transientPassIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_transientPassIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_transientPassIndex)) = value;
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0001F09C File Offset: 0x0001D29C
		// (set) Token: 0x06000688 RID: 1672 RVA: 0x0001F0C4 File Offset: 0x0001D2C4
		public unsafe int sharedResourceLastFrameUsed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_sharedResourceLastFrameUsed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_sharedResourceLastFrameUsed)) = value;
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0001F0E8 File Offset: 0x0001D2E8
		// (set) Token: 0x0600068A RID: 1674 RVA: 0x0001F11C File Offset: 0x0001D31C
		public unsafe IRenderGraphResourcePool m_Pool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_m_Pool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRenderGraphResourcePool>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IRenderGraphResource.NativeFieldInfoPtr_m_Pool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeFieldInfoPtr_imported;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeFieldInfoPtr_shared;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeFieldInfoPtr_sharedExplicitRelease;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeFieldInfoPtr_requestFallBack;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeFieldInfoPtr_writeCount;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeFieldInfoPtr_cachedHash;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeFieldInfoPtr_transientPassIndex;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeFieldInfoPtr_sharedResourceLastFrameUsed;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeFieldInfoPtr_m_Pool;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Virtual_New_Void_IRenderGraphResourcePool_0;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeMethodInfoPtr_GetName_Public_Virtual_New_String_0;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeMethodInfoPtr_IsCreated_Public_Virtual_New_Boolean_0;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeMethodInfoPtr_IncrementWriteCount_Public_Virtual_New_Void_0;

		// Token: 0x04000497 RID: 1175
		private static readonly IntPtr NativeMethodInfoPtr_NeedsFallBack_Public_Virtual_New_Boolean_0;

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeMethodInfoPtr_CreatePooledGraphicsResource_Public_Virtual_New_Void_0;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeMethodInfoPtr_CreateGraphicsResource_Public_Virtual_New_Void_String_0;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_ReleasePooledGraphicsResource_Public_Virtual_New_Void_Int32_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseGraphicsResource_Public_Virtual_New_Void_0;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeMethodInfoPtr_LogCreation_Public_Virtual_New_Void_RenderGraphLogger_0;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeMethodInfoPtr_LogRelease_Public_Virtual_New_Void_RenderGraphLogger_0;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeMethodInfoPtr_GetSortIndex_Public_Virtual_New_Int32_0;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
