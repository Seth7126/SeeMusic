using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000221 RID: 545
	public class TermInfoReader : Object
	{
		// Token: 0x06001B58 RID: 7000 RVA: 0x000A4A88 File Offset: 0x000A2C88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1286949, RefRangeEnd = 1286950, XrefRangeStart = 1286936, XrefRangeEnd = 1286949, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TermInfoReader(string term, string filename)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(term);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(filename);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr__ctor_Public_Void_String_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x000A4B04 File Offset: 0x000A2D04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286950, XrefRangeEnd = 1286960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TermInfoReader(string term, Il2CppStructArray<byte> buffer)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(term);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x000A4B80 File Offset: 0x000A2D80
		[CallerCount(0)]
		public unsafe void DetermineVersion(short magic)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref magic;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_DetermineVersion_Private_Void_Int16_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x000A4BD4 File Offset: 0x000A2DD4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1286964, RefRangeEnd = 1286968, XrefRangeStart = 1286960, XrefRangeEnd = 1286964, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadHeader(Il2CppStructArray<byte> buffer, ref int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_ReadHeader_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x000A4C44 File Offset: 0x000A2E44
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1286970, RefRangeEnd = 1286974, XrefRangeStart = 1286968, XrefRangeEnd = 1286970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReadNames(Il2CppStructArray<byte> buffer, ref int position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_ReadNames_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001B5D RID: 7005 RVA: 0x000A4CB4 File Offset: 0x000A2EB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1286974, RefRangeEnd = 1286977, XrefRangeStart = 1286974, XrefRangeEnd = 1286974, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Get(TermInfoNumbers number)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref number;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_Get_Public_Int32_TermInfoNumbers_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001B5E RID: 7006 RVA: 0x000A4D18 File Offset: 0x000A2F18
		[CallerCount(14)]
		[CachedScanResults(RefRangeStart = 1286980, RefRangeEnd = 1286994, XrefRangeStart = 1286977, XrefRangeEnd = 1286980, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string Get(TermInfoStrings tstr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tstr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_Get_Public_String_TermInfoStrings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x000A4D78 File Offset: 0x000A2F78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1286994, XrefRangeEnd = 1287000, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetStringBytes(TermInfoStrings tstr)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tstr;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_GetStringBytes_Public_Il2CppStructArray_1_Byte_TermInfoStrings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x000A4DE0 File Offset: 0x000A2FE0
		[CallerCount(0)]
		public unsafe short GetInt16(Il2CppStructArray<byte> buffer, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_GetInt16_Private_Int16_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x000A4E5C File Offset: 0x000A305C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287000, XrefRangeEnd = 1287002, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetString(Il2CppStructArray<byte> buffer, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_GetString_Private_String_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x000A4ED4 File Offset: 0x000A30D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1287002, XrefRangeEnd = 1287007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Il2CppStructArray<byte> GetStringBytes(Il2CppStructArray<byte> buffer, int offset)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref offset;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TermInfoReader.NativeMethodInfoPtr_GetStringBytes_Private_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x000A4F54 File Offset: 0x000A3154
		// Note: this type is marked as 'beforefieldinit'.
		static TermInfoReader()
		{
			Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "TermInfoReader");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr);
			TermInfoReader.NativeFieldInfoPtr_boolSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, "boolSize");
			TermInfoReader.NativeFieldInfoPtr_numSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, "numSize");
			TermInfoReader.NativeFieldInfoPtr_strOffsets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, "strOffsets");
			TermInfoReader.NativeFieldInfoPtr_buffer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, "buffer");
			TermInfoReader.NativeFieldInfoPtr_booleansOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, "booleansOffset");
			TermInfoReader.NativeFieldInfoPtr_intOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, "intOffset");
			TermInfoReader.NativeMethodInfoPtr__ctor_Public_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667527);
			TermInfoReader.NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667528);
			TermInfoReader.NativeMethodInfoPtr_DetermineVersion_Private_Void_Int16_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667529);
			TermInfoReader.NativeMethodInfoPtr_ReadHeader_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667530);
			TermInfoReader.NativeMethodInfoPtr_ReadNames_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667531);
			TermInfoReader.NativeMethodInfoPtr_Get_Public_Int32_TermInfoNumbers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667532);
			TermInfoReader.NativeMethodInfoPtr_Get_Public_String_TermInfoStrings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667533);
			TermInfoReader.NativeMethodInfoPtr_GetStringBytes_Public_Il2CppStructArray_1_Byte_TermInfoStrings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667534);
			TermInfoReader.NativeMethodInfoPtr_GetInt16_Private_Int16_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667535);
			TermInfoReader.NativeMethodInfoPtr_GetString_Private_String_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667536);
			TermInfoReader.NativeMethodInfoPtr_GetStringBytes_Private_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TermInfoReader>.NativeClassPtr, 100667537);
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0000215C File Offset: 0x0000035C
		public TermInfoReader(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x06001B65 RID: 7013 RVA: 0x000A50D8 File Offset: 0x000A32D8
		// (set) Token: 0x06001B66 RID: 7014 RVA: 0x000A5100 File Offset: 0x000A3300
		public unsafe int boolSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_boolSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_boolSize)) = value;
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001B67 RID: 7015 RVA: 0x000A5124 File Offset: 0x000A3324
		// (set) Token: 0x06001B68 RID: 7016 RVA: 0x000A514C File Offset: 0x000A334C
		public unsafe int numSize
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_numSize);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_numSize)) = value;
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001B69 RID: 7017 RVA: 0x000A5170 File Offset: 0x000A3370
		// (set) Token: 0x06001B6A RID: 7018 RVA: 0x000A5198 File Offset: 0x000A3398
		public unsafe int strOffsets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_strOffsets);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_strOffsets)) = value;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001B6B RID: 7019 RVA: 0x000A51BC File Offset: 0x000A33BC
		// (set) Token: 0x06001B6C RID: 7020 RVA: 0x000A51F0 File Offset: 0x000A33F0
		public unsafe Il2CppStructArray<byte> buffer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_buffer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_buffer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x06001B6D RID: 7021 RVA: 0x000A5218 File Offset: 0x000A3418
		// (set) Token: 0x06001B6E RID: 7022 RVA: 0x000A5240 File Offset: 0x000A3440
		public unsafe int booleansOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_booleansOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_booleansOffset)) = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06001B6F RID: 7023 RVA: 0x000A5264 File Offset: 0x000A3464
		// (set) Token: 0x06001B70 RID: 7024 RVA: 0x000A528C File Offset: 0x000A348C
		public unsafe int intOffset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_intOffset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TermInfoReader.NativeFieldInfoPtr_intOffset)) = value;
			}
		}

		// Token: 0x0400192A RID: 6442
		private static readonly IntPtr NativeFieldInfoPtr_boolSize;

		// Token: 0x0400192B RID: 6443
		private static readonly IntPtr NativeFieldInfoPtr_numSize;

		// Token: 0x0400192C RID: 6444
		private static readonly IntPtr NativeFieldInfoPtr_strOffsets;

		// Token: 0x0400192D RID: 6445
		private static readonly IntPtr NativeFieldInfoPtr_buffer;

		// Token: 0x0400192E RID: 6446
		private static readonly IntPtr NativeFieldInfoPtr_booleansOffset;

		// Token: 0x0400192F RID: 6447
		private static readonly IntPtr NativeFieldInfoPtr_intOffset;

		// Token: 0x04001930 RID: 6448
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_String_0;

		// Token: 0x04001931 RID: 6449
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04001932 RID: 6450
		private static readonly IntPtr NativeMethodInfoPtr_DetermineVersion_Private_Void_Int16_0;

		// Token: 0x04001933 RID: 6451
		private static readonly IntPtr NativeMethodInfoPtr_ReadHeader_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_0;

		// Token: 0x04001934 RID: 6452
		private static readonly IntPtr NativeMethodInfoPtr_ReadNames_Private_Void_Il2CppStructArray_1_Byte_byref_Int32_0;

		// Token: 0x04001935 RID: 6453
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_Int32_TermInfoNumbers_0;

		// Token: 0x04001936 RID: 6454
		private static readonly IntPtr NativeMethodInfoPtr_Get_Public_String_TermInfoStrings_0;

		// Token: 0x04001937 RID: 6455
		private static readonly IntPtr NativeMethodInfoPtr_GetStringBytes_Public_Il2CppStructArray_1_Byte_TermInfoStrings_0;

		// Token: 0x04001938 RID: 6456
		private static readonly IntPtr NativeMethodInfoPtr_GetInt16_Private_Int16_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x04001939 RID: 6457
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Private_String_Il2CppStructArray_1_Byte_Int32_0;

		// Token: 0x0400193A RID: 6458
		private static readonly IntPtr NativeMethodInfoPtr_GetStringBytes_Private_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_0;
	}
}
