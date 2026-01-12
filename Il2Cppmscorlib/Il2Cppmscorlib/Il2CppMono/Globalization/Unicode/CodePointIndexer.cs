using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Il2CppMono.Globalization.Unicode
{
	// Token: 0x02000050 RID: 80
	public class CodePointIndexer : Object
	{
		// Token: 0x0600019E RID: 414 RVA: 0x0000B3B0 File Offset: 0x000095B0
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1187552, RefRangeEnd = 1187557, XrefRangeStart = 1187544, XrefRangeEnd = 1187552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CodePointIndexer(Il2CppStructArray<int> starts, Il2CppStructArray<int> ends, int defaultIndex, int defaultCP)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(starts);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(ends);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultCP;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodePointIndexer.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000B450 File Offset: 0x00009650
		[CallerCount(13)]
		[CachedScanResults(RefRangeStart = 1187558, RefRangeEnd = 1187571, XrefRangeStart = 1187557, XrefRangeEnd = 1187558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int ToIndex(int cp)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref cp;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodePointIndexer.NativeMethodInfoPtr_ToIndex_Public_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x0000B4B4 File Offset: 0x000096B4
		// Note: this type is marked as 'beforefieldinit'.
		static CodePointIndexer()
		{
			Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "Mono.Globalization.Unicode", "CodePointIndexer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr);
			CodePointIndexer.NativeFieldInfoPtr_ranges = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr, "ranges");
			CodePointIndexer.NativeFieldInfoPtr_TotalCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr, "TotalCount");
			CodePointIndexer.NativeFieldInfoPtr_defaultIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr, "defaultIndex");
			CodePointIndexer.NativeFieldInfoPtr_defaultCP = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr, "defaultCP");
			CodePointIndexer.NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr, 100663496);
			CodePointIndexer.NativeMethodInfoPtr_ToIndex_Public_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr, 100663497);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000215C File Offset: 0x0000035C
		public CodePointIndexer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x0000B55C File Offset: 0x0000975C
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x0000B590 File Offset: 0x00009790
		public unsafe Il2CppStructArray<CodePointIndexer.TableRange> ranges
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePointIndexer.NativeFieldInfoPtr_ranges);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<CodePointIndexer.TableRange>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePointIndexer.NativeFieldInfoPtr_ranges), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x0000B5B8 File Offset: 0x000097B8
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x0000B5E0 File Offset: 0x000097E0
		public unsafe int TotalCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePointIndexer.NativeFieldInfoPtr_TotalCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePointIndexer.NativeFieldInfoPtr_TotalCount)) = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x0000B604 File Offset: 0x00009804
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x0000B62C File Offset: 0x0000982C
		public unsafe int defaultIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePointIndexer.NativeFieldInfoPtr_defaultIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePointIndexer.NativeFieldInfoPtr_defaultIndex)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000B650 File Offset: 0x00009850
		// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000B678 File Offset: 0x00009878
		public unsafe int defaultCP
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePointIndexer.NativeFieldInfoPtr_defaultCP);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CodePointIndexer.NativeFieldInfoPtr_defaultCP)) = value;
			}
		}

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeFieldInfoPtr_ranges;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeFieldInfoPtr_TotalCount;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeFieldInfoPtr_defaultIndex;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeFieldInfoPtr_defaultCP;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Il2CppStructArray_1_Int32_Il2CppStructArray_1_Int32_Int32_Int32_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_ToIndex_Public_Int32_Int32_0;

		// Token: 0x02000051 RID: 81
		[Serializable]
		[StructLayout(2)]
		public struct TableRange
		{
			// Token: 0x060001AA RID: 426 RVA: 0x0000B69C File Offset: 0x0000989C
			[CallerCount(0)]
			public unsafe TableRange(int start, int end, int indexStart)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref start;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref indexStart;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CodePointIndexer.TableRange.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001AB RID: 427 RVA: 0x0000B708 File Offset: 0x00009908
			// Note: this type is marked as 'beforefieldinit'.
			static TableRange()
			{
				Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CodePointIndexer>.NativeClassPtr, "TableRange");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr);
				CodePointIndexer.TableRange.NativeFieldInfoPtr_Start = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr, "Start");
				CodePointIndexer.TableRange.NativeFieldInfoPtr_End = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr, "End");
				CodePointIndexer.TableRange.NativeFieldInfoPtr_Count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr, "Count");
				CodePointIndexer.TableRange.NativeFieldInfoPtr_IndexStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr, "IndexStart");
				CodePointIndexer.TableRange.NativeFieldInfoPtr_IndexEnd = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr, "IndexEnd");
				CodePointIndexer.TableRange.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr, 100663498);
			}

			// Token: 0x060001AC RID: 428 RVA: 0x0000B7AB File Offset: 0x000099AB
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CodePointIndexer.TableRange>.NativeClassPtr, ref this));
			}

			// Token: 0x04000290 RID: 656
			private static readonly IntPtr NativeFieldInfoPtr_Start;

			// Token: 0x04000291 RID: 657
			private static readonly IntPtr NativeFieldInfoPtr_End;

			// Token: 0x04000292 RID: 658
			private static readonly IntPtr NativeFieldInfoPtr_Count;

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeFieldInfoPtr_IndexStart;

			// Token: 0x04000294 RID: 660
			private static readonly IntPtr NativeFieldInfoPtr_IndexEnd;

			// Token: 0x04000295 RID: 661
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_0;

			// Token: 0x04000296 RID: 662
			[FieldOffset(0)]
			public readonly int Start;

			// Token: 0x04000297 RID: 663
			[FieldOffset(4)]
			public readonly int End;

			// Token: 0x04000298 RID: 664
			[FieldOffset(8)]
			public readonly int Count;

			// Token: 0x04000299 RID: 665
			[FieldOffset(12)]
			public readonly int IndexStart;

			// Token: 0x0400029A RID: 666
			[FieldOffset(16)]
			public readonly int IndexEnd;
		}
	}
}
