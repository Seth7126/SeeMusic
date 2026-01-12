using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Linq.Expressions.Interpreter
{
	// Token: 0x020001FE RID: 510
	public sealed class TryCatchFinallyHandler : Object
	{
		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x00067E48 File Offset: 0x00066048
		public unsafe bool IsFinallyBlockExist
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 865092, RefRangeEnd = 865093, XrefRangeStart = 865092, XrefRangeEnd = 865092, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TryCatchFinallyHandler.NativeMethodInfoPtr_get_IsFinallyBlockExist_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x060012B3 RID: 4787 RVA: 0x00067E98 File Offset: 0x00066098
		public unsafe Il2CppReferenceArray<ExceptionHandler> Handlers
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TryCatchFinallyHandler.NativeMethodInfoPtr_get_Handlers_Internal_get_Il2CppReferenceArray_1_ExceptionHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExceptionHandler>>(intPtr3) : null;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00067EF0 File Offset: 0x000660F0
		public unsafe bool IsCatchBlockExist
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 865093, RefRangeEnd = 865094, XrefRangeStart = 865093, XrefRangeEnd = 865093, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TryCatchFinallyHandler.NativeMethodInfoPtr_get_IsCatchBlockExist_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060012B5 RID: 4789 RVA: 0x00067F40 File Offset: 0x00066140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865094, XrefRangeEnd = 865096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TryCatchFinallyHandler(int tryStart, int tryEnd, int gotoEndTargetIndex, Il2CppReferenceArray<ExceptionHandler> handlers)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tryStart;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tryEnd;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gotoEndTargetIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handlers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TryCatchFinallyHandler.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Il2CppReferenceArray_1_ExceptionHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00067FDC File Offset: 0x000661DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865096, XrefRangeEnd = 865098, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TryCatchFinallyHandler(int tryStart, int tryEnd, int gotoEndLabelIndex, int finallyStart, int finallyEnd, Il2CppReferenceArray<ExceptionHandler> handlers)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tryStart;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tryEnd;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref gotoEndLabelIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finallyStart;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref finallyEnd;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handlers);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TryCatchFinallyHandler.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Il2CppReferenceArray_1_ExceptionHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x000680A0 File Offset: 0x000662A0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 865102, RefRangeEnd = 865103, XrefRangeStart = 865098, XrefRangeEnd = 865102, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HasHandler(InterpretedFrame frame, Exception exception, out ExceptionHandler handler, out Object unwrappedException)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(exception);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(TryCatchFinallyHandler.NativeMethodInfoPtr_HasHandler_Internal_Boolean_InterpretedFrame_Exception_byref_ExceptionHandler_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			IntPtr intPtr5 = intPtr;
			handler = ((intPtr5 == 0) ? null : new ExceptionHandler(intPtr5));
			IntPtr intPtr6 = intPtr2;
			unwrappedException = ((intPtr6 == 0) ? null : new Object(intPtr6));
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x060012B8 RID: 4792 RVA: 0x00068180 File Offset: 0x00066380
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 865103, XrefRangeEnd = 865111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool FilterPasses(InterpretedFrame frame, ref Object exception, ExceptionFilter filter)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(frame);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtr(exception);
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(filter);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(TryCatchFinallyHandler.NativeMethodInfoPtr_FilterPasses_Private_Static_Boolean_InterpretedFrame_byref_Object_ExceptionFilter_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			exception = ((intPtr4 == 0) ? null : new Object(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060012B9 RID: 4793 RVA: 0x00068228 File Offset: 0x00066428
		// Note: this type is marked as 'beforefieldinit'.
		static TryCatchFinallyHandler()
		{
			Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Interpreter", "TryCatchFinallyHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr);
			TryCatchFinallyHandler.NativeFieldInfoPtr_TryStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, "TryStartIndex");
			TryCatchFinallyHandler.NativeFieldInfoPtr_TryEndIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, "TryEndIndex");
			TryCatchFinallyHandler.NativeFieldInfoPtr_FinallyStartIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, "FinallyStartIndex");
			TryCatchFinallyHandler.NativeFieldInfoPtr_FinallyEndIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, "FinallyEndIndex");
			TryCatchFinallyHandler.NativeFieldInfoPtr_GotoEndTargetIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, "GotoEndTargetIndex");
			TryCatchFinallyHandler.NativeFieldInfoPtr__handlers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, "_handlers");
			TryCatchFinallyHandler.NativeMethodInfoPtr_get_IsFinallyBlockExist_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, 100665624);
			TryCatchFinallyHandler.NativeMethodInfoPtr_get_Handlers_Internal_get_Il2CppReferenceArray_1_ExceptionHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, 100665625);
			TryCatchFinallyHandler.NativeMethodInfoPtr_get_IsCatchBlockExist_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, 100665626);
			TryCatchFinallyHandler.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Il2CppReferenceArray_1_ExceptionHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, 100665627);
			TryCatchFinallyHandler.NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Il2CppReferenceArray_1_ExceptionHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, 100665628);
			TryCatchFinallyHandler.NativeMethodInfoPtr_HasHandler_Internal_Boolean_InterpretedFrame_Exception_byref_ExceptionHandler_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, 100665629);
			TryCatchFinallyHandler.NativeMethodInfoPtr_FilterPasses_Private_Static_Boolean_InterpretedFrame_byref_Object_ExceptionFilter_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TryCatchFinallyHandler>.NativeClassPtr, 100665630);
		}

		// Token: 0x060012BA RID: 4794 RVA: 0x00002075 File Offset: 0x00000275
		public TryCatchFinallyHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x060012BB RID: 4795 RVA: 0x0006835C File Offset: 0x0006655C
		// (set) Token: 0x060012BC RID: 4796 RVA: 0x00068384 File Offset: 0x00066584
		public unsafe int TryStartIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_TryStartIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_TryStartIndex)) = value;
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x000683A8 File Offset: 0x000665A8
		// (set) Token: 0x060012BE RID: 4798 RVA: 0x000683D0 File Offset: 0x000665D0
		public unsafe int TryEndIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_TryEndIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_TryEndIndex)) = value;
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x000683F4 File Offset: 0x000665F4
		// (set) Token: 0x060012C0 RID: 4800 RVA: 0x0006841C File Offset: 0x0006661C
		public unsafe int FinallyStartIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_FinallyStartIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_FinallyStartIndex)) = value;
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x060012C1 RID: 4801 RVA: 0x00068440 File Offset: 0x00066640
		// (set) Token: 0x060012C2 RID: 4802 RVA: 0x00068468 File Offset: 0x00066668
		public unsafe int FinallyEndIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_FinallyEndIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_FinallyEndIndex)) = value;
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x060012C3 RID: 4803 RVA: 0x0006848C File Offset: 0x0006668C
		// (set) Token: 0x060012C4 RID: 4804 RVA: 0x000684B4 File Offset: 0x000666B4
		public unsafe int GotoEndTargetIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_GotoEndTargetIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr_GotoEndTargetIndex)) = value;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x060012C5 RID: 4805 RVA: 0x000684D8 File Offset: 0x000666D8
		// (set) Token: 0x060012C6 RID: 4806 RVA: 0x0006850C File Offset: 0x0006670C
		public unsafe Il2CppReferenceArray<ExceptionHandler> _handlers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr__handlers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ExceptionHandler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TryCatchFinallyHandler.NativeFieldInfoPtr__handlers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000CE5 RID: 3301
		private static readonly IntPtr NativeFieldInfoPtr_TryStartIndex;

		// Token: 0x04000CE6 RID: 3302
		private static readonly IntPtr NativeFieldInfoPtr_TryEndIndex;

		// Token: 0x04000CE7 RID: 3303
		private static readonly IntPtr NativeFieldInfoPtr_FinallyStartIndex;

		// Token: 0x04000CE8 RID: 3304
		private static readonly IntPtr NativeFieldInfoPtr_FinallyEndIndex;

		// Token: 0x04000CE9 RID: 3305
		private static readonly IntPtr NativeFieldInfoPtr_GotoEndTargetIndex;

		// Token: 0x04000CEA RID: 3306
		private static readonly IntPtr NativeFieldInfoPtr__handlers;

		// Token: 0x04000CEB RID: 3307
		private static readonly IntPtr NativeMethodInfoPtr_get_IsFinallyBlockExist_Internal_get_Boolean_0;

		// Token: 0x04000CEC RID: 3308
		private static readonly IntPtr NativeMethodInfoPtr_get_Handlers_Internal_get_Il2CppReferenceArray_1_ExceptionHandler_0;

		// Token: 0x04000CED RID: 3309
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCatchBlockExist_Internal_get_Boolean_0;

		// Token: 0x04000CEE RID: 3310
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Il2CppReferenceArray_1_ExceptionHandler_0;

		// Token: 0x04000CEF RID: 3311
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Int32_Int32_Int32_Int32_Int32_Il2CppReferenceArray_1_ExceptionHandler_0;

		// Token: 0x04000CF0 RID: 3312
		private static readonly IntPtr NativeMethodInfoPtr_HasHandler_Internal_Boolean_InterpretedFrame_Exception_byref_ExceptionHandler_byref_Object_0;

		// Token: 0x04000CF1 RID: 3313
		private static readonly IntPtr NativeMethodInfoPtr_FilterPasses_Private_Static_Boolean_InterpretedFrame_byref_Object_ExceptionFilter_0;
	}
}
