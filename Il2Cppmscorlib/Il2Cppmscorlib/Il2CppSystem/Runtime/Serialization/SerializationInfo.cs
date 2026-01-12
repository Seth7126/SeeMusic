using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Runtime.Serialization
{
	// Token: 0x020004D6 RID: 1238
	public sealed class SerializationInfo : Object
	{
		// Token: 0x06003BFC RID: 15356 RVA: 0x0014A74C File Offset: 0x0014894C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1328444, RefRangeEnd = 1328448, XrefRangeStart = 1328443, XrefRangeEnd = 1328444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationInfo(Type type, IFormatterConverter converter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr__ctor_Public_Void_Type_IFormatterConverter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x0014A7C8 File Offset: 0x001489C8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1328472, RefRangeEnd = 1328474, XrefRangeStart = 1328448, XrefRangeEnd = 1328472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationInfo(Type type, IFormatterConverter converter, bool requireSameTokenInPartialTrust)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(converter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref requireSameTokenInPartialTrust;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr__ctor_Public_Void_Type_IFormatterConverter_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06003BFE RID: 15358 RVA: 0x0014A858 File Offset: 0x00148A58
		public unsafe string FullTypeName
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 125568, RefRangeEnd = 125569, XrefRangeStart = 125568, XrefRangeEnd = 125569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_get_FullTypeName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06003BFF RID: 15359 RVA: 0x0014A8A4 File Offset: 0x00148AA4
		public unsafe string AssemblyName
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_get_AssemblyName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x0014A8F0 File Offset: 0x00148AF0
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1328494, RefRangeEnd = 1328507, XrefRangeStart = 1328474, XrefRangeEnd = 1328494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetType(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_SetType_Public_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x0014A94C File Offset: 0x00148B4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328507, XrefRangeEnd = 1328508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool Compare(Il2CppStructArray<byte> a, Il2CppStructArray<byte> b)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_Compare_Private_Static_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x0014A9BC File Offset: 0x00148BBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328508, XrefRangeEnd = 1328525, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DemandForUnsafeAssemblyNameAssignments(string originalAssemblyName, string newAssemblyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(originalAssemblyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newAssemblyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_DemandForUnsafeAssemblyNameAssignments_Internal_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C03 RID: 15363 RVA: 0x0014AA20 File Offset: 0x00148C20
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1328542, RefRangeEnd = 1328545, XrefRangeStart = 1328525, XrefRangeEnd = 1328542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAssemblyNameAssignmentSafe(string originalAssemblyName, string newAssemblyName)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(originalAssemblyName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(newAssemblyName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_IsAssemblyNameAssignmentSafe_Internal_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06003C04 RID: 15364 RVA: 0x0014AA90 File Offset: 0x00148C90
		public unsafe int MemberCount
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 124166, RefRangeEnd = 124167, XrefRangeStart = 124166, XrefRangeEnd = 124167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_get_MemberCount_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06003C05 RID: 15365 RVA: 0x0014AAE0 File Offset: 0x00148CE0
		public unsafe Type ObjectType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06003C06 RID: 15366 RVA: 0x0014AB38 File Offset: 0x00148D38
		public unsafe bool IsFullTypeNameSetExplicit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_get_IsFullTypeNameSetExplicit_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06003C07 RID: 15367 RVA: 0x0014AB88 File Offset: 0x00148D88
		public unsafe bool IsAssemblyNameSetExplicit
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_get_IsAssemblyNameSetExplicit_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x0014ABD8 File Offset: 0x00148DD8
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 1328552, RefRangeEnd = 1328572, XrefRangeStart = 1328545, XrefRangeEnd = 1328552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializationInfoEnumerator GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetEnumerator_Public_SerializationInfoEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SerializationInfoEnumerator>(intPtr3) : null;
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x0014AC30 File Offset: 0x00148E30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1328572, XrefRangeEnd = 1328587, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ExpandArrays()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_ExpandArrays_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x0014AC74 File Offset: 0x00148E74
		[CallerCount(83)]
		[CachedScanResults(RefRangeStart = 1328602, RefRangeEnd = 1328685, XrefRangeStart = 1328587, XrefRangeEnd = 1328602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, Object value, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x0014AD00 File Offset: 0x00148F00
		[CallerCount(149)]
		[CachedScanResults(RefRangeStart = 1328689, RefRangeEnd = 1328838, XrefRangeStart = 1328685, XrefRangeEnd = 1328689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C0C RID: 15372 RVA: 0x0014AD74 File Offset: 0x00148F74
		[CallerCount(27)]
		[CachedScanResults(RefRangeStart = 1328848, RefRangeEnd = 1328875, XrefRangeStart = 1328838, XrefRangeEnd = 1328848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C0D RID: 15373 RVA: 0x0014ADE0 File Offset: 0x00148FE0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1328885, RefRangeEnd = 1328888, XrefRangeStart = 1328875, XrefRangeEnd = 1328885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, byte value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x0014AE4C File Offset: 0x0014904C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1328898, RefRangeEnd = 1328899, XrefRangeStart = 1328888, XrefRangeEnd = 1328898, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, short value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C0F RID: 15375 RVA: 0x0014AEB8 File Offset: 0x001490B8
		[CallerCount(42)]
		[CachedScanResults(RefRangeStart = 1328909, RefRangeEnd = 1328951, XrefRangeStart = 1328899, XrefRangeEnd = 1328909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x0014AF24 File Offset: 0x00149124
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1328961, RefRangeEnd = 1328969, XrefRangeStart = 1328951, XrefRangeEnd = 1328961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, long value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x0014AF90 File Offset: 0x00149190
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1328979, RefRangeEnd = 1328981, XrefRangeStart = 1328969, XrefRangeEnd = 1328979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, ulong value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_UInt64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x0014AFFC File Offset: 0x001491FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1328991, RefRangeEnd = 1328992, XrefRangeStart = 1328981, XrefRangeEnd = 1328991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x0014B068 File Offset: 0x00149268
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1329002, RefRangeEnd = 1329006, XrefRangeStart = 1328992, XrefRangeEnd = 1329002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValue(string name, DateTime value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_DateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C14 RID: 15380 RVA: 0x0014B0D4 File Offset: 0x001492D4
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 1329033, RefRangeEnd = 1329064, XrefRangeStart = 1329006, XrefRangeEnd = 1329033, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddValueInternal(string name, Object value, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_AddValueInternal_Internal_Void_String_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C15 RID: 15381 RVA: 0x0014B160 File Offset: 0x00149360
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329071, RefRangeEnd = 1329072, XrefRangeStart = 1329064, XrefRangeEnd = 1329071, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateValue(string name, Object value, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_UpdateValue_Internal_Void_String_Object_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003C16 RID: 15382 RVA: 0x0014B1EC File Offset: 0x001493EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329072, XrefRangeEnd = 1329075, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FindElement(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_FindElement_Private_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003C17 RID: 15383 RVA: 0x0014B254 File Offset: 0x00149454
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1329079, RefRangeEnd = 1329085, XrefRangeStart = 1329075, XrefRangeEnd = 1329079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetElement(string name, out Type foundType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetElement_Private_Object_String_byref_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			foundType = ((intPtr4 == 0) ? null : new Type(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
		}

		// Token: 0x06003C18 RID: 15384 RVA: 0x0014B2F0 File Offset: 0x001494F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1329085, XrefRangeEnd = 1329089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetElementNoThrow(string name, out Type foundType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetElementNoThrow_Private_Object_String_byref_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			foundType = ((intPtr4 == 0) ? null : new Type(intPtr4));
			IntPtr intPtr5 = intPtr2;
			return (intPtr5 != 0) ? Il2CppObjectPool.Get<Object>(intPtr5) : null;
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x0014B38C File Offset: 0x0014958C
		[CallerCount(121)]
		[CachedScanResults(RefRangeStart = 1329099, RefRangeEnd = 1329220, XrefRangeStart = 1329089, XrefRangeEnd = 1329099, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetValue(string name, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetValue_Public_Object_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x0014B414 File Offset: 0x00149614
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 1329227, RefRangeEnd = 1329236, XrefRangeStart = 1329220, XrefRangeEnd = 1329227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetValueNoThrow(string name, Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(type);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetValueNoThrow_Internal_Object_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x0014B49C File Offset: 0x0014969C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1329247, RefRangeEnd = 1329266, XrefRangeStart = 1329236, XrefRangeEnd = 1329247, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetBoolean(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetBoolean_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x0014B504 File Offset: 0x00149704
		[CallerCount(31)]
		[CachedScanResults(RefRangeStart = 1329277, RefRangeEnd = 1329308, XrefRangeStart = 1329266, XrefRangeEnd = 1329277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetInt32(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetInt32_Public_Int32_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x0014B56C File Offset: 0x0014976C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1329319, RefRangeEnd = 1329326, XrefRangeStart = 1329308, XrefRangeEnd = 1329319, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe long GetInt64(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetInt64_Public_Int64_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003C1E RID: 15390 RVA: 0x0014B5D4 File Offset: 0x001497D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1329337, RefRangeEnd = 1329338, XrefRangeStart = 1329326, XrefRangeEnd = 1329337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetSingle(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetSingle_Public_Single_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06003C1F RID: 15391 RVA: 0x0014B63C File Offset: 0x0014983C
		[CallerCount(80)]
		[CachedScanResults(RefRangeStart = 1329349, RefRangeEnd = 1329429, XrefRangeStart = 1329338, XrefRangeEnd = 1329349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetString(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializationInfo.NativeMethodInfoPtr_GetString_Public_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x0014B6A0 File Offset: 0x001498A0
		// Note: this type is marked as 'beforefieldinit'.
		static SerializationInfo()
		{
			Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization", "SerializationInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr);
			SerializationInfo.NativeFieldInfoPtr_defaultSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "defaultSize");
			SerializationInfo.NativeFieldInfoPtr_s_mscorlibAssemblySimpleName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "s_mscorlibAssemblySimpleName");
			SerializationInfo.NativeFieldInfoPtr_s_mscorlibFileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "s_mscorlibFileName");
			SerializationInfo.NativeFieldInfoPtr_m_members = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "m_members");
			SerializationInfo.NativeFieldInfoPtr_m_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "m_data");
			SerializationInfo.NativeFieldInfoPtr_m_types = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "m_types");
			SerializationInfo.NativeFieldInfoPtr_m_nameToIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "m_nameToIndex");
			SerializationInfo.NativeFieldInfoPtr_m_currMember = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "m_currMember");
			SerializationInfo.NativeFieldInfoPtr_m_converter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "m_converter");
			SerializationInfo.NativeFieldInfoPtr_m_fullTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "m_fullTypeName");
			SerializationInfo.NativeFieldInfoPtr_m_assemName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "m_assemName");
			SerializationInfo.NativeFieldInfoPtr_objectType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "objectType");
			SerializationInfo.NativeFieldInfoPtr_isFullTypeNameSetExplicit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "isFullTypeNameSetExplicit");
			SerializationInfo.NativeFieldInfoPtr_isAssemblyNameSetExplicit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "isAssemblyNameSetExplicit");
			SerializationInfo.NativeFieldInfoPtr_requireSameTokenInPartialTrust = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, "requireSameTokenInPartialTrust");
			SerializationInfo.NativeMethodInfoPtr__ctor_Public_Void_Type_IFormatterConverter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671569);
			SerializationInfo.NativeMethodInfoPtr__ctor_Public_Void_Type_IFormatterConverter_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671570);
			SerializationInfo.NativeMethodInfoPtr_get_FullTypeName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671571);
			SerializationInfo.NativeMethodInfoPtr_get_AssemblyName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671572);
			SerializationInfo.NativeMethodInfoPtr_SetType_Public_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671573);
			SerializationInfo.NativeMethodInfoPtr_Compare_Private_Static_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671574);
			SerializationInfo.NativeMethodInfoPtr_DemandForUnsafeAssemblyNameAssignments_Internal_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671575);
			SerializationInfo.NativeMethodInfoPtr_IsAssemblyNameAssignmentSafe_Internal_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671576);
			SerializationInfo.NativeMethodInfoPtr_get_MemberCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671577);
			SerializationInfo.NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671578);
			SerializationInfo.NativeMethodInfoPtr_get_IsFullTypeNameSetExplicit_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671579);
			SerializationInfo.NativeMethodInfoPtr_get_IsAssemblyNameSetExplicit_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671580);
			SerializationInfo.NativeMethodInfoPtr_GetEnumerator_Public_SerializationInfoEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671581);
			SerializationInfo.NativeMethodInfoPtr_ExpandArrays_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671582);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671583);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671584);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671585);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671586);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671587);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671588);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671589);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671590);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671591);
			SerializationInfo.NativeMethodInfoPtr_AddValue_Public_Void_String_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671592);
			SerializationInfo.NativeMethodInfoPtr_AddValueInternal_Internal_Void_String_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671593);
			SerializationInfo.NativeMethodInfoPtr_UpdateValue_Internal_Void_String_Object_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671594);
			SerializationInfo.NativeMethodInfoPtr_FindElement_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671595);
			SerializationInfo.NativeMethodInfoPtr_GetElement_Private_Object_String_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671596);
			SerializationInfo.NativeMethodInfoPtr_GetElementNoThrow_Private_Object_String_byref_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671597);
			SerializationInfo.NativeMethodInfoPtr_GetValue_Public_Object_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671598);
			SerializationInfo.NativeMethodInfoPtr_GetValueNoThrow_Internal_Object_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671599);
			SerializationInfo.NativeMethodInfoPtr_GetBoolean_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671600);
			SerializationInfo.NativeMethodInfoPtr_GetInt32_Public_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671601);
			SerializationInfo.NativeMethodInfoPtr_GetInt64_Public_Int64_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671602);
			SerializationInfo.NativeMethodInfoPtr_GetSingle_Public_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671603);
			SerializationInfo.NativeMethodInfoPtr_GetString_Public_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializationInfo>.NativeClassPtr, 100671604);
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x0000215C File Offset: 0x0000035C
		public SerializationInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06003C22 RID: 15394 RVA: 0x0014BACC File Offset: 0x00149CCC
		// (set) Token: 0x06003C23 RID: 15395 RVA: 0x0014BAEA File Offset: 0x00149CEA
		public unsafe static int defaultSize
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(SerializationInfo.NativeFieldInfoPtr_defaultSize, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SerializationInfo.NativeFieldInfoPtr_defaultSize, (void*)(&value));
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06003C24 RID: 15396 RVA: 0x0014BAFC File Offset: 0x00149CFC
		// (set) Token: 0x06003C25 RID: 15397 RVA: 0x0014BB1C File Offset: 0x00149D1C
		public unsafe static string s_mscorlibAssemblySimpleName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SerializationInfo.NativeFieldInfoPtr_s_mscorlibAssemblySimpleName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SerializationInfo.NativeFieldInfoPtr_s_mscorlibAssemblySimpleName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06003C26 RID: 15398 RVA: 0x0014BB34 File Offset: 0x00149D34
		// (set) Token: 0x06003C27 RID: 15399 RVA: 0x0014BB54 File Offset: 0x00149D54
		public unsafe static string s_mscorlibFileName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SerializationInfo.NativeFieldInfoPtr_s_mscorlibFileName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SerializationInfo.NativeFieldInfoPtr_s_mscorlibFileName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06003C28 RID: 15400 RVA: 0x0014BB6C File Offset: 0x00149D6C
		// (set) Token: 0x06003C29 RID: 15401 RVA: 0x0014BBA0 File Offset: 0x00149DA0
		public unsafe Il2CppStringArray m_members
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_members);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_members), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x06003C2A RID: 15402 RVA: 0x0014BBC8 File Offset: 0x00149DC8
		// (set) Token: 0x06003C2B RID: 15403 RVA: 0x0014BBFC File Offset: 0x00149DFC
		public unsafe Il2CppReferenceArray<Object> m_data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x06003C2C RID: 15404 RVA: 0x0014BC24 File Offset: 0x00149E24
		// (set) Token: 0x06003C2D RID: 15405 RVA: 0x0014BC58 File Offset: 0x00149E58
		public unsafe Il2CppReferenceArray<Type> m_types
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_types);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Type>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_types), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x06003C2E RID: 15406 RVA: 0x0014BC80 File Offset: 0x00149E80
		// (set) Token: 0x06003C2F RID: 15407 RVA: 0x0014BCB4 File Offset: 0x00149EB4
		public unsafe Dictionary<string, int> m_nameToIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_nameToIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_nameToIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06003C30 RID: 15408 RVA: 0x0014BCDC File Offset: 0x00149EDC
		// (set) Token: 0x06003C31 RID: 15409 RVA: 0x0014BD04 File Offset: 0x00149F04
		public unsafe int m_currMember
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_currMember);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_currMember)) = value;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06003C32 RID: 15410 RVA: 0x0014BD28 File Offset: 0x00149F28
		// (set) Token: 0x06003C33 RID: 15411 RVA: 0x0014BD5C File Offset: 0x00149F5C
		public unsafe IFormatterConverter m_converter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_converter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IFormatterConverter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_converter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06003C34 RID: 15412 RVA: 0x0014BD84 File Offset: 0x00149F84
		// (set) Token: 0x06003C35 RID: 15413 RVA: 0x0014BDAD File Offset: 0x00149FAD
		public unsafe string m_fullTypeName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_fullTypeName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_fullTypeName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06003C36 RID: 15414 RVA: 0x0014BDD4 File Offset: 0x00149FD4
		// (set) Token: 0x06003C37 RID: 15415 RVA: 0x0014BDFD File Offset: 0x00149FFD
		public unsafe string m_assemName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_assemName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_m_assemName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06003C38 RID: 15416 RVA: 0x0014BE24 File Offset: 0x0014A024
		// (set) Token: 0x06003C39 RID: 15417 RVA: 0x0014BE58 File Offset: 0x0014A058
		public unsafe Type objectType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_objectType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_objectType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06003C3A RID: 15418 RVA: 0x0014BE80 File Offset: 0x0014A080
		// (set) Token: 0x06003C3B RID: 15419 RVA: 0x0014BEA8 File Offset: 0x0014A0A8
		public unsafe bool isFullTypeNameSetExplicit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_isFullTypeNameSetExplicit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_isFullTypeNameSetExplicit)) = value;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06003C3C RID: 15420 RVA: 0x0014BECC File Offset: 0x0014A0CC
		// (set) Token: 0x06003C3D RID: 15421 RVA: 0x0014BEF4 File Offset: 0x0014A0F4
		public unsafe bool isAssemblyNameSetExplicit
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_isAssemblyNameSetExplicit);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_isAssemblyNameSetExplicit)) = value;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x06003C3E RID: 15422 RVA: 0x0014BF18 File Offset: 0x0014A118
		// (set) Token: 0x06003C3F RID: 15423 RVA: 0x0014BF40 File Offset: 0x0014A140
		public unsafe bool requireSameTokenInPartialTrust
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_requireSameTokenInPartialTrust);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SerializationInfo.NativeFieldInfoPtr_requireSameTokenInPartialTrust)) = value;
			}
		}

		// Token: 0x040032BD RID: 12989
		private static readonly IntPtr NativeFieldInfoPtr_defaultSize;

		// Token: 0x040032BE RID: 12990
		private static readonly IntPtr NativeFieldInfoPtr_s_mscorlibAssemblySimpleName;

		// Token: 0x040032BF RID: 12991
		private static readonly IntPtr NativeFieldInfoPtr_s_mscorlibFileName;

		// Token: 0x040032C0 RID: 12992
		private static readonly IntPtr NativeFieldInfoPtr_m_members;

		// Token: 0x040032C1 RID: 12993
		private static readonly IntPtr NativeFieldInfoPtr_m_data;

		// Token: 0x040032C2 RID: 12994
		private static readonly IntPtr NativeFieldInfoPtr_m_types;

		// Token: 0x040032C3 RID: 12995
		private static readonly IntPtr NativeFieldInfoPtr_m_nameToIndex;

		// Token: 0x040032C4 RID: 12996
		private static readonly IntPtr NativeFieldInfoPtr_m_currMember;

		// Token: 0x040032C5 RID: 12997
		private static readonly IntPtr NativeFieldInfoPtr_m_converter;

		// Token: 0x040032C6 RID: 12998
		private static readonly IntPtr NativeFieldInfoPtr_m_fullTypeName;

		// Token: 0x040032C7 RID: 12999
		private static readonly IntPtr NativeFieldInfoPtr_m_assemName;

		// Token: 0x040032C8 RID: 13000
		private static readonly IntPtr NativeFieldInfoPtr_objectType;

		// Token: 0x040032C9 RID: 13001
		private static readonly IntPtr NativeFieldInfoPtr_isFullTypeNameSetExplicit;

		// Token: 0x040032CA RID: 13002
		private static readonly IntPtr NativeFieldInfoPtr_isAssemblyNameSetExplicit;

		// Token: 0x040032CB RID: 13003
		private static readonly IntPtr NativeFieldInfoPtr_requireSameTokenInPartialTrust;

		// Token: 0x040032CC RID: 13004
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_IFormatterConverter_0;

		// Token: 0x040032CD RID: 13005
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Type_IFormatterConverter_Boolean_0;

		// Token: 0x040032CE RID: 13006
		private static readonly IntPtr NativeMethodInfoPtr_get_FullTypeName_Public_get_String_0;

		// Token: 0x040032CF RID: 13007
		private static readonly IntPtr NativeMethodInfoPtr_get_AssemblyName_Public_get_String_0;

		// Token: 0x040032D0 RID: 13008
		private static readonly IntPtr NativeMethodInfoPtr_SetType_Public_Void_Type_0;

		// Token: 0x040032D1 RID: 13009
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Private_Static_Boolean_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_0;

		// Token: 0x040032D2 RID: 13010
		private static readonly IntPtr NativeMethodInfoPtr_DemandForUnsafeAssemblyNameAssignments_Internal_Static_Void_String_String_0;

		// Token: 0x040032D3 RID: 13011
		private static readonly IntPtr NativeMethodInfoPtr_IsAssemblyNameAssignmentSafe_Internal_Static_Boolean_String_String_0;

		// Token: 0x040032D4 RID: 13012
		private static readonly IntPtr NativeMethodInfoPtr_get_MemberCount_Public_get_Int32_0;

		// Token: 0x040032D5 RID: 13013
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectType_Public_get_Type_0;

		// Token: 0x040032D6 RID: 13014
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFullTypeNameSetExplicit_Public_get_Boolean_0;

		// Token: 0x040032D7 RID: 13015
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAssemblyNameSetExplicit_Public_get_Boolean_0;

		// Token: 0x040032D8 RID: 13016
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_SerializationInfoEnumerator_0;

		// Token: 0x040032D9 RID: 13017
		private static readonly IntPtr NativeMethodInfoPtr_ExpandArrays_Private_Void_0;

		// Token: 0x040032DA RID: 13018
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_Object_Type_0;

		// Token: 0x040032DB RID: 13019
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_Object_0;

		// Token: 0x040032DC RID: 13020
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_Boolean_0;

		// Token: 0x040032DD RID: 13021
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_Byte_0;

		// Token: 0x040032DE RID: 13022
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_Int16_0;

		// Token: 0x040032DF RID: 13023
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_Int32_0;

		// Token: 0x040032E0 RID: 13024
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_Int64_0;

		// Token: 0x040032E1 RID: 13025
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_UInt64_0;

		// Token: 0x040032E2 RID: 13026
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_Single_0;

		// Token: 0x040032E3 RID: 13027
		private static readonly IntPtr NativeMethodInfoPtr_AddValue_Public_Void_String_DateTime_0;

		// Token: 0x040032E4 RID: 13028
		private static readonly IntPtr NativeMethodInfoPtr_AddValueInternal_Internal_Void_String_Object_Type_0;

		// Token: 0x040032E5 RID: 13029
		private static readonly IntPtr NativeMethodInfoPtr_UpdateValue_Internal_Void_String_Object_Type_0;

		// Token: 0x040032E6 RID: 13030
		private static readonly IntPtr NativeMethodInfoPtr_FindElement_Private_Int32_String_0;

		// Token: 0x040032E7 RID: 13031
		private static readonly IntPtr NativeMethodInfoPtr_GetElement_Private_Object_String_byref_Type_0;

		// Token: 0x040032E8 RID: 13032
		private static readonly IntPtr NativeMethodInfoPtr_GetElementNoThrow_Private_Object_String_byref_Type_0;

		// Token: 0x040032E9 RID: 13033
		private static readonly IntPtr NativeMethodInfoPtr_GetValue_Public_Object_String_Type_0;

		// Token: 0x040032EA RID: 13034
		private static readonly IntPtr NativeMethodInfoPtr_GetValueNoThrow_Internal_Object_String_Type_0;

		// Token: 0x040032EB RID: 13035
		private static readonly IntPtr NativeMethodInfoPtr_GetBoolean_Public_Boolean_String_0;

		// Token: 0x040032EC RID: 13036
		private static readonly IntPtr NativeMethodInfoPtr_GetInt32_Public_Int32_String_0;

		// Token: 0x040032ED RID: 13037
		private static readonly IntPtr NativeMethodInfoPtr_GetInt64_Public_Int64_String_0;

		// Token: 0x040032EE RID: 13038
		private static readonly IntPtr NativeMethodInfoPtr_GetSingle_Public_Single_String_0;

		// Token: 0x040032EF RID: 13039
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_String_String_0;
	}
}
