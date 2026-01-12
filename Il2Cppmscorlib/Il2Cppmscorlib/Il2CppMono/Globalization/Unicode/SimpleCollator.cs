using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Globalization;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x0200005A RID: 90
	public class SimpleCollator : Object
	{
		// Token: 0x06000232 RID: 562 RVA: 0x0000D768 File Offset: 0x0000B968
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188080, RefRangeEnd = 1188081, XrefRangeStart = 1188047, XrefRangeEnd = 1188080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SimpleCollator(CultureInfo culture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr__ctor_Public_Void_CultureInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000D7CC File Offset: 0x0000B9CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188081, XrefRangeEnd = 1188089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCJKTable(CultureInfo culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(cjkIndexer);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &catTable;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lv1Table;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(lv2Indexer);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lv2Table;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_SetCJKTable_Private_Void_CultureInfo_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			cjkIndexer = ((intPtr5 == 0) ? null : new CodePointIndexer(intPtr5));
			IntPtr intPtr6 = intPtr2;
			lv2Indexer = ((intPtr6 == 0) ? null : new CodePointIndexer(intPtr6));
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000D8D4 File Offset: 0x0000BAD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188089, XrefRangeEnd = 1188090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static CultureInfo GetNeutralCulture(CultureInfo info)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(info);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetNeutralCulture_Private_Static_CultureInfo_CultureInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr3) : null;
			}
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000D934 File Offset: 0x0000BB34
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 1188092, RefRangeEnd = 1188103, XrefRangeStart = 1188090, XrefRangeEnd = 1188092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte Category(int cp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_Category_Private_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000D998 File Offset: 0x0000BB98
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1188105, RefRangeEnd = 1188111, XrefRangeStart = 1188103, XrefRangeEnd = 1188105, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte Level1(int cp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_Level1_Private_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000D9FC File Offset: 0x0000BBFC
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1188117, RefRangeEnd = 1188130, XrefRangeStart = 1188111, XrefRangeEnd = 1188117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe byte Level2(int cp, SimpleCollator.ExtenderType ext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_Level2_Private_Byte_Int32_ExtenderType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000DA74 File Offset: 0x0000BC74
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1188131, RefRangeEnd = 1188135, XrefRangeStart = 1188130, XrefRangeEnd = 1188131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsHalfKana(int cp, CompareOptions opt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IsHalfKana_Private_Static_Boolean_Int32_CompareOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000DADC File Offset: 0x0000BCDC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1188141, RefRangeEnd = 1188148, XrefRangeStart = 1188135, XrefRangeEnd = 1188141, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Contraction GetContraction(string s, int start, int end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetContraction_Private_Contraction_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Contraction>(intPtr3) : null;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000DB70 File Offset: 0x0000BD70
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188152, RefRangeEnd = 1188154, XrefRangeStart = 1188148, XrefRangeEnd = 1188152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Contraction GetContraction(string s, int start, int end, Il2CppReferenceArray<Contraction> clist)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clist);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetContraction_Private_Contraction_String_Int32_Int32_Il2CppReferenceArray_1_Contraction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Contraction>(intPtr3) : null;
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000DC1C File Offset: 0x0000BE1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188154, XrefRangeEnd = 1188160, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Contraction GetTailContraction(string s, int start, int end)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetTailContraction_Private_Contraction_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Contraction>(intPtr3) : null;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000DCB0 File Offset: 0x0000BEB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188164, RefRangeEnd = 1188166, XrefRangeStart = 1188160, XrefRangeEnd = 1188164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Contraction GetTailContraction(string s, int start, int end, Il2CppReferenceArray<Contraction> clist)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(clist);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetTailContraction_Private_Contraction_String_Int32_Int32_Il2CppReferenceArray_1_Contraction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Contraction>(intPtr3) : null;
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000DD5C File Offset: 0x0000BF5C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1188192, RefRangeEnd = 1188200, XrefRangeStart = 1188166, XrefRangeEnd = 1188192, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FilterOptions(int i, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_FilterOptions_Private_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000DDD4 File Offset: 0x0000BFD4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1188200, RefRangeEnd = 1188205, XrefRangeStart = 1188200, XrefRangeEnd = 1188200, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SimpleCollator.ExtenderType GetExtenderType(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetExtenderType_Private_ExtenderType_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000DE38 File Offset: 0x0000C038
		[CallerCount(0)]
		public unsafe static byte ToDashTypeValue(SimpleCollator.ExtenderType ext, CompareOptions opt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref ext;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_ToDashTypeValue_Private_Static_Byte_ExtenderType_CompareOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000DEA0 File Offset: 0x0000C0A0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1188209, RefRangeEnd = 1188213, XrefRangeStart = 1188205, XrefRangeEnd = 1188209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int FilterExtender(int i, SimpleCollator.ExtenderType ext, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ext;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_FilterExtender_Private_Int32_Int32_ExtenderType_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000DF28 File Offset: 0x0000C128
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1188217, RefRangeEnd = 1188222, XrefRangeStart = 1188213, XrefRangeEnd = 1188217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsIgnorable(int i, CompareOptions opt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IsIgnorable_Private_Static_Boolean_Int32_CompareOptions_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000DF90 File Offset: 0x0000C190
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188222, RefRangeEnd = 1188224, XrefRangeStart = 1188222, XrefRangeEnd = 1188222, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSafe(int i)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IsSafe_Private_Boolean_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000DFF4 File Offset: 0x0000C1F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188224, XrefRangeEnd = 1188231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual SortKey GetSortKey(string s, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetSortKey_Public_Virtual_Final_New_SortKey_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortKey>(intPtr3) : null;
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000E074 File Offset: 0x0000C274
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188231, XrefRangeEnd = 1188238, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SortKey GetSortKey(string s, int start, int length, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetSortKey_Public_SortKey_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<SortKey>(intPtr3) : null;
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000E11C File Offset: 0x0000C31C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1188269, RefRangeEnd = 1188272, XrefRangeStart = 1188238, XrefRangeEnd = 1188269, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void GetSortKey(string s, int start, int end, SortKeyBuffer buf, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buf);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_GetSortKey_Private_Void_String_Int32_Int32_SortKeyBuffer_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000E1C8 File Offset: 0x0000C3C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188282, RefRangeEnd = 1188283, XrefRangeStart = 1188272, XrefRangeEnd = 1188282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillSortKeyRaw(int i, SimpleCollator.ExtenderType ext, SortKeyBuffer buf, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ext;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buf);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_FillSortKeyRaw_Private_Void_Int32_ExtenderType_SortKeyBuffer_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000E25C File Offset: 0x0000C45C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188283, XrefRangeEnd = 1188287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FillSurrogateSortKeyRaw(int i, SortKeyBuffer buf)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buf);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_FillSurrogateSortKeyRaw_Private_Void_Int32_SortKeyBuffer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000E2C8 File Offset: 0x0000C4C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188287, XrefRangeEnd = 1188288, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int System_Globalization_ISimpleCollator_Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len2;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_System_Globalization_ISimpleCollator_Compare_Private_Virtual_Final_New_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000E3A8 File Offset: 0x0000C5A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188289, RefRangeEnd = 1188290, XrefRangeStart = 1188288, XrefRangeEnd = 1188289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len2;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref options;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_Compare_Internal_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000E488 File Offset: 0x0000C688
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188290, XrefRangeEnd = 1188291, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearBuffer(byte* buffer, int size)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(buffer);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref size;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_ClearBuffer_Private_Void_ptr_Byte_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000E4F4 File Offset: 0x0000C6F4
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1188432, RefRangeEnd = 1188437, XrefRangeStart = 1188291, XrefRangeEnd = 1188432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int CompareInternal(string s1, int idx1, int len1, string s2, int idx2, int len2, out bool targetConsumed, out bool sourceConsumed, bool skipHeadingExtenders, bool immediateBreakup, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)11) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len1;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(s2);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref len2;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &targetConsumed;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &sourceConsumed;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipHeadingExtenders;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref immediateBreakup;
			ptr[checked(unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_CompareInternal_Private_Int32_String_Int32_Int32_String_Int32_Int32_byref_Boolean_byref_Boolean_Boolean_Boolean_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000E624 File Offset: 0x0000C824
		[CallerCount(0)]
		public unsafe int CompareFlagPair(bool b1, bool b2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref b1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_CompareFlagPair_Private_Int32_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000E69C File Offset: 0x0000C89C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188437, XrefRangeEnd = 1188438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsPrefix(string src, string target, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IsPrefix_Public_Virtual_Final_New_Boolean_String_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000E730 File Offset: 0x0000C930
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188439, RefRangeEnd = 1188440, XrefRangeStart = 1188438, XrefRangeEnd = 1188439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPrefix(string s, string target, int start, int length, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IsPrefix_Public_Boolean_String_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000E7E8 File Offset: 0x0000C9E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188440, XrefRangeEnd = 1188441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsPrefix(string s, string target, int start, int length, bool skipHeadingExtenders, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref skipHeadingExtenders;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IsPrefix_Private_Boolean_String_String_Int32_Int32_Boolean_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000E8B4 File Offset: 0x0000CAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188441, XrefRangeEnd = 1188442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual bool IsSuffix(string src, string target, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(src);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IsSuffix_Public_Virtual_Final_New_Boolean_String_String_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000E948 File Offset: 0x0000CB48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188442, XrefRangeEnd = 1188443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsSuffix(string s, string target, int start, int length, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IsSuffix_Public_Boolean_String_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000EA00 File Offset: 0x0000CC00
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188443, XrefRangeEnd = 1188450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int QuickIndexOf(string s, string target, int start, int length, out bool testWasUnable)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &testWasUnable;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_QuickIndexOf_Private_Int32_String_String_Int32_Int32_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000EABC File Offset: 0x0000CCBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188450, XrefRangeEnd = 1188456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int IndexOf(string s, string target, int start, int length, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_String_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000EB74 File Offset: 0x0000CD74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188456, XrefRangeEnd = 1188459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfOrdinal(string s, string target, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IndexOfOrdinal_Private_Int32_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000EC1C File Offset: 0x0000CE1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188459, XrefRangeEnd = 1188460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfOrdinal(string s, char target, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref target;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IndexOfOrdinal_Private_Int32_String_Char_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000ECBC File Offset: 0x0000CEBC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188460, XrefRangeEnd = 1188463, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOfSortKey(string s, int start, int length, byte* sortkey, char target, int ti, bool noLv4, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortkey);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref target;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ti;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noLv4;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IndexOfSortKey_Private_Int32_String_Int32_Int32_ptr_Byte_Char_Int32_Boolean_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000EDB0 File Offset: 0x0000CFB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188495, RefRangeEnd = 1188496, XrefRangeStart = 1188463, XrefRangeEnd = 1188495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int IndexOf(string s, string target, int start, int length, byte* targetSortKey, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetSortKey);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_IndexOf_Private_Int32_String_String_Int32_Int32_ptr_Byte_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000EE84 File Offset: 0x0000D084
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188497, RefRangeEnd = 1188499, XrefRangeStart = 1188496, XrefRangeEnd = 1188497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual int LastIndexOf(string s, string target, int start, int length, CompareOptions opt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opt;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_LastIndexOf_Public_Virtual_Final_New_Int32_String_String_Int32_Int32_CompareOptions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000EF3C File Offset: 0x0000D13C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188499, XrefRangeEnd = 1188503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfOrdinal(string s, string target, int start, int length)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_LastIndexOfOrdinal_Private_Int32_String_String_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000EFE4 File Offset: 0x0000D1E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188506, RefRangeEnd = 1188507, XrefRangeStart = 1188503, XrefRangeEnd = 1188506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOfSortKey(string s, int start, int orgStart, int length, byte* sortkey, int ti, bool noLv4, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref orgStart;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortkey);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ti;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noLv4;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_LastIndexOfSortKey_Private_Int32_String_Int32_Int32_Int32_ptr_Byte_Int32_Boolean_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000F0D8 File Offset: 0x0000D2D8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188537, RefRangeEnd = 1188539, XrefRangeStart = 1188507, XrefRangeEnd = 1188537, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int LastIndexOf(string s, string target, int start, int length, byte* targetSortKey, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(target);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetSortKey);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_LastIndexOf_Private_Int32_String_String_Int32_Int32_ptr_Byte_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1188540, RefRangeEnd = 1188542, XrefRangeStart = 1188539, XrefRangeEnd = 1188540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesForward(string s, ref int idx, int end, int ti, byte* sortkey, bool noLv4, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ti;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortkey);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noLv4;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_MatchesForward_Private_Boolean_String_byref_Int32_Int32_Int32_ptr_Byte_Boolean_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000F28C File Offset: 0x0000D48C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188542, XrefRangeEnd = 1188545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesForwardCore(string s, ref int idx, int end, int ti, byte* sortkey, bool noLv4, SimpleCollator.ExtenderType ext, ref Contraction ct, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ti;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortkey);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noLv4;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ext;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(ct);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_MatchesForwardCore_Private_Boolean_String_byref_Int32_Int32_Int32_ptr_Byte_Boolean_ExtenderType_byref_Contraction_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ct = ((intPtr4 == 0) ? null : new Contraction(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000F3B8 File Offset: 0x0000D5B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188545, XrefRangeEnd = 1188567, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesPrimitive(CompareOptions opt, byte* source, int si, SimpleCollator.ExtenderType ext, byte* target, int ti, bool noLv4)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref opt;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(source);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref si;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ext;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(target);
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ti;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noLv4;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_MatchesPrimitive_Private_Boolean_CompareOptions_ptr_Byte_Int32_ExtenderType_ptr_Byte_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000F498 File Offset: 0x0000D698
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1188568, RefRangeEnd = 1188569, XrefRangeStart = 1188567, XrefRangeEnd = 1188568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesBackward(string s, ref int idx, int end, int orgStart, int ti, byte* sortkey, bool noLv4, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref orgStart;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ti;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortkey);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noLv4;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_MatchesBackward_Private_Boolean_String_byref_Int32_Int32_Int32_Int32_ptr_Byte_Boolean_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000F58C File Offset: 0x0000D78C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1188569, XrefRangeEnd = 1188582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool MatchesBackwardCore(string s, ref int idx, int end, int orgStart, int ti, byte* sortkey, bool noLv4, SimpleCollator.ExtenderType ext, ref Contraction ct, ref SimpleCollator.Context ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)10) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(s);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &idx;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref orgStart;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ti;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sortkey);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref noLv4;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ext;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(ct);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &ctx;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.NativeMethodInfoPtr_MatchesBackwardCore_Private_Boolean_String_byref_Int32_Int32_Int32_Int32_ptr_Byte_Boolean_ExtenderType_byref_Contraction_byref_Context_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			ct = ((intPtr4 == 0) ? null : new Contraction(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000F6CC File Offset: 0x0000D8CC
		// Note: this type is marked as 'beforefieldinit'.
		static SimpleCollator()
		{
			Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "SimpleCollator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr);
			SimpleCollator.NativeFieldInfoPtr_invariant = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "invariant");
			SimpleCollator.NativeFieldInfoPtr_textInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "textInfo");
			SimpleCollator.NativeFieldInfoPtr_cjkIndexer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "cjkIndexer");
			SimpleCollator.NativeFieldInfoPtr_contractions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "contractions");
			SimpleCollator.NativeFieldInfoPtr_level2Maps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "level2Maps");
			SimpleCollator.NativeFieldInfoPtr_unsafeFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "unsafeFlags");
			SimpleCollator.NativeFieldInfoPtr_cjkCatTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "cjkCatTable");
			SimpleCollator.NativeFieldInfoPtr_cjkLv1Table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "cjkLv1Table");
			SimpleCollator.NativeFieldInfoPtr_cjkLv2Table = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "cjkLv2Table");
			SimpleCollator.NativeFieldInfoPtr_cjkLv2Indexer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "cjkLv2Indexer");
			SimpleCollator.NativeFieldInfoPtr_lcid = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "lcid");
			SimpleCollator.NativeFieldInfoPtr_frenchSort = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "frenchSort");
			SimpleCollator.NativeMethodInfoPtr__ctor_Public_Void_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663533);
			SimpleCollator.NativeMethodInfoPtr_SetCJKTable_Private_Void_CultureInfo_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663534);
			SimpleCollator.NativeMethodInfoPtr_GetNeutralCulture_Private_Static_CultureInfo_CultureInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663535);
			SimpleCollator.NativeMethodInfoPtr_Category_Private_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663536);
			SimpleCollator.NativeMethodInfoPtr_Level1_Private_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663537);
			SimpleCollator.NativeMethodInfoPtr_Level2_Private_Byte_Int32_ExtenderType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663538);
			SimpleCollator.NativeMethodInfoPtr_IsHalfKana_Private_Static_Boolean_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663539);
			SimpleCollator.NativeMethodInfoPtr_GetContraction_Private_Contraction_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663540);
			SimpleCollator.NativeMethodInfoPtr_GetContraction_Private_Contraction_String_Int32_Int32_Il2CppReferenceArray_1_Contraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663541);
			SimpleCollator.NativeMethodInfoPtr_GetTailContraction_Private_Contraction_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663542);
			SimpleCollator.NativeMethodInfoPtr_GetTailContraction_Private_Contraction_String_Int32_Int32_Il2CppReferenceArray_1_Contraction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663543);
			SimpleCollator.NativeMethodInfoPtr_FilterOptions_Private_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663544);
			SimpleCollator.NativeMethodInfoPtr_GetExtenderType_Private_ExtenderType_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663545);
			SimpleCollator.NativeMethodInfoPtr_ToDashTypeValue_Private_Static_Byte_ExtenderType_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663546);
			SimpleCollator.NativeMethodInfoPtr_FilterExtender_Private_Int32_Int32_ExtenderType_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663547);
			SimpleCollator.NativeMethodInfoPtr_IsIgnorable_Private_Static_Boolean_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663548);
			SimpleCollator.NativeMethodInfoPtr_IsSafe_Private_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663549);
			SimpleCollator.NativeMethodInfoPtr_GetSortKey_Public_Virtual_Final_New_SortKey_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663550);
			SimpleCollator.NativeMethodInfoPtr_GetSortKey_Public_SortKey_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663551);
			SimpleCollator.NativeMethodInfoPtr_GetSortKey_Private_Void_String_Int32_Int32_SortKeyBuffer_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663552);
			SimpleCollator.NativeMethodInfoPtr_FillSortKeyRaw_Private_Void_Int32_ExtenderType_SortKeyBuffer_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663553);
			SimpleCollator.NativeMethodInfoPtr_FillSurrogateSortKeyRaw_Private_Void_Int32_SortKeyBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663554);
			SimpleCollator.NativeMethodInfoPtr_System_Globalization_ISimpleCollator_Compare_Private_Virtual_Final_New_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663555);
			SimpleCollator.NativeMethodInfoPtr_Compare_Internal_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663556);
			SimpleCollator.NativeMethodInfoPtr_ClearBuffer_Private_Void_ptr_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663557);
			SimpleCollator.NativeMethodInfoPtr_CompareInternal_Private_Int32_String_Int32_Int32_String_Int32_Int32_byref_Boolean_byref_Boolean_Boolean_Boolean_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663558);
			SimpleCollator.NativeMethodInfoPtr_CompareFlagPair_Private_Int32_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663559);
			SimpleCollator.NativeMethodInfoPtr_IsPrefix_Public_Virtual_Final_New_Boolean_String_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663560);
			SimpleCollator.NativeMethodInfoPtr_IsPrefix_Public_Boolean_String_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663561);
			SimpleCollator.NativeMethodInfoPtr_IsPrefix_Private_Boolean_String_String_Int32_Int32_Boolean_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663562);
			SimpleCollator.NativeMethodInfoPtr_IsSuffix_Public_Virtual_Final_New_Boolean_String_String_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663563);
			SimpleCollator.NativeMethodInfoPtr_IsSuffix_Public_Boolean_String_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663564);
			SimpleCollator.NativeMethodInfoPtr_QuickIndexOf_Private_Int32_String_String_Int32_Int32_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663565);
			SimpleCollator.NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_String_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663566);
			SimpleCollator.NativeMethodInfoPtr_IndexOfOrdinal_Private_Int32_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663567);
			SimpleCollator.NativeMethodInfoPtr_IndexOfOrdinal_Private_Int32_String_Char_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663568);
			SimpleCollator.NativeMethodInfoPtr_IndexOfSortKey_Private_Int32_String_Int32_Int32_ptr_Byte_Char_Int32_Boolean_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663569);
			SimpleCollator.NativeMethodInfoPtr_IndexOf_Private_Int32_String_String_Int32_Int32_ptr_Byte_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663570);
			SimpleCollator.NativeMethodInfoPtr_LastIndexOf_Public_Virtual_Final_New_Int32_String_String_Int32_Int32_CompareOptions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663571);
			SimpleCollator.NativeMethodInfoPtr_LastIndexOfOrdinal_Private_Int32_String_String_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663572);
			SimpleCollator.NativeMethodInfoPtr_LastIndexOfSortKey_Private_Int32_String_Int32_Int32_Int32_ptr_Byte_Int32_Boolean_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663573);
			SimpleCollator.NativeMethodInfoPtr_LastIndexOf_Private_Int32_String_String_Int32_Int32_ptr_Byte_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663574);
			SimpleCollator.NativeMethodInfoPtr_MatchesForward_Private_Boolean_String_byref_Int32_Int32_Int32_ptr_Byte_Boolean_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663575);
			SimpleCollator.NativeMethodInfoPtr_MatchesForwardCore_Private_Boolean_String_byref_Int32_Int32_Int32_ptr_Byte_Boolean_ExtenderType_byref_Contraction_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663576);
			SimpleCollator.NativeMethodInfoPtr_MatchesPrimitive_Private_Boolean_CompareOptions_ptr_Byte_Int32_ExtenderType_ptr_Byte_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663577);
			SimpleCollator.NativeMethodInfoPtr_MatchesBackward_Private_Boolean_String_byref_Int32_Int32_Int32_Int32_ptr_Byte_Boolean_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663578);
			SimpleCollator.NativeMethodInfoPtr_MatchesBackwardCore_Private_Boolean_String_byref_Int32_Int32_Int32_Int32_ptr_Byte_Boolean_ExtenderType_byref_Contraction_byref_Context_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, 100663579);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000215C File Offset: 0x0000035C
		public SimpleCollator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x06000263 RID: 611 RVA: 0x0000FB98 File Offset: 0x0000DD98
		// (set) Token: 0x06000264 RID: 612 RVA: 0x0000FBC3 File Offset: 0x0000DDC3
		public unsafe static SimpleCollator invariant
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SimpleCollator.NativeFieldInfoPtr_invariant, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<SimpleCollator>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SimpleCollator.NativeFieldInfoPtr_invariant, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x06000265 RID: 613 RVA: 0x0000FBD8 File Offset: 0x0000DDD8
		// (set) Token: 0x06000266 RID: 614 RVA: 0x0000FC0C File Offset: 0x0000DE0C
		public unsafe TextInfo textInfo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_textInfo);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_textInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0000FC34 File Offset: 0x0000DE34
		// (set) Token: 0x06000268 RID: 616 RVA: 0x0000FC68 File Offset: 0x0000DE68
		public unsafe CodePointIndexer cjkIndexer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkIndexer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkIndexer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000269 RID: 617 RVA: 0x0000FC90 File Offset: 0x0000DE90
		// (set) Token: 0x0600026A RID: 618 RVA: 0x0000FCC4 File Offset: 0x0000DEC4
		public unsafe Il2CppReferenceArray<Contraction> contractions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_contractions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Contraction>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_contractions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000FCEC File Offset: 0x0000DEEC
		// (set) Token: 0x0600026C RID: 620 RVA: 0x0000FD20 File Offset: 0x0000DF20
		public unsafe Il2CppReferenceArray<Level2Map> level2Maps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_level2Maps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Level2Map>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_level2Maps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000FD48 File Offset: 0x0000DF48
		// (set) Token: 0x0600026E RID: 622 RVA: 0x0000FD7C File Offset: 0x0000DF7C
		public unsafe Il2CppStructArray<byte> unsafeFlags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_unsafeFlags);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_unsafeFlags), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000FDA4 File Offset: 0x0000DFA4
		// (set) Token: 0x06000270 RID: 624 RVA: 0x0000FDD8 File Offset: 0x0000DFD8
		public unsafe byte* cjkCatTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkCatTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkCatTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000271 RID: 625 RVA: 0x0000FE00 File Offset: 0x0000E000
		// (set) Token: 0x06000272 RID: 626 RVA: 0x0000FE34 File Offset: 0x0000E034
		public unsafe byte* cjkLv1Table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkLv1Table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkLv1Table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000273 RID: 627 RVA: 0x0000FE5C File Offset: 0x0000E05C
		// (set) Token: 0x06000274 RID: 628 RVA: 0x0000FE90 File Offset: 0x0000E090
		public unsafe byte* cjkLv2Table
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkLv2Table);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkLv2Table), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000275 RID: 629 RVA: 0x0000FEB8 File Offset: 0x0000E0B8
		// (set) Token: 0x06000276 RID: 630 RVA: 0x0000FEEC File Offset: 0x0000E0EC
		public unsafe CodePointIndexer cjkLv2Indexer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkLv2Indexer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodePointIndexer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_cjkLv2Indexer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000277 RID: 631 RVA: 0x0000FF14 File Offset: 0x0000E114
		// (set) Token: 0x06000278 RID: 632 RVA: 0x0000FF3C File Offset: 0x0000E13C
		public unsafe int lcid
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_lcid);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_lcid)) = value;
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000279 RID: 633 RVA: 0x0000FF60 File Offset: 0x0000E160
		// (set) Token: 0x0600027A RID: 634 RVA: 0x0000FF88 File Offset: 0x0000E188
		public unsafe bool frenchSort
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_frenchSort);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.NativeFieldInfoPtr_frenchSort)) = value;
			}
		}

		// Token: 0x040002E4 RID: 740
		private static readonly IntPtr NativeFieldInfoPtr_invariant;

		// Token: 0x040002E5 RID: 741
		private static readonly IntPtr NativeFieldInfoPtr_textInfo;

		// Token: 0x040002E6 RID: 742
		private static readonly IntPtr NativeFieldInfoPtr_cjkIndexer;

		// Token: 0x040002E7 RID: 743
		private static readonly IntPtr NativeFieldInfoPtr_contractions;

		// Token: 0x040002E8 RID: 744
		private static readonly IntPtr NativeFieldInfoPtr_level2Maps;

		// Token: 0x040002E9 RID: 745
		private static readonly IntPtr NativeFieldInfoPtr_unsafeFlags;

		// Token: 0x040002EA RID: 746
		private static readonly IntPtr NativeFieldInfoPtr_cjkCatTable;

		// Token: 0x040002EB RID: 747
		private static readonly IntPtr NativeFieldInfoPtr_cjkLv1Table;

		// Token: 0x040002EC RID: 748
		private static readonly IntPtr NativeFieldInfoPtr_cjkLv2Table;

		// Token: 0x040002ED RID: 749
		private static readonly IntPtr NativeFieldInfoPtr_cjkLv2Indexer;

		// Token: 0x040002EE RID: 750
		private static readonly IntPtr NativeFieldInfoPtr_lcid;

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeFieldInfoPtr_frenchSort;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CultureInfo_0;

		// Token: 0x040002F1 RID: 753
		private static readonly IntPtr NativeMethodInfoPtr_SetCJKTable_Private_Void_CultureInfo_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0;

		// Token: 0x040002F2 RID: 754
		private static readonly IntPtr NativeMethodInfoPtr_GetNeutralCulture_Private_Static_CultureInfo_CultureInfo_0;

		// Token: 0x040002F3 RID: 755
		private static readonly IntPtr NativeMethodInfoPtr_Category_Private_Byte_Int32_0;

		// Token: 0x040002F4 RID: 756
		private static readonly IntPtr NativeMethodInfoPtr_Level1_Private_Byte_Int32_0;

		// Token: 0x040002F5 RID: 757
		private static readonly IntPtr NativeMethodInfoPtr_Level2_Private_Byte_Int32_ExtenderType_0;

		// Token: 0x040002F6 RID: 758
		private static readonly IntPtr NativeMethodInfoPtr_IsHalfKana_Private_Static_Boolean_Int32_CompareOptions_0;

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeMethodInfoPtr_GetContraction_Private_Contraction_String_Int32_Int32_0;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeMethodInfoPtr_GetContraction_Private_Contraction_String_Int32_Int32_Il2CppReferenceArray_1_Contraction_0;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeMethodInfoPtr_GetTailContraction_Private_Contraction_String_Int32_Int32_0;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeMethodInfoPtr_GetTailContraction_Private_Contraction_String_Int32_Int32_Il2CppReferenceArray_1_Contraction_0;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeMethodInfoPtr_FilterOptions_Private_Int32_Int32_CompareOptions_0;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeMethodInfoPtr_GetExtenderType_Private_ExtenderType_Int32_0;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_ToDashTypeValue_Private_Static_Byte_ExtenderType_CompareOptions_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_FilterExtender_Private_Int32_Int32_ExtenderType_CompareOptions_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_IsIgnorable_Private_Static_Boolean_Int32_CompareOptions_0;

		// Token: 0x04000300 RID: 768
		private static readonly IntPtr NativeMethodInfoPtr_IsSafe_Private_Boolean_Int32_0;

		// Token: 0x04000301 RID: 769
		private static readonly IntPtr NativeMethodInfoPtr_GetSortKey_Public_Virtual_Final_New_SortKey_String_CompareOptions_0;

		// Token: 0x04000302 RID: 770
		private static readonly IntPtr NativeMethodInfoPtr_GetSortKey_Public_SortKey_String_Int32_Int32_CompareOptions_0;

		// Token: 0x04000303 RID: 771
		private static readonly IntPtr NativeMethodInfoPtr_GetSortKey_Private_Void_String_Int32_Int32_SortKeyBuffer_CompareOptions_0;

		// Token: 0x04000304 RID: 772
		private static readonly IntPtr NativeMethodInfoPtr_FillSortKeyRaw_Private_Void_Int32_ExtenderType_SortKeyBuffer_CompareOptions_0;

		// Token: 0x04000305 RID: 773
		private static readonly IntPtr NativeMethodInfoPtr_FillSurrogateSortKeyRaw_Private_Void_Int32_SortKeyBuffer_0;

		// Token: 0x04000306 RID: 774
		private static readonly IntPtr NativeMethodInfoPtr_System_Globalization_ISimpleCollator_Compare_Private_Virtual_Final_New_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0;

		// Token: 0x04000307 RID: 775
		private static readonly IntPtr NativeMethodInfoPtr_Compare_Internal_Int32_String_Int32_Int32_String_Int32_Int32_CompareOptions_0;

		// Token: 0x04000308 RID: 776
		private static readonly IntPtr NativeMethodInfoPtr_ClearBuffer_Private_Void_ptr_Byte_Int32_0;

		// Token: 0x04000309 RID: 777
		private static readonly IntPtr NativeMethodInfoPtr_CompareInternal_Private_Int32_String_Int32_Int32_String_Int32_Int32_byref_Boolean_byref_Boolean_Boolean_Boolean_byref_Context_0;

		// Token: 0x0400030A RID: 778
		private static readonly IntPtr NativeMethodInfoPtr_CompareFlagPair_Private_Int32_Boolean_Boolean_0;

		// Token: 0x0400030B RID: 779
		private static readonly IntPtr NativeMethodInfoPtr_IsPrefix_Public_Virtual_Final_New_Boolean_String_String_CompareOptions_0;

		// Token: 0x0400030C RID: 780
		private static readonly IntPtr NativeMethodInfoPtr_IsPrefix_Public_Boolean_String_String_Int32_Int32_CompareOptions_0;

		// Token: 0x0400030D RID: 781
		private static readonly IntPtr NativeMethodInfoPtr_IsPrefix_Private_Boolean_String_String_Int32_Int32_Boolean_byref_Context_0;

		// Token: 0x0400030E RID: 782
		private static readonly IntPtr NativeMethodInfoPtr_IsSuffix_Public_Virtual_Final_New_Boolean_String_String_CompareOptions_0;

		// Token: 0x0400030F RID: 783
		private static readonly IntPtr NativeMethodInfoPtr_IsSuffix_Public_Boolean_String_String_Int32_Int32_CompareOptions_0;

		// Token: 0x04000310 RID: 784
		private static readonly IntPtr NativeMethodInfoPtr_QuickIndexOf_Private_Int32_String_String_Int32_Int32_byref_Boolean_0;

		// Token: 0x04000311 RID: 785
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Public_Virtual_Final_New_Int32_String_String_Int32_Int32_CompareOptions_0;

		// Token: 0x04000312 RID: 786
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfOrdinal_Private_Int32_String_String_Int32_Int32_0;

		// Token: 0x04000313 RID: 787
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfOrdinal_Private_Int32_String_Char_Int32_Int32_0;

		// Token: 0x04000314 RID: 788
		private static readonly IntPtr NativeMethodInfoPtr_IndexOfSortKey_Private_Int32_String_Int32_Int32_ptr_Byte_Char_Int32_Boolean_byref_Context_0;

		// Token: 0x04000315 RID: 789
		private static readonly IntPtr NativeMethodInfoPtr_IndexOf_Private_Int32_String_String_Int32_Int32_ptr_Byte_byref_Context_0;

		// Token: 0x04000316 RID: 790
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Public_Virtual_Final_New_Int32_String_String_Int32_Int32_CompareOptions_0;

		// Token: 0x04000317 RID: 791
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfOrdinal_Private_Int32_String_String_Int32_Int32_0;

		// Token: 0x04000318 RID: 792
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOfSortKey_Private_Int32_String_Int32_Int32_Int32_ptr_Byte_Int32_Boolean_byref_Context_0;

		// Token: 0x04000319 RID: 793
		private static readonly IntPtr NativeMethodInfoPtr_LastIndexOf_Private_Int32_String_String_Int32_Int32_ptr_Byte_byref_Context_0;

		// Token: 0x0400031A RID: 794
		private static readonly IntPtr NativeMethodInfoPtr_MatchesForward_Private_Boolean_String_byref_Int32_Int32_Int32_ptr_Byte_Boolean_byref_Context_0;

		// Token: 0x0400031B RID: 795
		private static readonly IntPtr NativeMethodInfoPtr_MatchesForwardCore_Private_Boolean_String_byref_Int32_Int32_Int32_ptr_Byte_Boolean_ExtenderType_byref_Contraction_byref_Context_0;

		// Token: 0x0400031C RID: 796
		private static readonly IntPtr NativeMethodInfoPtr_MatchesPrimitive_Private_Boolean_CompareOptions_ptr_Byte_Int32_ExtenderType_ptr_Byte_Int32_Boolean_0;

		// Token: 0x0400031D RID: 797
		private static readonly IntPtr NativeMethodInfoPtr_MatchesBackward_Private_Boolean_String_byref_Int32_Int32_Int32_Int32_ptr_Byte_Boolean_byref_Context_0;

		// Token: 0x0400031E RID: 798
		private static readonly IntPtr NativeMethodInfoPtr_MatchesBackwardCore_Private_Boolean_String_byref_Int32_Int32_Int32_Int32_ptr_Byte_Boolean_ExtenderType_byref_Contraction_byref_Context_0;

		// Token: 0x0200005B RID: 91
		[StructLayout(2)]
		public struct Context
		{
			// Token: 0x0600027B RID: 635 RVA: 0x0000FFAC File Offset: 0x0000E1AC
			[CallerCount(0)]
			public unsafe Context(CompareOptions opt, byte* alwaysMatchFlags, byte* neverMatchFlags, byte* buffer1, byte* buffer2, byte* prev1)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref opt;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(alwaysMatchFlags);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(neverMatchFlags);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer1);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(buffer2);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(prev1);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.Context.NativeMethodInfoPtr__ctor_Public_Void_CompareOptions_ptr_Byte_ptr_Byte_ptr_Byte_ptr_Byte_ptr_Byte_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600027C RID: 636 RVA: 0x0001006C File Offset: 0x0000E26C
			// Note: this type is marked as 'beforefieldinit'.
			static Context()
			{
				Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "Context");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr);
				SimpleCollator.Context.NativeFieldInfoPtr_Option = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, "Option");
				SimpleCollator.Context.NativeFieldInfoPtr_NeverMatchFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, "NeverMatchFlags");
				SimpleCollator.Context.NativeFieldInfoPtr_AlwaysMatchFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, "AlwaysMatchFlags");
				SimpleCollator.Context.NativeFieldInfoPtr_Buffer1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, "Buffer1");
				SimpleCollator.Context.NativeFieldInfoPtr_Buffer2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, "Buffer2");
				SimpleCollator.Context.NativeFieldInfoPtr_PrevCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, "PrevCode");
				SimpleCollator.Context.NativeFieldInfoPtr_PrevSortKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, "PrevSortKey");
				SimpleCollator.Context.NativeMethodInfoPtr__ctor_Public_Void_CompareOptions_ptr_Byte_ptr_Byte_ptr_Byte_ptr_Byte_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, 100663581);
			}

			// Token: 0x0600027D RID: 637 RVA: 0x00010137 File Offset: 0x0000E337
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SimpleCollator.Context>.NativeClassPtr, ref this));
			}

			// Token: 0x0400031F RID: 799
			private static readonly IntPtr NativeFieldInfoPtr_Option;

			// Token: 0x04000320 RID: 800
			private static readonly IntPtr NativeFieldInfoPtr_NeverMatchFlags;

			// Token: 0x04000321 RID: 801
			private static readonly IntPtr NativeFieldInfoPtr_AlwaysMatchFlags;

			// Token: 0x04000322 RID: 802
			private static readonly IntPtr NativeFieldInfoPtr_Buffer1;

			// Token: 0x04000323 RID: 803
			private static readonly IntPtr NativeFieldInfoPtr_Buffer2;

			// Token: 0x04000324 RID: 804
			private static readonly IntPtr NativeFieldInfoPtr_PrevCode;

			// Token: 0x04000325 RID: 805
			private static readonly IntPtr NativeFieldInfoPtr_PrevSortKey;

			// Token: 0x04000326 RID: 806
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_CompareOptions_ptr_Byte_ptr_Byte_ptr_Byte_ptr_Byte_ptr_Byte_0;

			// Token: 0x04000327 RID: 807
			[FieldOffset(0)]
			public readonly CompareOptions Option;

			// Token: 0x04000328 RID: 808
			[FieldOffset(8)]
			public readonly IntPtr NeverMatchFlags;

			// Token: 0x04000329 RID: 809
			[FieldOffset(16)]
			public readonly IntPtr AlwaysMatchFlags;

			// Token: 0x0400032A RID: 810
			[FieldOffset(24)]
			public IntPtr Buffer1;

			// Token: 0x0400032B RID: 811
			[FieldOffset(32)]
			public IntPtr Buffer2;

			// Token: 0x0400032C RID: 812
			[FieldOffset(40)]
			public int PrevCode;

			// Token: 0x0400032D RID: 813
			[FieldOffset(48)]
			public IntPtr PrevSortKey;
		}

		// Token: 0x0200005C RID: 92
		[StructLayout(2)]
		public struct PreviousInfo
		{
			// Token: 0x0600027E RID: 638 RVA: 0x0001014C File Offset: 0x0000E34C
			[CallerCount(0)]
			public unsafe PreviousInfo(bool dummy)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref dummy;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SimpleCollator.PreviousInfo.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600027F RID: 639 RVA: 0x00010194 File Offset: 0x0000E394
			// Note: this type is marked as 'beforefieldinit'.
			static PreviousInfo()
			{
				Il2CppClassPointerStore<SimpleCollator.PreviousInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "PreviousInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SimpleCollator.PreviousInfo>.NativeClassPtr);
				SimpleCollator.PreviousInfo.NativeFieldInfoPtr_Code = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.PreviousInfo>.NativeClassPtr, "Code");
				SimpleCollator.PreviousInfo.NativeFieldInfoPtr_SortKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.PreviousInfo>.NativeClassPtr, "SortKey");
				SimpleCollator.PreviousInfo.NativeMethodInfoPtr__ctor_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SimpleCollator.PreviousInfo>.NativeClassPtr, 100663582);
			}

			// Token: 0x06000280 RID: 640 RVA: 0x000101FB File Offset: 0x0000E3FB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<SimpleCollator.PreviousInfo>.NativeClassPtr, ref this));
			}

			// Token: 0x0400032E RID: 814
			private static readonly IntPtr NativeFieldInfoPtr_Code;

			// Token: 0x0400032F RID: 815
			private static readonly IntPtr NativeFieldInfoPtr_SortKey;

			// Token: 0x04000330 RID: 816
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Boolean_0;

			// Token: 0x04000331 RID: 817
			[FieldOffset(0)]
			public int Code;

			// Token: 0x04000332 RID: 818
			[FieldOffset(8)]
			public IntPtr SortKey;
		}

		// Token: 0x0200005D RID: 93
		public sealed class Escape : ValueType
		{
			// Token: 0x06000281 RID: 641 RVA: 0x00010210 File Offset: 0x0000E410
			// Note: this type is marked as 'beforefieldinit'.
			static Escape()
			{
				Il2CppClassPointerStore<SimpleCollator.Escape>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SimpleCollator>.NativeClassPtr, "Escape");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SimpleCollator.Escape>.NativeClassPtr);
				SimpleCollator.Escape.NativeFieldInfoPtr_Source = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Escape>.NativeClassPtr, "Source");
				SimpleCollator.Escape.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Escape>.NativeClassPtr, "Index");
				SimpleCollator.Escape.NativeFieldInfoPtr_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Escape>.NativeClassPtr, "Start");
				SimpleCollator.Escape.NativeFieldInfoPtr_End = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Escape>.NativeClassPtr, "End");
				SimpleCollator.Escape.NativeFieldInfoPtr_Optional = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SimpleCollator.Escape>.NativeClassPtr, "Optional");
			}

			// Token: 0x06000282 RID: 642 RVA: 0x00007B0B File Offset: 0x00005D0B
			public Escape(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000283 RID: 643 RVA: 0x0001029F File Offset: 0x0000E49F
			public Escape()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SimpleCollator.Escape>.NativeClassPtr))
			{
			}

			// Token: 0x1700007B RID: 123
			// (get) Token: 0x06000284 RID: 644 RVA: 0x000102B4 File Offset: 0x0000E4B4
			// (set) Token: 0x06000285 RID: 645 RVA: 0x000102DD File Offset: 0x0000E4DD
			public unsafe string Source
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_Source);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_Source), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700007C RID: 124
			// (get) Token: 0x06000286 RID: 646 RVA: 0x00010304 File Offset: 0x0000E504
			// (set) Token: 0x06000287 RID: 647 RVA: 0x0001032C File Offset: 0x0000E52C
			public unsafe int Index
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_Index);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_Index)) = value;
				}
			}

			// Token: 0x1700007D RID: 125
			// (get) Token: 0x06000288 RID: 648 RVA: 0x00010350 File Offset: 0x0000E550
			// (set) Token: 0x06000289 RID: 649 RVA: 0x00010378 File Offset: 0x0000E578
			public unsafe int Start
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_Start);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_Start)) = value;
				}
			}

			// Token: 0x1700007E RID: 126
			// (get) Token: 0x0600028A RID: 650 RVA: 0x0001039C File Offset: 0x0000E59C
			// (set) Token: 0x0600028B RID: 651 RVA: 0x000103C4 File Offset: 0x0000E5C4
			public unsafe int End
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_End);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_End)) = value;
				}
			}

			// Token: 0x1700007F RID: 127
			// (get) Token: 0x0600028C RID: 652 RVA: 0x000103E8 File Offset: 0x0000E5E8
			// (set) Token: 0x0600028D RID: 653 RVA: 0x00010410 File Offset: 0x0000E610
			public unsafe int Optional
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_Optional);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SimpleCollator.Escape.NativeFieldInfoPtr_Optional)) = value;
				}
			}

			// Token: 0x04000333 RID: 819
			private static readonly IntPtr NativeFieldInfoPtr_Source;

			// Token: 0x04000334 RID: 820
			private static readonly IntPtr NativeFieldInfoPtr_Index;

			// Token: 0x04000335 RID: 821
			private static readonly IntPtr NativeFieldInfoPtr_Start;

			// Token: 0x04000336 RID: 822
			private static readonly IntPtr NativeFieldInfoPtr_End;

			// Token: 0x04000337 RID: 823
			private static readonly IntPtr NativeFieldInfoPtr_Optional;
		}

		// Token: 0x0200005E RID: 94
		public enum ExtenderType
		{
			// Token: 0x04000339 RID: 825
			None,
			// Token: 0x0400033A RID: 826
			Simple,
			// Token: 0x0400033B RID: 827
			Voiced,
			// Token: 0x0400033C RID: 828
			Conditional,
			// Token: 0x0400033D RID: 829
			Buggy
		}
	}
}
