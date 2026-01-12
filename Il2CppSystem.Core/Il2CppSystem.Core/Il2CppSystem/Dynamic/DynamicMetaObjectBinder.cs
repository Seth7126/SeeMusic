using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Runtime.CompilerServices;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x02000332 RID: 818
	public class DynamicMetaObjectBinder : CallSiteBinder
	{
		// Token: 0x06001AA3 RID: 6819 RVA: 0x000956A0 File Offset: 0x000938A0
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 873341, RefRangeEnd = 873350, XrefRangeStart = 873337, XrefRangeEnd = 873341, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObjectBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObjectBinder.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001AA4 RID: 6820 RVA: 0x000956EC File Offset: 0x000938EC
		public unsafe virtual Type ReturnType
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873350, XrefRangeEnd = 873356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObjectBinder.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_New_get_Type_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001AA5 RID: 6821 RVA: 0x00095750 File Offset: 0x00093950
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873356, XrefRangeEnd = 873435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Expression Bind(Il2CppReferenceArray<Object> args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnLabel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObjectBinder.NativeMethodInfoPtr_Bind_Public_Virtual_Final_Expression_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000957F0 File Offset: 0x000939F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873435, XrefRangeEnd = 873441, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<DynamicMetaObject> CreateArgumentMetaObjects(Il2CppReferenceArray<Object> args, ReadOnlyCollection<ParameterExpression> parameters)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(parameters);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObjectBinder.NativeMethodInfoPtr_CreateArgumentMetaObjects_Private_Static_Il2CppReferenceArray_1_DynamicMetaObject_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr3) : null;
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x00095868 File Offset: 0x00093A68
		[CallerCount(0)]
		public unsafe virtual DynamicMetaObject Bind(DynamicMetaObject target, Il2CppReferenceArray<DynamicMetaObject> args)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObjectBinder.NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001AA8 RID: 6824 RVA: 0x000958F8 File Offset: 0x00093AF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 873452, RefRangeEnd = 873453, XrefRangeStart = 873441, XrefRangeEnd = 873452, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Expression GetUpdateExpression(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObjectBinder.NativeMethodInfoPtr_GetUpdateExpression_Public_Expression_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x06001AA9 RID: 6825 RVA: 0x00095968 File Offset: 0x00093B68
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 873475, RefRangeEnd = 873478, XrefRangeStart = 873453, XrefRangeEnd = 873475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject Defer(DynamicMetaObject target, Il2CppReferenceArray<DynamicMetaObject> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<DynamicMetaObject>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(target);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObjectBinder.NativeMethodInfoPtr_Defer_Public_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001AAA RID: 6826 RVA: 0x00095A04 File Offset: 0x00093C04
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 873506, RefRangeEnd = 873507, XrefRangeStart = 873478, XrefRangeEnd = 873506, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject MakeDeferred(BindingRestrictions rs, Il2CppReferenceArray<DynamicMetaObject> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<DynamicMetaObject>(0L);
			}
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObjectBinder.NativeMethodInfoPtr_MakeDeferred_Private_DynamicMetaObject_BindingRestrictions_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001AAB RID: 6827 RVA: 0x00095AA0 File Offset: 0x00093CA0
		public unsafe virtual bool IsStandardBinder
		{
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObjectBinder.NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001AAC RID: 6828 RVA: 0x00095AFB File Offset: 0x00093CFB
		public DynamicMetaObject Defer(DynamicMetaObject target, params DynamicMetaObject[] args)
		{
			return this.Defer(target, new Il2CppReferenceArray<DynamicMetaObject>(args));
		}

		// Token: 0x06001AAD RID: 6829 RVA: 0x00095B10 File Offset: 0x00093D10
		public DynamicMetaObject MakeDeferred(BindingRestrictions rs, params DynamicMetaObject[] args)
		{
			return this.MakeDeferred(rs, new Il2CppReferenceArray<DynamicMetaObject>(args));
		}

		// Token: 0x06001AAE RID: 6830 RVA: 0x00095B28 File Offset: 0x00093D28
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicMetaObjectBinder()
		{
			Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "DynamicMetaObjectBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr);
			DynamicMetaObjectBinder.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666569);
			DynamicMetaObjectBinder.NativeMethodInfoPtr_get_ReturnType_Public_Virtual_New_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666570);
			DynamicMetaObjectBinder.NativeMethodInfoPtr_Bind_Public_Virtual_Final_Expression_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666571);
			DynamicMetaObjectBinder.NativeMethodInfoPtr_CreateArgumentMetaObjects_Private_Static_Il2CppReferenceArray_1_DynamicMetaObject_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666572);
			DynamicMetaObjectBinder.NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666573);
			DynamicMetaObjectBinder.NativeMethodInfoPtr_GetUpdateExpression_Public_Expression_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666574);
			DynamicMetaObjectBinder.NativeMethodInfoPtr_Defer_Public_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666575);
			DynamicMetaObjectBinder.NativeMethodInfoPtr_MakeDeferred_Private_DynamicMetaObject_BindingRestrictions_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666576);
			DynamicMetaObjectBinder.NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObjectBinder>.NativeClassPtr, 100666577);
		}

		// Token: 0x06001AAF RID: 6831 RVA: 0x00095C0C File Offset: 0x00093E0C
		public DynamicMetaObjectBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011ED RID: 4589
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040011EE RID: 4590
		private static readonly IntPtr NativeMethodInfoPtr_get_ReturnType_Public_Virtual_New_get_Type_0;

		// Token: 0x040011EF RID: 4591
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Virtual_Final_Expression_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_LabelTarget_0;

		// Token: 0x040011F0 RID: 4592
		private static readonly IntPtr NativeMethodInfoPtr_CreateArgumentMetaObjects_Private_Static_Il2CppReferenceArray_1_DynamicMetaObject_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_0;

		// Token: 0x040011F1 RID: 4593
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011F2 RID: 4594
		private static readonly IntPtr NativeMethodInfoPtr_GetUpdateExpression_Public_Expression_Type_0;

		// Token: 0x040011F3 RID: 4595
		private static readonly IntPtr NativeMethodInfoPtr_Defer_Public_DynamicMetaObject_DynamicMetaObject_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011F4 RID: 4596
		private static readonly IntPtr NativeMethodInfoPtr_MakeDeferred_Private_DynamicMetaObject_BindingRestrictions_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011F5 RID: 4597
		private static readonly IntPtr NativeMethodInfoPtr_get_IsStandardBinder_Internal_Virtual_New_get_Boolean_0;
	}
}
