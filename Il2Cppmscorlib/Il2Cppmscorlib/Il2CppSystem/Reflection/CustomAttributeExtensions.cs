using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200061D RID: 1565
	public static class CustomAttributeExtensions : Object
	{
		// Token: 0x060048B3 RID: 18611 RVA: 0x00188998 File Offset: 0x00186B98
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342383, RefRangeEnd = 1342384, XrefRangeStart = 1342382, XrefRangeEnd = 1342383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Attribute GetCustomAttribute(this Assembly element, Type attributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_Assembly_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr3) : null;
		}

		// Token: 0x060048B4 RID: 18612 RVA: 0x00188A10 File Offset: 0x00186C10
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1342385, RefRangeEnd = 1342387, XrefRangeStart = 1342384, XrefRangeEnd = 1342385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Attribute GetCustomAttribute(this MemberInfo element, Type attributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_MemberInfo_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr3) : null;
		}

		// Token: 0x060048B5 RID: 18613 RVA: 0x00188A88 File Offset: 0x00186C88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342388, RefRangeEnd = 1342389, XrefRangeStart = 1342387, XrefRangeEnd = 1342388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Attribute GetCustomAttribute(this ParameterInfo element, Type attributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_ParameterInfo_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr3) : null;
		}

		// Token: 0x060048B6 RID: 18614 RVA: 0x00188B00 File Offset: 0x00186D00
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1342395, RefRangeEnd = 1342398, XrefRangeStart = 1342389, XrefRangeEnd = 1342395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetCustomAttribute<T>(this Assembly element) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_Assembly_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060048B7 RID: 18615 RVA: 0x00188B58 File Offset: 0x00186D58
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1342404, RefRangeEnd = 1342411, XrefRangeStart = 1342398, XrefRangeEnd = 1342404, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetCustomAttribute<T>(this MemberInfo element) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_MemberInfo_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060048B8 RID: 18616 RVA: 0x00188BB0 File Offset: 0x00186DB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342417, RefRangeEnd = 1342418, XrefRangeStart = 1342411, XrefRangeEnd = 1342417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetCustomAttribute<T>(this ParameterInfo element) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_ParameterInfo_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}
		}

		// Token: 0x060048B9 RID: 18617 RVA: 0x00188C08 File Offset: 0x00186E08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342419, RefRangeEnd = 1342420, XrefRangeStart = 1342418, XrefRangeEnd = 1342419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Attribute GetCustomAttribute(this MemberInfo element, Type attributeType, bool inherit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_MemberInfo_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr3) : null;
		}

		// Token: 0x060048BA RID: 18618 RVA: 0x00188C94 File Offset: 0x00186E94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1342421, RefRangeEnd = 1342423, XrefRangeStart = 1342420, XrefRangeEnd = 1342421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Attribute GetCustomAttribute(this ParameterInfo element, Type attributeType, bool inherit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_ParameterInfo_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Attribute>(intPtr3) : null;
		}

		// Token: 0x060048BB RID: 18619 RVA: 0x00188D20 File Offset: 0x00186F20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342429, RefRangeEnd = 1342430, XrefRangeStart = 1342423, XrefRangeEnd = 1342429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetCustomAttribute<T>(this MemberInfo element, bool inherit) where T : Attribute
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_MemberInfo_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060048BC RID: 18620 RVA: 0x00188D88 File Offset: 0x00186F88
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1342436, RefRangeEnd = 1342438, XrefRangeStart = 1342430, XrefRangeEnd = 1342436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T GetCustomAttribute<T>(this ParameterInfo element, bool inherit) where T : Attribute
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_ParameterInfo_Boolean_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x060048BD RID: 18621 RVA: 0x00188DF0 File Offset: 0x00186FF0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342439, RefRangeEnd = 1342440, XrefRangeStart = 1342438, XrefRangeEnd = 1342439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Attribute> GetCustomAttributes(this Assembly element)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_Assembly_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x060048BE RID: 18622 RVA: 0x00188E50 File Offset: 0x00187050
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1342441, RefRangeEnd = 1342445, XrefRangeStart = 1342440, XrefRangeEnd = 1342441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_MemberInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x060048BF RID: 18623 RVA: 0x00188EB0 File Offset: 0x001870B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342446, RefRangeEnd = 1342447, XrefRangeStart = 1342445, XrefRangeEnd = 1342446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Attribute> GetCustomAttributes(this Assembly element, Type attributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_Assembly_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Attribute>>(intPtr3) : null;
		}

		// Token: 0x060048C0 RID: 18624 RVA: 0x00188F28 File Offset: 0x00187128
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342448, RefRangeEnd = 1342449, XrefRangeStart = 1342447, XrefRangeEnd = 1342448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Attribute> GetCustomAttributes(this MemberInfo element, Type attributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_MemberInfo_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Attribute>>(intPtr3) : null;
		}

		// Token: 0x060048C1 RID: 18625 RVA: 0x00188FA0 File Offset: 0x001871A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1342449, XrefRangeEnd = 1342455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<T> GetCustomAttributes<T>(this Assembly element) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.MethodInfoStoreGeneric_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060048C2 RID: 18626 RVA: 0x00189000 File Offset: 0x00187200
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342461, RefRangeEnd = 1342462, XrefRangeStart = 1342455, XrefRangeEnd = 1342461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<T> GetCustomAttributes<T>(this MemberInfo element) where T : Attribute
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.MethodInfoStoreGeneric_GetCustomAttributes_Public_Static_IEnumerable_1_T_MemberInfo_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060048C3 RID: 18627 RVA: 0x00189060 File Offset: 0x00187260
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1342463, RefRangeEnd = 1342464, XrefRangeStart = 1342462, XrefRangeEnd = 1342463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDefined(this MemberInfo element, Type attributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomAttributeExtensions.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_MemberInfo_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060048C4 RID: 18628 RVA: 0x001890D0 File Offset: 0x001872D0
		// Note: this type is marked as 'beforefieldinit'.
		static CustomAttributeExtensions()
		{
			Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "CustomAttributeExtensions");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_Assembly_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673001);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_MemberInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673002);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_ParameterInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673003);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673004);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673005);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673006);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_MemberInfo_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673007);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_ParameterInfo_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673008);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_MemberInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673009);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_ParameterInfo_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673010);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673011);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673012);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_Assembly_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673013);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_MemberInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673014);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673015);
			CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673016);
			CustomAttributeExtensions.NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_MemberInfo_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr, 100673017);
		}

		// Token: 0x060048C5 RID: 18629 RVA: 0x0000215C File Offset: 0x0000035C
		public CustomAttributeExtensions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003CDE RID: 15582
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_Assembly_Type_0;

		// Token: 0x04003CDF RID: 15583
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_MemberInfo_Type_0;

		// Token: 0x04003CE0 RID: 15584
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_ParameterInfo_Type_0;

		// Token: 0x04003CE1 RID: 15585
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_Assembly_0;

		// Token: 0x04003CE2 RID: 15586
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_MemberInfo_0;

		// Token: 0x04003CE3 RID: 15587
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_ParameterInfo_0;

		// Token: 0x04003CE4 RID: 15588
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_MemberInfo_Type_Boolean_0;

		// Token: 0x04003CE5 RID: 15589
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_Attribute_ParameterInfo_Type_Boolean_0;

		// Token: 0x04003CE6 RID: 15590
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_MemberInfo_Boolean_0;

		// Token: 0x04003CE7 RID: 15591
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_ParameterInfo_Boolean_0;

		// Token: 0x04003CE8 RID: 15592
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_Assembly_0;

		// Token: 0x04003CE9 RID: 15593
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_MemberInfo_0;

		// Token: 0x04003CEA RID: 15594
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_Assembly_Type_0;

		// Token: 0x04003CEB RID: 15595
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_Attribute_MemberInfo_Type_0;

		// Token: 0x04003CEC RID: 15596
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0;

		// Token: 0x04003CED RID: 15597
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_MemberInfo_0;

		// Token: 0x04003CEE RID: 15598
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Public_Static_Boolean_MemberInfo_Type_0;

		// Token: 0x0200061E RID: 1566
		private sealed class MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_Assembly_0<T>
		{
			// Token: 0x04003CEF RID: 15599
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_Assembly_0, Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200061F RID: 1567
		private sealed class MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_MemberInfo_0<T>
		{
			// Token: 0x04003CF0 RID: 15600
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_MemberInfo_0, Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000620 RID: 1568
		private sealed class MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_ParameterInfo_0<T>
		{
			// Token: 0x04003CF1 RID: 15601
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_ParameterInfo_0, Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000621 RID: 1569
		private sealed class MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_MemberInfo_Boolean_0<T>
		{
			// Token: 0x04003CF2 RID: 15602
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_MemberInfo_Boolean_0, Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000622 RID: 1570
		private sealed class MethodInfoStoreGeneric_GetCustomAttribute_Public_Static_T_ParameterInfo_Boolean_0<T>
		{
			// Token: 0x04003CF3 RID: 15603
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttribute_Public_Static_T_ParameterInfo_Boolean_0, Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000623 RID: 1571
		private sealed class MethodInfoStoreGeneric_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0<T>
		{
			// Token: 0x04003CF4 RID: 15604
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_Assembly_0, Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000624 RID: 1572
		private sealed class MethodInfoStoreGeneric_GetCustomAttributes_Public_Static_IEnumerable_1_T_MemberInfo_0<T>
		{
			// Token: 0x04003CF5 RID: 15605
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CustomAttributeExtensions.NativeMethodInfoPtr_GetCustomAttributes_Public_Static_IEnumerable_1_T_MemberInfo_0, Il2CppClassPointerStore<CustomAttributeExtensions>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
