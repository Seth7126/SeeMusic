using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x02000347 RID: 839
	public class UnaryOperationBinder : DynamicMetaObjectBinder
	{
		// Token: 0x06001BEA RID: 7146 RVA: 0x0009C268 File Offset: 0x0009A468
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 874585, RefRangeEnd = 874587, XrefRangeStart = 874583, XrefRangeEnd = 874585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UnaryOperationBinder(ExpressionType operation)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref operation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryOperationBinder.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06001BEB RID: 7147 RVA: 0x0009C2C8 File Offset: 0x0009A4C8
		public unsafe override Type ReturnType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874587, XrefRangeEnd = 874595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryOperationBinder.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x0009C320 File Offset: 0x0009A520
		public unsafe ExpressionType Operation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryOperationBinder.NativeMethodInfoPtr_get_Operation_Public_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BED RID: 7149 RVA: 0x0009C370 File Offset: 0x0009A570
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 610327, RefRangeEnd = 610331, XrefRangeStart = 610327, XrefRangeEnd = 610331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject FallbackUnaryOperation(DynamicMetaObject target)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryOperationBinder.NativeMethodInfoPtr_FallbackUnaryOperation_Public_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06001BEE RID: 7150 RVA: 0x0009C3E0 File Offset: 0x0009A5E0
		[CallerCount(0)]
		public unsafe virtual DynamicMetaObject FallbackUnaryOperation(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorSuggestion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), UnaryOperationBinder.NativeMethodInfoPtr_FallbackUnaryOperation_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001BEF RID: 7151 RVA: 0x0009C470 File Offset: 0x0009A670
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 874595, XrefRangeEnd = 874608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject Bind(DynamicMetaObject target, Il2CppReferenceArray<DynamicMetaObject> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryOperationBinder.NativeMethodInfoPtr_Bind_Public_Virtual_Final_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x0009C4F8 File Offset: 0x0009A6F8
		public unsafe override bool IsStandardBinder
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryOperationBinder.NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_Final_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x0009C548 File Offset: 0x0009A748
		[CallerCount(0)]
		public unsafe static bool OperationIsValid(ExpressionType operation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref operation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UnaryOperationBinder.NativeMethodInfoPtr_OperationIsValid_Internal_Static_Boolean_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0009C59C File Offset: 0x0009A79C
		// Note: this type is marked as 'beforefieldinit'.
		static UnaryOperationBinder()
		{
			Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "UnaryOperationBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr);
			UnaryOperationBinder.NativeFieldInfoPtr_field_Private_ExpressionType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, "<Operation>k__BackingField");
			UnaryOperationBinder.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, 100666733);
			UnaryOperationBinder.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, 100666734);
			UnaryOperationBinder.NativeMethodInfoPtr_get_Operation_Public_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, 100666735);
			UnaryOperationBinder.NativeMethodInfoPtr_FallbackUnaryOperation_Public_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, 100666736);
			UnaryOperationBinder.NativeMethodInfoPtr_FallbackUnaryOperation_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, 100666737);
			UnaryOperationBinder.NativeMethodInfoPtr_Bind_Public_Virtual_Final_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, 100666738);
			UnaryOperationBinder.NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_Final_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, 100666739);
			UnaryOperationBinder.NativeMethodInfoPtr_OperationIsValid_Internal_Static_Boolean_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UnaryOperationBinder>.NativeClassPtr, 100666740);
		}

		// Token: 0x06001BF3 RID: 7155 RVA: 0x000924A0 File Offset: 0x000906A0
		public UnaryOperationBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06001BF4 RID: 7156 RVA: 0x0009C680 File Offset: 0x0009A880
		// (set) Token: 0x06001BF5 RID: 7157 RVA: 0x0009C6A8 File Offset: 0x0009A8A8
		public unsafe ExpressionType field_Private_ExpressionType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryOperationBinder.NativeFieldInfoPtr_field_Private_ExpressionType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UnaryOperationBinder.NativeFieldInfoPtr_field_Private_ExpressionType_0)) = value;
			}
		}

		// Token: 0x040012CB RID: 4811
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExpressionType_0;

		// Token: 0x040012CC RID: 4812
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ExpressionType_0;

		// Token: 0x040012CD RID: 4813
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_Final_get_Type_0;

		// Token: 0x040012CE RID: 4814
		private static readonly IntPtr NativeMethodInfoPtr_get_Operation_Public_get_ExpressionType_0;

		// Token: 0x040012CF RID: 4815
		private static readonly IntPtr NativeMethodInfoPtr_FallbackUnaryOperation_Public_DynamicMetaObject_DynamicMetaObject_0;

		// Token: 0x040012D0 RID: 4816
		private static readonly IntPtr NativeMethodInfoPtr_FallbackUnaryOperation_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;

		// Token: 0x040012D1 RID: 4817
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Virtual_Final_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040012D2 RID: 4818
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_Final_get_Boolean_0;

		// Token: 0x040012D3 RID: 4819
		private static readonly IntPtr NativeMethodInfoPtr_OperationIsValid_Internal_Static_Boolean_ExpressionType_0;
	}
}
