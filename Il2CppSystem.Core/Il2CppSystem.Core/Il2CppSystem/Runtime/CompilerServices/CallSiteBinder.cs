using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using Il2CppSystem.Linq.Expressions;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200030B RID: 779
	public class CallSiteBinder : Object
	{
		// Token: 0x06001974 RID: 6516 RVA: 0x0008ECA4 File Offset: 0x0008CEA4
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CallSiteBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteBinder.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001975 RID: 6517 RVA: 0x0008ECF0 File Offset: 0x0008CEF0
		public unsafe static LabelTarget UpdateLabel
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872487, XrefRangeEnd = 872491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteBinder.NativeMethodInfoPtr_get_UpdateLabel_Public_Static_get_LabelTarget_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr3) : null;
			}
		}

		// Token: 0x06001976 RID: 6518 RVA: 0x0008ED38 File Offset: 0x0008CF38
		[CallerCount(0)]
		public unsafe virtual Expression Bind(Il2CppReferenceArray<Object> args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallSiteBinder.NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Expression_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_LabelTarget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression>(intPtr3) : null;
		}

		// Token: 0x06001977 RID: 6519 RVA: 0x0008EDE0 File Offset: 0x0008CFE0
		[CallerCount(113)]
		[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual T BindDelegate<T>(CallSite<T> site, Il2CppReferenceArray<Object> args) where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CallSiteBinder.MethodInfoStoreGeneric_BindDelegate_Public_Virtual_New_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001978 RID: 6520 RVA: 0x0008EE68 File Offset: 0x0008D068
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872491, XrefRangeEnd = 872495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T BindCore<T>(CallSite<T> site, Il2CppReferenceArray<Object> args) where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteBinder.MethodInfoStoreGeneric_BindCore_Internal_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x06001979 RID: 6521 RVA: 0x0008EEE4 File Offset: 0x0008D0E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872495, XrefRangeEnd = 872496, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CacheTarget<T>(T target) where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = target;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref target;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CallSiteBinder.MethodInfoStoreGeneric_CacheTarget_Protected_Void_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600197A RID: 6522 RVA: 0x0008EF7C File Offset: 0x0008D17C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872496, XrefRangeEnd = 872552, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Expression<T> Stitch<T>(Expression binding, CallSiteBinder.LambdaSignature<T> signature) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binding);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(signature);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteBinder.MethodInfoStoreGeneric_Stitch_Private_Static_Expression_1_T_Expression_LambdaSignature_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Expression<T>>(intPtr3) : null;
		}

		// Token: 0x0600197B RID: 6523 RVA: 0x0008EFF4 File Offset: 0x0008D1F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872552, XrefRangeEnd = 872580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RuleCache<T> GetRuleCache<T>() where T : class
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteBinder.MethodInfoStoreGeneric_GetRuleCache_Internal_RuleCache_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuleCache<T>>(intPtr3) : null;
		}

		// Token: 0x0600197C RID: 6524 RVA: 0x0008F04C File Offset: 0x0008D24C
		// Note: this type is marked as 'beforefieldinit'.
		static CallSiteBinder()
		{
			Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Runtime.CompilerServices", "CallSiteBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr);
			CallSiteBinder.NativeFieldInfoPtr_Cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, "Cache");
			CallSiteBinder.NativeFieldInfoPtr_field_Private_Static_LabelTarget_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, "<UpdateLabel>k__BackingField");
			CallSiteBinder.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, 100666409);
			CallSiteBinder.NativeMethodInfoPtr_get_UpdateLabel_Public_Static_get_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, 100666410);
			CallSiteBinder.NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Expression_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_LabelTarget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, 100666411);
			CallSiteBinder.NativeMethodInfoPtr_BindDelegate_Public_Virtual_New_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, 100666412);
			CallSiteBinder.NativeMethodInfoPtr_BindCore_Internal_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, 100666413);
			CallSiteBinder.NativeMethodInfoPtr_CacheTarget_Protected_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, 100666414);
			CallSiteBinder.NativeMethodInfoPtr_Stitch_Private_Static_Expression_1_T_Expression_LambdaSignature_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, 100666415);
			CallSiteBinder.NativeMethodInfoPtr_GetRuleCache_Internal_RuleCache_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, 100666416);
		}

		// Token: 0x0600197D RID: 6525 RVA: 0x00002075 File Offset: 0x00000275
		public CallSiteBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x0600197E RID: 6526 RVA: 0x0008F144 File Offset: 0x0008D344
		// (set) Token: 0x0600197F RID: 6527 RVA: 0x0008F178 File Offset: 0x0008D378
		public unsafe Dictionary<Type, Object> Cache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSiteBinder.NativeFieldInfoPtr_Cache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, Object>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSiteBinder.NativeFieldInfoPtr_Cache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001980 RID: 6528 RVA: 0x0008F1A0 File Offset: 0x0008D3A0
		// (set) Token: 0x06001981 RID: 6529 RVA: 0x0008F1CB File Offset: 0x0008D3CB
		public unsafe static LabelTarget field_Private_Static_LabelTarget_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(CallSiteBinder.NativeFieldInfoPtr_field_Private_Static_LabelTarget_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(CallSiteBinder.NativeFieldInfoPtr_field_Private_Static_LabelTarget_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400111B RID: 4379
		private static readonly IntPtr NativeFieldInfoPtr_Cache;

		// Token: 0x0400111C RID: 4380
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_LabelTarget_0;

		// Token: 0x0400111D RID: 4381
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400111E RID: 4382
		private static readonly IntPtr NativeMethodInfoPtr_get_UpdateLabel_Public_Static_get_LabelTarget_0;

		// Token: 0x0400111F RID: 4383
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Abstract_Virtual_New_Expression_Il2CppReferenceArray_1_Object_ReadOnlyCollection_1_ParameterExpression_LabelTarget_0;

		// Token: 0x04001120 RID: 4384
		private static readonly IntPtr NativeMethodInfoPtr_BindDelegate_Public_Virtual_New_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04001121 RID: 4385
		private static readonly IntPtr NativeMethodInfoPtr_BindCore_Internal_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0;

		// Token: 0x04001122 RID: 4386
		private static readonly IntPtr NativeMethodInfoPtr_CacheTarget_Protected_Void_T_0;

		// Token: 0x04001123 RID: 4387
		private static readonly IntPtr NativeMethodInfoPtr_Stitch_Private_Static_Expression_1_T_Expression_LambdaSignature_1_T_0;

		// Token: 0x04001124 RID: 4388
		private static readonly IntPtr NativeMethodInfoPtr_GetRuleCache_Internal_RuleCache_1_T_0;

		// Token: 0x0200030C RID: 780
		public sealed class LambdaSignature<T> : Object where T : class
		{
			// Token: 0x1700066D RID: 1645
			// (get) Token: 0x06001982 RID: 6530 RVA: 0x0008F1E0 File Offset: 0x0008D3E0
			public unsafe static CallSiteBinder.LambdaSignature<T> Instance
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872423, XrefRangeEnd = 872437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteBinder.LambdaSignature<T>.NativeMethodInfoPtr_get_Instance_Internal_Static_get_LambdaSignature_1_T_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSiteBinder.LambdaSignature<T>>(intPtr3) : null;
				}
			}

			// Token: 0x06001983 RID: 6531 RVA: 0x0008F228 File Offset: 0x0008D428
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872437, XrefRangeEnd = 872487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe LambdaSignature()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CallSiteBinder.LambdaSignature<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteBinder.LambdaSignature<T>.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001984 RID: 6532 RVA: 0x0008F274 File Offset: 0x0008D474
			// Note: this type is marked as 'beforefieldinit'.
			static LambdaSignature()
			{
				Il2CppClassPointerStore<CallSiteBinder.LambdaSignature<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr, "LambdaSignature`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallSiteBinder.LambdaSignature<T>>.NativeClassPtr);
				CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_s_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSiteBinder.LambdaSignature<T>>.NativeClassPtr, "s_instance");
				CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_Parameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSiteBinder.LambdaSignature<T>>.NativeClassPtr, "Parameters");
				CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_ReturnLabel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CallSiteBinder.LambdaSignature<T>>.NativeClassPtr, "ReturnLabel");
				CallSiteBinder.LambdaSignature<T>.NativeMethodInfoPtr_get_Instance_Internal_Static_get_LambdaSignature_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder.LambdaSignature<T>>.NativeClassPtr, 100666418);
				CallSiteBinder.LambdaSignature<T>.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteBinder.LambdaSignature<T>>.NativeClassPtr, 100666419);
			}

			// Token: 0x06001985 RID: 6533 RVA: 0x00002075 File Offset: 0x00000275
			public LambdaSignature(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700066A RID: 1642
			// (get) Token: 0x06001986 RID: 6534 RVA: 0x0008F340 File Offset: 0x0008D540
			// (set) Token: 0x06001987 RID: 6535 RVA: 0x0008F36B File Offset: 0x0008D56B
			public unsafe static CallSiteBinder.LambdaSignature<T> s_instance
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_s_instance, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CallSiteBinder.LambdaSignature<T>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_s_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700066B RID: 1643
			// (get) Token: 0x06001988 RID: 6536 RVA: 0x0008F380 File Offset: 0x0008D580
			// (set) Token: 0x06001989 RID: 6537 RVA: 0x0008F3B4 File Offset: 0x0008D5B4
			public unsafe ReadOnlyCollection<ParameterExpression> Parameters
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_Parameters);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<ParameterExpression>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_Parameters), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700066C RID: 1644
			// (get) Token: 0x0600198A RID: 6538 RVA: 0x0008F3DC File Offset: 0x0008D5DC
			// (set) Token: 0x0600198B RID: 6539 RVA: 0x0008F410 File Offset: 0x0008D610
			public unsafe LabelTarget ReturnLabel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_ReturnLabel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LabelTarget>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CallSiteBinder.LambdaSignature<T>.NativeFieldInfoPtr_ReturnLabel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04001125 RID: 4389
			private static readonly IntPtr NativeFieldInfoPtr_s_instance;

			// Token: 0x04001126 RID: 4390
			private static readonly IntPtr NativeFieldInfoPtr_Parameters;

			// Token: 0x04001127 RID: 4391
			private static readonly IntPtr NativeFieldInfoPtr_ReturnLabel;

			// Token: 0x04001128 RID: 4392
			private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Internal_Static_get_LambdaSignature_1_T_0;

			// Token: 0x04001129 RID: 4393
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;
		}

		// Token: 0x0200030D RID: 781
		private sealed class MethodInfoStoreGeneric_BindDelegate_Public_Virtual_New_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0<T>
		{
			// Token: 0x0400112A RID: 4394
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteBinder.NativeMethodInfoPtr_BindDelegate_Public_Virtual_New_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200030E RID: 782
		private sealed class MethodInfoStoreGeneric_BindCore_Internal_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0<T>
		{
			// Token: 0x0400112B RID: 4395
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteBinder.NativeMethodInfoPtr_BindCore_Internal_T_CallSite_1_T_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200030F RID: 783
		private sealed class MethodInfoStoreGeneric_CacheTarget_Protected_Void_T_0<T>
		{
			// Token: 0x0400112C RID: 4396
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteBinder.NativeMethodInfoPtr_CacheTarget_Protected_Void_T_0, Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000310 RID: 784
		private sealed class MethodInfoStoreGeneric_Stitch_Private_Static_Expression_1_T_Expression_LambdaSignature_1_T_0<T>
		{
			// Token: 0x0400112D RID: 4397
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteBinder.NativeMethodInfoPtr_Stitch_Private_Static_Expression_1_T_Expression_LambdaSignature_1_T_0, Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000311 RID: 785
		private sealed class MethodInfoStoreGeneric_GetRuleCache_Internal_RuleCache_1_T_0<T>
		{
			// Token: 0x0400112E RID: 4398
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteBinder.NativeMethodInfoPtr_GetRuleCache_Internal_RuleCache_1_T_0, Il2CppClassPointerStore<CallSiteBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
