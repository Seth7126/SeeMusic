using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001FD RID: 509
	public sealed class ExceptionHandler : Object
	{
		// Token: 0x060012A3 RID: 4771 RVA: 0x00067A74 File Offset: 0x00065C74
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865078, RefRangeEnd = 865079, XrefRangeStart = 865075, XrefRangeEnd = 865078, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExceptionHandler(int labelIndex, int handlerStartIndex, int handlerEndIndex, Type exceptionType, ExceptionFilter filter)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref labelIndex;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handlerStartIndex;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref handlerEndIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exceptionType);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHandler.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Type_ExceptionFilter_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012A4 RID: 4772 RVA: 0x00067B28 File Offset: 0x00065D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865079, XrefRangeEnd = 865080, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Matches(Type exceptionType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(exceptionType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHandler.NativeMethodInfoPtr_Matches_Public_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012A5 RID: 4773 RVA: 0x00067B90 File Offset: 0x00065D90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865080, XrefRangeEnd = 865092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExceptionHandler.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060012A6 RID: 4774 RVA: 0x00067BDC File Offset: 0x00065DDC
		// Note: this type is marked as 'beforefieldinit'.
		static ExceptionHandler()
		{
			Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "ExceptionHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr);
			ExceptionHandler.NativeFieldInfoPtr__exceptionType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr, "_exceptionType");
			ExceptionHandler.NativeFieldInfoPtr_LabelIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr, "LabelIndex");
			ExceptionHandler.NativeFieldInfoPtr_HandlerStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr, "HandlerStartIndex");
			ExceptionHandler.NativeFieldInfoPtr_HandlerEndIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr, "HandlerEndIndex");
			ExceptionHandler.NativeFieldInfoPtr_Filter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr, "Filter");
			ExceptionHandler.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Type_ExceptionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr, 100665621);
			ExceptionHandler.NativeMethodInfoPtr_Matches_Public_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr, 100665622);
			ExceptionHandler.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExceptionHandler>.NativeClassPtr, 100665623);
		}

		// Token: 0x060012A7 RID: 4775 RVA: 0x00002075 File Offset: 0x00000275
		public ExceptionHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x060012A8 RID: 4776 RVA: 0x00067CAC File Offset: 0x00065EAC
		// (set) Token: 0x060012A9 RID: 4777 RVA: 0x00067CE0 File Offset: 0x00065EE0
		public unsafe Type _exceptionType
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr__exceptionType);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr__exceptionType), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x060012AA RID: 4778 RVA: 0x00067D08 File Offset: 0x00065F08
		// (set) Token: 0x060012AB RID: 4779 RVA: 0x00067D30 File Offset: 0x00065F30
		public unsafe int LabelIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr_LabelIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr_LabelIndex)) = value;
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x060012AC RID: 4780 RVA: 0x00067D54 File Offset: 0x00065F54
		// (set) Token: 0x060012AD RID: 4781 RVA: 0x00067D7C File Offset: 0x00065F7C
		public unsafe int HandlerStartIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr_HandlerStartIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr_HandlerStartIndex)) = value;
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x00067DA0 File Offset: 0x00065FA0
		// (set) Token: 0x060012AF RID: 4783 RVA: 0x00067DC8 File Offset: 0x00065FC8
		public unsafe int HandlerEndIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr_HandlerEndIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr_HandlerEndIndex)) = value;
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x060012B0 RID: 4784 RVA: 0x00067DEC File Offset: 0x00065FEC
		// (set) Token: 0x060012B1 RID: 4785 RVA: 0x00067E20 File Offset: 0x00066020
		public unsafe ExceptionFilter Filter
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr_Filter);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExceptionFilter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExceptionHandler.NativeFieldInfoPtr_Filter), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CDD RID: 3293
		private static readonly IntPtr NativeFieldInfoPtr__exceptionType;

		// Token: 0x04000CDE RID: 3294
		private static readonly IntPtr NativeFieldInfoPtr_LabelIndex;

		// Token: 0x04000CDF RID: 3295
		private static readonly IntPtr NativeFieldInfoPtr_HandlerStartIndex;

		// Token: 0x04000CE0 RID: 3296
		private static readonly IntPtr NativeFieldInfoPtr_HandlerEndIndex;

		// Token: 0x04000CE1 RID: 3297
		private static readonly IntPtr NativeFieldInfoPtr_Filter;

		// Token: 0x04000CE2 RID: 3298
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Type_ExceptionFilter_0;

		// Token: 0x04000CE3 RID: 3299
		private static readonly IntPtr NativeMethodInfoPtr_Matches_Public_Boolean_Type_0;

		// Token: 0x04000CE4 RID: 3300
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
	}
}
