using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001FF RID: 511
	public sealed class TryFaultHandler : Object
	{
		// Token: 0x060012C7 RID: 4807 RVA: 0x00068534 File Offset: 0x00066734
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865111, XrefRangeEnd = 865112, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TryFaultHandler(int tryStart, int tryEnd, int finallyStart, int finallyEnd)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TryFaultHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tryStart;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tryEnd;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finallyStart;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finallyEnd;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TryFaultHandler.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012C8 RID: 4808 RVA: 0x000685CC File Offset: 0x000667CC
		// Note: this type is marked as 'beforefieldinit'.
		static TryFaultHandler()
		{
			Il2CppClassPointerStore<TryFaultHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "TryFaultHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TryFaultHandler>.NativeClassPtr);
			TryFaultHandler.NativeFieldInfoPtr_TryStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryFaultHandler>.NativeClassPtr, "TryStartIndex");
			TryFaultHandler.NativeFieldInfoPtr_TryEndIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryFaultHandler>.NativeClassPtr, "TryEndIndex");
			TryFaultHandler.NativeFieldInfoPtr_FinallyStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryFaultHandler>.NativeClassPtr, "FinallyStartIndex");
			TryFaultHandler.NativeFieldInfoPtr_FinallyEndIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryFaultHandler>.NativeClassPtr, "FinallyEndIndex");
			TryFaultHandler.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TryFaultHandler>.NativeClassPtr, 100665631);
		}

		// Token: 0x060012C9 RID: 4809 RVA: 0x00002075 File Offset: 0x00000275
		public TryFaultHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x00068660 File Offset: 0x00066860
		// (set) Token: 0x060012CB RID: 4811 RVA: 0x00068688 File Offset: 0x00066888
		public unsafe int TryStartIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryFaultHandler.NativeFieldInfoPtr_TryStartIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryFaultHandler.NativeFieldInfoPtr_TryStartIndex)) = value;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x000686AC File Offset: 0x000668AC
		// (set) Token: 0x060012CD RID: 4813 RVA: 0x000686D4 File Offset: 0x000668D4
		public unsafe int TryEndIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryFaultHandler.NativeFieldInfoPtr_TryEndIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryFaultHandler.NativeFieldInfoPtr_TryEndIndex)) = value;
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x000686F8 File Offset: 0x000668F8
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x00068720 File Offset: 0x00066920
		public unsafe int FinallyStartIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryFaultHandler.NativeFieldInfoPtr_FinallyStartIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryFaultHandler.NativeFieldInfoPtr_FinallyStartIndex)) = value;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x00068744 File Offset: 0x00066944
		// (set) Token: 0x060012D1 RID: 4817 RVA: 0x0006876C File Offset: 0x0006696C
		public unsafe int FinallyEndIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryFaultHandler.NativeFieldInfoPtr_FinallyEndIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryFaultHandler.NativeFieldInfoPtr_FinallyEndIndex)) = value;
			}
		}

		// Token: 0x04000CF2 RID: 3314
		private static readonly IntPtr NativeFieldInfoPtr_TryStartIndex;

		// Token: 0x04000CF3 RID: 3315
		private static readonly IntPtr NativeFieldInfoPtr_TryEndIndex;

		// Token: 0x04000CF4 RID: 3316
		private static readonly IntPtr NativeFieldInfoPtr_FinallyStartIndex;

		// Token: 0x04000CF5 RID: 3317
		private static readonly IntPtr NativeFieldInfoPtr_FinallyEndIndex;

		// Token: 0x04000CF6 RID: 3318
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_0;
	}
}
