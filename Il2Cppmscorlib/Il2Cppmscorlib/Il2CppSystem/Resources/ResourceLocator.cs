using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Resources
{
	// Token: 0x020005D3 RID: 1491
	public sealed class ResourceLocator : ValueType
	{
		// Token: 0x06004582 RID: 17794 RVA: 0x00175D1C File Offset: 0x00173F1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceLocator(int dataPos, Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dataPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06004583 RID: 17795 RVA: 0x00175D98 File Offset: 0x00173F98
		public unsafe int DataPosition
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_get_DataPosition_Internal_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06004584 RID: 17796 RVA: 0x00175DF0 File Offset: 0x00173FF0
		// (set) Token: 0x06004585 RID: 17797 RVA: 0x00175E4C File Offset: 0x0017404C
		public unsafe Object Value
		{
			[CallerCount(88)]
			[CachedScanResults(RefRangeStart = 71226, RefRangeEnd = 71314, XrefRangeStart = 71226, XrefRangeEnd = 71314, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_get_Value_Internal_get_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 71319, RefRangeEnd = 71322, XrefRangeStart = 71319, XrefRangeEnd = 71322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_set_Value_Internal_set_Void_Object_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06004586 RID: 17798 RVA: 0x00175EAC File Offset: 0x001740AC
		[CallerCount(0)]
		public unsafe static bool CanCache(ResourceTypeCode value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceLocator.NativeMethodInfoPtr_CanCache_Internal_Static_Boolean_ResourceTypeCode_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06004587 RID: 17799 RVA: 0x00175F00 File Offset: 0x00174100
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceLocator()
		{
			Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Resources", "ResourceLocator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr);
			ResourceLocator.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_value");
			ResourceLocator.NativeFieldInfoPtr__dataPos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, "_dataPos");
			ResourceLocator.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100672457);
			ResourceLocator.NativeMethodInfoPtr_get_DataPosition_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100672458);
			ResourceLocator.NativeMethodInfoPtr_get_Value_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100672459);
			ResourceLocator.NativeMethodInfoPtr_set_Value_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100672460);
			ResourceLocator.NativeMethodInfoPtr_CanCache_Internal_Static_Boolean_ResourceTypeCode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr, 100672461);
		}

		// Token: 0x06004588 RID: 17800 RVA: 0x00007B0B File Offset: 0x00005D0B
		public ResourceLocator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06004589 RID: 17801 RVA: 0x00175FBC File Offset: 0x001741BC
		public ResourceLocator()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceLocator>.NativeClassPtr))
		{
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x00175FD0 File Offset: 0x001741D0
		// (set) Token: 0x0600458B RID: 17803 RVA: 0x00176004 File Offset: 0x00174204
		public unsafe Object _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x0600458C RID: 17804 RVA: 0x0017602C File Offset: 0x0017422C
		// (set) Token: 0x0600458D RID: 17805 RVA: 0x00176054 File Offset: 0x00174254
		public unsafe int _dataPos
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__dataPos);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceLocator.NativeFieldInfoPtr__dataPos)) = value;
			}
		}

		// Token: 0x040039BA RID: 14778
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x040039BB RID: 14779
		private static readonly IntPtr NativeFieldInfoPtr__dataPos;

		// Token: 0x040039BC RID: 14780
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Object_0;

		// Token: 0x040039BD RID: 14781
		private static readonly IntPtr NativeMethodInfoPtr_get_DataPosition_Internal_get_Int32_0;

		// Token: 0x040039BE RID: 14782
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Internal_get_Object_0;

		// Token: 0x040039BF RID: 14783
		private static readonly IntPtr NativeMethodInfoPtr_set_Value_Internal_set_Void_Object_0;

		// Token: 0x040039C0 RID: 14784
		private static readonly IntPtr NativeMethodInfoPtr_CanCache_Internal_Static_Boolean_ResourceTypeCode_0;
	}
}
