using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x02000323 RID: 803
	public class BinaryOperationBinder : DynamicMetaObjectBinder
	{
		// Token: 0x06001A02 RID: 6658 RVA: 0x00092058 File Offset: 0x00090258
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 872699, RefRangeEnd = 872701, XrefRangeStart = 872692, XrefRangeEnd = 872699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BinaryOperationBinder(ExpressionType operation)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref operation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryOperationBinder.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x000920B8 File Offset: 0x000902B8
		public unsafe override Type ReturnType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872701, XrefRangeEnd = 872707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryOperationBinder.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_Final_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001A04 RID: 6660 RVA: 0x00092110 File Offset: 0x00090310
		public unsafe ExpressionType Operation
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryOperationBinder.NativeMethodInfoPtr_get_Operation_Public_get_ExpressionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x00092160 File Offset: 0x00090360
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 872707, RefRangeEnd = 872711, XrefRangeStart = 872707, XrefRangeEnd = 872707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject FallbackBinaryOperation(DynamicMetaObject target, DynamicMetaObject arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryOperationBinder.NativeMethodInfoPtr_FallbackBinaryOperation_Public_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x000921E8 File Offset: 0x000903E8
		[CallerCount(0)]
		public unsafe virtual DynamicMetaObject FallbackBinaryOperation(DynamicMetaObject target, DynamicMetaObject arg, DynamicMetaObject errorSuggestion)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorSuggestion);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BinaryOperationBinder.NativeMethodInfoPtr_FallbackBinaryOperation_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x00092290 File Offset: 0x00090490
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872711, XrefRangeEnd = 872723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryOperationBinder.NativeMethodInfoPtr_Bind_Public_Virtual_Final_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x00092318 File Offset: 0x00090518
		public unsafe override bool IsStandardBinder
		{
			[CallerCount(21)]
			[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryOperationBinder.NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_Final_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x00092368 File Offset: 0x00090568
		[CallerCount(0)]
		public unsafe static bool OperationIsValid(ExpressionType operation)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref operation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BinaryOperationBinder.NativeMethodInfoPtr_OperationIsValid_Internal_Static_Boolean_ExpressionType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x000923BC File Offset: 0x000905BC
		// Note: this type is marked as 'beforefieldinit'.
		static BinaryOperationBinder()
		{
			Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "BinaryOperationBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr);
			BinaryOperationBinder.NativeFieldInfoPtr_field_Private_ExpressionType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, "<Operation>k__BackingField");
			BinaryOperationBinder.NativeMethodInfoPtr__ctor_Protected_Void_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, 100666485);
			BinaryOperationBinder.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_Final_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, 100666486);
			BinaryOperationBinder.NativeMethodInfoPtr_get_Operation_Public_get_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, 100666487);
			BinaryOperationBinder.NativeMethodInfoPtr_FallbackBinaryOperation_Public_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, 100666488);
			BinaryOperationBinder.NativeMethodInfoPtr_FallbackBinaryOperation_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, 100666489);
			BinaryOperationBinder.NativeMethodInfoPtr_Bind_Public_Virtual_Final_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, 100666490);
			BinaryOperationBinder.NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_Final_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, 100666491);
			BinaryOperationBinder.NativeMethodInfoPtr_OperationIsValid_Internal_Static_Boolean_ExpressionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BinaryOperationBinder>.NativeClassPtr, 100666492);
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x000924A0 File Offset: 0x000906A0
		public BinaryOperationBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001A0C RID: 6668 RVA: 0x000924AC File Offset: 0x000906AC
		// (set) Token: 0x06001A0D RID: 6669 RVA: 0x000924D4 File Offset: 0x000906D4
		public unsafe ExpressionType field_Private_ExpressionType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryOperationBinder.NativeFieldInfoPtr_field_Private_ExpressionType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BinaryOperationBinder.NativeFieldInfoPtr_field_Private_ExpressionType_0)) = value;
			}
		}

		// Token: 0x04001183 RID: 4483
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ExpressionType_0;

		// Token: 0x04001184 RID: 4484
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ExpressionType_0;

		// Token: 0x04001185 RID: 4485
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_Final_get_Type_0;

		// Token: 0x04001186 RID: 4486
		private static readonly IntPtr NativeMethodInfoPtr_get_Operation_Public_get_ExpressionType_0;

		// Token: 0x04001187 RID: 4487
		private static readonly IntPtr NativeMethodInfoPtr_FallbackBinaryOperation_Public_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;

		// Token: 0x04001188 RID: 4488
		private static readonly IntPtr NativeMethodInfoPtr_FallbackBinaryOperation_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;

		// Token: 0x04001189 RID: 4489
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Virtual_Final_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x0400118A RID: 4490
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_Final_get_Boolean_0;

		// Token: 0x0400118B RID: 4491
		private static readonly IntPtr NativeMethodInfoPtr_OperationIsValid_Internal_Static_Boolean_ExpressionType_0;
	}
}
