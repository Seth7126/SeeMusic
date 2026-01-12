using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000097 RID: 151
	public class ReflectionDelegateFactory : Object
	{
		// Token: 0x06000712 RID: 1810 RVA: 0x000274E0 File Offset: 0x000256E0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 886041, RefRangeEnd = 886044, XrefRangeStart = 886036, XrefRangeEnd = 886041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Func<T, Object> CreateGet<T>(MemberInfo memberInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionDelegateFactory.MethodInfoStoreGeneric_CreateGet_Public_Func_2_T_Object_MemberInfo_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x00027550 File Offset: 0x00025750
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 886050, RefRangeEnd = 886053, XrefRangeStart = 886044, XrefRangeEnd = 886050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Action<T, Object> CreateSet<T>(MemberInfo memberInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(memberInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionDelegateFactory.MethodInfoStoreGeneric_CreateSet_Public_Action_2_T_Object_MemberInfo_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x000275C0 File Offset: 0x000257C0
		[CallerCount(0)]
		public unsafe virtual MethodCall<T, Object> CreateMethodCall<T>(MethodBase method)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReflectionDelegateFactory.MethodInfoStoreGeneric_CreateMethodCall_Public_Abstract_Virtual_New_MethodCall_2_T_Object_MethodBase_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x00027638 File Offset: 0x00025838
		[CallerCount(0)]
		public unsafe virtual ObjectConstructor<Object> CreateParameterizedConstructor(MethodBase method)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReflectionDelegateFactory.NativeMethodInfoPtr_CreateParameterizedConstructor_Public_Abstract_Virtual_New_ObjectConstructor_1_Object_MethodBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x000276B0 File Offset: 0x000258B0
		[CallerCount(0)]
		public unsafe virtual Func<T> CreateDefaultConstructor<T>(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReflectionDelegateFactory.MethodInfoStoreGeneric_CreateDefaultConstructor_Public_Abstract_Virtual_New_Func_1_T_Type_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr3) : null;
			}
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00027728 File Offset: 0x00025928
		[CallerCount(0)]
		public unsafe virtual Func<T, Object> CreateGet<T>(PropertyInfo propertyInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReflectionDelegateFactory.MethodInfoStoreGeneric_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_PropertyInfo_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x000277A0 File Offset: 0x000259A0
		[CallerCount(0)]
		public unsafe virtual Func<T, Object> CreateGet<T>(FieldInfo fieldInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fieldInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReflectionDelegateFactory.MethodInfoStoreGeneric_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_FieldInfo_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x00027818 File Offset: 0x00025A18
		[CallerCount(0)]
		public unsafe virtual Action<T, Object> CreateSet<T>(FieldInfo fieldInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fieldInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReflectionDelegateFactory.MethodInfoStoreGeneric_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_FieldInfo_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00027890 File Offset: 0x00025A90
		[CallerCount(0)]
		public unsafe virtual Action<T, Object> CreateSet<T>(PropertyInfo propertyInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ReflectionDelegateFactory.MethodInfoStoreGeneric_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_PropertyInfo_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00027908 File Offset: 0x00025B08
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ReflectionDelegateFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ReflectionDelegateFactory.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00027954 File Offset: 0x00025B54
		// Note: this type is marked as 'beforefieldinit'.
		static ReflectionDelegateFactory()
		{
			Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "ReflectionDelegateFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Func_2_T_Object_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664175);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Action_2_T_Object_MemberInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664176);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateMethodCall_Public_Abstract_Virtual_New_MethodCall_2_T_Object_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664177);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateParameterizedConstructor_Public_Abstract_Virtual_New_ObjectConstructor_1_Object_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664178);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateDefaultConstructor_Public_Abstract_Virtual_New_Func_1_T_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664179);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664180);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664181);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664182);
			ReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664183);
			ReflectionDelegateFactory.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr, 100664184);
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x00002B3B File Offset: 0x00000D3B
		public ReflectionDelegateFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400059B RID: 1435
		private static readonly IntPtr NativeMethodInfoPtr_CreateGet_Public_Func_2_T_Object_MemberInfo_0;

		// Token: 0x0400059C RID: 1436
		private static readonly IntPtr NativeMethodInfoPtr_CreateSet_Public_Action_2_T_Object_MemberInfo_0;

		// Token: 0x0400059D RID: 1437
		private static readonly IntPtr NativeMethodInfoPtr_CreateMethodCall_Public_Abstract_Virtual_New_MethodCall_2_T_Object_MethodBase_0;

		// Token: 0x0400059E RID: 1438
		private static readonly IntPtr NativeMethodInfoPtr_CreateParameterizedConstructor_Public_Abstract_Virtual_New_ObjectConstructor_1_Object_MethodBase_0;

		// Token: 0x0400059F RID: 1439
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultConstructor_Public_Abstract_Virtual_New_Func_1_T_Type_0;

		// Token: 0x040005A0 RID: 1440
		private static readonly IntPtr NativeMethodInfoPtr_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_PropertyInfo_0;

		// Token: 0x040005A1 RID: 1441
		private static readonly IntPtr NativeMethodInfoPtr_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_FieldInfo_0;

		// Token: 0x040005A2 RID: 1442
		private static readonly IntPtr NativeMethodInfoPtr_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_FieldInfo_0;

		// Token: 0x040005A3 RID: 1443
		private static readonly IntPtr NativeMethodInfoPtr_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_PropertyInfo_0;

		// Token: 0x040005A4 RID: 1444
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x02000098 RID: 152
		private sealed class MethodInfoStoreGeneric_CreateGet_Public_Func_2_T_Object_MemberInfo_0<T>
		{
			// Token: 0x040005A5 RID: 1445
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Func_2_T_Object_MemberInfo_0, Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000099 RID: 153
		private sealed class MethodInfoStoreGeneric_CreateSet_Public_Action_2_T_Object_MemberInfo_0<T>
		{
			// Token: 0x040005A6 RID: 1446
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Action_2_T_Object_MemberInfo_0, Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009A RID: 154
		private sealed class MethodInfoStoreGeneric_CreateMethodCall_Public_Abstract_Virtual_New_MethodCall_2_T_Object_MethodBase_0<T>
		{
			// Token: 0x040005A7 RID: 1447
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionDelegateFactory.NativeMethodInfoPtr_CreateMethodCall_Public_Abstract_Virtual_New_MethodCall_2_T_Object_MethodBase_0, Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009B RID: 155
		private sealed class MethodInfoStoreGeneric_CreateDefaultConstructor_Public_Abstract_Virtual_New_Func_1_T_Type_0<T>
		{
			// Token: 0x040005A8 RID: 1448
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionDelegateFactory.NativeMethodInfoPtr_CreateDefaultConstructor_Public_Abstract_Virtual_New_Func_1_T_Type_0, Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009C RID: 156
		private sealed class MethodInfoStoreGeneric_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_PropertyInfo_0<T>
		{
			// Token: 0x040005A9 RID: 1449
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_PropertyInfo_0, Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009D RID: 157
		private sealed class MethodInfoStoreGeneric_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_FieldInfo_0<T>
		{
			// Token: 0x040005AA RID: 1450
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Abstract_Virtual_New_Func_2_T_Object_FieldInfo_0, Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009E RID: 158
		private sealed class MethodInfoStoreGeneric_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_FieldInfo_0<T>
		{
			// Token: 0x040005AB RID: 1451
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_FieldInfo_0, Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200009F RID: 159
		private sealed class MethodInfoStoreGeneric_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_PropertyInfo_0<T>
		{
			// Token: 0x040005AC RID: 1452
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Abstract_Virtual_New_Action_2_T_Object_PropertyInfo_0, Il2CppClassPointerStore<ReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
