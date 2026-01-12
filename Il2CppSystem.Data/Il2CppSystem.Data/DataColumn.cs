using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.ComponentModel;
using Il2CppSystem.Data.Common;
using Il2CppSystem.Globalization;
using Il2CppSystem.Xml;
using Il2CppSystem.Xml.Serialization;

namespace Il2CppSystem.Data
{
	// Token: 0x02000019 RID: 25
	public class DataColumn : MarshalByValueComponent
	{
		// Token: 0x060000B2 RID: 178 RVA: 0x00006C64 File Offset: 0x00004E64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678063, RefRangeEnd = 678064, XrefRangeStart = 678056, XrefRangeEnd = 678063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataColumn>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00006CB0 File Offset: 0x00004EB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678065, RefRangeEnd = 678066, XrefRangeStart = 678064, XrefRangeEnd = 678065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn(string columnName, Type dataType)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataColumn>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(columnName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr__ctor_Public_Void_String_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00006D2C File Offset: 0x00004F2C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 678113, RefRangeEnd = 678124, XrefRangeStart = 678066, XrefRangeEnd = 678113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn(string columnName, Type dataType, string expr, MappingType type)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DataColumn>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(columnName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dataType);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(expr);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr__ctor_Public_Void_String_Type_String_MappingType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00006DD4 File Offset: 0x00004FD4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 678133, RefRangeEnd = 678135, XrefRangeStart = 678124, XrefRangeEnd = 678133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateColumnType(Type type, StorageType typeCode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref typeCode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_UpdateColumnType_Private_Void_Type_StorageType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00006E40 File Offset: 0x00005040
		// (set) Token: 0x060000B7 RID: 183 RVA: 0x00006E90 File Offset: 0x00005090
		public unsafe bool AllowDBNull
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_AllowDBNull_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 678155, RefRangeEnd = 678171, XrefRangeStart = 678135, XrefRangeEnd = 678155, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_AllowDBNull_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x00006EE4 File Offset: 0x000050E4
		// (set) Token: 0x060000B9 RID: 185 RVA: 0x00006F34 File Offset: 0x00005134
		public unsafe bool AutoIncrement
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 678171, RefRangeEnd = 678177, XrefRangeStart = 678171, XrefRangeEnd = 678171, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_AutoIncrement_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 678196, RefRangeEnd = 678199, XrefRangeStart = 678177, XrefRangeEnd = 678196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_AutoIncrement_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00006F88 File Offset: 0x00005188
		// (set) Token: 0x060000BB RID: 187 RVA: 0x00006FE0 File Offset: 0x000051E0
		public unsafe Object AutoIncrementCurrent
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 678202, RefRangeEnd = 678203, XrefRangeStart = 678199, XrefRangeEnd = 678202, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_AutoIncrementCurrent_Internal_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 678223, RefRangeEnd = 678224, XrefRangeStart = 678203, XrefRangeEnd = 678223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_AutoIncrementCurrent_Internal_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000703C File Offset: 0x0000523C
		public unsafe AutoIncrementValue AutoInc
		{
			[CallerCount(9)]
			[CachedScanResults(RefRangeStart = 678241, RefRangeEnd = 678250, XrefRangeStart = 678224, XrefRangeEnd = 678241, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_AutoInc_Internal_get_AutoIncrementValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AutoIncrementValue>(intPtr3) : null;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00007094 File Offset: 0x00005294
		// (set) Token: 0x060000BE RID: 190 RVA: 0x000070E4 File Offset: 0x000052E4
		public unsafe long AutoIncrementSeed
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 678250, RefRangeEnd = 678253, XrefRangeStart = 678250, XrefRangeEnd = 678250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_AutoIncrementSeed_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 678264, RefRangeEnd = 678265, XrefRangeStart = 678253, XrefRangeEnd = 678264, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_AutoIncrementSeed_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00007138 File Offset: 0x00005338
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00007188 File Offset: 0x00005388
		public unsafe long AutoIncrementStep
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 678265, RefRangeEnd = 678268, XrefRangeStart = 678265, XrefRangeEnd = 678265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_AutoIncrementStep_Public_get_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 678279, RefRangeEnd = 678280, XrefRangeStart = 678268, XrefRangeEnd = 678279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_AutoIncrementStep_Public_set_Void_Int64_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x000071DC File Offset: 0x000053DC
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00007228 File Offset: 0x00005428
		public unsafe string Caption
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 678280, RefRangeEnd = 678283, XrefRangeStart = 678280, XrefRangeEnd = 678280, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Caption_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 678292, RefRangeEnd = 678293, XrefRangeStart = 678283, XrefRangeEnd = 678292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_Caption_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00007284 File Offset: 0x00005484
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x000072D0 File Offset: 0x000054D0
		public unsafe string ColumnName
		{
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 29354, RefRangeEnd = 29372, XrefRangeStart = 29354, XrefRangeEnd = 29372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_ColumnName_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 678346, RefRangeEnd = 678352, XrefRangeStart = 678293, XrefRangeEnd = 678346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_ColumnName_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x0000732C File Offset: 0x0000552C
		public unsafe string EncodedColumnName
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 678357, RefRangeEnd = 678377, XrefRangeStart = 678352, XrefRangeEnd = 678357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_EncodedColumnName_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00007378 File Offset: 0x00005578
		public unsafe IFormatProvider FormatProvider
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 678382, RefRangeEnd = 678387, XrefRangeStart = 678377, XrefRangeEnd = 678382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IFormatProvider>(intPtr3) : null;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x000073D0 File Offset: 0x000055D0
		public unsafe CultureInfo Locale
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 678387, XrefRangeEnd = 678388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Locale_Internal_get_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00007428 File Offset: 0x00005628
		public unsafe int ObjectID
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00007478 File Offset: 0x00005678
		// (set) Token: 0x060000CA RID: 202 RVA: 0x000074C4 File Offset: 0x000056C4
		public unsafe string Prefix
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Prefix_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 678413, RefRangeEnd = 678420, XrefRangeStart = 678388, XrefRangeEnd = 678413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00007520 File Offset: 0x00005720
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678426, RefRangeEnd = 678427, XrefRangeStart = 678420, XrefRangeEnd = 678426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetColumnValueAsString(DataRow row, DataRowVersion version)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref version;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_GetColumnValueAsString_Internal_String_DataRow_DataRowVersion_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00007598 File Offset: 0x00005798
		public unsafe bool Computed
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 678427, RefRangeEnd = 678438, XrefRangeStart = 678427, XrefRangeEnd = 678427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Computed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060000CD RID: 205 RVA: 0x000075E8 File Offset: 0x000057E8
		public unsafe DataExpression DataExpression
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_DataExpression_Internal_get_DataExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataExpression>(intPtr3) : null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00007640 File Offset: 0x00005840
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00007698 File Offset: 0x00005898
		public unsafe Type DataType
		{
			[CallerCount(12)]
			[CachedScanResults(RefRangeStart = 34983, RefRangeEnd = 34995, XrefRangeStart = 34983, XrefRangeEnd = 34995, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_DataType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 678536, RefRangeEnd = 678540, XrefRangeStart = 678438, XrefRangeEnd = 678536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_DataType_Public_set_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000076F4 File Offset: 0x000058F4
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00007744 File Offset: 0x00005944
		public unsafe DataSetDateTime DateTimeMode
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 72264, RefRangeEnd = 72267, XrefRangeStart = 72264, XrefRangeEnd = 72267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_DateTimeMode_Public_get_DataSetDateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 678549, RefRangeEnd = 678550, XrefRangeStart = 678540, XrefRangeEnd = 678549, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_DateTimeMode_Public_set_Void_DataSetDateTime_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00007798 File Offset: 0x00005998
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000077F0 File Offset: 0x000059F0
		public unsafe Object DefaultValue
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 678564, RefRangeEnd = 678584, XrefRangeStart = 678550, XrefRangeEnd = 678564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_DefaultValue_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 678618, RefRangeEnd = 678626, XrefRangeStart = 678584, XrefRangeEnd = 678618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_DefaultValue_Public_set_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x0000784C File Offset: 0x00005A4C
		public unsafe bool DefaultValueIsNull
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_DefaultValueIsNull_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000789C File Offset: 0x00005A9C
		// (set) Token: 0x060000D6 RID: 214 RVA: 0x000078E8 File Offset: 0x00005AE8
		public unsafe string Expression
		{
			[CallerCount(20)]
			[CachedScanResults(RefRangeStart = 678628, RefRangeEnd = 678648, XrefRangeStart = 678626, XrefRangeEnd = 678628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Expression_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 678717, RefRangeEnd = 678728, XrefRangeStart = 678648, XrefRangeEnd = 678717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_Expression_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00007944 File Offset: 0x00005B44
		public unsafe PropertyCollection ExtendedProperties
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 678733, RefRangeEnd = 678735, XrefRangeStart = 678728, XrefRangeEnd = 678733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x0000799C File Offset: 0x00005B9C
		public unsafe bool HasData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_HasData_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x000079EC File Offset: 0x00005BEC
		public unsafe bool ImplementsINullable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_ImplementsINullable_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00007A3C File Offset: 0x00005C3C
		public unsafe bool ImplementsIChangeTracking
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_ImplementsIChangeTracking_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00007A8C File Offset: 0x00005C8C
		public unsafe bool ImplementsIRevertibleChangeTracking
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_ImplementsIRevertibleChangeTracking_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00007ADC File Offset: 0x00005CDC
		public unsafe bool IsValueType
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 678735, RefRangeEnd = 678737, XrefRangeStart = 678735, XrefRangeEnd = 678735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_IsValueType_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000DD RID: 221 RVA: 0x00007B2C File Offset: 0x00005D2C
		public unsafe bool IsSqlType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_IsSqlType_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00007B7C File Offset: 0x00005D7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 678737, XrefRangeEnd = 678740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMaxLengthSimpleType()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_SetMaxLengthSimpleType_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00007BC0 File Offset: 0x00005DC0
		// (set) Token: 0x060000E0 RID: 224 RVA: 0x00007C10 File Offset: 0x00005E10
		public unsafe int MaxLength
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_MaxLength_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 678786, RefRangeEnd = 678788, XrefRangeStart = 678740, XrefRangeEnd = 678786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_MaxLength_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00007C64 File Offset: 0x00005E64
		// (set) Token: 0x060000E2 RID: 226 RVA: 0x00007CB0 File Offset: 0x00005EB0
		public unsafe string Namespace
		{
			[CallerCount(45)]
			[CachedScanResults(RefRangeStart = 678791, RefRangeEnd = 678836, XrefRangeStart = 678788, XrefRangeEnd = 678791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Namespace_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 678853, RefRangeEnd = 678859, XrefRangeStart = 678836, XrefRangeEnd = 678853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00007D0C File Offset: 0x00005F0C
		public unsafe int Ordinal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Ordinal_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00007D5C File Offset: 0x00005F5C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 678869, RefRangeEnd = 678875, XrefRangeStart = 678859, XrefRangeEnd = 678869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetOrdinalInternal(int ordinal)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ordinal;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_SetOrdinalInternal_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00007DB0 File Offset: 0x00005FB0
		// (set) Token: 0x060000E6 RID: 230 RVA: 0x00007E00 File Offset: 0x00006000
		public unsafe bool ReadOnly
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_ReadOnly_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 678884, RefRangeEnd = 678886, XrefRangeStart = 678875, XrefRangeEnd = 678884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_ReadOnly_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00007E54 File Offset: 0x00006054
		public unsafe Index SortIndex
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 678894, RefRangeEnd = 678897, XrefRangeStart = 678886, XrefRangeEnd = 678894, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_SortIndex_Private_get_Index_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Index>(intPtr3) : null;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00007EAC File Offset: 0x000060AC
		public unsafe DataTable Table
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Table_Public_get_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr3) : null;
			}
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00007F04 File Offset: 0x00006104
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678901, RefRangeEnd = 678902, XrefRangeStart = 678897, XrefRangeEnd = 678901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetTable(DataTable table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(table);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_SetTable_Internal_Void_DataTable_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00007F60 File Offset: 0x00006160
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 678902, XrefRangeEnd = 678904, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataRow GetDataRow(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_GetDataRow_Private_DataRow_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataRow>(intPtr3) : null;
			}
		}

		// Token: 0x17000069 RID: 105
		public unsafe Object this[int record]
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 678905, RefRangeEnd = 678912, XrefRangeStart = 678904, XrefRangeEnd = 678905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref record;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Item_Internal_get_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}
			[CallerCount(19)]
			[CachedScanResults(RefRangeStart = 678915, RefRangeEnd = 678934, XrefRangeStart = 678912, XrefRangeEnd = 678915, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref record;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x0000809C File Offset: 0x0000629C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678936, RefRangeEnd = 678937, XrefRangeStart = 678934, XrefRangeEnd = 678936, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitializeRecord(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_InitializeRecord_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000080F0 File Offset: 0x000062F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678939, RefRangeEnd = 678940, XrefRangeStart = 678937, XrefRangeEnd = 678939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue(int record, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_SetValue_Internal_Void_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x0000815C File Offset: 0x0000635C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 678941, RefRangeEnd = 678942, XrefRangeStart = 678940, XrefRangeEnd = 678941, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FreeRecord(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_FreeRecord_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000081B0 File Offset: 0x000063B0
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00008200 File Offset: 0x00006400
		public unsafe bool Unique
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_Unique_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 679005, RefRangeEnd = 679006, XrefRangeStart = 678942, XrefRangeEnd = 679005, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_Unique_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00008254 File Offset: 0x00006454
		[CallerCount(0)]
		public unsafe void InternalUnique(bool value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_InternalUnique_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x000082A8 File Offset: 0x000064A8
		// (set) Token: 0x060000F4 RID: 244 RVA: 0x000082F4 File Offset: 0x000064F4
		public unsafe string XmlDataType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_XmlDataType_Internal_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_XmlDataType_Internal_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x00008350 File Offset: 0x00006550
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x000083A8 File Offset: 0x000065A8
		public unsafe SimpleType SimpleType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_SimpleType_Internal_get_SimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SimpleType>(intPtr3) : null;
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 679008, RefRangeEnd = 679014, XrefRangeStart = 679006, XrefRangeEnd = 679008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_set_SimpleType_Internal_set_Void_SimpleType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00008404 File Offset: 0x00006604
		// (set) Token: 0x060000F8 RID: 248 RVA: 0x00008460 File Offset: 0x00006660
		public unsafe virtual MappingType ColumnMapping
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataColumn.NativeMethodInfoPtr_get_ColumnMapping_Public_Virtual_New_get_MappingType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679014, XrefRangeEnd = 679038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataColumn.NativeMethodInfoPtr_set_ColumnMapping_Public_Virtual_New_set_Void_MappingType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x000084C0 File Offset: 0x000066C0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679041, RefRangeEnd = 679043, XrefRangeStart = 679038, XrefRangeEnd = 679041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckColumnConstraint(DataRow row, DataRowAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref action;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CheckColumnConstraint_Internal_Void_DataRow_DataRowAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FA RID: 250 RVA: 0x0000852C File Offset: 0x0000672C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679057, RefRangeEnd = 679058, XrefRangeStart = 679043, XrefRangeEnd = 679057, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CheckMaxLength()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CheckMaxLength_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000FB RID: 251 RVA: 0x0000857C File Offset: 0x0000677C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679058, XrefRangeEnd = 679059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckMaxLength(DataRow dr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dr);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CheckMaxLength_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000085D8 File Offset: 0x000067D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679091, RefRangeEnd = 679092, XrefRangeStart = 679059, XrefRangeEnd = 679091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNotAllowNull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CheckNotAllowNull_FamOrAssem_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FD RID: 253 RVA: 0x0000861C File Offset: 0x0000681C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679092, XrefRangeEnd = 679093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckNullable(DataRow row)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(row);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CheckNullable_Internal_Void_DataRow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00008678 File Offset: 0x00006878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679093, XrefRangeEnd = 679095, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckUnique()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CheckUnique_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x000086BC File Offset: 0x000068BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679095, XrefRangeEnd = 679096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Compare(int record1, int record2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref record2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_Compare_Internal_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00008734 File Offset: 0x00006934
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679113, RefRangeEnd = 679114, XrefRangeStart = 679096, XrefRangeEnd = 679113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool CompareValueTo(int record1, Object value, bool checkType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref checkType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CompareValueTo_Internal_Boolean_Int32_Object_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x000087C4 File Offset: 0x000069C4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 679115, RefRangeEnd = 679122, XrefRangeStart = 679114, XrefRangeEnd = 679115, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareValueTo(int record1, Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CompareValueTo_Internal_Int32_Int32_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00008840 File Offset: 0x00006A40
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 679123, RefRangeEnd = 679129, XrefRangeStart = 679122, XrefRangeEnd = 679123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ConvertValue(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_ConvertValue_Internal_Object_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x000088B0 File Offset: 0x00006AB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679130, RefRangeEnd = 679131, XrefRangeStart = 679129, XrefRangeEnd = 679130, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Copy(int srcRecordNo, int dstRecordNo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref srcRecordNo;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dstRecordNo;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_Copy_Internal_Void_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00008918 File Offset: 0x00006B18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 679189, RefRangeEnd = 679192, XrefRangeStart = 679131, XrefRangeEnd = 679189, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DataColumn Clone()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_Clone_Internal_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DataColumn>(intPtr3) : null;
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00008970 File Offset: 0x00006B70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679196, RefRangeEnd = 679198, XrefRangeStart = 679192, XrefRangeEnd = 679196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetAggregateValue(Il2CppStructArray<int> records, AggregateType kind)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(records);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref kind;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_GetAggregateValue_Internal_Object_Il2CppStructArray_1_Int32_AggregateType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000106 RID: 262 RVA: 0x000089F0 File Offset: 0x00006BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679198, XrefRangeEnd = 679199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetStringLength(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_GetStringLength_Private_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00008A54 File Offset: 0x00006C54
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 679201, RefRangeEnd = 679205, XrefRangeStart = 679199, XrefRangeEnd = 679201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init(int record)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_Init_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000108 RID: 264 RVA: 0x00008AA8 File Offset: 0x00006CA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679260, RefRangeEnd = 679262, XrefRangeStart = 679205, XrefRangeEnd = 679260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsAutoIncrementType(Type dataType)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(dataType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_IsAutoIncrementType_Internal_Static_Boolean_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x06000109 RID: 265 RVA: 0x00008B00 File Offset: 0x00006D00
		public unsafe bool IsCustomType
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 679263, RefRangeEnd = 679268, XrefRangeStart = 679262, XrefRangeEnd = 679263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_IsCustomType_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00008B50 File Offset: 0x00006D50
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679274, RefRangeEnd = 679276, XrefRangeStart = 679268, XrefRangeEnd = 679274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValueCustomTypeInstance(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_IsValueCustomTypeInstance_Internal_Boolean_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00008BB8 File Offset: 0x00006DB8
		public unsafe bool ImplementsIXMLSerializable
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_get_ImplementsIXMLSerializable_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00008C08 File Offset: 0x00006E08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679284, RefRangeEnd = 679285, XrefRangeStart = 679276, XrefRangeEnd = 679284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsInRelation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_IsInRelation_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00008C58 File Offset: 0x00006E58
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679327, RefRangeEnd = 679329, XrefRangeStart = 679285, XrefRangeEnd = 679327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsMaxLengthViolated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_IsMaxLengthViolated_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00008CA8 File Offset: 0x00006EA8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679346, RefRangeEnd = 679348, XrefRangeStart = 679329, XrefRangeEnd = 679346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNotAllowDBNullViolated()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_IsNotAllowDBNullViolated_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00008CF8 File Offset: 0x00006EF8
		[CallerCount(0)]
		public unsafe virtual void OnPropertyChanging(PropertyChangedEventArgs pcevent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pcevent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataColumn.NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00008D5C File Offset: 0x00006F5C
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 679353, RefRangeEnd = 679358, XrefRangeStart = 679348, XrefRangeEnd = 679353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RaisePropertyChanging(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00008DB8 File Offset: 0x00006FB8
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 679363, RefRangeEnd = 679372, XrefRangeStart = 679358, XrefRangeEnd = 679363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InsureStorage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_InsureStorage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00008DFC File Offset: 0x00006FFC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679374, RefRangeEnd = 679376, XrefRangeStart = 679372, XrefRangeEnd = 679374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCapacity(int capacity)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capacity;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_SetCapacity_Internal_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00008E50 File Offset: 0x00007050
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSetDataSet()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_OnSetDataSet_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00008E94 File Offset: 0x00007094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679376, XrefRangeEnd = 679377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DataColumn.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00008EEC File Offset: 0x000070EC
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 679379, RefRangeEnd = 679397, XrefRangeStart = 679377, XrefRangeEnd = 679379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ConvertXmlToObject(string s)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_ConvertXmlToObject_Internal_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00008F5C File Offset: 0x0000715C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 679399, RefRangeEnd = 679403, XrefRangeStart = 679397, XrefRangeEnd = 679399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object ConvertXmlToObject(XmlReader xmlReader, XmlRootAttribute xmlAttrib)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(xmlReader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlAttrib);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_ConvertXmlToObject_Internal_Object_XmlReader_XmlRootAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00008FE4 File Offset: 0x000071E4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 679405, RefRangeEnd = 679412, XrefRangeStart = 679403, XrefRangeEnd = 679405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ConvertObjectToXml(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_ConvertObjectToXml_Internal_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00009048 File Offset: 0x00007248
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 679414, RefRangeEnd = 679417, XrefRangeStart = 679412, XrefRangeEnd = 679414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ConvertObjectToXml(Object value, XmlWriter xmlWriter, XmlRootAttribute xmlAttrib)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlWriter);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(xmlAttrib);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_ConvertObjectToXml_Internal_Void_Object_XmlWriter_XmlRootAttribute_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000090D4 File Offset: 0x000072D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679420, RefRangeEnd = 679421, XrefRangeStart = 679417, XrefRangeEnd = 679420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetEmptyColumnStore(int recordCount)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref recordCount;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_GetEmptyColumnStore_Internal_Object_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x0000913C File Offset: 0x0000733C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 679423, RefRangeEnd = 679426, XrefRangeStart = 679421, XrefRangeEnd = 679423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyValueIntoStore(int record, Object store, BitArray nullbits, int storeIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref record;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(store);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullbits);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref storeIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_CopyValueIntoStore_Internal_Void_Int32_Object_BitArray_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x000091D4 File Offset: 0x000073D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 679429, RefRangeEnd = 679430, XrefRangeStart = 679426, XrefRangeEnd = 679429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStorage(Object store, BitArray nullbits)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(store);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(nullbits);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_SetStorage_Internal_Void_Object_BitArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00009248 File Offset: 0x00007448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679430, XrefRangeEnd = 679442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddDependentColumn(DataColumn expressionColumn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expressionColumn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_AddDependentColumn_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000092A4 File Offset: 0x000074A4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 679442, XrefRangeEnd = 679450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveDependentColumn(DataColumn expressionColumn)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expressionColumn);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_RemoveDependentColumn_Internal_Void_DataColumn_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00009300 File Offset: 0x00007500
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 679474, RefRangeEnd = 679476, XrefRangeStart = 679450, XrefRangeEnd = 679474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void HandleDependentColumnList(DataExpression oldExpression, DataExpression newExpression)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(oldExpression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newExpression);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DataColumn.NativeMethodInfoPtr_HandleDependentColumnList_Internal_Void_DataExpression_DataExpression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00009374 File Offset: 0x00007574
		// Note: this type is marked as 'beforefieldinit'.
		static DataColumn()
		{
			Il2CppClassPointerStore<DataColumn>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Data.dll", "System.Data", "DataColumn");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DataColumn>.NativeClassPtr);
			DataColumn.NativeFieldInfoPtr__allowNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_allowNull");
			DataColumn.NativeFieldInfoPtr__caption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_caption");
			DataColumn.NativeFieldInfoPtr__columnName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_columnName");
			DataColumn.NativeFieldInfoPtr__dataType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_dataType");
			DataColumn.NativeFieldInfoPtr__storageType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_storageType");
			DataColumn.NativeFieldInfoPtr__defaultValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_defaultValue");
			DataColumn.NativeFieldInfoPtr__dateTimeMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_dateTimeMode");
			DataColumn.NativeFieldInfoPtr__expression = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_expression");
			DataColumn.NativeFieldInfoPtr__maxLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_maxLength");
			DataColumn.NativeFieldInfoPtr__ordinal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_ordinal");
			DataColumn.NativeFieldInfoPtr__readOnly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_readOnly");
			DataColumn.NativeFieldInfoPtr__sortIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_sortIndex");
			DataColumn.NativeFieldInfoPtr__table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_table");
			DataColumn.NativeFieldInfoPtr__unique = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_unique");
			DataColumn.NativeFieldInfoPtr__columnMapping = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_columnMapping");
			DataColumn.NativeFieldInfoPtr__hashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_hashCode");
			DataColumn.NativeFieldInfoPtr__errors = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_errors");
			DataColumn.NativeFieldInfoPtr__isSqlType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_isSqlType");
			DataColumn.NativeFieldInfoPtr__implementsINullable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_implementsINullable");
			DataColumn.NativeFieldInfoPtr__implementsIChangeTracking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_implementsIChangeTracking");
			DataColumn.NativeFieldInfoPtr__implementsIRevertibleChangeTracking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_implementsIRevertibleChangeTracking");
			DataColumn.NativeFieldInfoPtr__implementsIXMLSerializable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_implementsIXMLSerializable");
			DataColumn.NativeFieldInfoPtr__defaultValueIsNull = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_defaultValueIsNull");
			DataColumn.NativeFieldInfoPtr__dependentColumns = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_dependentColumns");
			DataColumn.NativeFieldInfoPtr__extendedProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_extendedProperties");
			DataColumn.NativeFieldInfoPtr__storage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_storage");
			DataColumn.NativeFieldInfoPtr__autoInc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_autoInc");
			DataColumn.NativeFieldInfoPtr__columnUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_columnUri");
			DataColumn.NativeFieldInfoPtr__columnPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_columnPrefix");
			DataColumn.NativeFieldInfoPtr__encodedColumnName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_encodedColumnName");
			DataColumn.NativeFieldInfoPtr__simpleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_simpleType");
			DataColumn.NativeFieldInfoPtr_s_objectTypeCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "s_objectTypeCount");
			DataColumn.NativeFieldInfoPtr__objectID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "_objectID");
			DataColumn.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "<XmlDataType>k__BackingField");
			DataColumn.NativeFieldInfoPtr_PropertyChanging = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, "PropertyChanging");
			DataColumn.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663403);
			DataColumn.NativeMethodInfoPtr__ctor_Public_Void_String_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663404);
			DataColumn.NativeMethodInfoPtr__ctor_Public_Void_String_Type_String_MappingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663405);
			DataColumn.NativeMethodInfoPtr_UpdateColumnType_Private_Void_Type_StorageType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663406);
			DataColumn.NativeMethodInfoPtr_get_AllowDBNull_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663407);
			DataColumn.NativeMethodInfoPtr_set_AllowDBNull_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663408);
			DataColumn.NativeMethodInfoPtr_get_AutoIncrement_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663409);
			DataColumn.NativeMethodInfoPtr_set_AutoIncrement_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663410);
			DataColumn.NativeMethodInfoPtr_get_AutoIncrementCurrent_Internal_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663411);
			DataColumn.NativeMethodInfoPtr_set_AutoIncrementCurrent_Internal_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663412);
			DataColumn.NativeMethodInfoPtr_get_AutoInc_Internal_get_AutoIncrementValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663413);
			DataColumn.NativeMethodInfoPtr_get_AutoIncrementSeed_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663414);
			DataColumn.NativeMethodInfoPtr_set_AutoIncrementSeed_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663415);
			DataColumn.NativeMethodInfoPtr_get_AutoIncrementStep_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663416);
			DataColumn.NativeMethodInfoPtr_set_AutoIncrementStep_Public_set_Void_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663417);
			DataColumn.NativeMethodInfoPtr_get_Caption_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663418);
			DataColumn.NativeMethodInfoPtr_set_Caption_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663419);
			DataColumn.NativeMethodInfoPtr_get_ColumnName_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663420);
			DataColumn.NativeMethodInfoPtr_set_ColumnName_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663421);
			DataColumn.NativeMethodInfoPtr_get_EncodedColumnName_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663422);
			DataColumn.NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663423);
			DataColumn.NativeMethodInfoPtr_get_Locale_Internal_get_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663424);
			DataColumn.NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663425);
			DataColumn.NativeMethodInfoPtr_get_Prefix_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663426);
			DataColumn.NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663427);
			DataColumn.NativeMethodInfoPtr_GetColumnValueAsString_Internal_String_DataRow_DataRowVersion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663428);
			DataColumn.NativeMethodInfoPtr_get_Computed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663429);
			DataColumn.NativeMethodInfoPtr_get_DataExpression_Internal_get_DataExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663430);
			DataColumn.NativeMethodInfoPtr_get_DataType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663431);
			DataColumn.NativeMethodInfoPtr_set_DataType_Public_set_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663432);
			DataColumn.NativeMethodInfoPtr_get_DateTimeMode_Public_get_DataSetDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663433);
			DataColumn.NativeMethodInfoPtr_set_DateTimeMode_Public_set_Void_DataSetDateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663434);
			DataColumn.NativeMethodInfoPtr_get_DefaultValue_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663435);
			DataColumn.NativeMethodInfoPtr_set_DefaultValue_Public_set_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663436);
			DataColumn.NativeMethodInfoPtr_get_DefaultValueIsNull_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663437);
			DataColumn.NativeMethodInfoPtr_get_Expression_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663438);
			DataColumn.NativeMethodInfoPtr_set_Expression_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663439);
			DataColumn.NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663440);
			DataColumn.NativeMethodInfoPtr_get_HasData_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663441);
			DataColumn.NativeMethodInfoPtr_get_ImplementsINullable_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663442);
			DataColumn.NativeMethodInfoPtr_get_ImplementsIChangeTracking_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663443);
			DataColumn.NativeMethodInfoPtr_get_ImplementsIRevertibleChangeTracking_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663444);
			DataColumn.NativeMethodInfoPtr_get_IsValueType_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663445);
			DataColumn.NativeMethodInfoPtr_get_IsSqlType_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663446);
			DataColumn.NativeMethodInfoPtr_SetMaxLengthSimpleType_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663447);
			DataColumn.NativeMethodInfoPtr_get_MaxLength_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663448);
			DataColumn.NativeMethodInfoPtr_set_MaxLength_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663449);
			DataColumn.NativeMethodInfoPtr_get_Namespace_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663450);
			DataColumn.NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663451);
			DataColumn.NativeMethodInfoPtr_get_Ordinal_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663452);
			DataColumn.NativeMethodInfoPtr_SetOrdinalInternal_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663453);
			DataColumn.NativeMethodInfoPtr_get_ReadOnly_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663454);
			DataColumn.NativeMethodInfoPtr_set_ReadOnly_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663455);
			DataColumn.NativeMethodInfoPtr_get_SortIndex_Private_get_Index_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663456);
			DataColumn.NativeMethodInfoPtr_get_Table_Public_get_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663457);
			DataColumn.NativeMethodInfoPtr_SetTable_Internal_Void_DataTable_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663458);
			DataColumn.NativeMethodInfoPtr_GetDataRow_Private_DataRow_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663459);
			DataColumn.NativeMethodInfoPtr_get_Item_Internal_get_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663460);
			DataColumn.NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663461);
			DataColumn.NativeMethodInfoPtr_InitializeRecord_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663462);
			DataColumn.NativeMethodInfoPtr_SetValue_Internal_Void_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663463);
			DataColumn.NativeMethodInfoPtr_FreeRecord_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663464);
			DataColumn.NativeMethodInfoPtr_get_Unique_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663465);
			DataColumn.NativeMethodInfoPtr_set_Unique_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663466);
			DataColumn.NativeMethodInfoPtr_InternalUnique_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663467);
			DataColumn.NativeMethodInfoPtr_get_XmlDataType_Internal_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663468);
			DataColumn.NativeMethodInfoPtr_set_XmlDataType_Internal_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663469);
			DataColumn.NativeMethodInfoPtr_get_SimpleType_Internal_get_SimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663470);
			DataColumn.NativeMethodInfoPtr_set_SimpleType_Internal_set_Void_SimpleType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663471);
			DataColumn.NativeMethodInfoPtr_get_ColumnMapping_Public_Virtual_New_get_MappingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663472);
			DataColumn.NativeMethodInfoPtr_set_ColumnMapping_Public_Virtual_New_set_Void_MappingType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663473);
			DataColumn.NativeMethodInfoPtr_CheckColumnConstraint_Internal_Void_DataRow_DataRowAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663474);
			DataColumn.NativeMethodInfoPtr_CheckMaxLength_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663475);
			DataColumn.NativeMethodInfoPtr_CheckMaxLength_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663476);
			DataColumn.NativeMethodInfoPtr_CheckNotAllowNull_FamOrAssem_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663477);
			DataColumn.NativeMethodInfoPtr_CheckNullable_Internal_Void_DataRow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663478);
			DataColumn.NativeMethodInfoPtr_CheckUnique_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663479);
			DataColumn.NativeMethodInfoPtr_Compare_Internal_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663480);
			DataColumn.NativeMethodInfoPtr_CompareValueTo_Internal_Boolean_Int32_Object_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663481);
			DataColumn.NativeMethodInfoPtr_CompareValueTo_Internal_Int32_Int32_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663482);
			DataColumn.NativeMethodInfoPtr_ConvertValue_Internal_Object_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663483);
			DataColumn.NativeMethodInfoPtr_Copy_Internal_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663484);
			DataColumn.NativeMethodInfoPtr_Clone_Internal_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663485);
			DataColumn.NativeMethodInfoPtr_GetAggregateValue_Internal_Object_Il2CppStructArray_1_Int32_AggregateType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663486);
			DataColumn.NativeMethodInfoPtr_GetStringLength_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663487);
			DataColumn.NativeMethodInfoPtr_Init_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663488);
			DataColumn.NativeMethodInfoPtr_IsAutoIncrementType_Internal_Static_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663489);
			DataColumn.NativeMethodInfoPtr_get_IsCustomType_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663490);
			DataColumn.NativeMethodInfoPtr_IsValueCustomTypeInstance_Internal_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663491);
			DataColumn.NativeMethodInfoPtr_get_ImplementsIXMLSerializable_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663492);
			DataColumn.NativeMethodInfoPtr_IsInRelation_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663493);
			DataColumn.NativeMethodInfoPtr_IsMaxLengthViolated_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663494);
			DataColumn.NativeMethodInfoPtr_IsNotAllowDBNullViolated_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663495);
			DataColumn.NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663496);
			DataColumn.NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663497);
			DataColumn.NativeMethodInfoPtr_InsureStorage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663498);
			DataColumn.NativeMethodInfoPtr_SetCapacity_Internal_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663499);
			DataColumn.NativeMethodInfoPtr_OnSetDataSet_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663500);
			DataColumn.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663501);
			DataColumn.NativeMethodInfoPtr_ConvertXmlToObject_Internal_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663502);
			DataColumn.NativeMethodInfoPtr_ConvertXmlToObject_Internal_Object_XmlReader_XmlRootAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663503);
			DataColumn.NativeMethodInfoPtr_ConvertObjectToXml_Internal_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663504);
			DataColumn.NativeMethodInfoPtr_ConvertObjectToXml_Internal_Void_Object_XmlWriter_XmlRootAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663505);
			DataColumn.NativeMethodInfoPtr_GetEmptyColumnStore_Internal_Object_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663506);
			DataColumn.NativeMethodInfoPtr_CopyValueIntoStore_Internal_Void_Int32_Object_BitArray_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663507);
			DataColumn.NativeMethodInfoPtr_SetStorage_Internal_Void_Object_BitArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663508);
			DataColumn.NativeMethodInfoPtr_AddDependentColumn_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663509);
			DataColumn.NativeMethodInfoPtr_RemoveDependentColumn_Internal_Void_DataColumn_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663510);
			DataColumn.NativeMethodInfoPtr_HandleDependentColumnList_Internal_Void_DataExpression_DataExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DataColumn>.NativeClassPtr, 100663511);
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00009EE4 File Offset: 0x000080E4
		public DataColumn(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00009EF0 File Offset: 0x000080F0
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00009F18 File Offset: 0x00008118
		public unsafe bool _allowNull
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__allowNull);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__allowNull)) = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00009F3C File Offset: 0x0000813C
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00009F65 File Offset: 0x00008165
		public unsafe string _caption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__caption);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__caption), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00009F8C File Offset: 0x0000818C
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00009FB5 File Offset: 0x000081B5
		public unsafe string _columnName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__columnName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__columnName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00009FDC File Offset: 0x000081DC
		// (set) Token: 0x06000128 RID: 296 RVA: 0x0000A010 File Offset: 0x00008210
		public unsafe Type _dataType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__dataType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__dataType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000129 RID: 297 RVA: 0x0000A038 File Offset: 0x00008238
		// (set) Token: 0x0600012A RID: 298 RVA: 0x0000A060 File Offset: 0x00008260
		public unsafe StorageType _storageType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__storageType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__storageType)) = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600012B RID: 299 RVA: 0x0000A084 File Offset: 0x00008284
		// (set) Token: 0x0600012C RID: 300 RVA: 0x0000A0B8 File Offset: 0x000082B8
		public unsafe Object _defaultValue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__defaultValue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__defaultValue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600012D RID: 301 RVA: 0x0000A0E0 File Offset: 0x000082E0
		// (set) Token: 0x0600012E RID: 302 RVA: 0x0000A108 File Offset: 0x00008308
		public unsafe DataSetDateTime _dateTimeMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__dateTimeMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__dateTimeMode)) = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600012F RID: 303 RVA: 0x0000A12C File Offset: 0x0000832C
		// (set) Token: 0x06000130 RID: 304 RVA: 0x0000A160 File Offset: 0x00008360
		public unsafe DataExpression _expression
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__expression);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataExpression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__expression), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000131 RID: 305 RVA: 0x0000A188 File Offset: 0x00008388
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000A1B0 File Offset: 0x000083B0
		public unsafe int _maxLength
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__maxLength);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__maxLength)) = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000133 RID: 307 RVA: 0x0000A1D4 File Offset: 0x000083D4
		// (set) Token: 0x06000134 RID: 308 RVA: 0x0000A1FC File Offset: 0x000083FC
		public unsafe int _ordinal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__ordinal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__ordinal)) = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000135 RID: 309 RVA: 0x0000A220 File Offset: 0x00008420
		// (set) Token: 0x06000136 RID: 310 RVA: 0x0000A248 File Offset: 0x00008448
		public unsafe bool _readOnly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__readOnly);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__readOnly)) = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000137 RID: 311 RVA: 0x0000A26C File Offset: 0x0000846C
		// (set) Token: 0x06000138 RID: 312 RVA: 0x0000A2A0 File Offset: 0x000084A0
		public unsafe Index _sortIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__sortIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Index>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__sortIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000139 RID: 313 RVA: 0x0000A2C8 File Offset: 0x000084C8
		// (set) Token: 0x0600013A RID: 314 RVA: 0x0000A2FC File Offset: 0x000084FC
		public unsafe DataTable _table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataTable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600013B RID: 315 RVA: 0x0000A324 File Offset: 0x00008524
		// (set) Token: 0x0600013C RID: 316 RVA: 0x0000A34C File Offset: 0x0000854C
		public unsafe bool _unique
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__unique);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__unique)) = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000A370 File Offset: 0x00008570
		// (set) Token: 0x0600013E RID: 318 RVA: 0x0000A398 File Offset: 0x00008598
		public unsafe MappingType _columnMapping
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__columnMapping);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__columnMapping)) = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600013F RID: 319 RVA: 0x0000A3BC File Offset: 0x000085BC
		// (set) Token: 0x06000140 RID: 320 RVA: 0x0000A3E4 File Offset: 0x000085E4
		public unsafe int _hashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__hashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__hashCode)) = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x06000141 RID: 321 RVA: 0x0000A408 File Offset: 0x00008608
		// (set) Token: 0x06000142 RID: 322 RVA: 0x0000A430 File Offset: 0x00008630
		public unsafe int _errors
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__errors);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__errors)) = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000143 RID: 323 RVA: 0x0000A454 File Offset: 0x00008654
		// (set) Token: 0x06000144 RID: 324 RVA: 0x0000A47C File Offset: 0x0000867C
		public unsafe bool _isSqlType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__isSqlType);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__isSqlType)) = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000145 RID: 325 RVA: 0x0000A4A0 File Offset: 0x000086A0
		// (set) Token: 0x06000146 RID: 326 RVA: 0x0000A4C8 File Offset: 0x000086C8
		public unsafe bool _implementsINullable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__implementsINullable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__implementsINullable)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000147 RID: 327 RVA: 0x0000A4EC File Offset: 0x000086EC
		// (set) Token: 0x06000148 RID: 328 RVA: 0x0000A514 File Offset: 0x00008714
		public unsafe bool _implementsIChangeTracking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__implementsIChangeTracking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__implementsIChangeTracking)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000149 RID: 329 RVA: 0x0000A538 File Offset: 0x00008738
		// (set) Token: 0x0600014A RID: 330 RVA: 0x0000A560 File Offset: 0x00008760
		public unsafe bool _implementsIRevertibleChangeTracking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__implementsIRevertibleChangeTracking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__implementsIRevertibleChangeTracking)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x0600014B RID: 331 RVA: 0x0000A584 File Offset: 0x00008784
		// (set) Token: 0x0600014C RID: 332 RVA: 0x0000A5AC File Offset: 0x000087AC
		public unsafe bool _implementsIXMLSerializable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__implementsIXMLSerializable);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__implementsIXMLSerializable)) = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600014D RID: 333 RVA: 0x0000A5D0 File Offset: 0x000087D0
		// (set) Token: 0x0600014E RID: 334 RVA: 0x0000A5F8 File Offset: 0x000087F8
		public unsafe bool _defaultValueIsNull
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__defaultValueIsNull);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__defaultValueIsNull)) = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600014F RID: 335 RVA: 0x0000A61C File Offset: 0x0000881C
		// (set) Token: 0x06000150 RID: 336 RVA: 0x0000A650 File Offset: 0x00008850
		public unsafe List<DataColumn> _dependentColumns
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__dependentColumns);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DataColumn>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__dependentColumns), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000151 RID: 337 RVA: 0x0000A678 File Offset: 0x00008878
		// (set) Token: 0x06000152 RID: 338 RVA: 0x0000A6AC File Offset: 0x000088AC
		public unsafe PropertyCollection _extendedProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__extendedProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__extendedProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000153 RID: 339 RVA: 0x0000A6D4 File Offset: 0x000088D4
		// (set) Token: 0x06000154 RID: 340 RVA: 0x0000A708 File Offset: 0x00008908
		public unsafe DataStorage _storage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__storage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DataStorage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__storage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000155 RID: 341 RVA: 0x0000A730 File Offset: 0x00008930
		// (set) Token: 0x06000156 RID: 342 RVA: 0x0000A764 File Offset: 0x00008964
		public unsafe AutoIncrementValue _autoInc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__autoInc);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AutoIncrementValue>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__autoInc), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000157 RID: 343 RVA: 0x0000A78C File Offset: 0x0000898C
		// (set) Token: 0x06000158 RID: 344 RVA: 0x0000A7B5 File Offset: 0x000089B5
		public unsafe string _columnUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__columnUri);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__columnUri), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000A7DC File Offset: 0x000089DC
		// (set) Token: 0x0600015A RID: 346 RVA: 0x0000A805 File Offset: 0x00008A05
		public unsafe string _columnPrefix
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__columnPrefix);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__columnPrefix), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600015B RID: 347 RVA: 0x0000A82C File Offset: 0x00008A2C
		// (set) Token: 0x0600015C RID: 348 RVA: 0x0000A855 File Offset: 0x00008A55
		public unsafe string _encodedColumnName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__encodedColumnName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__encodedColumnName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x0600015D RID: 349 RVA: 0x0000A87C File Offset: 0x00008A7C
		// (set) Token: 0x0600015E RID: 350 RVA: 0x0000A8B0 File Offset: 0x00008AB0
		public unsafe SimpleType _simpleType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__simpleType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SimpleType>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__simpleType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600015F RID: 351 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		// (set) Token: 0x06000160 RID: 352 RVA: 0x0000A8F6 File Offset: 0x00008AF6
		public unsafe static int s_objectTypeCount
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(DataColumn.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DataColumn.NativeFieldInfoPtr_s_objectTypeCount, (void*)(&value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000161 RID: 353 RVA: 0x0000A908 File Offset: 0x00008B08
		// (set) Token: 0x06000162 RID: 354 RVA: 0x0000A930 File Offset: 0x00008B30
		public unsafe int _objectID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__objectID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr__objectID)) = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000163 RID: 355 RVA: 0x0000A954 File Offset: 0x00008B54
		// (set) Token: 0x06000164 RID: 356 RVA: 0x0000A97D File Offset: 0x00008B7D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000165 RID: 357 RVA: 0x0000A9A4 File Offset: 0x00008BA4
		// (set) Token: 0x06000166 RID: 358 RVA: 0x0000A9D8 File Offset: 0x00008BD8
		public unsafe PropertyChangedEventHandler PropertyChanging
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr_PropertyChanging);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyChangedEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DataColumn.NativeFieldInfoPtr_PropertyChanging), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeFieldInfoPtr__allowNull;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeFieldInfoPtr__caption;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeFieldInfoPtr__columnName;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeFieldInfoPtr__dataType;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeFieldInfoPtr__storageType;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeFieldInfoPtr__defaultValue;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr__dateTimeMode;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr__expression;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeFieldInfoPtr__maxLength;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeFieldInfoPtr__ordinal;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr__readOnly;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr__sortIndex;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeFieldInfoPtr__table;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeFieldInfoPtr__unique;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeFieldInfoPtr__columnMapping;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr__hashCode;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr__errors;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr__isSqlType;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr__implementsINullable;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr__implementsIChangeTracking;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr__implementsIRevertibleChangeTracking;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr__implementsIXMLSerializable;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeFieldInfoPtr__defaultValueIsNull;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeFieldInfoPtr__dependentColumns;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeFieldInfoPtr__extendedProperties;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeFieldInfoPtr__storage;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr__autoInc;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr__columnUri;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr__columnPrefix;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr__encodedColumnName;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr__simpleType;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeFieldInfoPtr_s_objectTypeCount;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeFieldInfoPtr__objectID;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeFieldInfoPtr_PropertyChanging;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Type_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Type_String_MappingType_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_UpdateColumnType_Private_Void_Type_StorageType_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowDBNull_Public_get_Boolean_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowDBNull_Public_set_Void_Boolean_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoIncrement_Public_get_Boolean_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoIncrement_Public_set_Void_Boolean_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoIncrementCurrent_Internal_get_Object_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoIncrementCurrent_Internal_set_Void_Object_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoInc_Internal_get_AutoIncrementValue_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoIncrementSeed_Public_get_Int64_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoIncrementSeed_Public_set_Void_Int64_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_get_AutoIncrementStep_Public_get_Int64_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_set_AutoIncrementStep_Public_set_Void_Int64_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_get_Caption_Public_get_String_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_set_Caption_Public_set_Void_String_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_get_ColumnName_Public_get_String_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_set_ColumnName_Public_set_Void_String_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_get_EncodedColumnName_Internal_get_String_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_get_FormatProvider_Internal_get_IFormatProvider_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_get_Locale_Internal_get_CultureInfo_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectID_Internal_get_Int32_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_get_Prefix_Public_get_String_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_set_Prefix_Public_set_Void_String_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_GetColumnValueAsString_Internal_String_DataRow_DataRowVersion_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_get_Computed_Internal_get_Boolean_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_get_DataExpression_Internal_get_DataExpression_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_get_DataType_Public_get_Type_0;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_set_DataType_Public_set_Void_Type_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_get_DateTimeMode_Public_get_DataSetDateTime_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_set_DateTimeMode_Public_set_Void_DataSetDateTime_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValue_Public_get_Object_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_set_DefaultValue_Public_set_Void_Object_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_get_DefaultValueIsNull_Internal_get_Boolean_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_get_Expression_Public_get_String_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_set_Expression_Public_set_Void_String_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_get_ExtendedProperties_Public_get_PropertyCollection_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_get_HasData_Internal_get_Boolean_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_get_ImplementsINullable_Internal_get_Boolean_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_get_ImplementsIChangeTracking_Internal_get_Boolean_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_get_ImplementsIRevertibleChangeTracking_Internal_get_Boolean_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_get_IsValueType_Internal_get_Boolean_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_get_IsSqlType_Internal_get_Boolean_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_SetMaxLengthSimpleType_Private_Void_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_get_MaxLength_Public_get_Int32_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxLength_Public_set_Void_Int32_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_get_Namespace_Public_get_String_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_set_Namespace_Public_set_Void_String_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_get_Ordinal_Public_get_Int32_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_SetOrdinalInternal_Internal_Void_Int32_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_get_ReadOnly_Public_get_Boolean_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_set_ReadOnly_Public_set_Void_Boolean_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_get_SortIndex_Private_get_Index_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_get_Table_Public_get_DataTable_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_SetTable_Internal_Void_DataTable_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_GetDataRow_Private_DataRow_Int32_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_Object_Int32_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_set_Item_Internal_set_Void_Int32_Object_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_InitializeRecord_Internal_Void_Int32_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Internal_Void_Int32_Object_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_FreeRecord_Internal_Void_Int32_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_get_Unique_Public_get_Boolean_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_set_Unique_Public_set_Void_Boolean_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_InternalUnique_Internal_Void_Boolean_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_get_XmlDataType_Internal_get_String_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_set_XmlDataType_Internal_set_Void_String_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_get_SimpleType_Internal_get_SimpleType_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_set_SimpleType_Internal_set_Void_SimpleType_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_get_ColumnMapping_Public_Virtual_New_get_MappingType_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_set_ColumnMapping_Public_Virtual_New_set_Void_MappingType_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_CheckColumnConstraint_Internal_Void_DataRow_DataRowAction_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_CheckMaxLength_Internal_Boolean_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_CheckMaxLength_Internal_Void_DataRow_0;

		// Token: 0x04000101 RID: 257
		private static readonly IntPtr NativeMethodInfoPtr_CheckNotAllowNull_FamOrAssem_Void_0;

		// Token: 0x04000102 RID: 258
		private static readonly IntPtr NativeMethodInfoPtr_CheckNullable_Internal_Void_DataRow_0;

		// Token: 0x04000103 RID: 259
		private static readonly IntPtr NativeMethodInfoPtr_CheckUnique_Protected_Void_0;

		// Token: 0x04000104 RID: 260
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Internal_Int32_Int32_Int32_0;

		// Token: 0x04000105 RID: 261
		private static readonly IntPtr NativeMethodInfoPtr_CompareValueTo_Internal_Boolean_Int32_Object_Boolean_0;

		// Token: 0x04000106 RID: 262
		private static readonly IntPtr NativeMethodInfoPtr_CompareValueTo_Internal_Int32_Int32_Object_0;

		// Token: 0x04000107 RID: 263
		private static readonly IntPtr NativeMethodInfoPtr_ConvertValue_Internal_Object_Object_0;

		// Token: 0x04000108 RID: 264
		private static readonly IntPtr NativeMethodInfoPtr_Copy_Internal_Void_Int32_Int32_0;

		// Token: 0x04000109 RID: 265
		private static readonly IntPtr NativeMethodInfoPtr_Clone_Internal_DataColumn_0;

		// Token: 0x0400010A RID: 266
		private static readonly IntPtr NativeMethodInfoPtr_GetAggregateValue_Internal_Object_Il2CppStructArray_1_Int32_AggregateType_0;

		// Token: 0x0400010B RID: 267
		private static readonly IntPtr NativeMethodInfoPtr_GetStringLength_Private_Int32_Int32_0;

		// Token: 0x0400010C RID: 268
		private static readonly IntPtr NativeMethodInfoPtr_Init_Internal_Void_Int32_0;

		// Token: 0x0400010D RID: 269
		private static readonly IntPtr NativeMethodInfoPtr_IsAutoIncrementType_Internal_Static_Boolean_Type_0;

		// Token: 0x0400010E RID: 270
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCustomType_Internal_get_Boolean_0;

		// Token: 0x0400010F RID: 271
		private static readonly IntPtr NativeMethodInfoPtr_IsValueCustomTypeInstance_Internal_Boolean_Object_0;

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeMethodInfoPtr_get_ImplementsIXMLSerializable_Internal_get_Boolean_0;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeMethodInfoPtr_IsInRelation_Internal_Boolean_0;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeMethodInfoPtr_IsMaxLengthViolated_Internal_Boolean_0;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_IsNotAllowDBNullViolated_Internal_Boolean_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr_OnPropertyChanging_Protected_Virtual_New_Void_PropertyChangedEventArgs_0;

		// Token: 0x04000115 RID: 277
		private static readonly IntPtr NativeMethodInfoPtr_RaisePropertyChanging_FamOrAssem_Void_String_0;

		// Token: 0x04000116 RID: 278
		private static readonly IntPtr NativeMethodInfoPtr_InsureStorage_Private_Void_0;

		// Token: 0x04000117 RID: 279
		private static readonly IntPtr NativeMethodInfoPtr_SetCapacity_Internal_Void_Int32_0;

		// Token: 0x04000118 RID: 280
		private static readonly IntPtr NativeMethodInfoPtr_OnSetDataSet_Internal_Void_0;

		// Token: 0x04000119 RID: 281
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400011A RID: 282
		private static readonly IntPtr NativeMethodInfoPtr_ConvertXmlToObject_Internal_Object_String_0;

		// Token: 0x0400011B RID: 283
		private static readonly IntPtr NativeMethodInfoPtr_ConvertXmlToObject_Internal_Object_XmlReader_XmlRootAttribute_0;

		// Token: 0x0400011C RID: 284
		private static readonly IntPtr NativeMethodInfoPtr_ConvertObjectToXml_Internal_String_Object_0;

		// Token: 0x0400011D RID: 285
		private static readonly IntPtr NativeMethodInfoPtr_ConvertObjectToXml_Internal_Void_Object_XmlWriter_XmlRootAttribute_0;

		// Token: 0x0400011E RID: 286
		private static readonly IntPtr NativeMethodInfoPtr_GetEmptyColumnStore_Internal_Object_Int32_0;

		// Token: 0x0400011F RID: 287
		private static readonly IntPtr NativeMethodInfoPtr_CopyValueIntoStore_Internal_Void_Int32_Object_BitArray_Int32_0;

		// Token: 0x04000120 RID: 288
		private static readonly IntPtr NativeMethodInfoPtr_SetStorage_Internal_Void_Object_BitArray_0;

		// Token: 0x04000121 RID: 289
		private static readonly IntPtr NativeMethodInfoPtr_AddDependentColumn_Internal_Void_DataColumn_0;

		// Token: 0x04000122 RID: 290
		private static readonly IntPtr NativeMethodInfoPtr_RemoveDependentColumn_Internal_Void_DataColumn_0;

		// Token: 0x04000123 RID: 291
		private static readonly IntPtr NativeMethodInfoPtr_HandleDependentColumnList_Internal_Void_DataExpression_DataExpression_0;
	}
}
