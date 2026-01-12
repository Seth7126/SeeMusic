using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020002E8 RID: 744
	public class UxmlEnumeration : UxmlTypeRestriction
	{
		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x060026BF RID: 9919 RVA: 0x000B6D0C File Offset: 0x000B4F0C
		// (set) Token: 0x060026C0 RID: 9920 RVA: 0x000B6D64 File Offset: 0x000B4F64
		public unsafe IEnumerable<string> values
		{
			[CallerCount(169)]
			[CachedScanResults(RefRangeStart = 621782, RefRangeEnd = 621951, XrefRangeStart = 621782, XrefRangeEnd = 621951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlEnumeration.NativeMethodInfoPtr_get_values_Public_get_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 663691, RefRangeEnd = 663692, XrefRangeStart = 663687, XrefRangeEnd = 663691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlEnumeration.NativeMethodInfoPtr_set_values_Public_set_Void_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060026C1 RID: 9921 RVA: 0x000B6DC0 File Offset: 0x000B4FC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 663692, XrefRangeEnd = 663710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(UxmlTypeRestriction other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UxmlEnumeration.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_UxmlTypeRestriction_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060026C2 RID: 9922 RVA: 0x000B6E34 File Offset: 0x000B5034
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 663719, RefRangeEnd = 663720, XrefRangeStart = 663710, XrefRangeEnd = 663719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UxmlEnumeration()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UxmlEnumeration>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UxmlEnumeration.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060026C3 RID: 9923 RVA: 0x000B6E80 File Offset: 0x000B5080
		// Note: this type is marked as 'beforefieldinit'.
		static UxmlEnumeration()
		{
			Il2CppClassPointerStore<UxmlEnumeration>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "UxmlEnumeration");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UxmlEnumeration>.NativeClassPtr);
			UxmlEnumeration.NativeFieldInfoPtr_m_Values = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UxmlEnumeration>.NativeClassPtr, "m_Values");
			UxmlEnumeration.NativeMethodInfoPtr_get_values_Public_get_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumeration>.NativeClassPtr, 100667834);
			UxmlEnumeration.NativeMethodInfoPtr_set_values_Public_set_Void_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumeration>.NativeClassPtr, 100667835);
			UxmlEnumeration.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_UxmlTypeRestriction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumeration>.NativeClassPtr, 100667836);
			UxmlEnumeration.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UxmlEnumeration>.NativeClassPtr, 100667837);
		}

		// Token: 0x060026C4 RID: 9924 RVA: 0x000B6F14 File Offset: 0x000B5114
		public UxmlEnumeration(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x060026C5 RID: 9925 RVA: 0x000B6F20 File Offset: 0x000B5120
		// (set) Token: 0x060026C6 RID: 9926 RVA: 0x000B6F54 File Offset: 0x000B5154
		public unsafe List<string> m_Values
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlEnumeration.NativeFieldInfoPtr_m_Values);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UxmlEnumeration.NativeFieldInfoPtr_m_Values), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04001B15 RID: 6933
		private static readonly IntPtr NativeFieldInfoPtr_m_Values;

		// Token: 0x04001B16 RID: 6934
		private static readonly IntPtr NativeMethodInfoPtr_get_values_Public_get_IEnumerable_1_String_0;

		// Token: 0x04001B17 RID: 6935
		private static readonly IntPtr NativeMethodInfoPtr_set_values_Public_set_Void_IEnumerable_1_String_0;

		// Token: 0x04001B18 RID: 6936
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_UxmlTypeRestriction_0;

		// Token: 0x04001B19 RID: 6937
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
