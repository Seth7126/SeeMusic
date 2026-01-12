using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace Il2CppSystem.Text.RegularExpressions
{
	// Token: 0x020000FC RID: 252
	public sealed class RegexWriter : ValueType
	{
		// Token: 0x06000D5B RID: 3419 RVA: 0x00044910 File Offset: 0x00042B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577276, XrefRangeEnd = 577293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexWriter(Span<int> emittedSpan, Span<int> intStackSpan)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(emittedSpan);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(intStackSpan);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr__ctor_Private_Void_Span_1_Int32_Span_1_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5C RID: 3420 RVA: 0x00044990 File Offset: 0x00042B90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577293, XrefRangeEnd = 577320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RegexCode Write(RegexTree tree)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_Write_Public_Static_RegexCode_RegexTree_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexCode>(intPtr3) : null;
			}
		}

		// Token: 0x06000D5D RID: 3421 RVA: 0x000449F0 File Offset: 0x00042BF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 577320, XrefRangeEnd = 577325, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_Dispose_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D5E RID: 3422 RVA: 0x00044A38 File Offset: 0x00042C38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577390, RefRangeEnd = 577391, XrefRangeStart = 577325, XrefRangeEnd = 577390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RegexCode RegexCodeFromRegexTree(RegexTree tree)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(tree);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_RegexCodeFromRegexTree_Public_RegexCode_RegexTree_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RegexCode>(intPtr3) : null;
			}
		}

		// Token: 0x06000D5F RID: 3423 RVA: 0x00044AAC File Offset: 0x00042CAC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 577394, RefRangeEnd = 577395, XrefRangeStart = 577391, XrefRangeEnd = 577394, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PatchJump(int offset, int jumpDest)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref offset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref jumpDest;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_PatchJump_Private_Void_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D60 RID: 3424 RVA: 0x00044B18 File Offset: 0x00042D18
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 577399, RefRangeEnd = 577408, XrefRangeStart = 577395, XrefRangeEnd = 577399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit(int op)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_Emit_Private_Void_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x00044B74 File Offset: 0x00042D74
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 577414, RefRangeEnd = 577422, XrefRangeStart = 577408, XrefRangeEnd = 577414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit(int op, int opd1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opd1;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_Emit_Private_Void_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x00044BE0 File Offset: 0x00042DE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 577430, RefRangeEnd = 577434, XrefRangeStart = 577422, XrefRangeEnd = 577430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Emit(int op, int opd1, int opd2)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref op;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opd1;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref opd2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_Emit_Private_Void_Int32_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x00044C60 File Offset: 0x00042E60
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577446, RefRangeEnd = 577449, XrefRangeStart = 577434, XrefRangeEnd = 577446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int StringCode(string str)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(str);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_StringCode_Private_Int32_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x00044CCC File Offset: 0x00042ECC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 577450, RefRangeEnd = 577452, XrefRangeStart = 577449, XrefRangeEnd = 577450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int MapCapnum(int capnum)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref capnum;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_MapCapnum_Private_Int32_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x00044D34 File Offset: 0x00042F34
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 577521, RefRangeEnd = 577524, XrefRangeStart = 577452, XrefRangeEnd = 577521, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EmitFragment(int nodetype, RegexNode node, int curIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref nodetype;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref curIndex;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RegexWriter.NativeMethodInfoPtr_EmitFragment_Private_Void_Int32_RegexNode_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x00044DB8 File Offset: 0x00042FB8
		// Note: this type is marked as 'beforefieldinit'.
		static RegexWriter()
		{
			Il2CppClassPointerStore<RegexWriter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Text.RegularExpressions", "RegexWriter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr);
			RegexWriter.NativeFieldInfoPtr__emitted = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, "_emitted");
			RegexWriter.NativeFieldInfoPtr__intStack = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, "_intStack");
			RegexWriter.NativeFieldInfoPtr__stringHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, "_stringHash");
			RegexWriter.NativeFieldInfoPtr__stringTable = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, "_stringTable");
			RegexWriter.NativeFieldInfoPtr__caps = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, "_caps");
			RegexWriter.NativeFieldInfoPtr__trackCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, "_trackCount");
			RegexWriter.NativeMethodInfoPtr__ctor_Private_Void_Span_1_Int32_Span_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664897);
			RegexWriter.NativeMethodInfoPtr_Write_Public_Static_RegexCode_RegexTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664898);
			RegexWriter.NativeMethodInfoPtr_Dispose_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664899);
			RegexWriter.NativeMethodInfoPtr_RegexCodeFromRegexTree_Public_RegexCode_RegexTree_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664900);
			RegexWriter.NativeMethodInfoPtr_PatchJump_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664901);
			RegexWriter.NativeMethodInfoPtr_Emit_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664902);
			RegexWriter.NativeMethodInfoPtr_Emit_Private_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664903);
			RegexWriter.NativeMethodInfoPtr_Emit_Private_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664904);
			RegexWriter.NativeMethodInfoPtr_StringCode_Private_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664905);
			RegexWriter.NativeMethodInfoPtr_MapCapnum_Private_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664906);
			RegexWriter.NativeMethodInfoPtr_EmitFragment_Private_Void_Int32_RegexNode_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr, 100664907);
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x000042F3 File Offset: 0x000024F3
		public RegexWriter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x00044F3C File Offset: 0x0004313C
		public RegexWriter()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RegexWriter>.NativeClassPtr))
		{
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x06000D69 RID: 3433 RVA: 0x00044F50 File Offset: 0x00043150
		// (set) Token: 0x06000D6A RID: 3434 RVA: 0x00044F82 File Offset: 0x00043182
		public Il2CppSystem.Collections.Generic.ValueListBuilder<int> _emitted
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__emitted);
				return new Il2CppSystem.Collections.Generic.ValueListBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Collections.Generic.ValueListBuilder<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__emitted), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Collections.Generic.ValueListBuilder<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x00044FB8 File Offset: 0x000431B8
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x00044FEA File Offset: 0x000431EA
		public Il2CppSystem.Collections.Generic.ValueListBuilder<int> _intStack
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__intStack);
				return new Il2CppSystem.Collections.Generic.ValueListBuilder<int>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Il2CppSystem.Collections.Generic.ValueListBuilder<int>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__intStack), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<Il2CppSystem.Collections.Generic.ValueListBuilder<int>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x1700039B RID: 923
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x00045020 File Offset: 0x00043220
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x00045054 File Offset: 0x00043254
		public unsafe Dictionary<string, int> _stringHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__stringHash);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__stringHash), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700039C RID: 924
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x0004507C File Offset: 0x0004327C
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x000450B0 File Offset: 0x000432B0
		public unsafe List<string> _stringTable
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__stringTable);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__stringTable), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700039D RID: 925
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x000450D8 File Offset: 0x000432D8
		// (set) Token: 0x06000D72 RID: 3442 RVA: 0x0004510C File Offset: 0x0004330C
		public unsafe Hashtable _caps
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__caps);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__caps), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00045134 File Offset: 0x00043334
		// (set) Token: 0x06000D74 RID: 3444 RVA: 0x0004515C File Offset: 0x0004335C
		public unsafe int _trackCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__trackCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RegexWriter.NativeFieldInfoPtr__trackCount)) = value;
			}
		}

		// Token: 0x04000A6A RID: 2666
		private static readonly IntPtr NativeFieldInfoPtr__emitted;

		// Token: 0x04000A6B RID: 2667
		private static readonly IntPtr NativeFieldInfoPtr__intStack;

		// Token: 0x04000A6C RID: 2668
		private static readonly IntPtr NativeFieldInfoPtr__stringHash;

		// Token: 0x04000A6D RID: 2669
		private static readonly IntPtr NativeFieldInfoPtr__stringTable;

		// Token: 0x04000A6E RID: 2670
		private static readonly IntPtr NativeFieldInfoPtr__caps;

		// Token: 0x04000A6F RID: 2671
		private static readonly IntPtr NativeFieldInfoPtr__trackCount;

		// Token: 0x04000A70 RID: 2672
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_Span_1_Int32_Span_1_Int32_0;

		// Token: 0x04000A71 RID: 2673
		private static readonly IntPtr NativeMethodInfoPtr_Write_Public_Static_RegexCode_RegexTree_0;

		// Token: 0x04000A72 RID: 2674
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_0;

		// Token: 0x04000A73 RID: 2675
		private static readonly IntPtr NativeMethodInfoPtr_RegexCodeFromRegexTree_Public_RegexCode_RegexTree_0;

		// Token: 0x04000A74 RID: 2676
		private static readonly IntPtr NativeMethodInfoPtr_PatchJump_Private_Void_Int32_Int32_0;

		// Token: 0x04000A75 RID: 2677
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Private_Void_Int32_0;

		// Token: 0x04000A76 RID: 2678
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Private_Void_Int32_Int32_0;

		// Token: 0x04000A77 RID: 2679
		private static readonly IntPtr NativeMethodInfoPtr_Emit_Private_Void_Int32_Int32_Int32_0;

		// Token: 0x04000A78 RID: 2680
		private static readonly IntPtr NativeMethodInfoPtr_StringCode_Private_Int32_String_0;

		// Token: 0x04000A79 RID: 2681
		private static readonly IntPtr NativeMethodInfoPtr_MapCapnum_Private_Int32_Int32_0;

		// Token: 0x04000A7A RID: 2682
		private static readonly IntPtr NativeMethodInfoPtr_EmitFragment_Private_Void_Int32_RegexNode_Int32_0;
	}
}
