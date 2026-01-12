using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x02000201 RID: 513
	public sealed class DebugInfo : Object
	{
		// Token: 0x060012D5 RID: 4821 RVA: 0x00068820 File Offset: 0x00066A20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865117, XrefRangeEnd = 865128, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DebugInfo GetMatchingDebugInfo(Il2CppReferenceArray<DebugInfo> debugInfos, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(debugInfos);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugInfo.NativeMethodInfoPtr_GetMatchingDebugInfo_Public_Static_DebugInfo_Il2CppReferenceArray_1_DebugInfo_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugInfo>(intPtr3) : null;
		}

		// Token: 0x060012D6 RID: 4822 RVA: 0x00068894 File Offset: 0x00066A94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865128, XrefRangeEnd = 865154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060012D7 RID: 4823 RVA: 0x000688E0 File Offset: 0x00066AE0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugInfo()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012D8 RID: 4824 RVA: 0x0006892C File Offset: 0x00066B2C
		// Note: this type is marked as 'beforefieldinit'.
		static DebugInfo()
		{
			Il2CppClassPointerStore<DebugInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "DebugInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr);
			DebugInfo.NativeFieldInfoPtr_StartLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, "StartLine");
			DebugInfo.NativeFieldInfoPtr_EndLine = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, "EndLine");
			DebugInfo.NativeFieldInfoPtr_Index = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, "Index");
			DebugInfo.NativeFieldInfoPtr_FileName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, "FileName");
			DebugInfo.NativeFieldInfoPtr_IsClear = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, "IsClear");
			DebugInfo.NativeFieldInfoPtr_s_debugComparer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, "s_debugComparer");
			DebugInfo.NativeMethodInfoPtr_GetMatchingDebugInfo_Public_Static_DebugInfo_Il2CppReferenceArray_1_DebugInfo_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, 100665633);
			DebugInfo.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, 100665634);
			DebugInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, 100665635);
		}

		// Token: 0x060012D9 RID: 4825 RVA: 0x00002075 File Offset: 0x00000275
		public DebugInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x00068A10 File Offset: 0x00066C10
		// (set) Token: 0x060012DB RID: 4827 RVA: 0x00068A38 File Offset: 0x00066C38
		public unsafe int StartLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_StartLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_StartLine)) = value;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060012DC RID: 4828 RVA: 0x00068A5C File Offset: 0x00066C5C
		// (set) Token: 0x060012DD RID: 4829 RVA: 0x00068A84 File Offset: 0x00066C84
		public unsafe int EndLine
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_EndLine);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_EndLine)) = value;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060012DE RID: 4830 RVA: 0x00068AA8 File Offset: 0x00066CA8
		// (set) Token: 0x060012DF RID: 4831 RVA: 0x00068AD0 File Offset: 0x00066CD0
		public unsafe int Index
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_Index);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_Index)) = value;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060012E0 RID: 4832 RVA: 0x00068AF4 File Offset: 0x00066CF4
		// (set) Token: 0x060012E1 RID: 4833 RVA: 0x00068B1D File Offset: 0x00066D1D
		public unsafe string FileName
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_FileName);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_FileName), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060012E2 RID: 4834 RVA: 0x00068B44 File Offset: 0x00066D44
		// (set) Token: 0x060012E3 RID: 4835 RVA: 0x00068B6C File Offset: 0x00066D6C
		public unsafe bool IsClear
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_IsClear);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugInfo.NativeFieldInfoPtr_IsClear)) = value;
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060012E4 RID: 4836 RVA: 0x00068B90 File Offset: 0x00066D90
		// (set) Token: 0x060012E5 RID: 4837 RVA: 0x00068BBB File Offset: 0x00066DBB
		public unsafe static DebugInfo.DebugInfoComparer s_debugComparer
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugInfo.NativeFieldInfoPtr_s_debugComparer, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugInfo.DebugInfoComparer>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugInfo.NativeFieldInfoPtr_s_debugComparer, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CF8 RID: 3320
		private static readonly IntPtr NativeFieldInfoPtr_StartLine;

		// Token: 0x04000CF9 RID: 3321
		private static readonly IntPtr NativeFieldInfoPtr_EndLine;

		// Token: 0x04000CFA RID: 3322
		private static readonly IntPtr NativeFieldInfoPtr_Index;

		// Token: 0x04000CFB RID: 3323
		private static readonly IntPtr NativeFieldInfoPtr_FileName;

		// Token: 0x04000CFC RID: 3324
		private static readonly IntPtr NativeFieldInfoPtr_IsClear;

		// Token: 0x04000CFD RID: 3325
		private static readonly IntPtr NativeFieldInfoPtr_s_debugComparer;

		// Token: 0x04000CFE RID: 3326
		private static readonly IntPtr NativeMethodInfoPtr_GetMatchingDebugInfo_Public_Static_DebugInfo_Il2CppReferenceArray_1_DebugInfo_Int32_0;

		// Token: 0x04000CFF RID: 3327
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x04000D00 RID: 3328
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000202 RID: 514
		public class DebugInfoComparer : Object
		{
			// Token: 0x060012E6 RID: 4838 RVA: 0x00068BD0 File Offset: 0x00066DD0
			[CallerCount(0)]
			public unsafe virtual int System_Collections_Generic_IComparer_System_Linq_Expressions_Interpreter_DebugInfo__Compare(DebugInfo d1, DebugInfo d2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(d1);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(d2);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugInfo.DebugInfoComparer.NativeMethodInfoPtr_System_Collections_Generic_IComparer_System_Linq_Expressions_Interpreter_DebugInfo__Compare_Private_Virtual_Final_New_Int32_DebugInfo_DebugInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060012E7 RID: 4839 RVA: 0x00068C50 File Offset: 0x00066E50
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DebugInfoComparer()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugInfo.DebugInfoComparer>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugInfo.DebugInfoComparer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060012E8 RID: 4840 RVA: 0x00068C9C File Offset: 0x00066E9C
			// Note: this type is marked as 'beforefieldinit'.
			static DebugInfoComparer()
			{
				Il2CppClassPointerStore<DebugInfo.DebugInfoComparer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugInfo>.NativeClassPtr, "DebugInfoComparer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugInfo.DebugInfoComparer>.NativeClassPtr);
				DebugInfo.DebugInfoComparer.NativeMethodInfoPtr_System_Collections_Generic_IComparer_System_Linq_Expressions_Interpreter_DebugInfo__Compare_Private_Virtual_Final_New_Int32_DebugInfo_DebugInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfo.DebugInfoComparer>.NativeClassPtr, 100665637);
				DebugInfo.DebugInfoComparer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugInfo.DebugInfoComparer>.NativeClassPtr, 100665638);
			}

			// Token: 0x060012E9 RID: 4841 RVA: 0x00002075 File Offset: 0x00000275
			public DebugInfoComparer(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000D01 RID: 3329
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IComparer_System_Linq_Expressions_Interpreter_DebugInfo__Compare_Private_Virtual_Final_New_Int32_DebugInfo_DebugInfo_0;

			// Token: 0x04000D02 RID: 3330
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
