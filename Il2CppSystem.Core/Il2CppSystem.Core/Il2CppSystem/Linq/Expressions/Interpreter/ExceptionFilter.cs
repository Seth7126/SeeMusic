using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001FC RID: 508
	public sealed class ExceptionFilter : Object
	{
		// Token: 0x0600129A RID: 4762 RVA: 0x0006788C File Offset: 0x00065A8C
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 694237, RefRangeEnd = 694245, XrefRangeStart = 694237, XrefRangeEnd = 694245, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionFilter(int labelIndex, int start, int end)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExceptionFilter>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref labelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref start;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref end;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionFilter.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600129B RID: 4763 RVA: 0x00067910 File Offset: 0x00065B10
		// Note: this type is marked as 'beforefieldinit'.
		static ExceptionFilter()
		{
			Il2CppClassPointerStore<ExceptionFilter>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ExceptionFilter");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExceptionFilter>.NativeClassPtr);
			ExceptionFilter.NativeFieldInfoPtr_LabelIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionFilter>.NativeClassPtr, "LabelIndex");
			ExceptionFilter.NativeFieldInfoPtr_StartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionFilter>.NativeClassPtr, "StartIndex");
			ExceptionFilter.NativeFieldInfoPtr_EndIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionFilter>.NativeClassPtr, "EndIndex");
			ExceptionFilter.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionFilter>.NativeClassPtr, 100665620);
		}

		// Token: 0x0600129C RID: 4764 RVA: 0x00002075 File Offset: 0x00000275
		public ExceptionFilter(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x00067990 File Offset: 0x00065B90
		// (set) Token: 0x0600129E RID: 4766 RVA: 0x000679B8 File Offset: 0x00065BB8
		public unsafe int LabelIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionFilter.NativeFieldInfoPtr_LabelIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionFilter.NativeFieldInfoPtr_LabelIndex)) = value;
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x000679DC File Offset: 0x00065BDC
		// (set) Token: 0x060012A0 RID: 4768 RVA: 0x00067A04 File Offset: 0x00065C04
		public unsafe int StartIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionFilter.NativeFieldInfoPtr_StartIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionFilter.NativeFieldInfoPtr_StartIndex)) = value;
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x00067A28 File Offset: 0x00065C28
		// (set) Token: 0x060012A2 RID: 4770 RVA: 0x00067A50 File Offset: 0x00065C50
		public unsafe int EndIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionFilter.NativeFieldInfoPtr_EndIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionFilter.NativeFieldInfoPtr_EndIndex)) = value;
			}
		}

		// Token: 0x04000CD9 RID: 3289
		private static readonly IntPtr NativeFieldInfoPtr_LabelIndex;

		// Token: 0x04000CDA RID: 3290
		private static readonly IntPtr NativeFieldInfoPtr_StartIndex;

		// Token: 0x04000CDB RID: 3291
		private static readonly IntPtr NativeFieldInfoPtr_EndIndex;

		// Token: 0x04000CDC RID: 3292
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_0;
	}
}
