using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Il2CppSystem
{
	// Token: 0x0200020F RID: 527
	public static class MonoCustomAttrs : Object
	{
		// Token: 0x06001A12 RID: 6674 RVA: 0x0009E2E8 File Offset: 0x0009C4E8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1283965, RefRangeEnd = 1283968, XrefRangeStart = 1283959, XrefRangeEnd = 1283965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsUserCattrProvider(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_IsUserCattrProvider_Private_Static_Boolean_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x0009E340 File Offset: 0x0009C540
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283968, XrefRangeEnd = 1283969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Attribute> GetCustomAttributesInternal(ICustomAttributeProvider obj, Type attributeType, bool pseudoAttrs)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pseudoAttrs;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesInternal_Internal_Static_Il2CppReferenceArray_1_Attribute_ICustomAttributeProvider_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x0009E3CC File Offset: 0x0009C5CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1284017, RefRangeEnd = 1284019, XrefRangeStart = 1283969, XrefRangeEnd = 1284017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Object> GetPseudoCustomAttributes(ICustomAttributeProvider obj, Type attributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x0009E444 File Offset: 0x0009C644
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1284019, XrefRangeEnd = 1284035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Object> GetPseudoCustomAttributes(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetPseudoCustomAttributes_Private_Static_Il2CppReferenceArray_1_Object_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06001A16 RID: 6678 RVA: 0x0009E4A4 File Offset: 0x0009C6A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1284054, RefRangeEnd = 1284056, XrefRangeStart = 1284035, XrefRangeEnd = 1284054, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Object> GetCustomAttributesBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritedOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesBase_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06001A17 RID: 6679 RVA: 0x0009E530 File Offset: 0x0009C730
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1284162, RefRangeEnd = 1284176, XrefRangeStart = 1284056, XrefRangeEnd = 1284162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Object> GetCustomAttributes(ICustomAttributeProvider obj, Type attributeType, bool inherit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x0009E5BC File Offset: 0x0009C7BC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1284187, RefRangeEnd = 1284195, XrefRangeStart = 1284176, XrefRangeEnd = 1284187, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Object> GetCustomAttributes(ICustomAttributeProvider obj, bool inherit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr3) : null;
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x0009E630 File Offset: 0x0009C830
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1284195, XrefRangeEnd = 1284196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<CustomAttributeData> GetCustomAttributesDataInternal(ICustomAttributeProvider obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesDataInternal_Private_Static_Il2CppReferenceArray_1_CustomAttributeData_ICustomAttributeProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CustomAttributeData>>(intPtr3) : null;
			}
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x0009E690 File Offset: 0x0009C890
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1284216, RefRangeEnd = 1284226, XrefRangeStart = 1284196, XrefRangeEnd = 1284216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj, bool inherit = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesData_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeData>>(intPtr3) : null;
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x0009E704 File Offset: 0x0009C904
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1284271, RefRangeEnd = 1284272, XrefRangeStart = 1284226, XrefRangeEnd = 1284271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<CustomAttributeData> GetCustomAttributesData(ICustomAttributeProvider obj, Type attributeType, bool inherit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesData_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeData>>(intPtr3) : null;
		}

		// Token: 0x06001A1C RID: 6684 RVA: 0x0009E790 File Offset: 0x0009C990
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1284297, RefRangeEnd = 1284299, XrefRangeStart = 1284272, XrefRangeEnd = 1284297, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IList<CustomAttributeData> GetCustomAttributesDataBase(ICustomAttributeProvider obj, Type attributeType, bool inheritedOnly)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritedOnly;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesDataBase_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IList<CustomAttributeData>>(intPtr3) : null;
		}

		// Token: 0x06001A1D RID: 6685 RVA: 0x0009E81C File Offset: 0x0009CA1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1284361, RefRangeEnd = 1284362, XrefRangeStart = 1284299, XrefRangeEnd = 1284361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<CustomAttributeData> GetPseudoCustomAttributesData(ICustomAttributeProvider obj, Type attributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Static_Il2CppReferenceArray_1_CustomAttributeData_ICustomAttributeProvider_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CustomAttributeData>>(intPtr3) : null;
		}

		// Token: 0x06001A1E RID: 6686 RVA: 0x0009E894 File Offset: 0x0009CA94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1284362, XrefRangeEnd = 1284392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<CustomAttributeData> GetPseudoCustomAttributesData(Type type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetPseudoCustomAttributesData_Private_Static_Il2CppReferenceArray_1_CustomAttributeData_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CustomAttributeData>>(intPtr3) : null;
			}
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x0009E8F4 File Offset: 0x0009CAF4
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1284415, RefRangeEnd = 1284426, XrefRangeStart = 1284392, XrefRangeEnd = 1284415, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDefined(ICustomAttributeProvider obj, Type attributeType, bool inherit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inherit;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_IsDefined_Internal_Static_Boolean_ICustomAttributeProvider_Type_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x0009E978 File Offset: 0x0009CB78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1284426, XrefRangeEnd = 1284427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDefinedInternal(ICustomAttributeProvider obj, Type AttributeType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(AttributeType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_IsDefinedInternal_Internal_Static_Boolean_ICustomAttributeProvider_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x0009E9E8 File Offset: 0x0009CBE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1284443, RefRangeEnd = 1284444, XrefRangeStart = 1284427, XrefRangeEnd = 1284443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PropertyInfo GetBasePropertyDefinition(RuntimePropertyInfo property)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetBasePropertyDefinition_Private_Static_PropertyInfo_RuntimePropertyInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x0009EA48 File Offset: 0x0009CC48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1284444, XrefRangeEnd = 1284457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventInfo GetBaseEventDefinition(RuntimeEventInfo evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetBaseEventDefinition_Private_Static_EventInfo_RuntimeEventInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06001A23 RID: 6691 RVA: 0x0009EAA8 File Offset: 0x0009CCA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1284478, RefRangeEnd = 1284481, XrefRangeStart = 1284457, XrefRangeEnd = 1284478, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ICustomAttributeProvider GetBase(ICustomAttributeProvider obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_GetBase_Private_Static_ICustomAttributeProvider_ICustomAttributeProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomAttributeProvider>(intPtr3) : null;
			}
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x0009EB08 File Offset: 0x0009CD08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1284508, RefRangeEnd = 1284509, XrefRangeStart = 1284481, XrefRangeEnd = 1284508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AttributeUsageAttribute RetrieveAttributeUsageNoCache(Type attributeType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_RetrieveAttributeUsageNoCache_Private_Static_AttributeUsageAttribute_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeUsageAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x0009EB68 File Offset: 0x0009CD68
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1284542, RefRangeEnd = 1284546, XrefRangeStart = 1284509, XrefRangeEnd = 1284542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static AttributeUsageAttribute RetrieveAttributeUsage(Type attributeType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(attributeType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.NativeMethodInfoPtr_RetrieveAttributeUsage_Private_Static_AttributeUsageAttribute_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeUsageAttribute>(intPtr3) : null;
			}
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x0009EBC8 File Offset: 0x0009CDC8
		// Note: this type is marked as 'beforefieldinit'.
		static MonoCustomAttrs()
		{
			Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MonoCustomAttrs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr);
			MonoCustomAttrs.NativeFieldInfoPtr_corlib = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, "corlib");
			MonoCustomAttrs.NativeFieldInfoPtr_usage_cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, "usage_cache");
			MonoCustomAttrs.NativeFieldInfoPtr_DefaultAttributeUsage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, "DefaultAttributeUsage");
			MonoCustomAttrs.NativeMethodInfoPtr_IsUserCattrProvider_Private_Static_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667362);
			MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesInternal_Internal_Static_Il2CppReferenceArray_1_Attribute_ICustomAttributeProvider_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667363);
			MonoCustomAttrs.NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667364);
			MonoCustomAttrs.NativeMethodInfoPtr_GetPseudoCustomAttributes_Private_Static_Il2CppReferenceArray_1_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667365);
			MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesBase_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667366);
			MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667367);
			MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667368);
			MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesDataInternal_Private_Static_Il2CppReferenceArray_1_CustomAttributeData_ICustomAttributeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667369);
			MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesData_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667370);
			MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesData_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667371);
			MonoCustomAttrs.NativeMethodInfoPtr_GetCustomAttributesDataBase_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667372);
			MonoCustomAttrs.NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Static_Il2CppReferenceArray_1_CustomAttributeData_ICustomAttributeProvider_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667373);
			MonoCustomAttrs.NativeMethodInfoPtr_GetPseudoCustomAttributesData_Private_Static_Il2CppReferenceArray_1_CustomAttributeData_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667374);
			MonoCustomAttrs.NativeMethodInfoPtr_IsDefined_Internal_Static_Boolean_ICustomAttributeProvider_Type_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667375);
			MonoCustomAttrs.NativeMethodInfoPtr_IsDefinedInternal_Internal_Static_Boolean_ICustomAttributeProvider_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667376);
			MonoCustomAttrs.NativeMethodInfoPtr_GetBasePropertyDefinition_Private_Static_PropertyInfo_RuntimePropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667377);
			MonoCustomAttrs.NativeMethodInfoPtr_GetBaseEventDefinition_Private_Static_EventInfo_RuntimeEventInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667378);
			MonoCustomAttrs.NativeMethodInfoPtr_GetBase_Private_Static_ICustomAttributeProvider_ICustomAttributeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667379);
			MonoCustomAttrs.NativeMethodInfoPtr_RetrieveAttributeUsageNoCache_Private_Static_AttributeUsageAttribute_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667380);
			MonoCustomAttrs.NativeMethodInfoPtr_RetrieveAttributeUsage_Private_Static_AttributeUsageAttribute_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, 100667381);
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x0000215C File Offset: 0x0000035C
		public MonoCustomAttrs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x06001A28 RID: 6696 RVA: 0x0009EDC4 File Offset: 0x0009CFC4
		// (set) Token: 0x06001A29 RID: 6697 RVA: 0x0009EDEF File Offset: 0x0009CFEF
		public unsafe static Assembly corlib
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoCustomAttrs.NativeFieldInfoPtr_corlib, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoCustomAttrs.NativeFieldInfoPtr_corlib, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x06001A2A RID: 6698 RVA: 0x0009EE04 File Offset: 0x0009D004
		// (set) Token: 0x06001A2B RID: 6699 RVA: 0x0009EE2F File Offset: 0x0009D02F
		public unsafe static Dictionary<Type, AttributeUsageAttribute> usage_cache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoCustomAttrs.NativeFieldInfoPtr_usage_cache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, AttributeUsageAttribute>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoCustomAttrs.NativeFieldInfoPtr_usage_cache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x0009EE44 File Offset: 0x0009D044
		// (set) Token: 0x06001A2D RID: 6701 RVA: 0x0009EE6F File Offset: 0x0009D06F
		public unsafe static AttributeUsageAttribute DefaultAttributeUsage
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MonoCustomAttrs.NativeFieldInfoPtr_DefaultAttributeUsage, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AttributeUsageAttribute>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MonoCustomAttrs.NativeFieldInfoPtr_DefaultAttributeUsage, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400181C RID: 6172
		private static readonly IntPtr NativeFieldInfoPtr_corlib;

		// Token: 0x0400181D RID: 6173
		private static readonly IntPtr NativeFieldInfoPtr_usage_cache;

		// Token: 0x0400181E RID: 6174
		private static readonly IntPtr NativeFieldInfoPtr_DefaultAttributeUsage;

		// Token: 0x0400181F RID: 6175
		private static readonly IntPtr NativeMethodInfoPtr_IsUserCattrProvider_Private_Static_Boolean_Object_0;

		// Token: 0x04001820 RID: 6176
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributesInternal_Internal_Static_Il2CppReferenceArray_1_Attribute_ICustomAttributeProvider_Type_Boolean_0;

		// Token: 0x04001821 RID: 6177
		private static readonly IntPtr NativeMethodInfoPtr_GetPseudoCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_0;

		// Token: 0x04001822 RID: 6178
		private static readonly IntPtr NativeMethodInfoPtr_GetPseudoCustomAttributes_Private_Static_Il2CppReferenceArray_1_Object_Type_0;

		// Token: 0x04001823 RID: 6179
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributesBase_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_Boolean_0;

		// Token: 0x04001824 RID: 6180
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Type_Boolean_0;

		// Token: 0x04001825 RID: 6181
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributes_Internal_Static_Il2CppReferenceArray_1_Object_ICustomAttributeProvider_Boolean_0;

		// Token: 0x04001826 RID: 6182
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributesDataInternal_Private_Static_Il2CppReferenceArray_1_CustomAttributeData_ICustomAttributeProvider_0;

		// Token: 0x04001827 RID: 6183
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributesData_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Boolean_0;

		// Token: 0x04001828 RID: 6184
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributesData_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Type_Boolean_0;

		// Token: 0x04001829 RID: 6185
		private static readonly IntPtr NativeMethodInfoPtr_GetCustomAttributesDataBase_Internal_Static_IList_1_CustomAttributeData_ICustomAttributeProvider_Type_Boolean_0;

		// Token: 0x0400182A RID: 6186
		private static readonly IntPtr NativeMethodInfoPtr_GetPseudoCustomAttributesData_Internal_Static_Il2CppReferenceArray_1_CustomAttributeData_ICustomAttributeProvider_Type_0;

		// Token: 0x0400182B RID: 6187
		private static readonly IntPtr NativeMethodInfoPtr_GetPseudoCustomAttributesData_Private_Static_Il2CppReferenceArray_1_CustomAttributeData_Type_0;

		// Token: 0x0400182C RID: 6188
		private static readonly IntPtr NativeMethodInfoPtr_IsDefined_Internal_Static_Boolean_ICustomAttributeProvider_Type_Boolean_0;

		// Token: 0x0400182D RID: 6189
		private static readonly IntPtr NativeMethodInfoPtr_IsDefinedInternal_Internal_Static_Boolean_ICustomAttributeProvider_Type_0;

		// Token: 0x0400182E RID: 6190
		private static readonly IntPtr NativeMethodInfoPtr_GetBasePropertyDefinition_Private_Static_PropertyInfo_RuntimePropertyInfo_0;

		// Token: 0x0400182F RID: 6191
		private static readonly IntPtr NativeMethodInfoPtr_GetBaseEventDefinition_Private_Static_EventInfo_RuntimeEventInfo_0;

		// Token: 0x04001830 RID: 6192
		private static readonly IntPtr NativeMethodInfoPtr_GetBase_Private_Static_ICustomAttributeProvider_ICustomAttributeProvider_0;

		// Token: 0x04001831 RID: 6193
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveAttributeUsageNoCache_Private_Static_AttributeUsageAttribute_Type_0;

		// Token: 0x04001832 RID: 6194
		private static readonly IntPtr NativeMethodInfoPtr_RetrieveAttributeUsage_Private_Static_AttributeUsageAttribute_Type_0;

		// Token: 0x02000210 RID: 528
		public class AttributeInfo : Object
		{
			// Token: 0x06001A2E RID: 6702 RVA: 0x0009EE84 File Offset: 0x0009D084
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1283958, XrefRangeEnd = 1283959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe AttributeInfo(AttributeUsageAttribute usage, int inheritanceLevel)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoCustomAttrs.AttributeInfo>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(usage);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inheritanceLevel;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.AttributeInfo.NativeMethodInfoPtr__ctor_Public_Void_AttributeUsageAttribute_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170004BB RID: 1211
			// (get) Token: 0x06001A2F RID: 6703 RVA: 0x0009EEFC File Offset: 0x0009D0FC
			public unsafe AttributeUsageAttribute Usage
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.AttributeInfo.NativeMethodInfoPtr_get_Usage_Public_get_AttributeUsageAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<AttributeUsageAttribute>(intPtr3) : null;
				}
			}

			// Token: 0x170004BC RID: 1212
			// (get) Token: 0x06001A30 RID: 6704 RVA: 0x0009EF54 File Offset: 0x0009D154
			public unsafe int InheritanceLevel
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoCustomAttrs.AttributeInfo.NativeMethodInfoPtr_get_InheritanceLevel_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001A31 RID: 6705 RVA: 0x0009EFA4 File Offset: 0x0009D1A4
			// Note: this type is marked as 'beforefieldinit'.
			static AttributeInfo()
			{
				Il2CppClassPointerStore<MonoCustomAttrs.AttributeInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MonoCustomAttrs>.NativeClassPtr, "AttributeInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoCustomAttrs.AttributeInfo>.NativeClassPtr);
				MonoCustomAttrs.AttributeInfo.NativeFieldInfoPtr__usage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoCustomAttrs.AttributeInfo>.NativeClassPtr, "_usage");
				MonoCustomAttrs.AttributeInfo.NativeFieldInfoPtr__inheritanceLevel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MonoCustomAttrs.AttributeInfo>.NativeClassPtr, "_inheritanceLevel");
				MonoCustomAttrs.AttributeInfo.NativeMethodInfoPtr__ctor_Public_Void_AttributeUsageAttribute_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs.AttributeInfo>.NativeClassPtr, 100667383);
				MonoCustomAttrs.AttributeInfo.NativeMethodInfoPtr_get_Usage_Public_get_AttributeUsageAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs.AttributeInfo>.NativeClassPtr, 100667384);
				MonoCustomAttrs.AttributeInfo.NativeMethodInfoPtr_get_InheritanceLevel_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoCustomAttrs.AttributeInfo>.NativeClassPtr, 100667385);
			}

			// Token: 0x06001A32 RID: 6706 RVA: 0x0000215C File Offset: 0x0000035C
			public AttributeInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170004B9 RID: 1209
			// (get) Token: 0x06001A33 RID: 6707 RVA: 0x0009F034 File Offset: 0x0009D234
			// (set) Token: 0x06001A34 RID: 6708 RVA: 0x0009F068 File Offset: 0x0009D268
			public unsafe AttributeUsageAttribute _usage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoCustomAttrs.AttributeInfo.NativeFieldInfoPtr__usage);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AttributeUsageAttribute>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoCustomAttrs.AttributeInfo.NativeFieldInfoPtr__usage), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170004BA RID: 1210
			// (get) Token: 0x06001A35 RID: 6709 RVA: 0x0009F090 File Offset: 0x0009D290
			// (set) Token: 0x06001A36 RID: 6710 RVA: 0x0009F0B8 File Offset: 0x0009D2B8
			public unsafe int _inheritanceLevel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoCustomAttrs.AttributeInfo.NativeFieldInfoPtr__inheritanceLevel);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MonoCustomAttrs.AttributeInfo.NativeFieldInfoPtr__inheritanceLevel)) = value;
				}
			}

			// Token: 0x04001833 RID: 6195
			private static readonly IntPtr NativeFieldInfoPtr__usage;

			// Token: 0x04001834 RID: 6196
			private static readonly IntPtr NativeFieldInfoPtr__inheritanceLevel;

			// Token: 0x04001835 RID: 6197
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_AttributeUsageAttribute_Int32_0;

			// Token: 0x04001836 RID: 6198
			private static readonly IntPtr NativeMethodInfoPtr_get_Usage_Public_get_AttributeUsageAttribute_0;

			// Token: 0x04001837 RID: 6199
			private static readonly IntPtr NativeMethodInfoPtr_get_InheritanceLevel_Public_get_Int32_0;
		}
	}
}
