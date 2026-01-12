using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Data.Common;
using Il2CppSystem.Runtime.Serialization;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Schema;

namespace Il2CppSystem.Data
{
	// Token: 0x02000090 RID: 144
	[Serializable]
	public sealed class SimpleType : Object
	{
		// Token: 0x06000B7C RID: 2940 RVA: 0x00043E34 File Offset: 0x00042034
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 697560, RefRangeEnd = 697566, XrefRangeStart = 697541, XrefRangeEnd = 697560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SimpleType(string baseType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SimpleType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(baseType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr__ctor_Internal_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x00043E98 File Offset: 0x00042098
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 697597, RefRangeEnd = 697604, XrefRangeStart = 697566, XrefRangeEnd = 697597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SimpleType(XmlSchemaSimpleType node)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SimpleType>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x00043EFC File Offset: 0x000420FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697604, XrefRangeEnd = 697610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void System_Runtime_Serialization_ISerializable_GetObjectData(SerializationInfo info, StreamingContext context)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(context));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x00043F74 File Offset: 0x00042174
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697707, RefRangeEnd = 697709, XrefRangeStart = 697610, XrefRangeEnd = 697707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadTypeValues(XmlSchemaSimpleType node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_LoadTypeValues_Internal_Void_XmlSchemaSimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x00043FD0 File Offset: 0x000421D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697730, RefRangeEnd = 697731, XrefRangeStart = 697709, XrefRangeEnd = 697730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPlainString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_IsPlainString_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000B81 RID: 2945 RVA: 0x00044020 File Offset: 0x00042220
		public unsafe string BaseType
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_get_BaseType_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000B82 RID: 2946 RVA: 0x0004406C File Offset: 0x0004226C
		public unsafe XmlQualifiedName XmlBaseType
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_get_XmlBaseType_Internal_get_XmlQualifiedName_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr3) : null;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000B83 RID: 2947 RVA: 0x000440C4 File Offset: 0x000422C4
		public unsafe string Name
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_get_Name_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00044110 File Offset: 0x00042310
		public unsafe string Namespace
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_get_Namespace_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000B85 RID: 2949 RVA: 0x0004415C File Offset: 0x0004235C
		public unsafe int Length
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000B86 RID: 2950 RVA: 0x000441AC File Offset: 0x000423AC
		// (set) Token: 0x06000B87 RID: 2951 RVA: 0x000441FC File Offset: 0x000423FC
		public unsafe int MaxLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_get_MaxLength_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_set_MaxLength_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00044250 File Offset: 0x00042450
		public unsafe SimpleType BaseSimpleType
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_get_BaseSimpleType_Internal_get_SimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000B89 RID: 2953 RVA: 0x000442A8 File Offset: 0x000424A8
		public unsafe string SimpleTypeQualifiedName
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 697734, RefRangeEnd = 697737, XrefRangeStart = 697731, XrefRangeEnd = 697734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_get_SimpleTypeQualifiedName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B8A RID: 2954 RVA: 0x000442F4 File Offset: 0x000424F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697737, XrefRangeEnd = 697739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string QualifiedName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_QualifiedName_Internal_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B8B RID: 2955 RVA: 0x00044358 File Offset: 0x00042558
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697739, XrefRangeEnd = 697797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe XmlNode ToNode(XmlDocument dc, Hashtable prefixes, bool inRemoting)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(prefixes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inRemoting;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_ToNode_Internal_XmlNode_XmlDocument_Hashtable_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<XmlNode>(intPtr3) : null;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x000443F0 File Offset: 0x000425F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 697797, XrefRangeEnd = 697804, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SimpleType CreateEnumeratedType(string values)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(values);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_CreateEnumeratedType_Internal_Static_SimpleType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x00044450 File Offset: 0x00042650
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697810, RefRangeEnd = 697812, XrefRangeStart = 697804, XrefRangeEnd = 697810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SimpleType CreateByteArrayType(string encoding)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(encoding);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_CreateByteArrayType_Internal_Static_SimpleType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x000444B0 File Offset: 0x000426B0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697818, RefRangeEnd = 697820, XrefRangeStart = 697812, XrefRangeEnd = 697818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SimpleType CreateLimitedStringType(int length)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref length;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_CreateLimitedStringType_Internal_Static_SimpleType_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SimpleType>(intPtr3) : null;
			}
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x0004450C File Offset: 0x0004270C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697833, RefRangeEnd = 697835, XrefRangeStart = 697820, XrefRangeEnd = 697833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static SimpleType CreateSimpleType(StorageType typeCode, Type type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref typeCode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_CreateSimpleType_Internal_Static_SimpleType_StorageType_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SimpleType>(intPtr3) : null;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x00044580 File Offset: 0x00042780
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 697843, RefRangeEnd = 697845, XrefRangeStart = 697835, XrefRangeEnd = 697843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string HasConflictingDefinition(SimpleType otherSimpleType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(otherSimpleType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_HasConflictingDefinition_Internal_String_SimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000445E4 File Offset: 0x000427E4
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 697850, RefRangeEnd = 697856, XrefRangeStart = 697845, XrefRangeEnd = 697850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CanHaveMaxLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_CanHaveMaxLength_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x00044634 File Offset: 0x00042834
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 697865, RefRangeEnd = 697866, XrefRangeStart = 697856, XrefRangeEnd = 697865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConvertToAnnonymousSimpleType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleType.NativeMethodInfoPtr_ConvertToAnnonymousSimpleType_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x00044678 File Offset: 0x00042878
		// Note: this type is marked as 'beforefieldinit'.
		static SimpleType()
		{
			Il2CppClassPointerStore<SimpleType>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "SimpleType");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SimpleType>.NativeClassPtr);
			SimpleType.NativeFieldInfoPtr__baseType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_baseType");
			SimpleType.NativeFieldInfoPtr__baseSimpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_baseSimpleType");
			SimpleType.NativeFieldInfoPtr__xmlBaseType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_xmlBaseType");
			SimpleType.NativeFieldInfoPtr__name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_name");
			SimpleType.NativeFieldInfoPtr__length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_length");
			SimpleType.NativeFieldInfoPtr__minLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_minLength");
			SimpleType.NativeFieldInfoPtr__maxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_maxLength");
			SimpleType.NativeFieldInfoPtr__pattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_pattern");
			SimpleType.NativeFieldInfoPtr__ns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_ns");
			SimpleType.NativeFieldInfoPtr__maxExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_maxExclusive");
			SimpleType.NativeFieldInfoPtr__maxInclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_maxInclusive");
			SimpleType.NativeFieldInfoPtr__minExclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_minExclusive");
			SimpleType.NativeFieldInfoPtr__minInclusive = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_minInclusive");
			SimpleType.NativeFieldInfoPtr__enumeration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, "_enumeration");
			SimpleType.NativeMethodInfoPtr__ctor_Internal_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665072);
			SimpleType.NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665073);
			SimpleType.NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665074);
			SimpleType.NativeMethodInfoPtr_LoadTypeValues_Internal_Void_XmlSchemaSimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665075);
			SimpleType.NativeMethodInfoPtr_IsPlainString_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665076);
			SimpleType.NativeMethodInfoPtr_get_BaseType_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665077);
			SimpleType.NativeMethodInfoPtr_get_XmlBaseType_Internal_get_XmlQualifiedName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665078);
			SimpleType.NativeMethodInfoPtr_get_Name_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665079);
			SimpleType.NativeMethodInfoPtr_get_Namespace_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665080);
			SimpleType.NativeMethodInfoPtr_get_Length_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665081);
			SimpleType.NativeMethodInfoPtr_get_MaxLength_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665082);
			SimpleType.NativeMethodInfoPtr_set_MaxLength_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665083);
			SimpleType.NativeMethodInfoPtr_get_BaseSimpleType_Internal_get_SimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665084);
			SimpleType.NativeMethodInfoPtr_get_SimpleTypeQualifiedName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665085);
			SimpleType.NativeMethodInfoPtr_QualifiedName_Internal_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665086);
			SimpleType.NativeMethodInfoPtr_ToNode_Internal_XmlNode_XmlDocument_Hashtable_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665087);
			SimpleType.NativeMethodInfoPtr_CreateEnumeratedType_Internal_Static_SimpleType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665088);
			SimpleType.NativeMethodInfoPtr_CreateByteArrayType_Internal_Static_SimpleType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665089);
			SimpleType.NativeMethodInfoPtr_CreateLimitedStringType_Internal_Static_SimpleType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665090);
			SimpleType.NativeMethodInfoPtr_CreateSimpleType_Internal_Static_SimpleType_StorageType_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665091);
			SimpleType.NativeMethodInfoPtr_HasConflictingDefinition_Internal_String_SimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665092);
			SimpleType.NativeMethodInfoPtr_CanHaveMaxLength_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665093);
			SimpleType.NativeMethodInfoPtr_ConvertToAnnonymousSimpleType_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleType>.NativeClassPtr, 100665094);
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x000022B0 File Offset: 0x000004B0
		public SimpleType(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x0004498C File Offset: 0x00042B8C
		// (set) Token: 0x06000B96 RID: 2966 RVA: 0x000449B5 File Offset: 0x00042BB5
		public unsafe string _baseType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__baseType);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__baseType), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x000449DC File Offset: 0x00042BDC
		// (set) Token: 0x06000B98 RID: 2968 RVA: 0x00044A10 File Offset: 0x00042C10
		public unsafe SimpleType _baseSimpleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__baseSimpleType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SimpleType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__baseSimpleType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x06000B99 RID: 2969 RVA: 0x00044A38 File Offset: 0x00042C38
		// (set) Token: 0x06000B9A RID: 2970 RVA: 0x00044A6C File Offset: 0x00042C6C
		public unsafe XmlQualifiedName _xmlBaseType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__xmlBaseType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XmlQualifiedName>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__xmlBaseType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x06000B9B RID: 2971 RVA: 0x00044A94 File Offset: 0x00042C94
		// (set) Token: 0x06000B9C RID: 2972 RVA: 0x00044ABD File Offset: 0x00042CBD
		public unsafe string _name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00044AE4 File Offset: 0x00042CE4
		// (set) Token: 0x06000B9E RID: 2974 RVA: 0x00044B0C File Offset: 0x00042D0C
		public unsafe int _length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__length)) = value;
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x06000B9F RID: 2975 RVA: 0x00044B30 File Offset: 0x00042D30
		// (set) Token: 0x06000BA0 RID: 2976 RVA: 0x00044B58 File Offset: 0x00042D58
		public unsafe int _minLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__minLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__minLength)) = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x06000BA1 RID: 2977 RVA: 0x00044B7C File Offset: 0x00042D7C
		// (set) Token: 0x06000BA2 RID: 2978 RVA: 0x00044BA4 File Offset: 0x00042DA4
		public unsafe int _maxLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__maxLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__maxLength)) = value;
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00044BC8 File Offset: 0x00042DC8
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x00044BF1 File Offset: 0x00042DF1
		public unsafe string _pattern
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__pattern);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__pattern), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00044C18 File Offset: 0x00042E18
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x00044C41 File Offset: 0x00042E41
		public unsafe string _ns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__ns);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__ns), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00044C68 File Offset: 0x00042E68
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x00044C91 File Offset: 0x00042E91
		public unsafe string _maxExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__maxExclusive);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__maxExclusive), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00044CB8 File Offset: 0x00042EB8
		// (set) Token: 0x06000BAA RID: 2986 RVA: 0x00044CE1 File Offset: 0x00042EE1
		public unsafe string _maxInclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__maxInclusive);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__maxInclusive), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x00044D08 File Offset: 0x00042F08
		// (set) Token: 0x06000BAC RID: 2988 RVA: 0x00044D31 File Offset: 0x00042F31
		public unsafe string _minExclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__minExclusive);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__minExclusive), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x00044D58 File Offset: 0x00042F58
		// (set) Token: 0x06000BAE RID: 2990 RVA: 0x00044D81 File Offset: 0x00042F81
		public unsafe string _minInclusive
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__minInclusive);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__minInclusive), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000BAF RID: 2991 RVA: 0x00044DA8 File Offset: 0x00042FA8
		// (set) Token: 0x06000BB0 RID: 2992 RVA: 0x00044DD1 File Offset: 0x00042FD1
		public unsafe string _enumeration
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__enumeration);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleType.NativeFieldInfoPtr__enumeration), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000999 RID: 2457
		private static readonly IntPtr NativeFieldInfoPtr__baseType;

		// Token: 0x0400099A RID: 2458
		private static readonly IntPtr NativeFieldInfoPtr__baseSimpleType;

		// Token: 0x0400099B RID: 2459
		private static readonly IntPtr NativeFieldInfoPtr__xmlBaseType;

		// Token: 0x0400099C RID: 2460
		private static readonly IntPtr NativeFieldInfoPtr__name;

		// Token: 0x0400099D RID: 2461
		private static readonly IntPtr NativeFieldInfoPtr__length;

		// Token: 0x0400099E RID: 2462
		private static readonly IntPtr NativeFieldInfoPtr__minLength;

		// Token: 0x0400099F RID: 2463
		private static readonly IntPtr NativeFieldInfoPtr__maxLength;

		// Token: 0x040009A0 RID: 2464
		private static readonly IntPtr NativeFieldInfoPtr__pattern;

		// Token: 0x040009A1 RID: 2465
		private static readonly IntPtr NativeFieldInfoPtr__ns;

		// Token: 0x040009A2 RID: 2466
		private static readonly IntPtr NativeFieldInfoPtr__maxExclusive;

		// Token: 0x040009A3 RID: 2467
		private static readonly IntPtr NativeFieldInfoPtr__maxInclusive;

		// Token: 0x040009A4 RID: 2468
		private static readonly IntPtr NativeFieldInfoPtr__minExclusive;

		// Token: 0x040009A5 RID: 2469
		private static readonly IntPtr NativeFieldInfoPtr__minInclusive;

		// Token: 0x040009A6 RID: 2470
		private static readonly IntPtr NativeFieldInfoPtr__enumeration;

		// Token: 0x040009A7 RID: 2471
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_String_0;

		// Token: 0x040009A8 RID: 2472
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_XmlSchemaSimpleType_0;

		// Token: 0x040009A9 RID: 2473
		private static readonly IntPtr NativeMethodInfoPtr_System_Runtime_Serialization_ISerializable_GetObjectData_Private_Virtual_Final_New_Void_SerializationInfo_StreamingContext_0;

		// Token: 0x040009AA RID: 2474
		private static readonly IntPtr NativeMethodInfoPtr_LoadTypeValues_Internal_Void_XmlSchemaSimpleType_0;

		// Token: 0x040009AB RID: 2475
		private static readonly IntPtr NativeMethodInfoPtr_IsPlainString_Internal_Boolean_0;

		// Token: 0x040009AC RID: 2476
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseType_Internal_get_String_0;

		// Token: 0x040009AD RID: 2477
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlBaseType_Internal_get_XmlQualifiedName_0;

		// Token: 0x040009AE RID: 2478
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Internal_get_String_0;

		// Token: 0x040009AF RID: 2479
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespace_Internal_get_String_0;

		// Token: 0x040009B0 RID: 2480
		private static readonly IntPtr NativeMethodInfoPtr_get_Length_Internal_get_Int32_0;

		// Token: 0x040009B1 RID: 2481
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxLength_Internal_get_Int32_0;

		// Token: 0x040009B2 RID: 2482
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxLength_Internal_set_Void_Int32_0;

		// Token: 0x040009B3 RID: 2483
		private static readonly IntPtr NativeMethodInfoPtr_get_BaseSimpleType_Internal_get_SimpleType_0;

		// Token: 0x040009B4 RID: 2484
		private static readonly IntPtr NativeMethodInfoPtr_get_SimpleTypeQualifiedName_Public_get_String_0;

		// Token: 0x040009B5 RID: 2485
		private static readonly IntPtr NativeMethodInfoPtr_QualifiedName_Internal_String_String_0;

		// Token: 0x040009B6 RID: 2486
		private static readonly IntPtr NativeMethodInfoPtr_ToNode_Internal_XmlNode_XmlDocument_Hashtable_Boolean_0;

		// Token: 0x040009B7 RID: 2487
		private static readonly IntPtr NativeMethodInfoPtr_CreateEnumeratedType_Internal_Static_SimpleType_String_0;

		// Token: 0x040009B8 RID: 2488
		private static readonly IntPtr NativeMethodInfoPtr_CreateByteArrayType_Internal_Static_SimpleType_String_0;

		// Token: 0x040009B9 RID: 2489
		private static readonly IntPtr NativeMethodInfoPtr_CreateLimitedStringType_Internal_Static_SimpleType_Int32_0;

		// Token: 0x040009BA RID: 2490
		private static readonly IntPtr NativeMethodInfoPtr_CreateSimpleType_Internal_Static_SimpleType_StorageType_Type_0;

		// Token: 0x040009BB RID: 2491
		private static readonly IntPtr NativeMethodInfoPtr_HasConflictingDefinition_Internal_String_SimpleType_0;

		// Token: 0x040009BC RID: 2492
		private static readonly IntPtr NativeMethodInfoPtr_CanHaveMaxLength_Internal_Boolean_0;

		// Token: 0x040009BD RID: 2493
		private static readonly IntPtr NativeMethodInfoPtr_ConvertToAnnonymousSimpleType_Internal_Void_0;
	}
}
