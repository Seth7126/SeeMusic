using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	// Token: 0x02000065 RID: 101
	public class RenderGraphResourcePool<Type> : IRenderGraphResourcePool where Type : class
	{
		// Token: 0x060005B6 RID: 1462 RVA: 0x0001AC5C File Offset: 0x00018E5C
		[CallerCount(0)]
		public unsafe virtual void ReleaseInternalResource(Type res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(Type).IsValueType)
				{
					Type type = res;
					intPtr = ((type is string) ? IL2CPP.ManagedStringToIl2Cpp(type as string) : IL2CPP.Il2CppObjectBaseToPtr(type as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref res;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphResourcePool<Type>.NativeMethodInfoPtr_ReleaseInternalResource_Protected_Abstract_Virtual_New_Void_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0001AD00 File Offset: 0x00018F00
		[CallerCount(0)]
		public unsafe virtual string GetResourceName(Type res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(Type).IsValueType)
				{
					Type type = res;
					intPtr = ((type is string) ? IL2CPP.ManagedStringToIl2Cpp(type as string) : IL2CPP.Il2CppObjectBaseToPtr(type as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref res;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphResourcePool<Type>.NativeMethodInfoPtr_GetResourceName_Protected_Abstract_Virtual_New_String_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return IL2CPP.Il2CppStringToManaged(intPtr2);
			}
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x0001ADAC File Offset: 0x00018FAC
		[CallerCount(0)]
		public unsafe virtual long GetResourceSize(Type res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(Type).IsValueType)
				{
					Type type = res;
					intPtr = ((type is string) ? IL2CPP.ManagedStringToIl2Cpp(type as string) : IL2CPP.Il2CppObjectBaseToPtr(type as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref res;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphResourcePool<Type>.NativeMethodInfoPtr_GetResourceSize_Protected_Abstract_Virtual_New_Int64_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0001AE5C File Offset: 0x0001905C
		[CallerCount(0)]
		public unsafe virtual string GetResourceTypeName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphResourcePool<Type>.NativeMethodInfoPtr_GetResourceTypeName_Protected_Abstract_Virtual_New_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001AEB4 File Offset: 0x000190B4
		[CallerCount(0)]
		public unsafe virtual int GetSortIndex(Type res)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(Type).IsValueType)
				{
					Type type = res;
					intPtr = ((type is string) ? IL2CPP.ManagedStringToIl2Cpp(type as string) : IL2CPP.Il2CppObjectBaseToPtr(type as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref res;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphResourcePool<Type>.NativeMethodInfoPtr_GetSortIndex_Protected_Abstract_Virtual_New_Int32_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0001AF64 File Offset: 0x00019164
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926648, RefRangeEnd = 926650, XrefRangeStart = 926645, XrefRangeEnd = 926648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseResource(int hash, Type resource, int currentFrameIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(Type).IsValueType)
			{
				Type type = resource;
				intPtr = ((type is string) ? IL2CPP.ManagedStringToIl2Cpp(type as string) : IL2CPP.Il2CppObjectBaseToPtr(type as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref resource;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentFrameIndex;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourcePool<Type>.NativeMethodInfoPtr_ReleaseResource_Public_Void_Int32_Type_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0001B024 File Offset: 0x00019224
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926653, RefRangeEnd = 926655, XrefRangeStart = 926650, XrefRangeEnd = 926653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TryGetResource(int hashCode, out Type resource)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hashCode;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			IntPtr intPtr2;
			if (!typeof(Type).IsValueType)
			{
				intPtr = 0;
				intPtr2 = &intPtr;
			}
			else
			{
				intPtr2 = ref resource;
			}
			ptr2 = intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourcePool<Type>.NativeMethodInfoPtr_TryGetResource_Public_Boolean_Int32_byref_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			if (!typeof(Type).IsValueType)
			{
				IntPtr intPtr5 = intPtr;
				resource = ((intPtr5 == 0) ? null : IL2CPP.PointerToValueGeneric<Type>(intPtr5, false, false));
			}
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0001B0EC File Offset: 0x000192EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926655, XrefRangeEnd = 926672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Cleanup()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphResourcePool<Type>.NativeMethodInfoPtr_Cleanup_Public_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0001B13C File Offset: 0x0001933C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926673, RefRangeEnd = 926675, XrefRangeStart = 926672, XrefRangeEnd = 926673, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterFrameAllocation(int hash, Type value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(Type).IsValueType)
			{
				Type type = value;
				intPtr = ((type is string) ? IL2CPP.ManagedStringToIl2Cpp(type as string) : IL2CPP.Il2CppObjectBaseToPtr(type as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourcePool<Type>.NativeMethodInfoPtr_RegisterFrameAllocation_Public_Void_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0001B1E8 File Offset: 0x000193E8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926676, RefRangeEnd = 926678, XrefRangeStart = 926675, XrefRangeEnd = 926676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterFrameAllocation(int hash, Type value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hash;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(Type).IsValueType)
			{
				Type type = value;
				intPtr = ((type is string) ? IL2CPP.ManagedStringToIl2Cpp(type as string) : IL2CPP.Il2CppObjectBaseToPtr(type as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourcePool<Type>.NativeMethodInfoPtr_UnregisterFrameAllocation_Public_Void_Int32_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0001B294 File Offset: 0x00019494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926678, XrefRangeEnd = 926697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void CheckFrameAllocation(bool onException, int frameIndex)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphResourcePool<Type>.NativeMethodInfoPtr_CheckFrameAllocation_Public_Virtual_Void_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001B308 File Offset: 0x00019508
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 926697, XrefRangeEnd = 926764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void LogResources(RenderGraphLogger logger)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(logger);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), RenderGraphResourcePool<Type>.NativeMethodInfoPtr_LogResources_Public_Virtual_Void_RenderGraphLogger_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001B36C File Offset: 0x0001956C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 926764, RefRangeEnd = 926766, XrefRangeStart = 926764, XrefRangeEnd = 926764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldReleaseResource(int lastUsedFrameIndex, int currentFrameIndex)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lastUsedFrameIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentFrameIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourcePool<Type>.NativeMethodInfoPtr_ShouldReleaseResource_Protected_Static_Boolean_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001B3D4 File Offset: 0x000195D4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 926781, RefRangeEnd = 926785, XrefRangeStart = 926766, XrefRangeEnd = 926781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderGraphResourcePool()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourcePool<Type>.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001B420 File Offset: 0x00019620
		// Note: this type is marked as 'beforefieldinit'.
		static RenderGraphResourcePool()
		{
			Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Experimental.Rendering.RenderGraphModule", "RenderGraphResourcePool`1"))).MakeGenericType(new Il2CppReferenceArray<global::Il2CppSystem.Type>(new global::Il2CppSystem.Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Type>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr);
			RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_ResourcePool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, "m_ResourcePool");
			RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_RemoveList = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, "m_RemoveList");
			RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_FrameAllocatedResources = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, "m_FrameAllocatedResources");
			RenderGraphResourcePool<Type>.NativeFieldInfoPtr_s_CurrentFrameIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, "s_CurrentFrameIndex");
			RenderGraphResourcePool<Type>.NativeFieldInfoPtr_kStaleResourceLifetime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, "kStaleResourceLifetime");
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_ReleaseInternalResource_Protected_Abstract_Virtual_New_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663816);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_GetResourceName_Protected_Abstract_Virtual_New_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663817);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_GetResourceSize_Protected_Abstract_Virtual_New_Int64_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663818);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_GetResourceTypeName_Protected_Abstract_Virtual_New_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663819);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_GetSortIndex_Protected_Abstract_Virtual_New_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663820);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_ReleaseResource_Public_Void_Int32_Type_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663821);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_TryGetResource_Public_Boolean_Int32_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663822);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_Cleanup_Public_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663823);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_RegisterFrameAllocation_Public_Void_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663824);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_UnregisterFrameAllocation_Public_Void_Int32_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663825);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_CheckFrameAllocation_Public_Virtual_Void_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663826);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_LogResources_Public_Virtual_Void_RenderGraphLogger_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663827);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr_ShouldReleaseResource_Protected_Static_Boolean_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663828);
			RenderGraphResourcePool<Type>.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, 100663829);
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0001B607 File Offset: 0x00019807
		public RenderGraphResourcePool(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0001B610 File Offset: 0x00019810
		// (set) Token: 0x060005C7 RID: 1479 RVA: 0x0001B644 File Offset: 0x00019844
		public unsafe Dictionary<int, SortedList<int, ValueTuple<Type, int>>> m_ResourcePool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_ResourcePool);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, SortedList<int, ValueTuple<Type, int>>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_ResourcePool), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0001B66C File Offset: 0x0001986C
		// (set) Token: 0x060005C9 RID: 1481 RVA: 0x0001B6A0 File Offset: 0x000198A0
		public unsafe List<int> m_RemoveList
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_RemoveList);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_RemoveList), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0001B6C8 File Offset: 0x000198C8
		// (set) Token: 0x060005CB RID: 1483 RVA: 0x0001B6FC File Offset: 0x000198FC
		public unsafe List<ValueTuple<int, Type>> m_FrameAllocatedResources
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_FrameAllocatedResources);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ValueTuple<int, Type>>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_m_FrameAllocatedResources), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0001B724 File Offset: 0x00019924
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x0001B742 File Offset: 0x00019942
		public unsafe static int s_CurrentFrameIndex
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_s_CurrentFrameIndex, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_s_CurrentFrameIndex, (void*)(&value));
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0001B754 File Offset: 0x00019954
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0001B772 File Offset: 0x00019972
		public unsafe static int kStaleResourceLifetime
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_kStaleResourceLifetime, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RenderGraphResourcePool<Type>.NativeFieldInfoPtr_kStaleResourceLifetime, (void*)(&value));
			}
		}

		// Token: 0x04000401 RID: 1025
		private static readonly IntPtr NativeFieldInfoPtr_m_ResourcePool;

		// Token: 0x04000402 RID: 1026
		private static readonly IntPtr NativeFieldInfoPtr_m_RemoveList;

		// Token: 0x04000403 RID: 1027
		private static readonly IntPtr NativeFieldInfoPtr_m_FrameAllocatedResources;

		// Token: 0x04000404 RID: 1028
		private static readonly IntPtr NativeFieldInfoPtr_s_CurrentFrameIndex;

		// Token: 0x04000405 RID: 1029
		private static readonly IntPtr NativeFieldInfoPtr_kStaleResourceLifetime;

		// Token: 0x04000406 RID: 1030
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseInternalResource_Protected_Abstract_Virtual_New_Void_Type_0;

		// Token: 0x04000407 RID: 1031
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceName_Protected_Abstract_Virtual_New_String_Type_0;

		// Token: 0x04000408 RID: 1032
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceSize_Protected_Abstract_Virtual_New_Int64_Type_0;

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeMethodInfoPtr_GetResourceTypeName_Protected_Abstract_Virtual_New_String_0;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeMethodInfoPtr_GetSortIndex_Protected_Abstract_Virtual_New_Int32_Type_0;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseResource_Public_Void_Int32_Type_Int32_0;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeMethodInfoPtr_TryGetResource_Public_Boolean_Int32_byref_Type_0;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_Cleanup_Public_Virtual_Void_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_RegisterFrameAllocation_Public_Void_Int32_Type_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterFrameAllocation_Public_Void_Int32_Type_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_CheckFrameAllocation_Public_Virtual_Void_Boolean_Int32_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_LogResources_Public_Virtual_Void_RenderGraphLogger_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_ShouldReleaseResource_Protected_Static_Boolean_Int32_Int32_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000066 RID: 102
		public sealed class ResourceLogInfo : ValueType
		{
			// Token: 0x060005D0 RID: 1488 RVA: 0x0001B784 File Offset: 0x00019984
			// Note: this type is marked as 'beforefieldinit'.
			static ResourceLogInfo()
			{
				Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ResourceLogInfo>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, "ResourceLogInfo"))).MakeGenericType(new Il2CppReferenceArray<global::Il2CppSystem.Type>(new global::Il2CppSystem.Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Type>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ResourceLogInfo>.NativeClassPtr);
				RenderGraphResourcePool<Type>.ResourceLogInfo.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ResourceLogInfo>.NativeClassPtr, "name");
				RenderGraphResourcePool<Type>.ResourceLogInfo.NativeFieldInfoPtr_size = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ResourceLogInfo>.NativeClassPtr, "size");
			}

			// Token: 0x060005D1 RID: 1489 RVA: 0x0000415B File Offset: 0x0000235B
			public ResourceLogInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060005D2 RID: 1490 RVA: 0x0001B812 File Offset: 0x00019A12
			public ResourceLogInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ResourceLogInfo>.NativeClassPtr))
			{
			}

			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x060005D3 RID: 1491 RVA: 0x0001B824 File Offset: 0x00019A24
			// (set) Token: 0x060005D4 RID: 1492 RVA: 0x0001B84D File Offset: 0x00019A4D
			public unsafe string name
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.ResourceLogInfo.NativeFieldInfoPtr_name);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.ResourceLogInfo.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x060005D5 RID: 1493 RVA: 0x0001B874 File Offset: 0x00019A74
			// (set) Token: 0x060005D6 RID: 1494 RVA: 0x0001B89C File Offset: 0x00019A9C
			public unsafe long size
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.ResourceLogInfo.NativeFieldInfoPtr_size);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RenderGraphResourcePool<Type>.ResourceLogInfo.NativeFieldInfoPtr_size)) = value;
				}
			}

			// Token: 0x04000414 RID: 1044
			private static readonly IntPtr NativeFieldInfoPtr_name;

			// Token: 0x04000415 RID: 1045
			private static readonly IntPtr NativeFieldInfoPtr_size;
		}

		// Token: 0x02000067 RID: 103
		[ObfuscatedName("UnityEngine.Experimental.Rendering.RenderGraphModule.RenderGraphResourcePool`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique : Object
		{
			// Token: 0x060005D7 RID: 1495 RVA: 0x0001B8C0 File Offset: 0x00019AC0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D8 RID: 1496 RVA: 0x0001B90C File Offset: 0x00019B0C
			[CallerCount(0)]
			public unsafe int _LogResources_b__17_0(RenderGraphResourcePool<Type>.ResourceLogInfo a, RenderGraphResourcePool<Type>.ResourceLogInfo b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(a));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(b));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeMethodInfoPtr__LogResources_b__17_0_Internal_Int32_ResourceLogInfo_Type_ResourceLogInfo_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005D9 RID: 1497 RVA: 0x0001B998 File Offset: 0x00019B98
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique()
			{
				Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<RenderGraphResourcePool<Type>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<global::Il2CppSystem.Type>(new global::Il2CppSystem.Type[] { global::Il2CppSystem.Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<Type>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique>.NativeClassPtr);
				RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique>.NativeClassPtr, "<>9");
				RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique>.NativeClassPtr, "<>9__17_0");
				RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique>.NativeClassPtr, 100663831);
				RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeMethodInfoPtr__LogResources_b__17_0_Internal_Int32_ResourceLogInfo_Type_ResourceLogInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique>.NativeClassPtr, 100663832);
			}

			// Token: 0x060005DA RID: 1498 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001B8 RID: 440
			// (get) Token: 0x060005DB RID: 1499 RVA: 0x0001BA50 File Offset: 0x00019C50
			// (set) Token: 0x060005DC RID: 1500 RVA: 0x0001BA7B File Offset: 0x00019C7B
			public unsafe static RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001B9 RID: 441
			// (get) Token: 0x060005DD RID: 1501 RVA: 0x0001BA90 File Offset: 0x00019C90
			// (set) Token: 0x060005DE RID: 1502 RVA: 0x0001BABB File Offset: 0x00019CBB
			public unsafe static Comparison<RenderGraphResourcePool<Type>.ResourceLogInfo> __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<RenderGraphResourcePool<Type>.ResourceLogInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(RenderGraphResourcePool<Type>.ObjectCompilerGeneratedNPrivateSealed1TyCoRe1Ty1Unique.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000416 RID: 1046
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000417 RID: 1047
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x04000418 RID: 1048
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000419 RID: 1049
			private static readonly IntPtr NativeMethodInfoPtr__LogResources_b__17_0_Internal_Int32_ResourceLogInfo_Type_ResourceLogInfo_Type_0;
		}
	}
}
