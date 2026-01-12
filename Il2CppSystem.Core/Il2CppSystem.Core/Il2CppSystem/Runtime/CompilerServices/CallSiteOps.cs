using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Reflection;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000312 RID: 786
	public static class CallSiteOps : Object
	{
		// Token: 0x06001991 RID: 6545 RVA: 0x0008F5DC File Offset: 0x0008D7DC
		[CallerCount(0)]
		public unsafe static CallSite<T> CreateMatchmaker<T>(CallSite<T> site) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.MethodInfoStoreGeneric_CreateMatchmaker_Public_Static_CallSite_1_T_CallSite_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<CallSite<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06001992 RID: 6546 RVA: 0x0008F63C File Offset: 0x0008D83C
		[CallerCount(0)]
		public unsafe static bool SetNotMatched(CallSite site)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.NativeMethodInfoPtr_SetNotMatched_Public_Static_Boolean_CallSite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001993 RID: 6547 RVA: 0x0008F694 File Offset: 0x0008D894
		[CallerCount(0)]
		public unsafe static bool GetMatch(CallSite site)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.NativeMethodInfoPtr_GetMatch_Public_Static_Boolean_CallSite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001994 RID: 6548 RVA: 0x0008F6EC File Offset: 0x0008D8EC
		[CallerCount(0)]
		public unsafe static void ClearMatch(CallSite site)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.NativeMethodInfoPtr_ClearMatch_Public_Static_Void_CallSite_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x0008F738 File Offset: 0x0008D938
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872580, XrefRangeEnd = 872581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AddRule<T>(CallSite<T> site, T rule) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = rule;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref rule;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.MethodInfoStoreGeneric_AddRule_Public_Static_Void_CallSite_1_T_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x06001996 RID: 6550 RVA: 0x0008F7D8 File Offset: 0x0008D9D8
		[CallerCount(0)]
		public unsafe static void UpdateRules<T>(CallSite<T> @this, int matched) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(@this);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref matched;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.MethodInfoStoreGeneric_UpdateRules_Public_Static_Void_CallSite_1_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001997 RID: 6551 RVA: 0x0008F838 File Offset: 0x0008DA38
		[CallerCount(0)]
		public unsafe static Il2CppArrayBase<T> GetRules<T>(CallSite<T> site) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.MethodInfoStoreGeneric_GetRules_Public_Static_Il2CppArrayBase_1_T_CallSite_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x0008F88C File Offset: 0x0008DA8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872581, XrefRangeEnd = 872582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static RuleCache<T> GetRuleCache<T>(CallSite<T> site) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(site);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.MethodInfoStoreGeneric_GetRuleCache_Public_Static_RuleCache_1_T_CallSite_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RuleCache<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x0008F8EC File Offset: 0x0008DAEC
		[CallerCount(0)]
		public unsafe static void MoveRule<T>(RuleCache<T> cache, T rule, int i) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = rule;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref rule;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref i;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.MethodInfoStoreGeneric_MoveRule_Public_Static_Void_RuleCache_1_T_T_Int32_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600199A RID: 6554 RVA: 0x0008F9A0 File Offset: 0x0008DBA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872582, XrefRangeEnd = 872583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppArrayBase<T> GetCachedRules<T>(RuleCache<T> cache) where T : class
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cache);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.MethodInfoStoreGeneric_GetCachedRules_Public_Static_Il2CppArrayBase_1_T_RuleCache_1_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return Il2CppArrayBase<T>.WrapNativeGenericArrayPointer(intPtr);
			}
		}

		// Token: 0x0600199B RID: 6555 RVA: 0x0008F9F4 File Offset: 0x0008DBF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 872583, XrefRangeEnd = 872584, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T Bind<T>(CallSiteBinder binder, CallSite<T> site, Il2CppReferenceArray<Object> args) where T : class
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(site);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(args);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CallSiteOps.MethodInfoStoreGeneric_Bind_Public_Static_T_CallSiteBinder_CallSite_1_T_Il2CppReferenceArray_1_Object_0<T>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600199C RID: 6556 RVA: 0x0008FA7C File Offset: 0x0008DC7C
		// Note: this type is marked as 'beforefieldinit'.
		static CallSiteOps()
		{
			Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Runtime.CompilerServices", "CallSiteOps");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr);
			CallSiteOps.NativeMethodInfoPtr_CreateMatchmaker_Public_Static_CallSite_1_T_CallSite_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666420);
			CallSiteOps.NativeMethodInfoPtr_SetNotMatched_Public_Static_Boolean_CallSite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666421);
			CallSiteOps.NativeMethodInfoPtr_GetMatch_Public_Static_Boolean_CallSite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666422);
			CallSiteOps.NativeMethodInfoPtr_ClearMatch_Public_Static_Void_CallSite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666423);
			CallSiteOps.NativeMethodInfoPtr_AddRule_Public_Static_Void_CallSite_1_T_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666424);
			CallSiteOps.NativeMethodInfoPtr_UpdateRules_Public_Static_Void_CallSite_1_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666425);
			CallSiteOps.NativeMethodInfoPtr_GetRules_Public_Static_Il2CppArrayBase_1_T_CallSite_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666426);
			CallSiteOps.NativeMethodInfoPtr_GetRuleCache_Public_Static_RuleCache_1_T_CallSite_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666427);
			CallSiteOps.NativeMethodInfoPtr_MoveRule_Public_Static_Void_RuleCache_1_T_T_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666428);
			CallSiteOps.NativeMethodInfoPtr_GetCachedRules_Public_Static_Il2CppArrayBase_1_T_RuleCache_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666429);
			CallSiteOps.NativeMethodInfoPtr_Bind_Public_Static_T_CallSiteBinder_CallSite_1_T_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr, 100666430);
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x00002075 File Offset: 0x00000275
		public CallSiteOps(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400112F RID: 4399
		private static readonly IntPtr NativeMethodInfoPtr_CreateMatchmaker_Public_Static_CallSite_1_T_CallSite_1_T_0;

		// Token: 0x04001130 RID: 4400
		private static readonly IntPtr NativeMethodInfoPtr_SetNotMatched_Public_Static_Boolean_CallSite_0;

		// Token: 0x04001131 RID: 4401
		private static readonly IntPtr NativeMethodInfoPtr_GetMatch_Public_Static_Boolean_CallSite_0;

		// Token: 0x04001132 RID: 4402
		private static readonly IntPtr NativeMethodInfoPtr_ClearMatch_Public_Static_Void_CallSite_0;

		// Token: 0x04001133 RID: 4403
		private static readonly IntPtr NativeMethodInfoPtr_AddRule_Public_Static_Void_CallSite_1_T_T_0;

		// Token: 0x04001134 RID: 4404
		private static readonly IntPtr NativeMethodInfoPtr_UpdateRules_Public_Static_Void_CallSite_1_T_Int32_0;

		// Token: 0x04001135 RID: 4405
		private static readonly IntPtr NativeMethodInfoPtr_GetRules_Public_Static_Il2CppArrayBase_1_T_CallSite_1_T_0;

		// Token: 0x04001136 RID: 4406
		private static readonly IntPtr NativeMethodInfoPtr_GetRuleCache_Public_Static_RuleCache_1_T_CallSite_1_T_0;

		// Token: 0x04001137 RID: 4407
		private static readonly IntPtr NativeMethodInfoPtr_MoveRule_Public_Static_Void_RuleCache_1_T_T_Int32_0;

		// Token: 0x04001138 RID: 4408
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedRules_Public_Static_Il2CppArrayBase_1_T_RuleCache_1_T_0;

		// Token: 0x04001139 RID: 4409
		private static readonly IntPtr NativeMethodInfoPtr_Bind_Public_Static_T_CallSiteBinder_CallSite_1_T_Il2CppReferenceArray_1_Object_0;

		// Token: 0x02000313 RID: 787
		private sealed class MethodInfoStoreGeneric_CreateMatchmaker_Public_Static_CallSite_1_T_CallSite_1_T_0<T>
		{
			// Token: 0x0400113A RID: 4410
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteOps.NativeMethodInfoPtr_CreateMatchmaker_Public_Static_CallSite_1_T_CallSite_1_T_0, Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000314 RID: 788
		private sealed class MethodInfoStoreGeneric_AddRule_Public_Static_Void_CallSite_1_T_T_0<T>
		{
			// Token: 0x0400113B RID: 4411
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteOps.NativeMethodInfoPtr_AddRule_Public_Static_Void_CallSite_1_T_T_0, Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000315 RID: 789
		private sealed class MethodInfoStoreGeneric_UpdateRules_Public_Static_Void_CallSite_1_T_Int32_0<T>
		{
			// Token: 0x0400113C RID: 4412
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteOps.NativeMethodInfoPtr_UpdateRules_Public_Static_Void_CallSite_1_T_Int32_0, Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000316 RID: 790
		private sealed class MethodInfoStoreGeneric_GetRules_Public_Static_Il2CppArrayBase_1_T_CallSite_1_T_0<T>
		{
			// Token: 0x0400113D RID: 4413
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteOps.NativeMethodInfoPtr_GetRules_Public_Static_Il2CppArrayBase_1_T_CallSite_1_T_0, Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000317 RID: 791
		private sealed class MethodInfoStoreGeneric_GetRuleCache_Public_Static_RuleCache_1_T_CallSite_1_T_0<T>
		{
			// Token: 0x0400113E RID: 4414
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteOps.NativeMethodInfoPtr_GetRuleCache_Public_Static_RuleCache_1_T_CallSite_1_T_0, Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000318 RID: 792
		private sealed class MethodInfoStoreGeneric_MoveRule_Public_Static_Void_RuleCache_1_T_T_Int32_0<T>
		{
			// Token: 0x0400113F RID: 4415
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteOps.NativeMethodInfoPtr_MoveRule_Public_Static_Void_RuleCache_1_T_T_Int32_0, Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000319 RID: 793
		private sealed class MethodInfoStoreGeneric_GetCachedRules_Public_Static_Il2CppArrayBase_1_T_RuleCache_1_T_0<T>
		{
			// Token: 0x04001140 RID: 4416
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteOps.NativeMethodInfoPtr_GetCachedRules_Public_Static_Il2CppArrayBase_1_T_RuleCache_1_T_0, Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200031A RID: 794
		private sealed class MethodInfoStoreGeneric_Bind_Public_Static_T_CallSiteBinder_CallSite_1_T_Il2CppReferenceArray_1_Object_0<T>
		{
			// Token: 0x04001141 RID: 4417
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(CallSiteOps.NativeMethodInfoPtr_Bind_Public_Static_T_CallSiteBinder_CallSite_1_T_Il2CppReferenceArray_1_Object_0, Il2CppClassPointerStore<CallSiteOps>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
