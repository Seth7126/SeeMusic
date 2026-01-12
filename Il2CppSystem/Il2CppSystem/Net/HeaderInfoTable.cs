using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;

namespace Il2CppSystem.Net
{
	// Token: 0x020001B6 RID: 438
	public class HeaderInfoTable : Object
	{
		// Token: 0x06001924 RID: 6436 RVA: 0x00081814 File Offset: 0x0007FA14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593437, XrefRangeEnd = 593442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray ParseSingleValue(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfoTable.NativeMethodInfoPtr_ParseSingleValue_Private_Static_Il2CppStringArray_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x00081874 File Offset: 0x0007FA74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 593442, XrefRangeEnd = 593465, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStringArray ParseMultiValue(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfoTable.NativeMethodInfoPtr_ParseMultiValue_Private_Static_Il2CppStringArray_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr3) : null;
			}
		}

		// Token: 0x17000784 RID: 1924
		public unsafe HeaderInfo this[string name]
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 593471, RefRangeEnd = 593475, XrefRangeStart = 593465, XrefRangeEnd = 593471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfoTable.NativeMethodInfoPtr_get_Item_Internal_get_HeaderInfo_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<HeaderInfo>(intPtr3) : null;
				}
			}
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x00081944 File Offset: 0x0007FB44
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe HeaderInfoTable()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(HeaderInfoTable.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x00081990 File Offset: 0x0007FB90
		// Note: this type is marked as 'beforefieldinit'.
		static HeaderInfoTable()
		{
			Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net", "HeaderInfoTable");
			HeaderInfoTable.NativeFieldInfoPtr_HeaderHashTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr, "HeaderHashTable");
			HeaderInfoTable.NativeFieldInfoPtr_UnknownHeaderInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr, "UnknownHeaderInfo");
			HeaderInfoTable.NativeFieldInfoPtr_SingleParser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr, "SingleParser");
			HeaderInfoTable.NativeFieldInfoPtr_MultiParser = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr, "MultiParser");
			HeaderInfoTable.NativeMethodInfoPtr_ParseSingleValue_Private_Static_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr, 100666541);
			HeaderInfoTable.NativeMethodInfoPtr_ParseMultiValue_Private_Static_Il2CppStringArray_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr, 100666542);
			HeaderInfoTable.NativeMethodInfoPtr_get_Item_Internal_get_HeaderInfo_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr, 100666544);
			HeaderInfoTable.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<HeaderInfoTable>.NativeClassPtr, 100666545);
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x0000257C File Offset: 0x0000077C
		public HeaderInfoTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x0600192A RID: 6442 RVA: 0x00081A58 File Offset: 0x0007FC58
		// (set) Token: 0x0600192B RID: 6443 RVA: 0x00081A83 File Offset: 0x0007FC83
		public unsafe static Hashtable HeaderHashTable
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HeaderInfoTable.NativeFieldInfoPtr_HeaderHashTable, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HeaderInfoTable.NativeFieldInfoPtr_HeaderHashTable, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x0600192C RID: 6444 RVA: 0x00081A98 File Offset: 0x0007FC98
		// (set) Token: 0x0600192D RID: 6445 RVA: 0x00081AC3 File Offset: 0x0007FCC3
		public unsafe static HeaderInfo UnknownHeaderInfo
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HeaderInfoTable.NativeFieldInfoPtr_UnknownHeaderInfo, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HeaderInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HeaderInfoTable.NativeFieldInfoPtr_UnknownHeaderInfo, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x00081AD8 File Offset: 0x0007FCD8
		// (set) Token: 0x0600192F RID: 6447 RVA: 0x00081B03 File Offset: 0x0007FD03
		public unsafe static HeaderParser SingleParser
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HeaderInfoTable.NativeFieldInfoPtr_SingleParser, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HeaderParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HeaderInfoTable.NativeFieldInfoPtr_SingleParser, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06001930 RID: 6448 RVA: 0x00081B18 File Offset: 0x0007FD18
		// (set) Token: 0x06001931 RID: 6449 RVA: 0x00081B43 File Offset: 0x0007FD43
		public unsafe static HeaderParser MultiParser
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(HeaderInfoTable.NativeFieldInfoPtr_MultiParser, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HeaderParser>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(HeaderInfoTable.NativeFieldInfoPtr_MultiParser, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040014DD RID: 5341
		private static readonly IntPtr NativeFieldInfoPtr_HeaderHashTable;

		// Token: 0x040014DE RID: 5342
		private static readonly IntPtr NativeFieldInfoPtr_UnknownHeaderInfo;

		// Token: 0x040014DF RID: 5343
		private static readonly IntPtr NativeFieldInfoPtr_SingleParser;

		// Token: 0x040014E0 RID: 5344
		private static readonly IntPtr NativeFieldInfoPtr_MultiParser;

		// Token: 0x040014E1 RID: 5345
		private static readonly IntPtr NativeMethodInfoPtr_ParseSingleValue_Private_Static_Il2CppStringArray_String_0;

		// Token: 0x040014E2 RID: 5346
		private static readonly IntPtr NativeMethodInfoPtr_ParseMultiValue_Private_Static_Il2CppStringArray_String_0;

		// Token: 0x040014E3 RID: 5347
		private static readonly IntPtr NativeMethodInfoPtr_get_Item_Internal_get_HeaderInfo_String_0;

		// Token: 0x040014E4 RID: 5348
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
