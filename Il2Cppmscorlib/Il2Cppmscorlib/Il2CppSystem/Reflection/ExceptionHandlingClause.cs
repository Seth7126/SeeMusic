using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Reflection
{
	// Token: 0x0200062E RID: 1582
	public class ExceptionHandlingClause : Object
	{
		// Token: 0x0600496F RID: 18799 RVA: 0x0018CECC File Offset: 0x0018B0CC
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionHandlingClause()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHandlingClause.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004970 RID: 18800 RVA: 0x0018CF18 File Offset: 0x0018B118
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1343384, XrefRangeEnd = 1343424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ExceptionHandlingClause.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06004971 RID: 18801 RVA: 0x0018CF70 File Offset: 0x0018B170
		// Note: this type is marked as 'beforefieldinit'.
		static ExceptionHandlingClause()
		{
			Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Reflection", "ExceptionHandlingClause");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr);
			ExceptionHandlingClause.NativeFieldInfoPtr_catch_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, "catch_type");
			ExceptionHandlingClause.NativeFieldInfoPtr_filter_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, "filter_offset");
			ExceptionHandlingClause.NativeFieldInfoPtr_flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, "flags");
			ExceptionHandlingClause.NativeFieldInfoPtr_try_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, "try_offset");
			ExceptionHandlingClause.NativeFieldInfoPtr_try_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, "try_length");
			ExceptionHandlingClause.NativeFieldInfoPtr_handler_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, "handler_offset");
			ExceptionHandlingClause.NativeFieldInfoPtr_handler_length = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, "handler_length");
			ExceptionHandlingClause.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, 100673109);
			ExceptionHandlingClause.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHandlingClause>.NativeClassPtr, 100673110);
		}

		// Token: 0x06004972 RID: 18802 RVA: 0x0000215C File Offset: 0x0000035C
		public ExceptionHandlingClause(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06004973 RID: 18803 RVA: 0x0018D054 File Offset: 0x0018B254
		// (set) Token: 0x06004974 RID: 18804 RVA: 0x0018D088 File Offset: 0x0018B288
		public unsafe Type catch_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_catch_type);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_catch_type), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06004975 RID: 18805 RVA: 0x0018D0B0 File Offset: 0x0018B2B0
		// (set) Token: 0x06004976 RID: 18806 RVA: 0x0018D0D8 File Offset: 0x0018B2D8
		public unsafe int filter_offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_filter_offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_filter_offset)) = value;
			}
		}

		// Token: 0x17001189 RID: 4489
		// (get) Token: 0x06004977 RID: 18807 RVA: 0x0018D0FC File Offset: 0x0018B2FC
		// (set) Token: 0x06004978 RID: 18808 RVA: 0x0018D124 File Offset: 0x0018B324
		public unsafe ExceptionHandlingClauseOptions flags
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_flags);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_flags)) = value;
			}
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x06004979 RID: 18809 RVA: 0x0018D148 File Offset: 0x0018B348
		// (set) Token: 0x0600497A RID: 18810 RVA: 0x0018D170 File Offset: 0x0018B370
		public unsafe int try_offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_try_offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_try_offset)) = value;
			}
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x0600497B RID: 18811 RVA: 0x0018D194 File Offset: 0x0018B394
		// (set) Token: 0x0600497C RID: 18812 RVA: 0x0018D1BC File Offset: 0x0018B3BC
		public unsafe int try_length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_try_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_try_length)) = value;
			}
		}

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x0600497D RID: 18813 RVA: 0x0018D1E0 File Offset: 0x0018B3E0
		// (set) Token: 0x0600497E RID: 18814 RVA: 0x0018D208 File Offset: 0x0018B408
		public unsafe int handler_offset
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_handler_offset);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_handler_offset)) = value;
			}
		}

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x0600497F RID: 18815 RVA: 0x0018D22C File Offset: 0x0018B42C
		// (set) Token: 0x06004980 RID: 18816 RVA: 0x0018D254 File Offset: 0x0018B454
		public unsafe int handler_length
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_handler_length);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandlingClause.NativeFieldInfoPtr_handler_length)) = value;
			}
		}

		// Token: 0x04003DCF RID: 15823
		private static readonly IntPtr NativeFieldInfoPtr_catch_type;

		// Token: 0x04003DD0 RID: 15824
		private static readonly IntPtr NativeFieldInfoPtr_filter_offset;

		// Token: 0x04003DD1 RID: 15825
		private static readonly IntPtr NativeFieldInfoPtr_flags;

		// Token: 0x04003DD2 RID: 15826
		private static readonly IntPtr NativeFieldInfoPtr_try_offset;

		// Token: 0x04003DD3 RID: 15827
		private static readonly IntPtr NativeFieldInfoPtr_try_length;

		// Token: 0x04003DD4 RID: 15828
		private static readonly IntPtr NativeFieldInfoPtr_handler_offset;

		// Token: 0x04003DD5 RID: 15829
		private static readonly IntPtr NativeFieldInfoPtr_handler_length;

		// Token: 0x04003DD6 RID: 15830
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04003DD7 RID: 15831
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
