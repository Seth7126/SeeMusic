using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace Namotion.Reflection
{
	// Token: 0x02000006 RID: 6
	public class CachedType : Object
	{
		// Token: 0x06000012 RID: 18 RVA: 0x000023F4 File Offset: 0x000005F4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1143204, RefRangeEnd = 1143207, XrefRangeStart = 1143204, XrefRangeEnd = 1143204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static implicit operator Type(CachedType type)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_op_Implicit_Public_Static_Type_CachedType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002454 File Offset: 0x00000654
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CachedType(Type type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CachedType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr__ctor_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000024B8 File Offset: 0x000006B8
		public unsafe Type OriginalType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_get_OriginalType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002510 File Offset: 0x00000710
		public unsafe virtual IEnumerable<Attribute> Attributes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143207, XrefRangeEnd = 1143208, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CachedType.NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_IEnumerable_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002574 File Offset: 0x00000774
		public unsafe string TypeName
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1143210, RefRangeEnd = 1143220, XrefRangeStart = 1143208, XrefRangeEnd = 1143210, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_get_TypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000017 RID: 23 RVA: 0x000025C0 File Offset: 0x000007C0
		public unsafe TypeInfo TypeInfo
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1143223, RefRangeEnd = 1143230, XrefRangeStart = 1143220, XrefRangeEnd = 1143223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_get_TypeInfo_Public_get_TypeInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TypeInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000018 RID: 24 RVA: 0x00002618 File Offset: 0x00000818
		public unsafe Il2CppReferenceArray<Attribute> InheritedAttributes
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 1143243, RefRangeEnd = 1143255, XrefRangeStart = 1143230, XrefRangeEnd = 1143243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_get_InheritedAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002670 File Offset: 0x00000870
		public unsafe Type Type
		{
			[CallerCount(27)]
			[CachedScanResults(RefRangeStart = 1143256, RefRangeEnd = 1143283, XrefRangeStart = 1143255, XrefRangeEnd = 1143256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_get_Type_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000026C8 File Offset: 0x000008C8
		public unsafe bool IsNullableType
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1143284, RefRangeEnd = 1143287, XrefRangeStart = 1143283, XrefRangeEnd = 1143284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_get_IsNullableType_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002718 File Offset: 0x00000918
		public unsafe Il2CppReferenceArray<CachedType> GenericArguments
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143287, XrefRangeEnd = 1143291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_get_GenericArguments_Public_get_Il2CppReferenceArray_1_CachedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<CachedType>>(intPtr3) : null;
			}
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002770 File Offset: 0x00000970
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1143292, RefRangeEnd = 1143295, XrefRangeStart = 1143291, XrefRangeEnd = 1143292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetInheritedAttribute<T>() where T : Attribute
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.MethodInfoStoreGeneric_GetInheritedAttribute_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000027C0 File Offset: 0x000009C0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1143292, RefRangeEnd = 1143295, XrefRangeStart = 1143292, XrefRangeEnd = 1143295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<T> GetInheritedAttributes<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.MethodInfoStoreGeneric_GetInheritedAttributes_Public_IEnumerable_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002818 File Offset: 0x00000A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143295, XrefRangeEnd = 1143339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CachedType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002870 File Offset: 0x00000A70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143339, XrefRangeEnd = 1143343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual CachedType GetCachedType(Type type, ref int nullableFlagsIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nullableFlagsIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CachedType.NativeMethodInfoPtr_GetCachedType_Protected_Virtual_New_CachedType_Type_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CachedType>(intPtr3) : null;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000028FC File Offset: 0x00000AFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143343, XrefRangeEnd = 1143344, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateOriginalGenericArguments()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_UpdateOriginalGenericArguments_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002940 File Offset: 0x00000B40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143344, XrefRangeEnd = 1143388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateOriginalGenericArguments(ref int nullableFlagsIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &nullableFlagsIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.NativeMethodInfoPtr_UpdateOriginalGenericArguments_Protected_Void_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002998 File Offset: 0x00000B98
		// Note: this type is marked as 'beforefieldinit'.
		static CachedType()
		{
			Il2CppClassPointerStore<CachedType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "CachedType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CachedType>.NativeClassPtr);
			CachedType.NativeFieldInfoPtr__type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "_type");
			CachedType.NativeFieldInfoPtr__isNullableType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "_isNullableType");
			CachedType.NativeFieldInfoPtr__typeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "_typeName");
			CachedType.NativeFieldInfoPtr__inheritedAttributes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "_inheritedAttributes");
			CachedType.NativeFieldInfoPtr__genericArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "_genericArguments");
			CachedType.NativeFieldInfoPtr__originalGenericArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "_originalGenericArguments");
			CachedType.NativeFieldInfoPtr__elementType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "_elementType");
			CachedType.NativeFieldInfoPtr_field_Private_Type_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "<OriginalType>k__BackingField");
			CachedType.NativeFieldInfoPtr__typeInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "_typeInfo");
			CachedType.NativeMethodInfoPtr_op_Implicit_Public_Static_Type_CachedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663302);
			CachedType.NativeMethodInfoPtr__ctor_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663303);
			CachedType.NativeMethodInfoPtr_get_OriginalType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663304);
			CachedType.NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663305);
			CachedType.NativeMethodInfoPtr_get_TypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663306);
			CachedType.NativeMethodInfoPtr_get_TypeInfo_Public_get_TypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663307);
			CachedType.NativeMethodInfoPtr_get_InheritedAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663308);
			CachedType.NativeMethodInfoPtr_get_Type_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663309);
			CachedType.NativeMethodInfoPtr_get_IsNullableType_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663310);
			CachedType.NativeMethodInfoPtr_get_GenericArguments_Public_get_Il2CppReferenceArray_1_CachedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663311);
			CachedType.NativeMethodInfoPtr_GetInheritedAttribute_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663312);
			CachedType.NativeMethodInfoPtr_GetInheritedAttributes_Public_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663313);
			CachedType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663314);
			CachedType.NativeMethodInfoPtr_GetCachedType_Protected_Virtual_New_CachedType_Type_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663315);
			CachedType.NativeMethodInfoPtr_UpdateOriginalGenericArguments_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663316);
			CachedType.NativeMethodInfoPtr_UpdateOriginalGenericArguments_Protected_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType>.NativeClassPtr, 100663317);
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002BBC File Offset: 0x00000DBC
		public CachedType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002BC8 File Offset: 0x00000DC8
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002BFC File Offset: 0x00000DFC
		public unsafe Type _type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002C24 File Offset: 0x00000E24
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002C4C File Offset: 0x00000E4C
		public unsafe bool _isNullableType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__isNullableType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__isNullableType)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002C70 File Offset: 0x00000E70
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002C99 File Offset: 0x00000E99
		public unsafe string _typeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__typeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__typeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002CC0 File Offset: 0x00000EC0
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002CF4 File Offset: 0x00000EF4
		public unsafe Il2CppReferenceArray<Attribute> _inheritedAttributes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__inheritedAttributes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__inheritedAttributes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002D1C File Offset: 0x00000F1C
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002D50 File Offset: 0x00000F50
		public unsafe Object _genericArguments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__genericArguments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__genericArguments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002D78 File Offset: 0x00000F78
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002DAC File Offset: 0x00000FAC
		public unsafe Object _originalGenericArguments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__originalGenericArguments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__originalGenericArguments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002DD4 File Offset: 0x00000FD4
		// (set) Token: 0x06000031 RID: 49 RVA: 0x00002E08 File Offset: 0x00001008
		public unsafe Object _elementType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__elementType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__elementType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002E30 File Offset: 0x00001030
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00002E64 File Offset: 0x00001064
		public unsafe Type field_Private_Type_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr_field_Private_Type_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr_field_Private_Type_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000034 RID: 52 RVA: 0x00002E8C File Offset: 0x0000108C
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00002EC0 File Offset: 0x000010C0
		public unsafe TypeInfo _typeInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__typeInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TypeInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CachedType.NativeFieldInfoPtr__typeInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr__type;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr__isNullableType;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr__typeName;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr__inheritedAttributes;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr__genericArguments;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr__originalGenericArguments;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr__elementType;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Type_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr__typeInfo;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Type_CachedType_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalType_Public_get_Type_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_Virtual_New_get_IEnumerable_1_Attribute_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeName_Public_get_String_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_get_TypeInfo_Public_get_TypeInfo_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_get_InheritedAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_get_Type_Public_get_Type_0;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_get_IsNullableType_Public_get_Boolean_0;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeMethodInfoPtr_get_GenericArguments_Public_get_Il2CppReferenceArray_1_CachedType_0;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_GetInheritedAttribute_Public_T_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_GetInheritedAttributes_Public_IEnumerable_1_T_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedType_Protected_Virtual_New_CachedType_Type_byref_Int32_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_UpdateOriginalGenericArguments_Protected_Void_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_UpdateOriginalGenericArguments_Protected_Void_byref_Int32_0;

		// Token: 0x02000007 RID: 7
		[ObfuscatedName("Namotion.Reflection.CachedType/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique : Object
		{
			// Token: 0x06000036 RID: 54 RVA: 0x00002EE8 File Offset: 0x000010E8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000037 RID: 55 RVA: 0x00002F34 File Offset: 0x00001134
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ToString_b__34_0(CachedType a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeMethodInfoPtr__ToString_b__34_0_Internal_String_CachedType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000038 RID: 56 RVA: 0x00002F98 File Offset: 0x00001198
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique()
			{
				Il2CppClassPointerStore<CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CachedType>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique>.NativeClassPtr);
				CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique>.NativeClassPtr, "<>9");
				CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeFieldInfoPtr___9__34_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique>.NativeClassPtr, "<>9__34_0");
				CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique>.NativeClassPtr, 100663319);
				CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeMethodInfoPtr__ToString_b__34_0_Internal_String_CachedType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique>.NativeClassPtr, 100663320);
			}

			// Token: 0x06000039 RID: 57 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000014 RID: 20
			// (get) Token: 0x0600003A RID: 58 RVA: 0x00003014 File Offset: 0x00001214
			// (set) Token: 0x0600003B RID: 59 RVA: 0x0000303F File Offset: 0x0000123F
			public unsafe static CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000015 RID: 21
			// (get) Token: 0x0600003C RID: 60 RVA: 0x00003054 File Offset: 0x00001254
			// (set) Token: 0x0600003D RID: 61 RVA: 0x0000307F File Offset: 0x0000127F
			public unsafe static Func<CachedType, string> __9__34_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeFieldInfoPtr___9__34_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<CachedType, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CachedType.ObjectCompilerGeneratedNPrivateSealedObFu2CaStUnique.NativeFieldInfoPtr___9__34_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000021 RID: 33
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000022 RID: 34
			private static readonly IntPtr NativeFieldInfoPtr___9__34_0;

			// Token: 0x04000023 RID: 35
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000024 RID: 36
			private static readonly IntPtr NativeMethodInfoPtr__ToString_b__34_0_Internal_String_CachedType_0;
		}

		// Token: 0x02000008 RID: 8
		private sealed class MethodInfoStoreGeneric_GetInheritedAttribute_Public_T_0<T>
		{
			// Token: 0x04000025 RID: 37
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CachedType.NativeMethodInfoPtr_GetInheritedAttribute_Public_T_0, Il2CppClassPointerStore<CachedType>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000009 RID: 9
		private sealed class MethodInfoStoreGeneric_GetInheritedAttributes_Public_IEnumerable_1_T_0<T>
		{
			// Token: 0x04000026 RID: 38
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CachedType.NativeMethodInfoPtr_GetInheritedAttributes_Public_IEnumerable_1_T_0, Il2CppClassPointerStore<CachedType>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
