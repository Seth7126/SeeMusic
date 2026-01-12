using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Dynamic;
using Il2CppSystem.Linq.Expressions;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000060 RID: 96
	public sealed class DynamicProxyMetaObject<T> : DynamicMetaObject
	{
		// Token: 0x0600052B RID: 1323 RVA: 0x0001DEA0 File Offset: 0x0001C0A0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 884283, RefRangeEnd = 884286, XrefRangeStart = 884274, XrefRangeEnd = 884283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicProxyMetaObject(Expression expression, T value, DynamicProxy<T> proxy)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(expression);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(proxy);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr__ctor_Internal_Void_Expression_T_DynamicProxy_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001DF70 File Offset: 0x0001C170
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884286, XrefRangeEnd = 884296, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsOverridden(string method)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_IsOverridden_Private_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001DFD8 File Offset: 0x0001C1D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884296, XrefRangeEnd = 884305, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindGetMember(GetMemberBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindGetMember_Public_Virtual_DynamicMetaObject_GetMemberBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001E048 File Offset: 0x0001C248
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884305, XrefRangeEnd = 884320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindSetMember_Public_Virtual_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001E0D0 File Offset: 0x0001C2D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884320, XrefRangeEnd = 884329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindDeleteMember(DeleteMemberBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_DynamicMetaObject_DeleteMemberBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001E140 File Offset: 0x0001C340
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884329, XrefRangeEnd = 884338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindConvert(ConvertBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindConvert_Public_Virtual_DynamicMetaObject_ConvertBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001E1B0 File Offset: 0x0001C3B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884338, XrefRangeEnd = 884354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, Il2CppReferenceArray<DynamicMetaObject> args)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001E238 File Offset: 0x0001C438
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884354, XrefRangeEnd = 884364, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindCreateInstance(CreateInstanceBinder binder, Il2CppReferenceArray<DynamicMetaObject> args)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindCreateInstance_Public_Virtual_DynamicMetaObject_CreateInstanceBinder_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001E2C0 File Offset: 0x0001C4C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884364, XrefRangeEnd = 884374, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindInvoke(InvokeBinder binder, Il2CppReferenceArray<DynamicMetaObject> args)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindInvoke_Public_Virtual_DynamicMetaObject_InvokeBinder_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001E348 File Offset: 0x0001C548
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884374, XrefRangeEnd = 884389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindBinaryOperation(BinaryOperationBinder binder, DynamicMetaObject arg)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindBinaryOperation_Public_Virtual_DynamicMetaObject_BinaryOperationBinder_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001E3D0 File Offset: 0x0001C5D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884389, XrefRangeEnd = 884398, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindUnaryOperation(UnaryOperationBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindUnaryOperation_Public_Virtual_DynamicMetaObject_UnaryOperationBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x0001E440 File Offset: 0x0001C640
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884398, XrefRangeEnd = 884408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindGetIndex(GetIndexBinder binder, Il2CppReferenceArray<DynamicMetaObject> indexes)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindGetIndex_Public_Virtual_DynamicMetaObject_GetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000537 RID: 1335 RVA: 0x0001E4C8 File Offset: 0x0001C6C8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884408, XrefRangeEnd = 884419, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindSetIndex(SetIndexBinder binder, Il2CppReferenceArray<DynamicMetaObject> indexes, DynamicMetaObject value)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindSetIndex_Public_Virtual_DynamicMetaObject_SetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000538 RID: 1336 RVA: 0x0001E568 File Offset: 0x0001C768
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884419, XrefRangeEnd = 884429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override DynamicMetaObject BindDeleteIndex(DeleteIndexBinder binder, Il2CppReferenceArray<DynamicMetaObject> indexes)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindDeleteIndex_Public_Virtual_DynamicMetaObject_DeleteIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0001E5F0 File Offset: 0x0001C7F0
		public unsafe static Il2CppReferenceArray<Expression> NoArgs
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884429, XrefRangeEnd = 884432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_get_NoArgs_Private_Static_get_Il2CppReferenceArray_1_Expression_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001E638 File Offset: 0x0001C838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884432, XrefRangeEnd = 884456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerable<Expression> GetArgs(Il2CppReferenceArray<DynamicMetaObject> args = null)
		{
			if (args == null)
			{
				args = new Il2CppReferenceArray<DynamicMetaObject>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetArgs_Private_Static_IEnumerable_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001E6AC File Offset: 0x0001C8AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884456, XrefRangeEnd = 884473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Expression> GetArgArray(Il2CppReferenceArray<DynamicMetaObject> args)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetArgArray_Private_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr3) : null;
			}
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001E70C File Offset: 0x0001C90C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884473, XrefRangeEnd = 884500, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppReferenceArray<Expression> GetArgArray(Il2CppReferenceArray<DynamicMetaObject> args, DynamicMetaObject value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetArgArray_Private_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Expression>>(intPtr3) : null;
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x0001E784 File Offset: 0x0001C984
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884500, XrefRangeEnd = 884509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ConstantExpression Constant(DynamicMetaObjectBinder binder)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_Constant_Private_Static_ConstantExpression_DynamicMetaObjectBinder_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConstantExpression>(intPtr3) : null;
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001E7E4 File Offset: 0x0001C9E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884509, XrefRangeEnd = 884510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject CallMethodWithResult(string methodName, DynamicMetaObjectBinder binder, IEnumerable<Expression> args, DynamicProxyMetaObject<T>.Fallback fallback, DynamicProxyMetaObject<T>.Fallback fallbackInvoke = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallback);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallbackInvoke);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_CallMethodWithResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_Fallback_T_Fallback_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x0001E8B4 File Offset: 0x0001CAB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884510, XrefRangeEnd = 884580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject BuildCallMethodWithResult(string methodName, DynamicMetaObjectBinder binder, IEnumerable<Expression> args, DynamicMetaObject fallbackResult, DynamicProxyMetaObject<T>.Fallback fallbackInvoke)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallbackResult);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallbackInvoke);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BuildCallMethodWithResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_DynamicMetaObject_Fallback_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x0001E984 File Offset: 0x0001CB84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884580, XrefRangeEnd = 884642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject CallMethodReturnLast(string methodName, DynamicMetaObjectBinder binder, IEnumerable<Expression> args, DynamicProxyMetaObject<T>.Fallback fallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_CallMethodReturnLast_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_Fallback_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001EA3C File Offset: 0x0001CC3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884642, XrefRangeEnd = 884678, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DynamicMetaObject CallMethodNoResult(string methodName, DynamicMetaObjectBinder binder, Il2CppReferenceArray<Expression> args, DynamicProxyMetaObject<T>.Fallback fallback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(methodName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(binder);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(fallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_CallMethodNoResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_Il2CppReferenceArray_1_Expression_Fallback_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x0001EAF4 File Offset: 0x0001CCF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884678, XrefRangeEnd = 884689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BindingRestrictions GetRestrictions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetRestrictions_Private_BindingRestrictions_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<BindingRestrictions>(intPtr3) : null;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x0001EB4C File Offset: 0x0001CD4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884689, XrefRangeEnd = 884695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override IEnumerable<string> GetDynamicMemberNames()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_IEnumerable_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr3) : null;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x0001EBA2 File Offset: 0x0001CDA2
		public static IEnumerable<Expression> GetArgs(params DynamicMetaObject[] args)
		{
			return DynamicProxyMetaObject.GetArgs(new Il2CppReferenceArray<DynamicMetaObject>(args));
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x0001EBB4 File Offset: 0x0001CDB4
		// Note: this type is marked as 'beforefieldinit'.
		static DynamicProxyMetaObject()
		{
			Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "DynamicProxyMetaObject`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr);
			DynamicProxyMetaObject<T>.NativeFieldInfoPtr__proxy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "_proxy");
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr__ctor_Internal_Void_Expression_T_DynamicProxy_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663983);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_IsOverridden_Private_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663984);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindGetMember_Public_Virtual_DynamicMetaObject_GetMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663985);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindSetMember_Public_Virtual_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663986);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_DynamicMetaObject_DeleteMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663987);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindConvert_Public_Virtual_DynamicMetaObject_ConvertBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663988);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663989);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindCreateInstance_Public_Virtual_DynamicMetaObject_CreateInstanceBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663990);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindInvoke_Public_Virtual_DynamicMetaObject_InvokeBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663991);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindBinaryOperation_Public_Virtual_DynamicMetaObject_BinaryOperationBinder_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663992);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindUnaryOperation_Public_Virtual_DynamicMetaObject_UnaryOperationBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663993);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindGetIndex_Public_Virtual_DynamicMetaObject_GetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663994);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindSetIndex_Public_Virtual_DynamicMetaObject_SetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663995);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BindDeleteIndex_Public_Virtual_DynamicMetaObject_DeleteIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663996);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_get_NoArgs_Private_Static_get_Il2CppReferenceArray_1_Expression_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663997);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetArgs_Private_Static_IEnumerable_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663998);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetArgArray_Private_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100663999);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetArgArray_Private_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100664000);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_Constant_Private_Static_ConstantExpression_DynamicMetaObjectBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100664001);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_CallMethodWithResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_Fallback_T_Fallback_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100664002);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_BuildCallMethodWithResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_DynamicMetaObject_Fallback_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100664003);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_CallMethodReturnLast_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_Fallback_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100664004);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_CallMethodNoResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_Il2CppReferenceArray_1_Expression_Fallback_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100664005);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetRestrictions_Private_BindingRestrictions_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100664006);
			DynamicProxyMetaObject<T>.NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_IEnumerable_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, 100664007);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001EE27 File Offset: 0x0001D027
		public DynamicProxyMetaObject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0001EE30 File Offset: 0x0001D030
		// (set) Token: 0x06000548 RID: 1352 RVA: 0x0001EE64 File Offset: 0x0001D064
		public unsafe DynamicProxy<T> _proxy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.NativeFieldInfoPtr__proxy);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxy<T>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.NativeFieldInfoPtr__proxy), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400047D RID: 1149
		private static readonly IntPtr NativeFieldInfoPtr__proxy;

		// Token: 0x0400047E RID: 1150
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Expression_T_DynamicProxy_1_T_0;

		// Token: 0x0400047F RID: 1151
		private static readonly IntPtr NativeMethodInfoPtr_IsOverridden_Private_Boolean_String_0;

		// Token: 0x04000480 RID: 1152
		private static readonly IntPtr NativeMethodInfoPtr_BindGetMember_Public_Virtual_DynamicMetaObject_GetMemberBinder_0;

		// Token: 0x04000481 RID: 1153
		private static readonly IntPtr NativeMethodInfoPtr_BindSetMember_Public_Virtual_DynamicMetaObject_SetMemberBinder_DynamicMetaObject_0;

		// Token: 0x04000482 RID: 1154
		private static readonly IntPtr NativeMethodInfoPtr_BindDeleteMember_Public_Virtual_DynamicMetaObject_DeleteMemberBinder_0;

		// Token: 0x04000483 RID: 1155
		private static readonly IntPtr NativeMethodInfoPtr_BindConvert_Public_Virtual_DynamicMetaObject_ConvertBinder_0;

		// Token: 0x04000484 RID: 1156
		private static readonly IntPtr NativeMethodInfoPtr_BindInvokeMember_Public_Virtual_DynamicMetaObject_InvokeMemberBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x04000485 RID: 1157
		private static readonly IntPtr NativeMethodInfoPtr_BindCreateInstance_Public_Virtual_DynamicMetaObject_CreateInstanceBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x04000486 RID: 1158
		private static readonly IntPtr NativeMethodInfoPtr_BindInvoke_Public_Virtual_DynamicMetaObject_InvokeBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x04000487 RID: 1159
		private static readonly IntPtr NativeMethodInfoPtr_BindBinaryOperation_Public_Virtual_DynamicMetaObject_BinaryOperationBinder_DynamicMetaObject_0;

		// Token: 0x04000488 RID: 1160
		private static readonly IntPtr NativeMethodInfoPtr_BindUnaryOperation_Public_Virtual_DynamicMetaObject_UnaryOperationBinder_0;

		// Token: 0x04000489 RID: 1161
		private static readonly IntPtr NativeMethodInfoPtr_BindGetIndex_Public_Virtual_DynamicMetaObject_GetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x0400048A RID: 1162
		private static readonly IntPtr NativeMethodInfoPtr_BindSetIndex_Public_Virtual_DynamicMetaObject_SetIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0;

		// Token: 0x0400048B RID: 1163
		private static readonly IntPtr NativeMethodInfoPtr_BindDeleteIndex_Public_Virtual_DynamicMetaObject_DeleteIndexBinder_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x0400048C RID: 1164
		private static readonly IntPtr NativeMethodInfoPtr_get_NoArgs_Private_Static_get_Il2CppReferenceArray_1_Expression_0;

		// Token: 0x0400048D RID: 1165
		private static readonly IntPtr NativeMethodInfoPtr_GetArgs_Private_Static_IEnumerable_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x0400048E RID: 1166
		private static readonly IntPtr NativeMethodInfoPtr_GetArgArray_Private_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_0;

		// Token: 0x0400048F RID: 1167
		private static readonly IntPtr NativeMethodInfoPtr_GetArgArray_Private_Static_Il2CppReferenceArray_1_Expression_Il2CppReferenceArray_1_DynamicMetaObject_DynamicMetaObject_0;

		// Token: 0x04000490 RID: 1168
		private static readonly IntPtr NativeMethodInfoPtr_Constant_Private_Static_ConstantExpression_DynamicMetaObjectBinder_0;

		// Token: 0x04000491 RID: 1169
		private static readonly IntPtr NativeMethodInfoPtr_CallMethodWithResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_Fallback_T_Fallback_T_0;

		// Token: 0x04000492 RID: 1170
		private static readonly IntPtr NativeMethodInfoPtr_BuildCallMethodWithResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_DynamicMetaObject_Fallback_T_0;

		// Token: 0x04000493 RID: 1171
		private static readonly IntPtr NativeMethodInfoPtr_CallMethodReturnLast_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_IEnumerable_1_Expression_Fallback_T_0;

		// Token: 0x04000494 RID: 1172
		private static readonly IntPtr NativeMethodInfoPtr_CallMethodNoResult_Private_DynamicMetaObject_String_DynamicMetaObjectBinder_Il2CppReferenceArray_1_Expression_Fallback_T_0;

		// Token: 0x04000495 RID: 1173
		private static readonly IntPtr NativeMethodInfoPtr_GetRestrictions_Private_BindingRestrictions_0;

		// Token: 0x04000496 RID: 1174
		private static readonly IntPtr NativeMethodInfoPtr_GetDynamicMemberNames_Public_Virtual_IEnumerable_1_String_0;

		// Token: 0x02000061 RID: 97
		public sealed class Fallback : MulticastDelegate
		{
			// Token: 0x06000549 RID: 1353 RVA: 0x0001EE8C File Offset: 0x0001D08C
			[CallerCount(294)]
			[CachedScanResults(RefRangeStart = 571959, RefRangeEnd = 572253, XrefRangeStart = 571959, XrefRangeEnd = 572253, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Fallback(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.Fallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.Fallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600054A RID: 1354 RVA: 0x0001EF04 File Offset: 0x0001D104
			[CallerCount(0)]
			public unsafe DynamicMetaObject Invoke(DynamicMetaObject errorSuggestion)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(errorSuggestion);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.Fallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x0600054B RID: 1355 RVA: 0x0001EF74 File Offset: 0x0001D174
			// Note: this type is marked as 'beforefieldinit'.
			static Fallback()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.Fallback>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "Fallback"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DynamicProxyMetaObject<T>.Fallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.Fallback>.NativeClassPtr, 100664008);
				DynamicProxyMetaObject<T>.Fallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.Fallback>.NativeClassPtr, 100664009);
			}

			// Token: 0x0600054C RID: 1356 RVA: 0x0001EFF8 File Offset: 0x0001D1F8
			public Fallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600054D RID: 1357 RVA: 0x0001F001 File Offset: 0x0001D201
			public static implicit operator DynamicProxyMetaObject<T>.Fallback(Func<DynamicMetaObject, DynamicMetaObject> A_0)
			{
				return DelegateSupport.ConvertDelegate<DynamicProxyMetaObject<T>.Fallback>(A_0);
			}

			// Token: 0x0600054E RID: 1358 RVA: 0x0001F009 File Offset: 0x0001D209
			public static DynamicProxyMetaObject<T>.Fallback operator +(DynamicProxyMetaObject<T>.Fallback A_0, DynamicProxyMetaObject<T>.Fallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DynamicProxyMetaObject<T>.Fallback>();
			}

			// Token: 0x0600054F RID: 1359 RVA: 0x0001F017 File Offset: 0x0001D217
			public static DynamicProxyMetaObject<T>.Fallback operator -(DynamicProxyMetaObject<T>.Fallback A_0, DynamicProxyMetaObject<T>.Fallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<DynamicProxyMetaObject<T>.Fallback>();
				}
				return delegate2;
			}

			// Token: 0x04000497 RID: 1175
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000498 RID: 1176
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x02000062 RID: 98
		public sealed class GetBinderAdapter : GetMemberBinder
		{
			// Token: 0x06000550 RID: 1360 RVA: 0x0001F028 File Offset: 0x0001D228
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884254, XrefRangeEnd = 884256, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe GetBinderAdapter(InvokeMemberBinder binder)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.GetBinderAdapter>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.GetBinderAdapter.NativeMethodInfoPtr__ctor_Internal_Void_InvokeMemberBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000551 RID: 1361 RVA: 0x0001F08C File Offset: 0x0001D28C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884256, XrefRangeEnd = 884262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override DynamicMetaObject FallbackGetMember(DynamicMetaObject target, DynamicMetaObject errorSuggestion)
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
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.GetBinderAdapter.NativeMethodInfoPtr_FallbackGetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
			}

			// Token: 0x06000552 RID: 1362 RVA: 0x0001F114 File Offset: 0x0001D314
			// Note: this type is marked as 'beforefieldinit'.
			static GetBinderAdapter()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.GetBinderAdapter>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "GetBinderAdapter"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.GetBinderAdapter>.NativeClassPtr);
				DynamicProxyMetaObject<T>.GetBinderAdapter.NativeMethodInfoPtr__ctor_Internal_Void_InvokeMemberBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.GetBinderAdapter>.NativeClassPtr, 100664010);
				DynamicProxyMetaObject<T>.GetBinderAdapter.NativeMethodInfoPtr_FallbackGetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.GetBinderAdapter>.NativeClassPtr, 100664011);
			}

			// Token: 0x06000553 RID: 1363 RVA: 0x0001F1A2 File Offset: 0x0001D3A2
			public GetBinderAdapter(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000499 RID: 1177
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_InvokeMemberBinder_0;

			// Token: 0x0400049A RID: 1178
			private static readonly IntPtr NativeMethodInfoPtr_FallbackGetMember_Public_Virtual_DynamicMetaObject_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x02000063 RID: 99
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique : Object
		{
			// Token: 0x06000554 RID: 1364 RVA: 0x0001F1AC File Offset: 0x0001D3AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000555 RID: 1365 RVA: 0x0001F1F8 File Offset: 0x0001D3F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884262, XrefRangeEnd = 884273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Expression _GetArgs_b__18_0(DynamicMetaObject arg)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(arg);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeMethodInfoPtr__GetArgs_b__18_0_Internal_Expression_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
				}
			}

			// Token: 0x06000556 RID: 1366 RVA: 0x0001F268 File Offset: 0x0001D468
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique>.NativeClassPtr, "<>9");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeFieldInfoPtr___9__18_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique>.NativeClassPtr, "<>9__18_0");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique>.NativeClassPtr, 100664013);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeMethodInfoPtr__GetArgs_b__18_0_Internal_Expression_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique>.NativeClassPtr, 100664014);
			}

			// Token: 0x06000557 RID: 1367 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000184 RID: 388
			// (get) Token: 0x06000558 RID: 1368 RVA: 0x0001F320 File Offset: 0x0001D520
			// (set) Token: 0x06000559 RID: 1369 RVA: 0x0001F34B File Offset: 0x0001D54B
			public unsafe static DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000185 RID: 389
			// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001F360 File Offset: 0x0001D560
			// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001F38B File Offset: 0x0001D58B
			public unsafe static Func<DynamicMetaObject, Expression> __9__18_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeFieldInfoPtr___9__18_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DynamicMetaObject, Expression>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealed1TFu2DyExUnique.NativeFieldInfoPtr___9__18_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400049B RID: 1179
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400049C RID: 1180
			private static readonly IntPtr NativeFieldInfoPtr___9__18_0;

			// Token: 0x0400049D RID: 1181
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400049E RID: 1182
			private static readonly IntPtr NativeMethodInfoPtr__GetArgs_b__18_0_Internal_Expression_DynamicMetaObject_0;
		}

		// Token: 0x02000064 RID: 100
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass10_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique : Object
		{
			// Token: 0x0600055C RID: 1372 RVA: 0x0001F3A0 File Offset: 0x0001D5A0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600055D RID: 1373 RVA: 0x0001F3EC File Offset: 0x0001D5EC
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindBinaryOperation_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeMethodInfoPtr__BindBinaryOperation_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x0600055E RID: 1374 RVA: 0x0001F45C File Offset: 0x0001D65C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass10_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_arg = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique>.NativeClassPtr, "arg");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique>.NativeClassPtr, 100664015);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeMethodInfoPtr__BindBinaryOperation_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique>.NativeClassPtr, 100664016);
			}

			// Token: 0x0600055F RID: 1375 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000186 RID: 390
			// (get) Token: 0x06000560 RID: 1376 RVA: 0x0001F528 File Offset: 0x0001D728
			// (set) Token: 0x06000561 RID: 1377 RVA: 0x0001F55C File Offset: 0x0001D75C
			public unsafe BinaryOperationBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BinaryOperationBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x06000562 RID: 1378 RVA: 0x0001F584 File Offset: 0x0001D784
			// (set) Token: 0x06000563 RID: 1379 RVA: 0x0001F5B8 File Offset: 0x0001D7B8
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001F5E0 File Offset: 0x0001D7E0
			// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001F614 File Offset: 0x0001D814
			public unsafe DynamicMetaObject arg
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_arg);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedBibiDy1TarDyUnique.NativeFieldInfoPtr_arg), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400049F RID: 1183
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004A0 RID: 1184
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004A1 RID: 1185
			private static readonly IntPtr NativeFieldInfoPtr_arg;

			// Token: 0x040004A2 RID: 1186
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004A3 RID: 1187
			private static readonly IntPtr NativeMethodInfoPtr__BindBinaryOperation_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x02000065 RID: 101
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass11_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique : Object
		{
			// Token: 0x06000566 RID: 1382 RVA: 0x0001F63C File Offset: 0x0001D83C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000567 RID: 1383 RVA: 0x0001F688 File Offset: 0x0001D888
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 884273, XrefRangeEnd = 884274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DynamicMetaObject _BindUnaryOperation_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeMethodInfoPtr__BindUnaryOperation_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x06000568 RID: 1384 RVA: 0x0001F6F8 File Offset: 0x0001D8F8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass11_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique>.NativeClassPtr, 100664017);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeMethodInfoPtr__BindUnaryOperation_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique>.NativeClassPtr, 100664018);
			}

			// Token: 0x06000569 RID: 1385 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x0600056A RID: 1386 RVA: 0x0001F7B0 File Offset: 0x0001D9B0
			// (set) Token: 0x0600056B RID: 1387 RVA: 0x0001F7E4 File Offset: 0x0001D9E4
			public unsafe UnaryOperationBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnaryOperationBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x0600056C RID: 1388 RVA: 0x0001F80C File Offset: 0x0001DA0C
			// (set) Token: 0x0600056D RID: 1389 RVA: 0x0001F840 File Offset: 0x0001DA40
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedUnbiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004A4 RID: 1188
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004A5 RID: 1189
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004A6 RID: 1190
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004A7 RID: 1191
			private static readonly IntPtr NativeMethodInfoPtr__BindUnaryOperation_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x02000066 RID: 102
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass12_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique : Object
		{
			// Token: 0x0600056E RID: 1390 RVA: 0x0001F868 File Offset: 0x0001DA68
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600056F RID: 1391 RVA: 0x0001F8B4 File Offset: 0x0001DAB4
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindGetIndex_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeMethodInfoPtr__BindGetIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x06000570 RID: 1392 RVA: 0x0001F924 File Offset: 0x0001DB24
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass12_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_indexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique>.NativeClassPtr, "indexes");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique>.NativeClassPtr, 100664019);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeMethodInfoPtr__BindGetIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique>.NativeClassPtr, 100664020);
			}

			// Token: 0x06000571 RID: 1393 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x06000572 RID: 1394 RVA: 0x0001F9F0 File Offset: 0x0001DBF0
			// (set) Token: 0x06000573 RID: 1395 RVA: 0x0001FA24 File Offset: 0x0001DC24
			public unsafe GetIndexBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GetIndexBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x06000574 RID: 1396 RVA: 0x0001FA4C File Offset: 0x0001DC4C
			// (set) Token: 0x06000575 RID: 1397 RVA: 0x0001FA80 File Offset: 0x0001DC80
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x06000576 RID: 1398 RVA: 0x0001FAA8 File Offset: 0x0001DCA8
			// (set) Token: 0x06000577 RID: 1399 RVA: 0x0001FADC File Offset: 0x0001DCDC
			public unsafe Il2CppReferenceArray<DynamicMetaObject> indexes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_indexes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TinDyUnique.NativeFieldInfoPtr_indexes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004A8 RID: 1192
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004A9 RID: 1193
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004AA RID: 1194
			private static readonly IntPtr NativeFieldInfoPtr_indexes;

			// Token: 0x040004AB RID: 1195
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004AC RID: 1196
			private static readonly IntPtr NativeMethodInfoPtr__BindGetIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x02000067 RID: 103
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass13_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique : Object
		{
			// Token: 0x06000578 RID: 1400 RVA: 0x0001FB04 File Offset: 0x0001DD04
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000579 RID: 1401 RVA: 0x0001FB50 File Offset: 0x0001DD50
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindSetIndex_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeMethodInfoPtr__BindSetIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x0600057A RID: 1402 RVA: 0x0001FBC0 File Offset: 0x0001DDC0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass13_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_indexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr, "indexes");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr, "value");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr, 100664021);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeMethodInfoPtr__BindSetIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique>.NativeClassPtr, 100664022);
			}

			// Token: 0x0600057B RID: 1403 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018E RID: 398
			// (get) Token: 0x0600057C RID: 1404 RVA: 0x0001FCA0 File Offset: 0x0001DEA0
			// (set) Token: 0x0600057D RID: 1405 RVA: 0x0001FCD4 File Offset: 0x0001DED4
			public unsafe SetIndexBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SetIndexBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018F RID: 399
			// (get) Token: 0x0600057E RID: 1406 RVA: 0x0001FCFC File Offset: 0x0001DEFC
			// (set) Token: 0x0600057F RID: 1407 RVA: 0x0001FD30 File Offset: 0x0001DF30
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000190 RID: 400
			// (get) Token: 0x06000580 RID: 1408 RVA: 0x0001FD58 File Offset: 0x0001DF58
			// (set) Token: 0x06000581 RID: 1409 RVA: 0x0001FD8C File Offset: 0x0001DF8C
			public unsafe Il2CppReferenceArray<DynamicMetaObject> indexes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_indexes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_indexes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000191 RID: 401
			// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001FDB4 File Offset: 0x0001DFB4
			// (set) Token: 0x06000583 RID: 1411 RVA: 0x0001FDE8 File Offset: 0x0001DFE8
			public unsafe DynamicMetaObject value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TinDyvaDyUnique.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004AD RID: 1197
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004AE RID: 1198
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004AF RID: 1199
			private static readonly IntPtr NativeFieldInfoPtr_indexes;

			// Token: 0x040004B0 RID: 1200
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040004B1 RID: 1201
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004B2 RID: 1202
			private static readonly IntPtr NativeMethodInfoPtr__BindSetIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x02000068 RID: 104
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass14_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique : Object
		{
			// Token: 0x06000584 RID: 1412 RVA: 0x0001FE10 File Offset: 0x0001E010
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000585 RID: 1413 RVA: 0x0001FE5C File Offset: 0x0001E05C
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindDeleteIndex_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeMethodInfoPtr__BindDeleteIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x06000586 RID: 1414 RVA: 0x0001FECC File Offset: 0x0001E0CC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass14_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_indexes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique>.NativeClassPtr, "indexes");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique>.NativeClassPtr, 100664023);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeMethodInfoPtr__BindDeleteIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique>.NativeClassPtr, 100664024);
			}

			// Token: 0x06000587 RID: 1415 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000192 RID: 402
			// (get) Token: 0x06000588 RID: 1416 RVA: 0x0001FF98 File Offset: 0x0001E198
			// (set) Token: 0x06000589 RID: 1417 RVA: 0x0001FFCC File Offset: 0x0001E1CC
			public unsafe DeleteIndexBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeleteIndexBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000193 RID: 403
			// (get) Token: 0x0600058A RID: 1418 RVA: 0x0001FFF4 File Offset: 0x0001E1F4
			// (set) Token: 0x0600058B RID: 1419 RVA: 0x00020028 File Offset: 0x0001E228
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000194 RID: 404
			// (get) Token: 0x0600058C RID: 1420 RVA: 0x00020050 File Offset: 0x0001E250
			// (set) Token: 0x0600058D RID: 1421 RVA: 0x00020084 File Offset: 0x0001E284
			public unsafe Il2CppReferenceArray<DynamicMetaObject> indexes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_indexes);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TinDyUnique.NativeFieldInfoPtr_indexes), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004B3 RID: 1203
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004B4 RID: 1204
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004B5 RID: 1205
			private static readonly IntPtr NativeFieldInfoPtr_indexes;

			// Token: 0x040004B6 RID: 1206
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004B7 RID: 1207
			private static readonly IntPtr NativeMethodInfoPtr__BindDeleteIndex_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x02000069 RID: 105
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique : Object
		{
			// Token: 0x0600058E RID: 1422 RVA: 0x000200AC File Offset: 0x0001E2AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600058F RID: 1423 RVA: 0x000200F8 File Offset: 0x0001E2F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DynamicMetaObject _BindGetMember_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeMethodInfoPtr__BindGetMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x06000590 RID: 1424 RVA: 0x00020168 File Offset: 0x0001E368
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass3_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique>.NativeClassPtr, 100664025);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeMethodInfoPtr__BindGetMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique>.NativeClassPtr, 100664026);
			}

			// Token: 0x06000591 RID: 1425 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000195 RID: 405
			// (get) Token: 0x06000592 RID: 1426 RVA: 0x00020220 File Offset: 0x0001E420
			// (set) Token: 0x06000593 RID: 1427 RVA: 0x00020254 File Offset: 0x0001E454
			public unsafe GetMemberBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GetMemberBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000196 RID: 406
			// (get) Token: 0x06000594 RID: 1428 RVA: 0x0002027C File Offset: 0x0001E47C
			// (set) Token: 0x06000595 RID: 1429 RVA: 0x000202B0 File Offset: 0x0001E4B0
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedGebiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004B8 RID: 1208
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004B9 RID: 1209
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004BA RID: 1210
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004BB RID: 1211
			private static readonly IntPtr NativeMethodInfoPtr__BindGetMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x0200006A RID: 106
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass4_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique : Object
		{
			// Token: 0x06000596 RID: 1430 RVA: 0x000202D8 File Offset: 0x0001E4D8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000597 RID: 1431 RVA: 0x00020324 File Offset: 0x0001E524
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindSetMember_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeMethodInfoPtr__BindSetMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x06000598 RID: 1432 RVA: 0x00020394 File Offset: 0x0001E594
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass4_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique>.NativeClassPtr, "value");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique>.NativeClassPtr, 100664027);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeMethodInfoPtr__BindSetMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique>.NativeClassPtr, 100664028);
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000197 RID: 407
			// (get) Token: 0x0600059A RID: 1434 RVA: 0x00020460 File Offset: 0x0001E660
			// (set) Token: 0x0600059B RID: 1435 RVA: 0x00020494 File Offset: 0x0001E694
			public unsafe SetMemberBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<SetMemberBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x0600059C RID: 1436 RVA: 0x000204BC File Offset: 0x0001E6BC
			// (set) Token: 0x0600059D RID: 1437 RVA: 0x000204F0 File Offset: 0x0001E6F0
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000199 RID: 409
			// (get) Token: 0x0600059E RID: 1438 RVA: 0x00020518 File Offset: 0x0001E718
			// (set) Token: 0x0600059F RID: 1439 RVA: 0x0002054C File Offset: 0x0001E74C
			public unsafe DynamicMetaObject value
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_value);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedSebiDy1TvaDyUnique.NativeFieldInfoPtr_value), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004BC RID: 1212
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004BD RID: 1213
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004BE RID: 1214
			private static readonly IntPtr NativeFieldInfoPtr_value;

			// Token: 0x040004BF RID: 1215
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004C0 RID: 1216
			private static readonly IntPtr NativeMethodInfoPtr__BindSetMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x0200006B RID: 107
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass5_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique : Object
		{
			// Token: 0x060005A0 RID: 1440 RVA: 0x00020574 File Offset: 0x0001E774
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005A1 RID: 1441 RVA: 0x000205C0 File Offset: 0x0001E7C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DynamicMetaObject _BindDeleteMember_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeMethodInfoPtr__BindDeleteMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x060005A2 RID: 1442 RVA: 0x00020630 File Offset: 0x0001E830
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass5_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique>.NativeClassPtr, 100664029);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeMethodInfoPtr__BindDeleteMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique>.NativeClassPtr, 100664030);
			}

			// Token: 0x060005A3 RID: 1443 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019A RID: 410
			// (get) Token: 0x060005A4 RID: 1444 RVA: 0x000206E8 File Offset: 0x0001E8E8
			// (set) Token: 0x060005A5 RID: 1445 RVA: 0x0002071C File Offset: 0x0001E91C
			public unsafe DeleteMemberBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DeleteMemberBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019B RID: 411
			// (get) Token: 0x060005A6 RID: 1446 RVA: 0x00020744 File Offset: 0x0001E944
			// (set) Token: 0x060005A7 RID: 1447 RVA: 0x00020778 File Offset: 0x0001E978
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedDebiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004C1 RID: 1217
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004C2 RID: 1218
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004C3 RID: 1219
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004C4 RID: 1220
			private static readonly IntPtr NativeMethodInfoPtr__BindDeleteMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x0200006C RID: 108
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique : Object
		{
			// Token: 0x060005A8 RID: 1448 RVA: 0x000207A0 File Offset: 0x0001E9A0
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005A9 RID: 1449 RVA: 0x000207EC File Offset: 0x0001E9EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DynamicMetaObject _BindConvert_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeMethodInfoPtr__BindConvert_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x0002085C File Offset: 0x0001EA5C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass6_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique>.NativeClassPtr, 100664031);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeMethodInfoPtr__BindConvert_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique>.NativeClassPtr, 100664032);
			}

			// Token: 0x060005AB RID: 1451 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019C RID: 412
			// (get) Token: 0x060005AC RID: 1452 RVA: 0x00020914 File Offset: 0x0001EB14
			// (set) Token: 0x060005AD RID: 1453 RVA: 0x00020948 File Offset: 0x0001EB48
			public unsafe ConvertBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConvertBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019D RID: 413
			// (get) Token: 0x060005AE RID: 1454 RVA: 0x00020970 File Offset: 0x0001EB70
			// (set) Token: 0x060005AF RID: 1455 RVA: 0x000209A4 File Offset: 0x0001EBA4
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCobiDy1TUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004C5 RID: 1221
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004C6 RID: 1222
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004C7 RID: 1223
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004C8 RID: 1224
			private static readonly IntPtr NativeMethodInfoPtr__BindConvert_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x0200006D RID: 109
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass7_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique : Object
		{
			// Token: 0x060005B0 RID: 1456 RVA: 0x000209CC File Offset: 0x0001EBCC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005B1 RID: 1457 RVA: 0x00020A18 File Offset: 0x0001EC18
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindInvokeMember_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeMethodInfoPtr__BindInvokeMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x060005B2 RID: 1458 RVA: 0x00020A88 File Offset: 0x0001EC88
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindInvokeMember_b__1(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeMethodInfoPtr__BindInvokeMember_b__1_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x060005B3 RID: 1459 RVA: 0x00020AF8 File Offset: 0x0001ECF8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass7_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr, "args");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr, 100664033);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeMethodInfoPtr__BindInvokeMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr, 100664034);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeMethodInfoPtr__BindInvokeMember_b__1_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique>.NativeClassPtr, 100664035);
			}

			// Token: 0x060005B4 RID: 1460 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019E RID: 414
			// (get) Token: 0x060005B5 RID: 1461 RVA: 0x00020BD8 File Offset: 0x0001EDD8
			// (set) Token: 0x060005B6 RID: 1462 RVA: 0x00020C0C File Offset: 0x0001EE0C
			public unsafe InvokeMemberBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InvokeMemberBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019F RID: 415
			// (get) Token: 0x060005B7 RID: 1463 RVA: 0x00020C34 File Offset: 0x0001EE34
			// (set) Token: 0x060005B8 RID: 1464 RVA: 0x00020C68 File Offset: 0x0001EE68
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00020C90 File Offset: 0x0001EE90
			// (set) Token: 0x060005BA RID: 1466 RVA: 0x00020CC4 File Offset: 0x0001EEC4
			public unsafe Il2CppReferenceArray<DynamicMetaObject> args
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_args);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeeUnique.NativeFieldInfoPtr_args), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004C9 RID: 1225
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004CA RID: 1226
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004CB RID: 1227
			private static readonly IntPtr NativeFieldInfoPtr_args;

			// Token: 0x040004CC RID: 1228
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004CD RID: 1229
			private static readonly IntPtr NativeMethodInfoPtr__BindInvokeMember_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;

			// Token: 0x040004CE RID: 1230
			private static readonly IntPtr NativeMethodInfoPtr__BindInvokeMember_b__1_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x0200006E RID: 110
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass8_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique : Object
		{
			// Token: 0x060005BB RID: 1467 RVA: 0x00020CEC File Offset: 0x0001EEEC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005BC RID: 1468 RVA: 0x00020D38 File Offset: 0x0001EF38
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindCreateInstance_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeMethodInfoPtr__BindCreateInstance_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x060005BD RID: 1469 RVA: 0x00020DA8 File Offset: 0x0001EFA8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass8_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique>.NativeClassPtr, "args");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique>.NativeClassPtr, 100664036);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeMethodInfoPtr__BindCreateInstance_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique>.NativeClassPtr, 100664037);
			}

			// Token: 0x060005BE RID: 1470 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x060005BF RID: 1471 RVA: 0x00020E74 File Offset: 0x0001F074
			// (set) Token: 0x060005C0 RID: 1472 RVA: 0x00020EA8 File Offset: 0x0001F0A8
			public unsafe CreateInstanceBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CreateInstanceBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A2 RID: 418
			// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00020ED0 File Offset: 0x0001F0D0
			// (set) Token: 0x060005C2 RID: 1474 RVA: 0x00020F04 File Offset: 0x0001F104
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A3 RID: 419
			// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00020F2C File Offset: 0x0001F12C
			// (set) Token: 0x060005C4 RID: 1476 RVA: 0x00020F60 File Offset: 0x0001F160
			public unsafe Il2CppReferenceArray<DynamicMetaObject> args
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_args);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedCrbiDy1TarDyUnique.NativeFieldInfoPtr_args), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004CF RID: 1231
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004D0 RID: 1232
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004D1 RID: 1233
			private static readonly IntPtr NativeFieldInfoPtr_args;

			// Token: 0x040004D2 RID: 1234
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004D3 RID: 1235
			private static readonly IntPtr NativeMethodInfoPtr__BindCreateInstance_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}

		// Token: 0x0200006F RID: 111
		[ObfuscatedName("Newtonsoft.Json.Utilities.DynamicProxyMetaObject`1/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique : Object
		{
			// Token: 0x060005C5 RID: 1477 RVA: 0x00020F88 File Offset: 0x0001F188
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005C6 RID: 1478 RVA: 0x00020FD4 File Offset: 0x0001F1D4
			[CallerCount(0)]
			public unsafe DynamicMetaObject _BindInvoke_b__0(DynamicMetaObject e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeMethodInfoPtr__BindInvoke_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<DynamicMetaObject>(intPtr3) : null;
				}
			}

			// Token: 0x060005C7 RID: 1479 RVA: 0x00021044 File Offset: 0x0001F244
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique()
			{
				Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DynamicProxyMetaObject<T>>.NativeClassPtr, "<>c__DisplayClass9_0"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique>.NativeClassPtr);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique>.NativeClassPtr, "binder");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique>.NativeClassPtr, "<>4__this");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique>.NativeClassPtr, "args");
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique>.NativeClassPtr, 100664038);
				DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeMethodInfoPtr__BindInvoke_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique>.NativeClassPtr, 100664039);
			}

			// Token: 0x060005C8 RID: 1480 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001A4 RID: 420
			// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00021110 File Offset: 0x0001F310
			// (set) Token: 0x060005CA RID: 1482 RVA: 0x00021144 File Offset: 0x0001F344
			public unsafe InvokeBinder binder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_binder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<InvokeBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_binder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A5 RID: 421
			// (get) Token: 0x060005CB RID: 1483 RVA: 0x0002116C File Offset: 0x0001F36C
			// (set) Token: 0x060005CC RID: 1484 RVA: 0x000211A0 File Offset: 0x0001F3A0
			public unsafe DynamicProxyMetaObject<T> field_Public_DynamicProxyMetaObject_1_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DynamicProxyMetaObject<T>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001A6 RID: 422
			// (get) Token: 0x060005CD RID: 1485 RVA: 0x000211C8 File Offset: 0x0001F3C8
			// (set) Token: 0x060005CE RID: 1486 RVA: 0x000211FC File Offset: 0x0001F3FC
			public unsafe Il2CppReferenceArray<DynamicMetaObject> args
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_args);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DynamicMetaObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DynamicProxyMetaObject<T>.ObjectCompilerGeneratedNPrivateSealedInbiDy1TarDyVoeDyUnique.NativeFieldInfoPtr_args), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004D4 RID: 1236
			private static readonly IntPtr NativeFieldInfoPtr_binder;

			// Token: 0x040004D5 RID: 1237
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DynamicProxyMetaObject_1_T_0;

			// Token: 0x040004D6 RID: 1238
			private static readonly IntPtr NativeFieldInfoPtr_args;

			// Token: 0x040004D7 RID: 1239
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004D8 RID: 1240
			private static readonly IntPtr NativeMethodInfoPtr__BindInvoke_b__0_Internal_DynamicMetaObject_DynamicMetaObject_0;
		}
	}
}
