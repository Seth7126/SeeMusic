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
	// Token: 0x02000012 RID: 18
	public class ContextualType : CachedType
	{
		// Token: 0x06000090 RID: 144 RVA: 0x00004B7C File Offset: 0x00002D7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1143707, RefRangeEnd = 1143710, XrefRangeStart = 1143703, XrefRangeEnd = 1143707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ContextualType ForType(Type type, IEnumerable<Attribute> contextAttributes)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contextAttributes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_ForType_Internal_Static_ContextualType_Type_IEnumerable_1_Attribute_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004BF4 File Offset: 0x00002DF4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1143726, RefRangeEnd = 1143731, XrefRangeStart = 1143710, XrefRangeEnd = 1143726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextualType(Type type, IEnumerable<Attribute> contextAttributes, ContextualType parent, ref int nullableFlagsIndex, Il2CppStructArray<byte> nullableFlags, Il2CppReferenceArray<NullableFlagsSource> customAttributeProviders)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualType>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(contextAttributes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parent);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &nullableFlagsIndex;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullableFlags);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(customAttributeProviders);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr__ctor_Internal_Void_Type_IEnumerable_1_Attribute_ContextualType_byref_Int32_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_NullableFlagsSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00004CCC File Offset: 0x00002ECC
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00004D24 File Offset: 0x00002F24
		public unsafe Il2CppReferenceArray<Attribute> ContextAttributes
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_ContextAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_set_ContextAttributes_Private_set_Void_Il2CppReferenceArray_1_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00004D80 File Offset: 0x00002F80
		// (set) Token: 0x06000095 RID: 149 RVA: 0x00004DD0 File Offset: 0x00002FD0
		public unsafe Nullability OriginalNullability
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 536295, RefRangeEnd = 536307, XrefRangeStart = 536295, XrefRangeEnd = 536307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_OriginalNullability_Public_get_Nullability_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_set_OriginalNullability_Private_set_Void_Nullability_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00004E24 File Offset: 0x00003024
		public unsafe override IEnumerable<Attribute> Attributes
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143731, XrefRangeEnd = 1143735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualType.NativeMethodInfoPtr_get_Attributes_Public_Virtual_get_IEnumerable_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Attribute>>(intPtr3) : null;
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004E88 File Offset: 0x00003088
		public new unsafe Il2CppReferenceArray<ContextualType> GenericArguments
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1143752, RefRangeEnd = 1143758, XrefRangeStart = 1143735, XrefRangeEnd = 1143752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_GenericArguments_Public_get_Il2CppReferenceArray_1_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContextualType>>(intPtr3) : null;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00004EE0 File Offset: 0x000030E0
		public unsafe Il2CppReferenceArray<ContextualType> OriginalGenericArguments
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1143775, RefRangeEnd = 1143776, XrefRangeStart = 1143758, XrefRangeEnd = 1143775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_OriginalGenericArguments_Public_get_Il2CppReferenceArray_1_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContextualType>>(intPtr3) : null;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00004F38 File Offset: 0x00003138
		public unsafe ContextualType ElementType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143776, XrefRangeEnd = 1143780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_ElementType_Public_get_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00004F90 File Offset: 0x00003190
		public unsafe ContextualType EnumerableItemType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1143804, RefRangeEnd = 1143805, XrefRangeStart = 1143780, XrefRangeEnd = 1143804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_EnumerableItemType_Public_get_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00004FE8 File Offset: 0x000031E8
		public unsafe ContextualType BaseType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1143817, RefRangeEnd = 1143818, XrefRangeStart = 1143805, XrefRangeEnd = 1143817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_BaseType_Public_get_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr3) : null;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00005040 File Offset: 0x00003240
		public unsafe Nullability Nullability
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1143831, RefRangeEnd = 1143834, XrefRangeStart = 1143818, XrefRangeEnd = 1143831, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_Nullability_Public_get_Nullability_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00005090 File Offset: 0x00003290
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1143834, RefRangeEnd = 1143838, XrefRangeStart = 1143834, XrefRangeEnd = 1143834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetContextAttribute<T>() where T : Attribute
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.MethodInfoStoreGeneric_GetContextAttribute_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000050E0 File Offset: 0x000032E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1143839, RefRangeEnd = 1143841, XrefRangeStart = 1143838, XrefRangeEnd = 1143839, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T GetAttribute<T>()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.MethodInfoStoreGeneric_GetAttribute_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00005130 File Offset: 0x00003330
		public unsafe Il2CppReferenceArray<ContextualPropertyInfo> Properties
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1143860, RefRangeEnd = 1143861, XrefRangeStart = 1143841, XrefRangeEnd = 1143860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_Properties_Public_get_Il2CppReferenceArray_1_ContextualPropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContextualPropertyInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000A0 RID: 160 RVA: 0x00005188 File Offset: 0x00003388
		public unsafe Il2CppReferenceArray<ContextualMethodInfo> Methods
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1143889, RefRangeEnd = 1143890, XrefRangeStart = 1143861, XrefRangeEnd = 1143889, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_get_Methods_Public_get_Il2CppReferenceArray_1_ContextualMethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContextualMethodInfo>>(intPtr3) : null;
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x000051E0 File Offset: 0x000033E0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1143957, RefRangeEnd = 1143958, XrefRangeStart = 1143890, XrefRangeEnd = 1143957, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00005238 File Offset: 0x00003438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143958, XrefRangeEnd = 1143962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override CachedType GetCachedType(Type type, ref int nullableFlagsIndex)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ContextualType.NativeMethodInfoPtr_GetCachedType_Protected_Virtual_CachedType_Type_byref_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<CachedType>(intPtr3) : null;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000052C4 File Offset: 0x000034C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144043, RefRangeEnd = 1144044, XrefRangeStart = 1143962, XrefRangeEnd = 1144043, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeNullableFlagsAndOriginalNullability(ref int nullableFlagsIndex, Il2CppReferenceArray<NullableFlagsSource> customAttributeProviders)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &nullableFlagsIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(customAttributeProviders);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_InitializeNullableFlagsAndOriginalNullability_Private_Void_byref_Int32_Il2CppReferenceArray_1_NullableFlagsSource_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005334 File Offset: 0x00003534
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1144056, RefRangeEnd = 1144057, XrefRangeStart = 1144044, XrefRangeEnd = 1144056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetFlagsFromNullableAttribute(Attribute nullableAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(nullableAttribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_GetFlagsFromNullableAttribute_Private_Il2CppStructArray_1_Byte_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000053A4 File Offset: 0x000035A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1144062, RefRangeEnd = 1144064, XrefRangeStart = 1144057, XrefRangeEnd = 1144062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetFlagsFromCustomAttributeProviders(Il2CppReferenceArray<NullableFlagsSource> customAttributeProviders)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(customAttributeProviders);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr_GetFlagsFromCustomAttributeProviders_Private_Static_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_NullableFlagsSource_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005404 File Offset: 0x00003604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1144064, XrefRangeEnd = 1144095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ContextualPropertyInfo _get_Properties_b__43_0(PropertyInfo property)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(property);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.NativeMethodInfoPtr__get_Properties_b__43_0_Private_ContextualPropertyInfo_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualPropertyInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00005474 File Offset: 0x00003674
		// Note: this type is marked as 'beforefieldinit'.
		static ContextualType()
		{
			Il2CppClassPointerStore<ContextualType>.NativeClassPtr = IL2CPP.GetIl2CppClass("Namotion.Reflection.dll", "Namotion.Reflection", "ContextualType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualType>.NativeClassPtr);
			ContextualType.NativeFieldInfoPtr__emptyNullableFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "_emptyNullableFlags");
			ContextualType.NativeFieldInfoPtr__nullableFlagsIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "_nullableFlagsIndex");
			ContextualType.NativeFieldInfoPtr__nullableFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "_nullableFlags");
			ContextualType.NativeFieldInfoPtr_nullability = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "nullability");
			ContextualType.NativeFieldInfoPtr__methods = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "_methods");
			ContextualType.NativeFieldInfoPtr__properties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "_properties");
			ContextualType.NativeFieldInfoPtr_field_Private_ContextualType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "<Parent>k__BackingField");
			ContextualType.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "<ContextAttributes>k__BackingField");
			ContextualType.NativeFieldInfoPtr_field_Private_Nullability_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "<OriginalNullability>k__BackingField");
			ContextualType.NativeFieldInfoPtr__enumerableItemType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "_enumerableItemType");
			ContextualType.NativeMethodInfoPtr_ForType_Internal_Static_ContextualType_Type_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663361);
			ContextualType.NativeMethodInfoPtr__ctor_Internal_Void_Type_IEnumerable_1_Attribute_ContextualType_byref_Int32_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_NullableFlagsSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663362);
			ContextualType.NativeMethodInfoPtr_get_ContextAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663363);
			ContextualType.NativeMethodInfoPtr_set_ContextAttributes_Private_set_Void_Il2CppReferenceArray_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663364);
			ContextualType.NativeMethodInfoPtr_get_OriginalNullability_Public_get_Nullability_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663365);
			ContextualType.NativeMethodInfoPtr_set_OriginalNullability_Private_set_Void_Nullability_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663366);
			ContextualType.NativeMethodInfoPtr_get_Attributes_Public_Virtual_get_IEnumerable_1_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663367);
			ContextualType.NativeMethodInfoPtr_get_GenericArguments_Public_get_Il2CppReferenceArray_1_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663368);
			ContextualType.NativeMethodInfoPtr_get_OriginalGenericArguments_Public_get_Il2CppReferenceArray_1_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663369);
			ContextualType.NativeMethodInfoPtr_get_ElementType_Public_get_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663370);
			ContextualType.NativeMethodInfoPtr_get_EnumerableItemType_Public_get_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663371);
			ContextualType.NativeMethodInfoPtr_get_BaseType_Public_get_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663372);
			ContextualType.NativeMethodInfoPtr_get_Nullability_Public_get_Nullability_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663373);
			ContextualType.NativeMethodInfoPtr_GetContextAttribute_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663374);
			ContextualType.NativeMethodInfoPtr_GetAttribute_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663375);
			ContextualType.NativeMethodInfoPtr_get_Properties_Public_get_Il2CppReferenceArray_1_ContextualPropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663376);
			ContextualType.NativeMethodInfoPtr_get_Methods_Public_get_Il2CppReferenceArray_1_ContextualMethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663377);
			ContextualType.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663378);
			ContextualType.NativeMethodInfoPtr_GetCachedType_Protected_Virtual_CachedType_Type_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663379);
			ContextualType.NativeMethodInfoPtr_InitializeNullableFlagsAndOriginalNullability_Private_Void_byref_Int32_Il2CppReferenceArray_1_NullableFlagsSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663380);
			ContextualType.NativeMethodInfoPtr_GetFlagsFromNullableAttribute_Private_Il2CppStructArray_1_Byte_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663381);
			ContextualType.NativeMethodInfoPtr_GetFlagsFromCustomAttributeProviders_Private_Static_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_NullableFlagsSource_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663382);
			ContextualType.NativeMethodInfoPtr__get_Properties_b__43_0_Private_ContextualPropertyInfo_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, 100663384);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005738 File Offset: 0x00003938
		public ContextualType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00005744 File Offset: 0x00003944
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000576F File Offset: 0x0000396F
		public unsafe static Il2CppStructArray<byte> _emptyNullableFlags
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ContextualType.NativeFieldInfoPtr__emptyNullableFlags, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ContextualType.NativeFieldInfoPtr__emptyNullableFlags, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00005784 File Offset: 0x00003984
		// (set) Token: 0x060000AC RID: 172 RVA: 0x000057AC File Offset: 0x000039AC
		public unsafe int _nullableFlagsIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__nullableFlagsIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__nullableFlagsIndex)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000057D0 File Offset: 0x000039D0
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00005804 File Offset: 0x00003A04
		public unsafe Il2CppStructArray<byte> _nullableFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__nullableFlags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__nullableFlags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000AF RID: 175 RVA: 0x0000582C File Offset: 0x00003A2C
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00005860 File Offset: 0x00003A60
		public unsafe Nullable<Nullability> nullability
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr_nullability);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<Nullability>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr_nullability), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005888 File Offset: 0x00003A88
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x000058BC File Offset: 0x00003ABC
		public unsafe Il2CppReferenceArray<ContextualMethodInfo> _methods
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__methods);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContextualMethodInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__methods), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x000058E4 File Offset: 0x00003AE4
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00005918 File Offset: 0x00003B18
		public unsafe Il2CppReferenceArray<ContextualPropertyInfo> _properties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__properties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ContextualPropertyInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__properties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00005940 File Offset: 0x00003B40
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00005974 File Offset: 0x00003B74
		public unsafe ContextualType field_Private_ContextualType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr_field_Private_ContextualType_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr_field_Private_ContextualType_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000599C File Offset: 0x00003B9C
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000059D0 File Offset: 0x00003BD0
		public unsafe Il2CppReferenceArray<Attribute> field_Private_Il2CppReferenceArray_1_Attribute_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Attribute_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Attribute>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Attribute_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000059F8 File Offset: 0x00003BF8
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00005A20 File Offset: 0x00003C20
		public unsafe Nullability field_Private_Nullability_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr_field_Private_Nullability_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr_field_Private_Nullability_0)) = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005A44 File Offset: 0x00003C44
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005A78 File Offset: 0x00003C78
		public unsafe ContextualType _enumerableItemType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__enumerableItemType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.NativeFieldInfoPtr__enumerableItemType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr__emptyNullableFlags;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr__nullableFlagsIndex;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr__nullableFlags;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_nullability;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr__methods;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr__properties;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ContextualType_0;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Nullability_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeFieldInfoPtr__enumerableItemType;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_ForType_Internal_Static_ContextualType_Type_IEnumerable_1_Attribute_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Type_IEnumerable_1_Attribute_ContextualType_byref_Int32_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_NullableFlagsSource_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_get_ContextAttributes_Public_get_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_set_ContextAttributes_Private_set_Void_Il2CppReferenceArray_1_Attribute_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalNullability_Public_get_Nullability_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_set_OriginalNullability_Private_set_Void_Nullability_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_get_Attributes_Public_Virtual_get_IEnumerable_1_Attribute_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_get_GenericArguments_Public_get_Il2CppReferenceArray_1_ContextualType_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_get_OriginalGenericArguments_Public_get_Il2CppReferenceArray_1_ContextualType_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_get_ElementType_Public_get_ContextualType_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_get_EnumerableItemType_Public_get_ContextualType_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseType_Public_get_ContextualType_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_get_Nullability_Public_get_Nullability_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_GetContextAttribute_Public_T_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_GetAttribute_Public_T_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Public_get_Il2CppReferenceArray_1_ContextualPropertyInfo_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_get_Methods_Public_get_Il2CppReferenceArray_1_ContextualMethodInfo_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedType_Protected_Virtual_CachedType_Type_byref_Int32_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_InitializeNullableFlagsAndOriginalNullability_Private_Void_byref_Int32_Il2CppReferenceArray_1_NullableFlagsSource_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_GetFlagsFromNullableAttribute_Private_Il2CppStructArray_1_Byte_Attribute_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_GetFlagsFromCustomAttributeProviders_Private_Static_Il2CppStructArray_1_Byte_Il2CppReferenceArray_1_NullableFlagsSource_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr__get_Properties_b__43_0_Private_ContextualPropertyInfo_PropertyInfo_0;

		// Token: 0x02000013 RID: 19
		[ObfuscatedName("Namotion.Reflection.ContextualType/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique : Object
		{
			// Token: 0x060000BD RID: 189 RVA: 0x00005AA0 File Offset: 0x00003CA0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000BE RID: 190 RVA: 0x00005AEC File Offset: 0x00003CEC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143651, XrefRangeEnd = 1143655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_EnumerableItemType_b__31_0(ContextualMethodInfo m)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(m);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__get_EnumerableItemType_b__31_0_Internal_Boolean_ContextualMethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000BF RID: 191 RVA: 0x00005B54 File Offset: 0x00003D54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143655, XrefRangeEnd = 1143687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContextualMethodInfo _get_Methods_b__45_0(MethodInfo method)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__get_Methods_b__45_0_Internal_ContextualMethodInfo_MethodInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualMethodInfo>(intPtr3) : null;
				}
			}

			// Token: 0x060000C0 RID: 192 RVA: 0x00005BC4 File Offset: 0x00003DC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143687, XrefRangeEnd = 1143691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ContextualParameterInfo _get_Methods_b__45_1(ParameterInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__get_Methods_b__45_1_Internal_ContextualParameterInfo_ParameterInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualParameterInfo>(intPtr3) : null;
				}
			}

			// Token: 0x060000C1 RID: 193 RVA: 0x00005C34 File Offset: 0x00003E34
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _ToString_b__50_0(ContextualType a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__ToString_b__50_0_Internal_String_ContextualType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x060000C2 RID: 194 RVA: 0x00005C98 File Offset: 0x00003E98
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143691, XrefRangeEnd = 1143696, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _InitializeNullableFlagsAndOriginalNullability_b__52_0(Attribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__InitializeNullableFlagsAndOriginalNullability_b__52_0_Internal_Boolean_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000C3 RID: 195 RVA: 0x00005D00 File Offset: 0x00003F00
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143696, XrefRangeEnd = 1143701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _InitializeNullableFlagsAndOriginalNullability_b__52_1(Attribute a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__InitializeNullableFlagsAndOriginalNullability_b__52_1_Internal_Boolean_Attribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000C4 RID: 196 RVA: 0x00005D68 File Offset: 0x00003F68
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique()
			{
				Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, "<>9");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, "<>9__31_0");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__45_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, "<>9__45_1");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__45_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, "<>9__45_0");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__50_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, "<>9__50_0");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__52_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, "<>9__52_0");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__52_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, "<>9__52_1");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, 100663386);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__get_EnumerableItemType_b__31_0_Internal_Boolean_ContextualMethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, 100663387);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__get_Methods_b__45_0_Internal_ContextualMethodInfo_MethodInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, 100663388);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__get_Methods_b__45_1_Internal_ContextualParameterInfo_ParameterInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, 100663389);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__ToString_b__50_0_Internal_String_ContextualType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, 100663390);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__InitializeNullableFlagsAndOriginalNullability_b__52_0_Internal_Boolean_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, 100663391);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeMethodInfoPtr__InitializeNullableFlagsAndOriginalNullability_b__52_1_Internal_Boolean_Attribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>.NativeClassPtr, 100663392);
			}

			// Token: 0x060000C5 RID: 197 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700004C RID: 76
			// (get) Token: 0x060000C6 RID: 198 RVA: 0x00005EAC File Offset: 0x000040AC
			// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005ED7 File Offset: 0x000040D7
			public unsafe static ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004D RID: 77
			// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005EEC File Offset: 0x000040EC
			// (set) Token: 0x060000C9 RID: 201 RVA: 0x00005F17 File Offset: 0x00004117
			public unsafe static Func<ContextualMethodInfo, bool> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ContextualMethodInfo, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004E RID: 78
			// (get) Token: 0x060000CA RID: 202 RVA: 0x00005F2C File Offset: 0x0000412C
			// (set) Token: 0x060000CB RID: 203 RVA: 0x00005F57 File Offset: 0x00004157
			public unsafe static Func<ParameterInfo, ContextualParameterInfo> __9__45_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__45_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ParameterInfo, ContextualParameterInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__45_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x060000CC RID: 204 RVA: 0x00005F6C File Offset: 0x0000416C
			// (set) Token: 0x060000CD RID: 205 RVA: 0x00005F97 File Offset: 0x00004197
			public unsafe static Func<MethodInfo, ContextualMethodInfo> __9__45_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__45_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<MethodInfo, ContextualMethodInfo>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__45_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000050 RID: 80
			// (get) Token: 0x060000CE RID: 206 RVA: 0x00005FAC File Offset: 0x000041AC
			// (set) Token: 0x060000CF RID: 207 RVA: 0x00005FD7 File Offset: 0x000041D7
			public unsafe static Func<ContextualType, string> __9__50_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__50_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ContextualType, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__50_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000051 RID: 81
			// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005FEC File Offset: 0x000041EC
			// (set) Token: 0x060000D1 RID: 209 RVA: 0x00006017 File Offset: 0x00004217
			public unsafe static Func<Attribute, bool> __9__52_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__52_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Attribute, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__52_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000052 RID: 82
			// (get) Token: 0x060000D2 RID: 210 RVA: 0x0000602C File Offset: 0x0000422C
			// (set) Token: 0x060000D3 RID: 211 RVA: 0x00006057 File Offset: 0x00004257
			public unsafe static Func<Attribute, bool> __9__52_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__52_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Attribute, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ContextualType.ObjectCompilerGeneratedNPrivateSealedObFu2CoBoPaFu2MeCoUnique.NativeFieldInfoPtr___9__52_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400007F RID: 127
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000080 RID: 128
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x04000081 RID: 129
			private static readonly IntPtr NativeFieldInfoPtr___9__45_1;

			// Token: 0x04000082 RID: 130
			private static readonly IntPtr NativeFieldInfoPtr___9__45_0;

			// Token: 0x04000083 RID: 131
			private static readonly IntPtr NativeFieldInfoPtr___9__50_0;

			// Token: 0x04000084 RID: 132
			private static readonly IntPtr NativeFieldInfoPtr___9__52_0;

			// Token: 0x04000085 RID: 133
			private static readonly IntPtr NativeFieldInfoPtr___9__52_1;

			// Token: 0x04000086 RID: 134
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000087 RID: 135
			private static readonly IntPtr NativeMethodInfoPtr__get_EnumerableItemType_b__31_0_Internal_Boolean_ContextualMethodInfo_0;

			// Token: 0x04000088 RID: 136
			private static readonly IntPtr NativeMethodInfoPtr__get_Methods_b__45_0_Internal_ContextualMethodInfo_MethodInfo_0;

			// Token: 0x04000089 RID: 137
			private static readonly IntPtr NativeMethodInfoPtr__get_Methods_b__45_1_Internal_ContextualParameterInfo_ParameterInfo_0;

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeMethodInfoPtr__ToString_b__50_0_Internal_String_ContextualType_0;

			// Token: 0x0400008B RID: 139
			private static readonly IntPtr NativeMethodInfoPtr__InitializeNullableFlagsAndOriginalNullability_b__52_0_Internal_Boolean_Attribute_0;

			// Token: 0x0400008C RID: 140
			private static readonly IntPtr NativeMethodInfoPtr__InitializeNullableFlagsAndOriginalNullability_b__52_1_Internal_Boolean_Attribute_0;
		}

		// Token: 0x02000014 RID: 20
		[ObfuscatedName("Namotion.Reflection.ContextualType/<>c__DisplayClass43_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique : Object
		{
			// Token: 0x060000D4 RID: 212 RVA: 0x0000606C File Offset: 0x0000426C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000D5 RID: 213 RVA: 0x000060B8 File Offset: 0x000042B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1143701, XrefRangeEnd = 1143703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _get_Properties_b__1(PropertyInfo p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(p);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeMethodInfoPtr__get_Properties_b__1_Internal_Boolean_PropertyInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000D6 RID: 214 RVA: 0x00006120 File Offset: 0x00004320
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique()
			{
				Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ContextualType>.NativeClassPtr, "<>c__DisplayClass43_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique>.NativeClassPtr);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeFieldInfoPtr_property = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique>.NativeClassPtr, "property");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeFieldInfoPtr_genericType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique>.NativeClassPtr, "genericType");
				ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique>.NativeClassPtr, 100663393);
				ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeMethodInfoPtr__get_Properties_b__1_Internal_Boolean_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique>.NativeClassPtr, 100663394);
			}

			// Token: 0x060000D7 RID: 215 RVA: 0x00002BBC File Offset: 0x00000DBC
			public ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000053 RID: 83
			// (get) Token: 0x060000D8 RID: 216 RVA: 0x0000619C File Offset: 0x0000439C
			// (set) Token: 0x060000D9 RID: 217 RVA: 0x000061D0 File Offset: 0x000043D0
			public unsafe PropertyInfo property
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeFieldInfoPtr_property);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeFieldInfoPtr_property), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x060000DA RID: 218 RVA: 0x000061F8 File Offset: 0x000043F8
			// (set) Token: 0x060000DB RID: 219 RVA: 0x0000622C File Offset: 0x0000442C
			public unsafe Type genericType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeFieldInfoPtr_genericType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ContextualType.ObjectCompilerGeneratedNPrivateSealedPrprTygeUnique.NativeFieldInfoPtr_genericType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400008D RID: 141
			private static readonly IntPtr NativeFieldInfoPtr_property;

			// Token: 0x0400008E RID: 142
			private static readonly IntPtr NativeFieldInfoPtr_genericType;

			// Token: 0x0400008F RID: 143
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000090 RID: 144
			private static readonly IntPtr NativeMethodInfoPtr__get_Properties_b__1_Internal_Boolean_PropertyInfo_0;
		}

		// Token: 0x02000015 RID: 21
		private sealed class MethodInfoStoreGeneric_GetContextAttribute_Public_T_0<T>
		{
			// Token: 0x04000091 RID: 145
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ContextualType.NativeMethodInfoPtr_GetContextAttribute_Public_T_0, Il2CppClassPointerStore<ContextualType>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000016 RID: 22
		private sealed class MethodInfoStoreGeneric_GetAttribute_Public_T_0<T>
		{
			// Token: 0x04000092 RID: 146
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ContextualType.NativeMethodInfoPtr_GetAttribute_Public_T_0, Il2CppClassPointerStore<ContextualType>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
