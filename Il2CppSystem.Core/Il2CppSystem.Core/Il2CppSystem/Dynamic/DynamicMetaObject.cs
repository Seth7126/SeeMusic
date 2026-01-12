using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Linq.Expressions;

namespace Il2CppSystem.Dynamic
{
	// Token: 0x02000331 RID: 817
	public class DynamicMetaObject : Object
	{
		// Token: 0x06001A80 RID: 6784 RVA: 0x000947E0 File Offset: 0x000929E0
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 873157, RefRangeEnd = 873175, XrefRangeStart = 873143, XrefRangeEnd = 873157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject(Expression expression, BindingRestrictions restrictions)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(restrictions);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr__ctor_Public_Void_Expression_BindingRestrictions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x0009485C File Offset: 0x00092A5C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 873177, RefRangeEnd = 873180, XrefRangeStart = 873175, XrefRangeEnd = 873177, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject(Expression expression, BindingRestrictions restrictions, Object value)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(restrictions);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr__ctor_Public_Void_Expression_BindingRestrictions_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x06001A82 RID: 6786 RVA: 0x000948F0 File Offset: 0x00092AF0
		public unsafe Expression Expression
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr_get_Expression_Public_get_Expression_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x06001A83 RID: 6787 RVA: 0x00094948 File Offset: 0x00092B48
		public unsafe BindingRestrictions Restrictions
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr_get_Restrictions_Public_get_BindingRestrictions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x06001A84 RID: 6788 RVA: 0x000949A0 File Offset: 0x00092BA0
		public unsafe Object Value
		{
			[CallerCount(31)]
			[CachedScanResults(RefRangeStart = 873184, RefRangeEnd = 873215, XrefRangeStart = 873180, XrefRangeEnd = 873184, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr_get_Value_Public_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06001A85 RID: 6789 RVA: 0x000949F8 File Offset: 0x00092BF8
		public unsafe bool HasValue
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 873219, RefRangeEnd = 873235, XrefRangeStart = 873215, XrefRangeEnd = 873219, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr_get_HasValue_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001A86 RID: 6790 RVA: 0x00094A48 File Offset: 0x00092C48
		public unsafe Type RuntimeType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 873242, RefRangeEnd = 873243, XrefRangeStart = 873235, XrefRangeEnd = 873242, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr_get_RuntimeType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001A87 RID: 6791 RVA: 0x00094AA0 File Offset: 0x00092CA0
		public unsafe Type LimitType
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 873250, RefRangeEnd = 873254, XrefRangeStart = 873243, XrefRangeEnd = 873250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr_get_LimitType_Public_get_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x00094AF8 File Offset: 0x00092CF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873254, XrefRangeEnd = 873258, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindConvert(ConvertBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindConvert_Public_Virtual_New_DynamicMetaObject_ConvertBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x00094B70 File Offset: 0x00092D70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873258, XrefRangeEnd = 873263, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindGetMember(GetMemberBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindGetMember_Public_Virtual_New_DynamicMetaObject_GetMemberBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00094BE8 File Offset: 0x00092DE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873263, XrefRangeEnd = 873268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindSetMember_Public_Virtual_New_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x00094C78 File Offset: 0x00092E78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873268, XrefRangeEnd = 873272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindDeleteMember(DeleteMemberBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_New_DynamicMetaObject_DeleteMemberBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x00094CF0 File Offset: 0x00092EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873272, XrefRangeEnd = 873277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindGetIndex(GetIndexBinder binder, Il2CppReferenceArray<DynamicMetaObject> indexes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindGetIndex_Public_Virtual_New_DynamicMetaObject_GetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x00094D80 File Offset: 0x00092F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873277, XrefRangeEnd = 873282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindSetIndex(SetIndexBinder binder, Il2CppReferenceArray<DynamicMetaObject> indexes, DynamicMetaObject value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindSetIndex_Public_Virtual_New_DynamicMetaObject_SetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x00094E28 File Offset: 0x00093028
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873282, XrefRangeEnd = 873285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindDeleteIndex(DeleteIndexBinder binder, Il2CppReferenceArray<DynamicMetaObject> indexes)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(indexes);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindDeleteIndex_Public_Virtual_New_DynamicMetaObject_DeleteIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x00094EB8 File Offset: 0x000930B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873285, XrefRangeEnd = 873290, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, Il2CppReferenceArray<DynamicMetaObject> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_New_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x00094F48 File Offset: 0x00093148
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873290, XrefRangeEnd = 873295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindInvoke(InvokeBinder binder, Il2CppReferenceArray<DynamicMetaObject> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindInvoke_Public_Virtual_New_DynamicMetaObject_InvokeBinder_Il2CppReferenceArray_1_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x00094FD8 File Offset: 0x000931D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873295, XrefRangeEnd = 873298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindCreateInstance(CreateInstanceBinder binder, Il2CppReferenceArray<DynamicMetaObject> args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindCreateInstance_Public_Virtual_New_DynamicMetaObject_CreateInstanceBinder_Il2CppReferenceArray_1_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00095068 File Offset: 0x00093268
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873298, XrefRangeEnd = 873303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindUnaryOperation(UnaryOperationBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindUnaryOperation_Public_Virtual_New_DynamicMetaObject_UnaryOperationBinder_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06001A93 RID: 6803 RVA: 0x000950E0 File Offset: 0x000932E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873303, XrefRangeEnd = 873306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual DynamicMetaObject BindBinaryOperation(BinaryOperationBinder binder, DynamicMetaObject arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(arg);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_BindBinaryOperation_Public_Virtual_New_DynamicMetaObject_BinaryOperationBinder_DynamicMetaObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x00095170 File Offset: 0x00093370
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873306, XrefRangeEnd = 873309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerable<string> GetDynamicMemberNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DynamicMetaObject.NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_New_IEnumerable_1_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000951D4 File Offset: 0x000933D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 873309, XrefRangeEnd = 873320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Expression> GetExpressions(Il2CppReferenceArray<DynamicMetaObject> objects)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(objects);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr_GetExpressions_Internal_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x00095234 File Offset: 0x00093434
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 873335, RefRangeEnd = 873337, XrefRangeStart = 873320, XrefRangeEnd = 873335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DynamicMetaObject Create(Object value, Expression expression)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(expression);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicMetaObject.NativeMethodInfoPtr_Create_Public_Static_DynamicMetaObject_Object_Expression_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x000952AC File Offset: 0x000934AC
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicMetaObject()
		{
			Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Dynamic", "DynamicMetaObject");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr);
			DynamicMetaObject.NativeFieldInfoPtr_EmptyMetaObjects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, "EmptyMetaObjects");
			DynamicMetaObject.NativeFieldInfoPtr_s_noValueSentinel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, "s_noValueSentinel");
			DynamicMetaObject.NativeFieldInfoPtr__value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, "_value");
			DynamicMetaObject.NativeFieldInfoPtr_field_Private_Expression_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, "<Expression>k__BackingField");
			DynamicMetaObject.NativeFieldInfoPtr_field_Private_BindingRestrictions_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, "<Restrictions>k__BackingField");
			DynamicMetaObject.NativeMethodInfoPtr__ctor_Public_Void_Expression_BindingRestrictions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666545);
			DynamicMetaObject.NativeMethodInfoPtr__ctor_Public_Void_Expression_BindingRestrictions_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666546);
			DynamicMetaObject.NativeMethodInfoPtr_get_Expression_Public_get_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666547);
			DynamicMetaObject.NativeMethodInfoPtr_get_Restrictions_Public_get_BindingRestrictions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666548);
			DynamicMetaObject.NativeMethodInfoPtr_get_Value_Public_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666549);
			DynamicMetaObject.NativeMethodInfoPtr_get_HasValue_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666550);
			DynamicMetaObject.NativeMethodInfoPtr_get_RuntimeType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666551);
			DynamicMetaObject.NativeMethodInfoPtr_get_LimitType_Public_get_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666552);
			DynamicMetaObject.NativeMethodInfoPtr_BindConvert_Public_Virtual_New_DynamicMetaObject_ConvertBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666553);
			DynamicMetaObject.NativeMethodInfoPtr_BindGetMember_Public_Virtual_New_DynamicMetaObject_GetMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666554);
			DynamicMetaObject.NativeMethodInfoPtr_BindSetMember_Public_Virtual_New_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666555);
			DynamicMetaObject.NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_New_DynamicMetaObject_DeleteMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666556);
			DynamicMetaObject.NativeMethodInfoPtr_BindGetIndex_Public_Virtual_New_DynamicMetaObject_GetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666557);
			DynamicMetaObject.NativeMethodInfoPtr_BindSetIndex_Public_Virtual_New_DynamicMetaObject_SetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666558);
			DynamicMetaObject.NativeMethodInfoPtr_BindDeleteIndex_Public_Virtual_New_DynamicMetaObject_DeleteIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666559);
			DynamicMetaObject.NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_New_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666560);
			DynamicMetaObject.NativeMethodInfoPtr_BindInvoke_Public_Virtual_New_DynamicMetaObject_InvokeBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666561);
			DynamicMetaObject.NativeMethodInfoPtr_BindCreateInstance_Public_Virtual_New_DynamicMetaObject_CreateInstanceBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666562);
			DynamicMetaObject.NativeMethodInfoPtr_BindUnaryOperation_Public_Virtual_New_DynamicMetaObject_UnaryOperationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666563);
			DynamicMetaObject.NativeMethodInfoPtr_BindBinaryOperation_Public_Virtual_New_DynamicMetaObject_BinaryOperationBinder_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666564);
			DynamicMetaObject.NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_New_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666565);
			DynamicMetaObject.NativeMethodInfoPtr_GetExpressions_Internal_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666566);
			DynamicMetaObject.NativeMethodInfoPtr_Create_Public_Static_DynamicMetaObject_Object_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicMetaObject>.NativeClassPtr, 100666567);
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x00002075 File Offset: 0x00000275
		public DynamicMetaObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170006A5 RID: 1701
		// (get) Token: 0x06001A99 RID: 6809 RVA: 0x0009550C File Offset: 0x0009370C
		// (set) Token: 0x06001A9A RID: 6810 RVA: 0x00095537 File Offset: 0x00093737
		public unsafe static Il2CppReferenceArray<DynamicMetaObject> EmptyMetaObjects
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DynamicMetaObject.NativeFieldInfoPtr_EmptyMetaObjects, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicMetaObject.NativeFieldInfoPtr_EmptyMetaObjects, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A6 RID: 1702
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x0009554C File Offset: 0x0009374C
		// (set) Token: 0x06001A9C RID: 6812 RVA: 0x00095577 File Offset: 0x00093777
		public unsafe static Object s_noValueSentinel
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DynamicMetaObject.NativeFieldInfoPtr_s_noValueSentinel, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DynamicMetaObject.NativeFieldInfoPtr_s_noValueSentinel, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x0009558C File Offset: 0x0009378C
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x000955C0 File Offset: 0x000937C0
		public unsafe Object _value
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicMetaObject.NativeFieldInfoPtr__value);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicMetaObject.NativeFieldInfoPtr__value), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x000955E8 File Offset: 0x000937E8
		// (set) Token: 0x06001AA0 RID: 6816 RVA: 0x0009561C File Offset: 0x0009381C
		public unsafe Expression field_Private_Expression_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicMetaObject.NativeFieldInfoPtr_field_Private_Expression_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicMetaObject.NativeFieldInfoPtr_field_Private_Expression_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x00095644 File Offset: 0x00093844
		// (set) Token: 0x06001AA2 RID: 6818 RVA: 0x00095678 File Offset: 0x00093878
		public unsafe BindingRestrictions field_Private_BindingRestrictions_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicMetaObject.NativeFieldInfoPtr_field_Private_BindingRestrictions_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicMetaObject.NativeFieldInfoPtr_field_Private_BindingRestrictions_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040011D1 RID: 4561
		private static readonly IntPtr NativeFieldInfoPtr_EmptyMetaObjects;

		// Token: 0x040011D2 RID: 4562
		private static readonly IntPtr NativeFieldInfoPtr_s_noValueSentinel;

		// Token: 0x040011D3 RID: 4563
		private static readonly IntPtr NativeFieldInfoPtr__value;

		// Token: 0x040011D4 RID: 4564
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Expression_0;

		// Token: 0x040011D5 RID: 4565
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_BindingRestrictions_0;

		// Token: 0x040011D6 RID: 4566
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expression_BindingRestrictions_0;

		// Token: 0x040011D7 RID: 4567
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Expression_BindingRestrictions_Object_0;

		// Token: 0x040011D8 RID: 4568
		private static readonly IntPtr NativeMethodInfoPtr_get_Expression_Public_get_Expression_0;

		// Token: 0x040011D9 RID: 4569
		private static readonly IntPtr NativeMethodInfoPtr_get_Restrictions_Public_get_BindingRestrictions_0;

		// Token: 0x040011DA RID: 4570
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_get_Object_0;

		// Token: 0x040011DB RID: 4571
		private static readonly IntPtr NativeMethodInfoPtr_get_HasValue_Public_get_Boolean_0;

		// Token: 0x040011DC RID: 4572
		private static readonly IntPtr NativeMethodInfoPtr_get_RuntimeType_Public_get_Type_0;

		// Token: 0x040011DD RID: 4573
		private static readonly IntPtr NativeMethodInfoPtr_get_LimitType_Public_get_Type_0;

		// Token: 0x040011DE RID: 4574
		private static readonly IntPtr NativeMethodInfoPtr_BindConvert_Public_Virtual_New_DynamicMetaObject_ConvertBinder_0;

		// Token: 0x040011DF RID: 4575
		private static readonly IntPtr NativeMethodInfoPtr_BindGetMember_Public_Virtual_New_DynamicMetaObject_GetMemberBinder_0;

		// Token: 0x040011E0 RID: 4576
		private static readonly IntPtr NativeMethodInfoPtr_BindSetMember_Public_Virtual_New_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0;

		// Token: 0x040011E1 RID: 4577
		private static readonly IntPtr NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_New_DynamicMetaObject_DeleteMemberBinder_0;

		// Token: 0x040011E2 RID: 4578
		private static readonly IntPtr NativeMethodInfoPtr_BindGetIndex_Public_Virtual_New_DynamicMetaObject_GetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011E3 RID: 4579
		private static readonly IntPtr NativeMethodInfoPtr_BindSetIndex_Public_Virtual_New_DynamicMetaObject_SetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0;

		// Token: 0x040011E4 RID: 4580
		private static readonly IntPtr NativeMethodInfoPtr_BindDeleteIndex_Public_Virtual_New_DynamicMetaObject_DeleteIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011E5 RID: 4581
		private static readonly IntPtr NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_New_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011E6 RID: 4582
		private static readonly IntPtr NativeMethodInfoPtr_BindInvoke_Public_Virtual_New_DynamicMetaObject_InvokeBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011E7 RID: 4583
		private static readonly IntPtr NativeMethodInfoPtr_BindCreateInstance_Public_Virtual_New_DynamicMetaObject_CreateInstanceBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011E8 RID: 4584
		private static readonly IntPtr NativeMethodInfoPtr_BindUnaryOperation_Public_Virtual_New_DynamicMetaObject_UnaryOperationBinder_0;

		// Token: 0x040011E9 RID: 4585
		private static readonly IntPtr NativeMethodInfoPtr_BindBinaryOperation_Public_Virtual_New_DynamicMetaObject_BinaryOperationBinder_DynamicMetaObject_0;

		// Token: 0x040011EA RID: 4586
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_New_IEnumerable_1_String_0;

		// Token: 0x040011EB RID: 4587
		private static readonly IntPtr NativeMethodInfoPtr_GetExpressions_Internal_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x040011EC RID: 4588
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_DynamicMetaObject_Object_Expression_0;
	}
}
