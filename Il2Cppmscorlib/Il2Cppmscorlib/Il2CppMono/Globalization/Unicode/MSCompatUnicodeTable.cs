using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Globalization;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x02000056 RID: 86
	public class MSCompatUnicodeTable : Object
	{
		// Token: 0x060001D0 RID: 464 RVA: 0x0000BF98 File Offset: 0x0000A198
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187590, RefRangeEnd = 1187592, XrefRangeStart = 1187581, XrefRangeEnd = 1187590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TailoringInfo GetTailoringInfo(int lcid)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref lcid;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_GetTailoringInfo_Public_Static_TailoringInfo_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TailoringInfo>(intPtr3) : null;
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000BFF4 File Offset: 0x0000A1F4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187699, RefRangeEnd = 1187700, XrefRangeStart = 1187592, XrefRangeEnd = 1187699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void BuildTailoringTables(CultureInfo culture, TailoringInfo t, ref Il2CppReferenceArray<Contraction> contractions, ref Il2CppReferenceArray<Level2Map> diacriticals)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(culture);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(t);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(contractions);
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(diacriticals);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_BuildTailoringTables_Public_Static_Void_CultureInfo_TailoringInfo_byref_Il2CppReferenceArray_1_Contraction_byref_Il2CppReferenceArray_1_Level2Map_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			contractions = ((intPtr5 == 0) ? null : new Il2CppReferenceArray(intPtr5));
			IntPtr intPtr6 = intPtr2;
			diacriticals = ((intPtr6 == 0) ? null : new Il2CppReferenceArray(intPtr6));
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187746, RefRangeEnd = 1187747, XrefRangeStart = 1187700, XrefRangeEnd = 1187746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetCJKReferences(string name, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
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
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_SetCJKReferences_Private_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			cjkIndexer = ((intPtr5 == 0) ? null : new CodePointIndexer(intPtr5));
			IntPtr intPtr6 = intPtr2;
			lv2Indexer = ((intPtr6 == 0) ? null : new CodePointIndexer(intPtr6));
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x0000C1C0 File Offset: 0x0000A3C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187747, XrefRangeEnd = 1187756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte Category(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_Category_Public_Static_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000C214 File Offset: 0x0000A414
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187756, XrefRangeEnd = 1187765, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte Level1(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_Level1_Public_Static_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000C268 File Offset: 0x0000A468
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187774, RefRangeEnd = 1187775, XrefRangeStart = 1187765, XrefRangeEnd = 1187774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte Level2(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_Level2_Public_Static_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000C2BC File Offset: 0x0000A4BC
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1187784, RefRangeEnd = 1187792, XrefRangeStart = 1187775, XrefRangeEnd = 1187784, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static byte Level3(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_Level3_Public_Static_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x0000C310 File Offset: 0x0000A510
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1187802, RefRangeEnd = 1187805, XrefRangeStart = 1187792, XrefRangeEnd = 1187802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsIgnorable(int cp, byte flag)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref flag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_IsIgnorable_Public_Static_Boolean_Int32_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000C378 File Offset: 0x0000A578
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1187809, RefRangeEnd = 1187814, XrefRangeStart = 1187805, XrefRangeEnd = 1187809, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsIgnorableNonSpacing(int cp)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_IsIgnorableNonSpacing_Public_Static_Boolean_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000C3CC File Offset: 0x0000A5CC
		[CallerCount(0)]
		public unsafe static int ToKanaTypeInsensitive(int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_ToKanaTypeInsensitive_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DA RID: 474 RVA: 0x0000C420 File Offset: 0x0000A620
		[CallerCount(0)]
		public unsafe static int ToWidthCompat(int i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_ToWidthCompat_Public_Static_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DB RID: 475 RVA: 0x0000C474 File Offset: 0x0000A674
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1187814, RefRangeEnd = 1187819, XrefRangeStart = 1187814, XrefRangeEnd = 1187814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasSpecialWeight(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_HasSpecialWeight_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DC RID: 476 RVA: 0x0000C4C8 File Offset: 0x0000A6C8
		[CallerCount(0)]
		public unsafe static bool IsHalfWidthKana(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_IsHalfWidthKana_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DD RID: 477 RVA: 0x0000C51C File Offset: 0x0000A71C
		[CallerCount(0)]
		public unsafe static bool IsHiragana(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_IsHiragana_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001DE RID: 478 RVA: 0x0000C570 File Offset: 0x0000A770
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1187819, RefRangeEnd = 1187823, XrefRangeStart = 1187819, XrefRangeEnd = 1187819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsJapaneseSmallLetter(char c)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref c;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_IsJapaneseSmallLetter_Public_Static_Boolean_Char_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000C5C4 File Offset: 0x0000A7C4
		public unsafe static bool IsReady
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1187823, XrefRangeEnd = 1187827, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_get_IsReady_Public_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x0000C608 File Offset: 0x0000A808
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187833, RefRangeEnd = 1187835, XrefRangeStart = 1187827, XrefRangeEnd = 1187833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IntPtr GetResource(string name)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_GetResource_Private_Static_IntPtr_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x0000C660 File Offset: 0x0000A860
		[CallerCount(0)]
		public unsafe static uint UInt32FromBytePtr(byte* raw, uint idx)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(raw);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref idx;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_UInt32FromBytePtr_Private_Static_UInt32_ptr_Byte_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x0000C6CC File Offset: 0x0000A8CC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1187847, RefRangeEnd = 1187849, XrefRangeStart = 1187835, XrefRangeEnd = 1187847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillCJK(string culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer lv2Indexer, ref byte* lv2Table)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(culture);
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
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_FillCJK_Public_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			cjkIndexer = ((intPtr5 == 0) ? null : new CodePointIndexer(intPtr5));
			IntPtr intPtr6 = intPtr2;
			lv2Indexer = ((intPtr6 == 0) ? null : new CodePointIndexer(intPtr6));
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x0000C7C4 File Offset: 0x0000A9C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1187948, RefRangeEnd = 1187949, XrefRangeStart = 1187849, XrefRangeEnd = 1187948, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillCJKCore(string culture, ref CodePointIndexer cjkIndexer, ref byte* catTable, ref byte* lv1Table, ref CodePointIndexer cjkLv2Indexer, ref byte* lv2Table)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(culture);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(cjkIndexer);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &catTable;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lv1Table;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(cjkLv2Indexer);
			ptr3 = &intPtr2;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &lv2Table;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.NativeMethodInfoPtr_FillCJKCore_Private_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			cjkIndexer = ((intPtr5 == 0) ? null : new CodePointIndexer(intPtr5));
			IntPtr intPtr6 = intPtr2;
			cjkLv2Indexer = ((intPtr6 == 0) ? null : new CodePointIndexer(intPtr6));
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000C8BC File Offset: 0x0000AABC
		// Note: this type is marked as 'beforefieldinit'.
		static MSCompatUnicodeTable()
		{
			Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "MSCompatUnicodeTable");
			MSCompatUnicodeTable.NativeFieldInfoPtr_MaxExpansionLength = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "MaxExpansionLength");
			MSCompatUnicodeTable.NativeFieldInfoPtr_ignorableFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "ignorableFlags");
			MSCompatUnicodeTable.NativeFieldInfoPtr_categories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "categories");
			MSCompatUnicodeTable.NativeFieldInfoPtr_level1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "level1");
			MSCompatUnicodeTable.NativeFieldInfoPtr_level2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "level2");
			MSCompatUnicodeTable.NativeFieldInfoPtr_level3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "level3");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHScategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkCHScategory");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHTcategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkCHTcategory");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkJAcategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkJAcategory");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOcategory = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkKOcategory");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHSlv1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkCHSlv1");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHTlv1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkCHTlv1");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkJAlv1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkJAlv1");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOlv1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkKOlv1");
			MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOlv2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "cjkKOlv2");
			MSCompatUnicodeTable.NativeFieldInfoPtr_tailoringArr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "tailoringArr");
			MSCompatUnicodeTable.NativeFieldInfoPtr_tailoringInfos = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "tailoringInfos");
			MSCompatUnicodeTable.NativeFieldInfoPtr_forLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "forLock");
			MSCompatUnicodeTable.NativeFieldInfoPtr_isReady = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "isReady");
			MSCompatUnicodeTable.NativeMethodInfoPtr_GetTailoringInfo_Public_Static_TailoringInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663505);
			MSCompatUnicodeTable.NativeMethodInfoPtr_BuildTailoringTables_Public_Static_Void_CultureInfo_TailoringInfo_byref_Il2CppReferenceArray_1_Contraction_byref_Il2CppReferenceArray_1_Level2Map_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663506);
			MSCompatUnicodeTable.NativeMethodInfoPtr_SetCJKReferences_Private_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663507);
			MSCompatUnicodeTable.NativeMethodInfoPtr_Category_Public_Static_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663508);
			MSCompatUnicodeTable.NativeMethodInfoPtr_Level1_Public_Static_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663509);
			MSCompatUnicodeTable.NativeMethodInfoPtr_Level2_Public_Static_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663510);
			MSCompatUnicodeTable.NativeMethodInfoPtr_Level3_Public_Static_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663511);
			MSCompatUnicodeTable.NativeMethodInfoPtr_IsIgnorable_Public_Static_Boolean_Int32_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663512);
			MSCompatUnicodeTable.NativeMethodInfoPtr_IsIgnorableNonSpacing_Public_Static_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663513);
			MSCompatUnicodeTable.NativeMethodInfoPtr_ToKanaTypeInsensitive_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663514);
			MSCompatUnicodeTable.NativeMethodInfoPtr_ToWidthCompat_Public_Static_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663515);
			MSCompatUnicodeTable.NativeMethodInfoPtr_HasSpecialWeight_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663516);
			MSCompatUnicodeTable.NativeMethodInfoPtr_IsHalfWidthKana_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663517);
			MSCompatUnicodeTable.NativeMethodInfoPtr_IsHiragana_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663518);
			MSCompatUnicodeTable.NativeMethodInfoPtr_IsJapaneseSmallLetter_Public_Static_Boolean_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663519);
			MSCompatUnicodeTable.NativeMethodInfoPtr_get_IsReady_Public_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663520);
			MSCompatUnicodeTable.NativeMethodInfoPtr_GetResource_Private_Static_IntPtr_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663521);
			MSCompatUnicodeTable.NativeMethodInfoPtr_UInt32FromBytePtr_Private_Static_UInt32_ptr_Byte_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663522);
			MSCompatUnicodeTable.NativeMethodInfoPtr_FillCJK_Public_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663524);
			MSCompatUnicodeTable.NativeMethodInfoPtr_FillCJKCore_Private_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, 100663525);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000215C File Offset: 0x0000035C
		public MSCompatUnicodeTable(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x0000CBF0 File Offset: 0x0000ADF0
		// (set) Token: 0x060001E7 RID: 487 RVA: 0x0000CC0E File Offset: 0x0000AE0E
		public unsafe static int MaxExpansionLength
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_MaxExpansionLength, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_MaxExpansionLength, (void*)(&value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x0000CC20 File Offset: 0x0000AE20
		// (set) Token: 0x060001E9 RID: 489 RVA: 0x0000CC4B File Offset: 0x0000AE4B
		public unsafe static byte* ignorableFlags
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_ignorableFlags, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_ignorableFlags, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000CC60 File Offset: 0x0000AE60
		// (set) Token: 0x060001EB RID: 491 RVA: 0x0000CC8B File Offset: 0x0000AE8B
		public unsafe static byte* categories
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_categories, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_categories, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001EC RID: 492 RVA: 0x0000CCA0 File Offset: 0x0000AEA0
		// (set) Token: 0x060001ED RID: 493 RVA: 0x0000CCCB File Offset: 0x0000AECB
		public unsafe static byte* level1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_level1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_level1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001EE RID: 494 RVA: 0x0000CCE0 File Offset: 0x0000AEE0
		// (set) Token: 0x060001EF RID: 495 RVA: 0x0000CD0B File Offset: 0x0000AF0B
		public unsafe static byte* level2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_level2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_level2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001F0 RID: 496 RVA: 0x0000CD20 File Offset: 0x0000AF20
		// (set) Token: 0x060001F1 RID: 497 RVA: 0x0000CD4B File Offset: 0x0000AF4B
		public unsafe static byte* level3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_level3, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_level3, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x0000CD60 File Offset: 0x0000AF60
		// (set) Token: 0x060001F3 RID: 499 RVA: 0x0000CD8B File Offset: 0x0000AF8B
		public unsafe static byte* cjkCHScategory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHScategory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHScategory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x0000CDA0 File Offset: 0x0000AFA0
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x0000CDCB File Offset: 0x0000AFCB
		public unsafe static byte* cjkCHTcategory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHTcategory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHTcategory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000CDE0 File Offset: 0x0000AFE0
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000CE0B File Offset: 0x0000B00B
		public unsafe static byte* cjkJAcategory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkJAcategory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkJAcategory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000CE20 File Offset: 0x0000B020
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x0000CE4B File Offset: 0x0000B04B
		public unsafe static byte* cjkKOcategory
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOcategory, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOcategory, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001FA RID: 506 RVA: 0x0000CE60 File Offset: 0x0000B060
		// (set) Token: 0x060001FB RID: 507 RVA: 0x0000CE8B File Offset: 0x0000B08B
		public unsafe static byte* cjkCHSlv1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHSlv1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHSlv1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000CEA0 File Offset: 0x0000B0A0
		// (set) Token: 0x060001FD RID: 509 RVA: 0x0000CECB File Offset: 0x0000B0CB
		public unsafe static byte* cjkCHTlv1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHTlv1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkCHTlv1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060001FE RID: 510 RVA: 0x0000CEE0 File Offset: 0x0000B0E0
		// (set) Token: 0x060001FF RID: 511 RVA: 0x0000CF0B File Offset: 0x0000B10B
		public unsafe static byte* cjkJAlv1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkJAlv1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkJAlv1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000200 RID: 512 RVA: 0x0000CF20 File Offset: 0x0000B120
		// (set) Token: 0x06000201 RID: 513 RVA: 0x0000CF4B File Offset: 0x0000B14B
		public unsafe static byte* cjkKOlv1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOlv1, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOlv1, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000CF60 File Offset: 0x0000B160
		// (set) Token: 0x06000203 RID: 515 RVA: 0x0000CF8B File Offset: 0x0000B18B
		public unsafe static byte* cjkKOlv2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOlv2, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<byte*>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_cjkKOlv2, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000CFA0 File Offset: 0x0000B1A0
		// (set) Token: 0x06000205 RID: 517 RVA: 0x0000CFCB File Offset: 0x0000B1CB
		public unsafe static Il2CppStructArray<char> tailoringArr
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_tailoringArr, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_tailoringArr, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000206 RID: 518 RVA: 0x0000CFE0 File Offset: 0x0000B1E0
		// (set) Token: 0x06000207 RID: 519 RVA: 0x0000D00B File Offset: 0x0000B20B
		public unsafe static Il2CppReferenceArray<TailoringInfo> tailoringInfos
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_tailoringInfos, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<TailoringInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_tailoringInfos, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000208 RID: 520 RVA: 0x0000D020 File Offset: 0x0000B220
		// (set) Token: 0x06000209 RID: 521 RVA: 0x0000D04B File Offset: 0x0000B24B
		public unsafe static Object forLock
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_forLock, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_forLock, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000D060 File Offset: 0x0000B260
		// (set) Token: 0x0600020B RID: 523 RVA: 0x0000D07E File Offset: 0x0000B27E
		public unsafe static bool isReady
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.NativeFieldInfoPtr_isReady, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.NativeFieldInfoPtr_isReady, (void*)(&value));
			}
		}

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeFieldInfoPtr_MaxExpansionLength;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeFieldInfoPtr_ignorableFlags;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeFieldInfoPtr_categories;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeFieldInfoPtr_level1;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeFieldInfoPtr_level2;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeFieldInfoPtr_level3;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeFieldInfoPtr_cjkCHScategory;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeFieldInfoPtr_cjkCHTcategory;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeFieldInfoPtr_cjkJAcategory;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeFieldInfoPtr_cjkKOcategory;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeFieldInfoPtr_cjkCHSlv1;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeFieldInfoPtr_cjkCHTlv1;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeFieldInfoPtr_cjkJAlv1;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeFieldInfoPtr_cjkKOlv1;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeFieldInfoPtr_cjkKOlv2;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeFieldInfoPtr_tailoringArr;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeFieldInfoPtr_tailoringInfos;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeFieldInfoPtr_forLock;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeFieldInfoPtr_isReady;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_GetTailoringInfo_Public_Static_TailoringInfo_Int32_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_BuildTailoringTables_Public_Static_Void_CultureInfo_TailoringInfo_byref_Il2CppReferenceArray_1_Contraction_byref_Il2CppReferenceArray_1_Level2Map_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_SetCJKReferences_Private_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_Category_Public_Static_Byte_Int32_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_Level1_Public_Static_Byte_Int32_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_Level2_Public_Static_Byte_Int32_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr_Level3_Public_Static_Byte_Int32_0;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeMethodInfoPtr_IsIgnorable_Public_Static_Boolean_Int32_Byte_0;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeMethodInfoPtr_IsIgnorableNonSpacing_Public_Static_Boolean_Int32_0;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr_ToKanaTypeInsensitive_Public_Static_Int32_Int32_0;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeMethodInfoPtr_ToWidthCompat_Public_Static_Int32_Int32_0;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeMethodInfoPtr_HasSpecialWeight_Public_Static_Boolean_Char_0;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeMethodInfoPtr_IsHalfWidthKana_Public_Static_Boolean_Char_0;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_IsHiragana_Public_Static_Boolean_Char_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_IsJapaneseSmallLetter_Public_Static_Boolean_Char_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_get_IsReady_Public_Static_get_Boolean_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_GetResource_Private_Static_IntPtr_String_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_UInt32FromBytePtr_Private_Static_UInt32_ptr_Byte_UInt32_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_FillCJK_Public_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_FillCJKCore_Private_Static_Void_String_byref_CodePointIndexer_byref_ptr_Byte_byref_ptr_Byte_byref_CodePointIndexer_byref_ptr_Byte_0;

		// Token: 0x02000057 RID: 87
		[ObfuscatedName("Mono.Globalization.Unicode.MSCompatUnicodeTable/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique : Object
		{
			// Token: 0x0600020C RID: 524 RVA: 0x0000D090 File Offset: 0x0000B290
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600020D RID: 525 RVA: 0x0000D0DC File Offset: 0x0000B2DC
			[CallerCount(0)]
			public unsafe int _BuildTailoringTables_b__17_0(Level2Map a, Level2Map b)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(b);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeMethodInfoPtr__BuildTailoringTables_b__17_0_Internal_Int32_Level2Map_Level2Map_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x0600020E RID: 526 RVA: 0x0000D15C File Offset: 0x0000B35C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique()
			{
				Il2CppClassPointerStore<MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MSCompatUnicodeTable>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique>.NativeClassPtr);
				MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique>.NativeClassPtr, "<>9");
				MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeFieldInfoPtr___9__17_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique>.NativeClassPtr, "<>9__17_0");
				MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique>.NativeClassPtr, 100663527);
				MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeMethodInfoPtr__BuildTailoringTables_b__17_0_Internal_Int32_Level2Map_Level2Map_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique>.NativeClassPtr, 100663528);
			}

			// Token: 0x0600020F RID: 527 RVA: 0x0000215C File Offset: 0x0000035C
			public ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000210 RID: 528 RVA: 0x0000D1D8 File Offset: 0x0000B3D8
			// (set) Token: 0x06000211 RID: 529 RVA: 0x0000D203 File Offset: 0x0000B403
			public unsafe static MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000062 RID: 98
			// (get) Token: 0x06000212 RID: 530 RVA: 0x0000D218 File Offset: 0x0000B418
			// (set) Token: 0x06000213 RID: 531 RVA: 0x0000D243 File Offset: 0x0000B443
			public unsafe static Comparison<Level2Map> __9__17_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeFieldInfoPtr___9__17_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Comparison<Level2Map>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(MSCompatUnicodeTable.ObjectCompilerGeneratedNPrivateSealedObCo1LeUnique.NativeFieldInfoPtr___9__17_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002D2 RID: 722
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040002D3 RID: 723
			private static readonly IntPtr NativeFieldInfoPtr___9__17_0;

			// Token: 0x040002D4 RID: 724
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040002D5 RID: 725
			private static readonly IntPtr NativeMethodInfoPtr__BuildTailoringTables_b__17_0_Internal_Int32_Level2Map_Level2Map_0;
		}
	}
}
