using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Globalization;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x0200005F RID: 95
	public class SortKeyBuffer : Object
	{
		// Token: 0x0600028E RID: 654 RVA: 0x00010434 File Offset: 0x0000E634
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKeyBuffer(int lcid)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lcid;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00010494 File Offset: 0x0000E694
		[CallerCount(0)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x000104D8 File Offset: 0x0000E6D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188608, RefRangeEnd = 1188610, XrefRangeStart = 1188582, XrefRangeEnd = 1188608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize(CompareOptions options, int lcid, string s, bool frenchSort)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref options;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lcid;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref frenchSort;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_Initialize_Internal_Void_CompareOptions_Int32_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0001056C File Offset: 0x0000E76C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188610, XrefRangeEnd = 1188616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendCJKExtension(byte lv1msb, byte lv1lsb)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lv1msb;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv1lsb;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_AppendCJKExtension_Internal_Void_Byte_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x000105D4 File Offset: 0x0000E7D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188616, XrefRangeEnd = 1188622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendKana(byte category, byte lv1, byte lv2, byte lv3, bool isSmallKana, byte markType, bool isKatakana, bool isHalfWidth)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref category;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv3;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isSmallKana;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref markType;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isKatakana;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isHalfWidth;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_AppendKana_Internal_Void_Byte_Byte_Byte_Byte_Boolean_Byte_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x000106B0 File Offset: 0x0000E8B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1188630, RefRangeEnd = 1188635, XrefRangeStart = 1188622, XrefRangeEnd = 1188630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendNormal(byte category, byte lv1, byte lv2, byte lv3)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref category;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv2;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv3;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_AppendNormal_Internal_Void_Byte_Byte_Byte_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00010740 File Offset: 0x0000E940
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188647, RefRangeEnd = 1188648, XrefRangeStart = 1188635, XrefRangeEnd = 1188647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendLevel5(byte category, byte lv1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref category;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref lv1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_AppendLevel5_Private_Void_Byte_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x000107A8 File Offset: 0x0000E9A8
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1188653, RefRangeEnd = 1188669, XrefRangeStart = 1188648, XrefRangeEnd = 1188653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AppendBufferPrimitive(byte value, ref Il2CppStructArray<byte> buf, ref int bidx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(buf);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bidx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_AppendBufferPrimitive_Private_Void_Byte_byref_Il2CppStructArray_1_Byte_byref_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0001082C File Offset: 0x0000EA2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188669, XrefRangeEnd = 1188670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey GetResultAndReset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_GetResultAndReset_Public_SortKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortKey>(intPtr3) : null;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00010884 File Offset: 0x0000EA84
		[CallerCount(0)]
		public unsafe int GetOptimizedLength(Il2CppStructArray<byte> data, int len, byte defaultValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_GetOptimizedLength_Private_Int32_Il2CppStructArray_1_Byte_Int32_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00010914 File Offset: 0x0000EB14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1188689, RefRangeEnd = 1188692, XrefRangeStart = 1188670, XrefRangeEnd = 1188689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey GetResult()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SortKeyBuffer.NativeMethodInfoPtr_GetResult_Public_SortKey_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortKey>(intPtr3) : null;
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0001096C File Offset: 0x0000EB6C
		// Note: this type is marked as 'beforefieldinit'.
		static SortKeyBuffer()
		{
			Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "SortKeyBuffer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr);
			SortKeyBuffer.NativeFieldInfoPtr_l1b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l1b");
			SortKeyBuffer.NativeFieldInfoPtr_l2b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l2b");
			SortKeyBuffer.NativeFieldInfoPtr_l3b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l3b");
			SortKeyBuffer.NativeFieldInfoPtr_l4sb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l4sb");
			SortKeyBuffer.NativeFieldInfoPtr_l4tb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l4tb");
			SortKeyBuffer.NativeFieldInfoPtr_l4kb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l4kb");
			SortKeyBuffer.NativeFieldInfoPtr_l4wb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l4wb");
			SortKeyBuffer.NativeFieldInfoPtr_l5b = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l5b");
			SortKeyBuffer.NativeFieldInfoPtr_source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "source");
			SortKeyBuffer.NativeFieldInfoPtr_l1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l1");
			SortKeyBuffer.NativeFieldInfoPtr_l2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l2");
			SortKeyBuffer.NativeFieldInfoPtr_l3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l3");
			SortKeyBuffer.NativeFieldInfoPtr_l4s = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l4s");
			SortKeyBuffer.NativeFieldInfoPtr_l4t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l4t");
			SortKeyBuffer.NativeFieldInfoPtr_l4k = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l4k");
			SortKeyBuffer.NativeFieldInfoPtr_l4w = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l4w");
			SortKeyBuffer.NativeFieldInfoPtr_l5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "l5");
			SortKeyBuffer.NativeFieldInfoPtr_lcid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "lcid");
			SortKeyBuffer.NativeFieldInfoPtr_options = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "options");
			SortKeyBuffer.NativeFieldInfoPtr_processLevel2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "processLevel2");
			SortKeyBuffer.NativeFieldInfoPtr_frenchSort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "frenchSort");
			SortKeyBuffer.NativeFieldInfoPtr_frenchSorted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, "frenchSorted");
			SortKeyBuffer.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663583);
			SortKeyBuffer.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663584);
			SortKeyBuffer.NativeMethodInfoPtr_Initialize_Internal_Void_CompareOptions_Int32_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663585);
			SortKeyBuffer.NativeMethodInfoPtr_AppendCJKExtension_Internal_Void_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663586);
			SortKeyBuffer.NativeMethodInfoPtr_AppendKana_Internal_Void_Byte_Byte_Byte_Byte_Boolean_Byte_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663587);
			SortKeyBuffer.NativeMethodInfoPtr_AppendNormal_Internal_Void_Byte_Byte_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663588);
			SortKeyBuffer.NativeMethodInfoPtr_AppendLevel5_Private_Void_Byte_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663589);
			SortKeyBuffer.NativeMethodInfoPtr_AppendBufferPrimitive_Private_Void_Byte_byref_Il2CppStructArray_1_Byte_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663590);
			SortKeyBuffer.NativeMethodInfoPtr_GetResultAndReset_Public_SortKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663591);
			SortKeyBuffer.NativeMethodInfoPtr_GetOptimizedLength_Private_Int32_Il2CppStructArray_1_Byte_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663592);
			SortKeyBuffer.NativeMethodInfoPtr_GetResult_Public_SortKey_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SortKeyBuffer>.NativeClassPtr, 100663593);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000215C File Offset: 0x0000035C
		public SortKeyBuffer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00010C30 File Offset: 0x0000EE30
		// (set) Token: 0x0600029C RID: 668 RVA: 0x00010C64 File Offset: 0x0000EE64
		public unsafe Il2CppStructArray<byte> l1b
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l1b);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l1b), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600029D RID: 669 RVA: 0x00010C8C File Offset: 0x0000EE8C
		// (set) Token: 0x0600029E RID: 670 RVA: 0x00010CC0 File Offset: 0x0000EEC0
		public unsafe Il2CppStructArray<byte> l2b
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l2b);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l2b), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00010CE8 File Offset: 0x0000EEE8
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00010D1C File Offset: 0x0000EF1C
		public unsafe Il2CppStructArray<byte> l3b
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l3b);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l3b), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x00010D44 File Offset: 0x0000EF44
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x00010D78 File Offset: 0x0000EF78
		public unsafe Il2CppStructArray<byte> l4sb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4sb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4sb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x00010DD4 File Offset: 0x0000EFD4
		public unsafe Il2CppStructArray<byte> l4tb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4tb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4tb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00010DFC File Offset: 0x0000EFFC
		// (set) Token: 0x060002A6 RID: 678 RVA: 0x00010E30 File Offset: 0x0000F030
		public unsafe Il2CppStructArray<byte> l4kb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4kb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4kb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x00010E58 File Offset: 0x0000F058
		// (set) Token: 0x060002A8 RID: 680 RVA: 0x00010E8C File Offset: 0x0000F08C
		public unsafe Il2CppStructArray<byte> l4wb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4wb);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4wb), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00010EB4 File Offset: 0x0000F0B4
		// (set) Token: 0x060002AA RID: 682 RVA: 0x00010EE8 File Offset: 0x0000F0E8
		public unsafe Il2CppStructArray<byte> l5b
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l5b);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l5b), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00010F10 File Offset: 0x0000F110
		// (set) Token: 0x060002AC RID: 684 RVA: 0x00010F39 File Offset: 0x0000F139
		public unsafe string source
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_source);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_source), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x060002AD RID: 685 RVA: 0x00010F60 File Offset: 0x0000F160
		// (set) Token: 0x060002AE RID: 686 RVA: 0x00010F88 File Offset: 0x0000F188
		public unsafe int l1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l1)) = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x060002AF RID: 687 RVA: 0x00010FAC File Offset: 0x0000F1AC
		// (set) Token: 0x060002B0 RID: 688 RVA: 0x00010FD4 File Offset: 0x0000F1D4
		public unsafe int l2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l2)) = value;
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00010FF8 File Offset: 0x0000F1F8
		// (set) Token: 0x060002B2 RID: 690 RVA: 0x00011020 File Offset: 0x0000F220
		public unsafe int l3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l3)) = value;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00011044 File Offset: 0x0000F244
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0001106C File Offset: 0x0000F26C
		public unsafe int l4s
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4s);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4s)) = value;
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x00011090 File Offset: 0x0000F290
		// (set) Token: 0x060002B6 RID: 694 RVA: 0x000110B8 File Offset: 0x0000F2B8
		public unsafe int l4t
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4t);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4t)) = value;
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x000110DC File Offset: 0x0000F2DC
		// (set) Token: 0x060002B8 RID: 696 RVA: 0x00011104 File Offset: 0x0000F304
		public unsafe int l4k
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4k);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4k)) = value;
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x00011128 File Offset: 0x0000F328
		// (set) Token: 0x060002BA RID: 698 RVA: 0x00011150 File Offset: 0x0000F350
		public unsafe int l4w
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4w);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l4w)) = value;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002BB RID: 699 RVA: 0x00011174 File Offset: 0x0000F374
		// (set) Token: 0x060002BC RID: 700 RVA: 0x0001119C File Offset: 0x0000F39C
		public unsafe int l5
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l5);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_l5)) = value;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002BD RID: 701 RVA: 0x000111C0 File Offset: 0x0000F3C0
		// (set) Token: 0x060002BE RID: 702 RVA: 0x000111E8 File Offset: 0x0000F3E8
		public unsafe int lcid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_lcid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_lcid)) = value;
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002BF RID: 703 RVA: 0x0001120C File Offset: 0x0000F40C
		// (set) Token: 0x060002C0 RID: 704 RVA: 0x00011234 File Offset: 0x0000F434
		public unsafe CompareOptions options
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_options);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_options)) = value;
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x00011258 File Offset: 0x0000F458
		// (set) Token: 0x060002C2 RID: 706 RVA: 0x00011280 File Offset: 0x0000F480
		public unsafe bool processLevel2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_processLevel2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_processLevel2)) = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x000112A4 File Offset: 0x0000F4A4
		// (set) Token: 0x060002C4 RID: 708 RVA: 0x000112CC File Offset: 0x0000F4CC
		public unsafe bool frenchSort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_frenchSort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_frenchSort)) = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x000112F0 File Offset: 0x0000F4F0
		// (set) Token: 0x060002C6 RID: 710 RVA: 0x00011318 File Offset: 0x0000F518
		public unsafe bool frenchSorted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_frenchSorted);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SortKeyBuffer.NativeFieldInfoPtr_frenchSorted)) = value;
			}
		}

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeFieldInfoPtr_l1b;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeFieldInfoPtr_l2b;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeFieldInfoPtr_l3b;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeFieldInfoPtr_l4sb;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeFieldInfoPtr_l4tb;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeFieldInfoPtr_l4kb;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeFieldInfoPtr_l4wb;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeFieldInfoPtr_l5b;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeFieldInfoPtr_source;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeFieldInfoPtr_l1;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeFieldInfoPtr_l2;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeFieldInfoPtr_l3;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeFieldInfoPtr_l4s;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeFieldInfoPtr_l4t;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeFieldInfoPtr_l4k;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeFieldInfoPtr_l4w;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeFieldInfoPtr_l5;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeFieldInfoPtr_lcid;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeFieldInfoPtr_options;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeFieldInfoPtr_processLevel2;

		// Token: 0x04000352 RID: 850
		private static readonly IntPtr NativeFieldInfoPtr_frenchSort;

		// Token: 0x04000353 RID: 851
		private static readonly IntPtr NativeFieldInfoPtr_frenchSorted;

		// Token: 0x04000354 RID: 852
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

		// Token: 0x04000355 RID: 853
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Internal_Void_CompareOptions_Int32_String_Boolean_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_AppendCJKExtension_Internal_Void_Byte_Byte_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_AppendKana_Internal_Void_Byte_Byte_Byte_Byte_Boolean_Byte_Boolean_Boolean_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_AppendNormal_Internal_Void_Byte_Byte_Byte_Byte_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_AppendLevel5_Private_Void_Byte_Byte_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_AppendBufferPrimitive_Private_Void_Byte_byref_Il2CppStructArray_1_Byte_byref_Int32_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_GetResultAndReset_Public_SortKey_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_GetOptimizedLength_Private_Int32_Il2CppStructArray_1_Byte_Int32_Byte_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_GetResult_Public_SortKey_0;
	}
}
