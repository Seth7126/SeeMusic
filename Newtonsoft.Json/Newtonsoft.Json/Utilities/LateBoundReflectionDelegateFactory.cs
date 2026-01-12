using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Newtonsoft.Json.Serialization;

namespace Newtonsoft.Json.Utilities
{
	// Token: 0x02000086 RID: 134
	public class LateBoundReflectionDelegateFactory : ReflectionDelegateFactory
	{
		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x000255F0 File Offset: 0x000237F0
		public unsafe static ReflectionDelegateFactory Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885866, XrefRangeEnd = 885870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_get_Instance_Internal_Static_get_ReflectionDelegateFactory_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReflectionDelegateFactory>(intPtr3) : null;
			}
		}

		// Token: 0x060006B7 RID: 1719 RVA: 0x00025638 File Offset: 0x00023838
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885870, XrefRangeEnd = 885890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override ObjectConstructor<Object> CreateParameterizedConstructor(MethodBase method)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateParameterizedConstructor_Public_Virtual_ObjectConstructor_1_Object_MethodBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectConstructor<Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060006B8 RID: 1720 RVA: 0x000256B0 File Offset: 0x000238B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885890, XrefRangeEnd = 885905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override MethodCall<T, Object> CreateMethodCall<T>(MethodBase method)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(method);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LateBoundReflectionDelegateFactory.MethodInfoStoreGeneric_CreateMethodCall_Public_Virtual_MethodCall_2_T_Object_MethodBase_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MethodCall<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060006B9 RID: 1721 RVA: 0x00025728 File Offset: 0x00023928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885905, XrefRangeEnd = 885923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Func<T> CreateDefaultConstructor<T>(Type type)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(type);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LateBoundReflectionDelegateFactory.MethodInfoStoreGeneric_CreateDefaultConstructor_Public_Virtual_Func_1_T_Type_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BA RID: 1722 RVA: 0x000257A0 File Offset: 0x000239A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885923, XrefRangeEnd = 885931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Func<T, Object> CreateGet<T>(PropertyInfo propertyInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LateBoundReflectionDelegateFactory.MethodInfoStoreGeneric_CreateGet_Public_Virtual_Func_2_T_Object_PropertyInfo_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BB RID: 1723 RVA: 0x00025818 File Offset: 0x00023A18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885931, XrefRangeEnd = 885939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Func<T, Object> CreateGet<T>(FieldInfo fieldInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fieldInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LateBoundReflectionDelegateFactory.MethodInfoStoreGeneric_CreateGet_Public_Virtual_Func_2_T_Object_FieldInfo_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00025890 File Offset: 0x00023A90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885939, XrefRangeEnd = 885947, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Action<T, Object> CreateSet<T>(FieldInfo fieldInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(fieldInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LateBoundReflectionDelegateFactory.MethodInfoStoreGeneric_CreateSet_Public_Virtual_Action_2_T_Object_FieldInfo_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BD RID: 1725 RVA: 0x00025908 File Offset: 0x00023B08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885947, XrefRangeEnd = 885955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Action<T, Object> CreateSet<T>(PropertyInfo propertyInfo)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(propertyInfo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), LateBoundReflectionDelegateFactory.MethodInfoStoreGeneric_CreateSet_Public_Virtual_Action_2_T_Object_PropertyInfo_0<T>.Pointer), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action<T, Object>>(intPtr3) : null;
			}
		}

		// Token: 0x060006BE RID: 1726 RVA: 0x00025980 File Offset: 0x00023B80
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LateBoundReflectionDelegateFactory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006BF RID: 1727 RVA: 0x000259CC File Offset: 0x00023BCC
		// Note: this type is marked as 'beforefieldinit'.
		static LateBoundReflectionDelegateFactory()
		{
			Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Utilities", "LateBoundReflectionDelegateFactory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr);
			LateBoundReflectionDelegateFactory.NativeFieldInfoPtr__instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, "_instance");
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_get_Instance_Internal_Static_get_ReflectionDelegateFactory_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664135);
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateParameterizedConstructor_Public_Virtual_ObjectConstructor_1_Object_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664136);
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateMethodCall_Public_Virtual_MethodCall_2_T_Object_MethodBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664137);
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateDefaultConstructor_Public_Virtual_Func_1_T_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664138);
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Virtual_Func_2_T_Object_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664139);
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Virtual_Func_2_T_Object_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664140);
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Virtual_Action_2_T_Object_FieldInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664141);
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Virtual_Action_2_T_Object_PropertyInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664142);
			LateBoundReflectionDelegateFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, 100664143);
		}

		// Token: 0x060006C0 RID: 1728 RVA: 0x00025AC4 File Offset: 0x00023CC4
		public LateBoundReflectionDelegateFactory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00025AD0 File Offset: 0x00023CD0
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00025AFB File Offset: 0x00023CFB
		public unsafe static LateBoundReflectionDelegateFactory _instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(LateBoundReflectionDelegateFactory.NativeFieldInfoPtr__instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<LateBoundReflectionDelegateFactory>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(LateBoundReflectionDelegateFactory.NativeFieldInfoPtr__instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeFieldInfoPtr__instance;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Internal_Static_get_ReflectionDelegateFactory_0;

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeMethodInfoPtr_CreateParameterizedConstructor_Public_Virtual_ObjectConstructor_1_Object_MethodBase_0;

		// Token: 0x04000566 RID: 1382
		private static readonly IntPtr NativeMethodInfoPtr_CreateMethodCall_Public_Virtual_MethodCall_2_T_Object_MethodBase_0;

		// Token: 0x04000567 RID: 1383
		private static readonly IntPtr NativeMethodInfoPtr_CreateDefaultConstructor_Public_Virtual_Func_1_T_Type_0;

		// Token: 0x04000568 RID: 1384
		private static readonly IntPtr NativeMethodInfoPtr_CreateGet_Public_Virtual_Func_2_T_Object_PropertyInfo_0;

		// Token: 0x04000569 RID: 1385
		private static readonly IntPtr NativeMethodInfoPtr_CreateGet_Public_Virtual_Func_2_T_Object_FieldInfo_0;

		// Token: 0x0400056A RID: 1386
		private static readonly IntPtr NativeMethodInfoPtr_CreateSet_Public_Virtual_Action_2_T_Object_FieldInfo_0;

		// Token: 0x0400056B RID: 1387
		private static readonly IntPtr NativeMethodInfoPtr_CreateSet_Public_Virtual_Action_2_T_Object_PropertyInfo_0;

		// Token: 0x0400056C RID: 1388
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000087 RID: 135
		[ObfuscatedName("Newtonsoft.Json.Utilities.LateBoundReflectionDelegateFactory/<>c__DisplayClass3_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCocMemeUnique : Object
		{
			// Token: 0x060006C3 RID: 1731 RVA: 0x00025B10 File Offset: 0x00023D10
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCocMemeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006C4 RID: 1732 RVA: 0x00025B5C File Offset: 0x00023D5C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _CreateParameterizedConstructor_b__0(Il2CppReferenceArray<Object> a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeMethodInfoPtr__CreateParameterizedConstructor_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060006C5 RID: 1733 RVA: 0x00025BCC File Offset: 0x00023DCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885855, XrefRangeEnd = 885857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _CreateParameterizedConstructor_b__1(Il2CppReferenceArray<Object> a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(a);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeMethodInfoPtr__CreateParameterizedConstructor_b__1_Internal_Object_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060006C6 RID: 1734 RVA: 0x00025C3C File Offset: 0x00023E3C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCocMemeUnique()
			{
				Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, "<>c__DisplayClass3_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique>.NativeClassPtr);
				LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeFieldInfoPtr_c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique>.NativeClassPtr, "c");
				LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique>.NativeClassPtr, "method");
				LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique>.NativeClassPtr, 100664145);
				LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeMethodInfoPtr__CreateParameterizedConstructor_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique>.NativeClassPtr, 100664146);
				LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeMethodInfoPtr__CreateParameterizedConstructor_b__1_Internal_Object_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique>.NativeClassPtr, 100664147);
			}

			// Token: 0x060006C7 RID: 1735 RVA: 0x00002B3B File Offset: 0x00000D3B
			public ObjectCompilerGeneratedNPrivateSealedCocMemeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E9 RID: 489
			// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00025CCC File Offset: 0x00023ECC
			// (set) Token: 0x060006C9 RID: 1737 RVA: 0x00025D00 File Offset: 0x00023F00
			public unsafe ConstructorInfo c
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeFieldInfoPtr_c);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeFieldInfoPtr_c), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EA RID: 490
			// (get) Token: 0x060006CA RID: 1738 RVA: 0x00025D28 File Offset: 0x00023F28
			// (set) Token: 0x060006CB RID: 1739 RVA: 0x00025D5C File Offset: 0x00023F5C
			public unsafe MethodBase method
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeFieldInfoPtr_method);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.ObjectCompilerGeneratedNPrivateSealedCocMemeUnique.NativeFieldInfoPtr_method), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400056D RID: 1389
			private static readonly IntPtr NativeFieldInfoPtr_c;

			// Token: 0x0400056E RID: 1390
			private static readonly IntPtr NativeFieldInfoPtr_method;

			// Token: 0x0400056F RID: 1391
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000570 RID: 1392
			private static readonly IntPtr NativeMethodInfoPtr__CreateParameterizedConstructor_b__0_Internal_Object_Il2CppReferenceArray_1_Object_0;

			// Token: 0x04000571 RID: 1393
			private static readonly IntPtr NativeMethodInfoPtr__CreateParameterizedConstructor_b__1_Internal_Object_Il2CppReferenceArray_1_Object_0;
		}

		// Token: 0x02000088 RID: 136
		[ObfuscatedName("Newtonsoft.Json.Utilities.LateBoundReflectionDelegateFactory/<>c__DisplayClass4_0`1")]
		public sealed class __c__DisplayClass4_0<T> : Object
		{
			// Token: 0x060006CC RID: 1740 RVA: 0x00025D84 File Offset: 0x00023F84
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass4_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006CD RID: 1741 RVA: 0x00025DD0 File Offset: 0x00023FD0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885857, XrefRangeEnd = 885859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _CreateMethodCall_b__0(T o, Il2CppReferenceArray<Object> a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = o;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref o;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeMethodInfoPtr__CreateMethodCall_b__0_Internal_Object_T_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Object>(intPtr4) : null;
			}

			// Token: 0x060006CE RID: 1742 RVA: 0x00025E94 File Offset: 0x00024094
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885859, XrefRangeEnd = 885861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _CreateMethodCall_b__1(T o, Il2CppReferenceArray<Object> a)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = o;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref o;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(a);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeMethodInfoPtr__CreateMethodCall_b__1_Internal_Object_T_Il2CppReferenceArray_1_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Object>(intPtr4) : null;
			}

			// Token: 0x060006CF RID: 1743 RVA: 0x00025F58 File Offset: 0x00024158
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass4_0()
			{
				Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, "<>c__DisplayClass4_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>>.NativeClassPtr);
				LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeFieldInfoPtr_c = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>>.NativeClassPtr, "c");
				LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>>.NativeClassPtr, "method");
				LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>>.NativeClassPtr, 100664148);
				LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeMethodInfoPtr__CreateMethodCall_b__0_Internal_Object_T_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>>.NativeClassPtr, 100664149);
				LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeMethodInfoPtr__CreateMethodCall_b__1_Internal_Object_T_Il2CppReferenceArray_1_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>>.NativeClassPtr, 100664150);
			}

			// Token: 0x060006D0 RID: 1744 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__DisplayClass4_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001EB RID: 491
			// (get) Token: 0x060006D1 RID: 1745 RVA: 0x00026024 File Offset: 0x00024224
			// (set) Token: 0x060006D2 RID: 1746 RVA: 0x00026058 File Offset: 0x00024258
			public unsafe ConstructorInfo c
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeFieldInfoPtr_c);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeFieldInfoPtr_c), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EC RID: 492
			// (get) Token: 0x060006D3 RID: 1747 RVA: 0x00026080 File Offset: 0x00024280
			// (set) Token: 0x060006D4 RID: 1748 RVA: 0x000260B4 File Offset: 0x000242B4
			public unsafe MethodBase method
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeFieldInfoPtr_method);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodBase>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass4_0<T>.NativeFieldInfoPtr_method), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000572 RID: 1394
			private static readonly IntPtr NativeFieldInfoPtr_c;

			// Token: 0x04000573 RID: 1395
			private static readonly IntPtr NativeFieldInfoPtr_method;

			// Token: 0x04000574 RID: 1396
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000575 RID: 1397
			private static readonly IntPtr NativeMethodInfoPtr__CreateMethodCall_b__0_Internal_Object_T_Il2CppReferenceArray_1_Object_0;

			// Token: 0x04000576 RID: 1398
			private static readonly IntPtr NativeMethodInfoPtr__CreateMethodCall_b__1_Internal_Object_T_Il2CppReferenceArray_1_Object_0;
		}

		// Token: 0x02000089 RID: 137
		[ObfuscatedName("Newtonsoft.Json.Utilities.LateBoundReflectionDelegateFactory/<>c__DisplayClass5_0`1")]
		public sealed class __c__DisplayClass5_0<T> : Object
		{
			// Token: 0x060006D5 RID: 1749 RVA: 0x000260DC File Offset: 0x000242DC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass5_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006D6 RID: 1750 RVA: 0x00026128 File Offset: 0x00024328
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885861, XrefRangeEnd = 885863, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _CreateDefaultConstructor_b__0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeMethodInfoPtr__CreateDefaultConstructor_b__0_Internal_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x060006D7 RID: 1751 RVA: 0x00026178 File Offset: 0x00024378
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885863, XrefRangeEnd = 885865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe T _CreateDefaultConstructor_b__1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeMethodInfoPtr__CreateDefaultConstructor_b__1_Internal_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
			}

			// Token: 0x060006D8 RID: 1752 RVA: 0x000261C8 File Offset: 0x000243C8
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass5_0()
			{
				Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, "<>c__DisplayClass5_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>>.NativeClassPtr);
				LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeFieldInfoPtr_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>>.NativeClassPtr, "type");
				LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeFieldInfoPtr_constructorInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>>.NativeClassPtr, "constructorInfo");
				LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>>.NativeClassPtr, 100664151);
				LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeMethodInfoPtr__CreateDefaultConstructor_b__0_Internal_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>>.NativeClassPtr, 100664152);
				LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeMethodInfoPtr__CreateDefaultConstructor_b__1_Internal_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>>.NativeClassPtr, 100664153);
			}

			// Token: 0x060006D9 RID: 1753 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__DisplayClass5_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001ED RID: 493
			// (get) Token: 0x060006DA RID: 1754 RVA: 0x00026294 File Offset: 0x00024494
			// (set) Token: 0x060006DB RID: 1755 RVA: 0x000262C8 File Offset: 0x000244C8
			public unsafe Type type
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeFieldInfoPtr_type);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeFieldInfoPtr_type), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EE RID: 494
			// (get) Token: 0x060006DC RID: 1756 RVA: 0x000262F0 File Offset: 0x000244F0
			// (set) Token: 0x060006DD RID: 1757 RVA: 0x00026324 File Offset: 0x00024524
			public unsafe ConstructorInfo constructorInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeFieldInfoPtr_constructorInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConstructorInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass5_0<T>.NativeFieldInfoPtr_constructorInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000577 RID: 1399
			private static readonly IntPtr NativeFieldInfoPtr_type;

			// Token: 0x04000578 RID: 1400
			private static readonly IntPtr NativeFieldInfoPtr_constructorInfo;

			// Token: 0x04000579 RID: 1401
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400057A RID: 1402
			private static readonly IntPtr NativeMethodInfoPtr__CreateDefaultConstructor_b__0_Internal_T_0;

			// Token: 0x0400057B RID: 1403
			private static readonly IntPtr NativeMethodInfoPtr__CreateDefaultConstructor_b__1_Internal_T_0;
		}

		// Token: 0x0200008A RID: 138
		[ObfuscatedName("Newtonsoft.Json.Utilities.LateBoundReflectionDelegateFactory/<>c__DisplayClass6_0`1")]
		public sealed class __c__DisplayClass6_0<T> : Object
		{
			// Token: 0x060006DE RID: 1758 RVA: 0x0002634C File Offset: 0x0002454C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass6_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006DF RID: 1759 RVA: 0x00026398 File Offset: 0x00024598
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 885865, XrefRangeEnd = 885866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _CreateGet_b__0(T o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = o;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref o;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>.NativeMethodInfoPtr__CreateGet_b__0_Internal_Object_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr2;
					return (intPtr4 != 0) ? Il2CppObjectPool.Get<Object>(intPtr4) : null;
				}
			}

			// Token: 0x060006E0 RID: 1760 RVA: 0x00026444 File Offset: 0x00024644
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass6_0()
			{
				Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, "<>c__DisplayClass6_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>>.NativeClassPtr);
				LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>.NativeFieldInfoPtr_propertyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>>.NativeClassPtr, "propertyInfo");
				LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>>.NativeClassPtr, 100664154);
				LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>.NativeMethodInfoPtr__CreateGet_b__0_Internal_Object_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>>.NativeClassPtr, 100664155);
			}

			// Token: 0x060006E1 RID: 1761 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__DisplayClass6_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001EF RID: 495
			// (get) Token: 0x060006E2 RID: 1762 RVA: 0x000264E8 File Offset: 0x000246E8
			// (set) Token: 0x060006E3 RID: 1763 RVA: 0x0002651C File Offset: 0x0002471C
			public unsafe PropertyInfo propertyInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>.NativeFieldInfoPtr_propertyInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass6_0<T>.NativeFieldInfoPtr_propertyInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400057C RID: 1404
			private static readonly IntPtr NativeFieldInfoPtr_propertyInfo;

			// Token: 0x0400057D RID: 1405
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400057E RID: 1406
			private static readonly IntPtr NativeMethodInfoPtr__CreateGet_b__0_Internal_Object_T_0;
		}

		// Token: 0x0200008B RID: 139
		[ObfuscatedName("Newtonsoft.Json.Utilities.LateBoundReflectionDelegateFactory/<>c__DisplayClass7_0`1")]
		public sealed class __c__DisplayClass7_0<T> : Object
		{
			// Token: 0x060006E4 RID: 1764 RVA: 0x00026544 File Offset: 0x00024744
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass7_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006E5 RID: 1765 RVA: 0x00026590 File Offset: 0x00024790
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object _CreateGet_b__0(T o)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = o;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref o;
					}
					ptr2 = intPtr;
					IntPtr intPtr3;
					IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>.NativeMethodInfoPtr__CreateGet_b__0_Internal_Object_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
					Il2CppException.RaiseExceptionIfNecessary(intPtr3);
					IntPtr intPtr4 = intPtr2;
					return (intPtr4 != 0) ? Il2CppObjectPool.Get<Object>(intPtr4) : null;
				}
			}

			// Token: 0x060006E6 RID: 1766 RVA: 0x0002663C File Offset: 0x0002483C
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass7_0()
			{
				Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, "<>c__DisplayClass7_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>>.NativeClassPtr);
				LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>.NativeFieldInfoPtr_fieldInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>>.NativeClassPtr, "fieldInfo");
				LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>>.NativeClassPtr, 100664156);
				LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>.NativeMethodInfoPtr__CreateGet_b__0_Internal_Object_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>>.NativeClassPtr, 100664157);
			}

			// Token: 0x060006E7 RID: 1767 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__DisplayClass7_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001F0 RID: 496
			// (get) Token: 0x060006E8 RID: 1768 RVA: 0x000266E0 File Offset: 0x000248E0
			// (set) Token: 0x060006E9 RID: 1769 RVA: 0x00026714 File Offset: 0x00024914
			public unsafe FieldInfo fieldInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>.NativeFieldInfoPtr_fieldInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass7_0<T>.NativeFieldInfoPtr_fieldInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400057F RID: 1407
			private static readonly IntPtr NativeFieldInfoPtr_fieldInfo;

			// Token: 0x04000580 RID: 1408
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000581 RID: 1409
			private static readonly IntPtr NativeMethodInfoPtr__CreateGet_b__0_Internal_Object_T_0;
		}

		// Token: 0x0200008C RID: 140
		[ObfuscatedName("Newtonsoft.Json.Utilities.LateBoundReflectionDelegateFactory/<>c__DisplayClass8_0`1")]
		public sealed class __c__DisplayClass8_0<T> : Object
		{
			// Token: 0x060006EA RID: 1770 RVA: 0x0002673C File Offset: 0x0002493C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass8_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006EB RID: 1771 RVA: 0x00026788 File Offset: 0x00024988
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _CreateSet_b__0(T o, Object v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = o;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref o;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>.NativeMethodInfoPtr__CreateSet_b__0_Internal_Void_T_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x060006EC RID: 1772 RVA: 0x00026838 File Offset: 0x00024A38
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass8_0()
			{
				Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, "<>c__DisplayClass8_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>>.NativeClassPtr);
				LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>.NativeFieldInfoPtr_fieldInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>>.NativeClassPtr, "fieldInfo");
				LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>>.NativeClassPtr, 100664158);
				LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>.NativeMethodInfoPtr__CreateSet_b__0_Internal_Void_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>>.NativeClassPtr, 100664159);
			}

			// Token: 0x060006ED RID: 1773 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__DisplayClass8_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001F1 RID: 497
			// (get) Token: 0x060006EE RID: 1774 RVA: 0x000268DC File Offset: 0x00024ADC
			// (set) Token: 0x060006EF RID: 1775 RVA: 0x00026910 File Offset: 0x00024B10
			public unsafe FieldInfo fieldInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>.NativeFieldInfoPtr_fieldInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<FieldInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass8_0<T>.NativeFieldInfoPtr_fieldInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000582 RID: 1410
			private static readonly IntPtr NativeFieldInfoPtr_fieldInfo;

			// Token: 0x04000583 RID: 1411
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000584 RID: 1412
			private static readonly IntPtr NativeMethodInfoPtr__CreateSet_b__0_Internal_Void_T_Object_0;
		}

		// Token: 0x0200008D RID: 141
		[ObfuscatedName("Newtonsoft.Json.Utilities.LateBoundReflectionDelegateFactory/<>c__DisplayClass9_0`1")]
		public sealed class __c__DisplayClass9_0<T> : Object
		{
			// Token: 0x060006F0 RID: 1776 RVA: 0x00026938 File Offset: 0x00024B38
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe __c__DisplayClass9_0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060006F1 RID: 1777 RVA: 0x00026984 File Offset: 0x00024B84
			[CallerCount(0)]
			public unsafe void _CreateSet_b__0(T o, Object v)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = o;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref o;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(v);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>.NativeMethodInfoPtr__CreateSet_b__0_Internal_Void_T_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}

			// Token: 0x060006F2 RID: 1778 RVA: 0x00026A34 File Offset: 0x00024C34
			// Note: this type is marked as 'beforefieldinit'.
			static __c__DisplayClass9_0()
			{
				Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr, "<>c__DisplayClass9_0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>>.NativeClassPtr);
				LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>.NativeFieldInfoPtr_propertyInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>>.NativeClassPtr, "propertyInfo");
				LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>>.NativeClassPtr, 100664160);
				LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>.NativeMethodInfoPtr__CreateSet_b__0_Internal_Void_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>>.NativeClassPtr, 100664161);
			}

			// Token: 0x060006F3 RID: 1779 RVA: 0x00002B3B File Offset: 0x00000D3B
			public __c__DisplayClass9_0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001F2 RID: 498
			// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00026AD8 File Offset: 0x00024CD8
			// (set) Token: 0x060006F5 RID: 1781 RVA: 0x00026B0C File Offset: 0x00024D0C
			public unsafe PropertyInfo propertyInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>.NativeFieldInfoPtr_propertyInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PropertyInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(LateBoundReflectionDelegateFactory.__c__DisplayClass9_0<T>.NativeFieldInfoPtr_propertyInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000585 RID: 1413
			private static readonly IntPtr NativeFieldInfoPtr_propertyInfo;

			// Token: 0x04000586 RID: 1414
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000587 RID: 1415
			private static readonly IntPtr NativeMethodInfoPtr__CreateSet_b__0_Internal_Void_T_Object_0;
		}

		// Token: 0x0200008E RID: 142
		private sealed class MethodInfoStoreGeneric_CreateMethodCall_Public_Virtual_MethodCall_2_T_Object_MethodBase_0<T>
		{
			// Token: 0x04000588 RID: 1416
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateMethodCall_Public_Virtual_MethodCall_2_T_Object_MethodBase_0, Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200008F RID: 143
		private sealed class MethodInfoStoreGeneric_CreateDefaultConstructor_Public_Virtual_Func_1_T_Type_0<T>
		{
			// Token: 0x04000589 RID: 1417
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateDefaultConstructor_Public_Virtual_Func_1_T_Type_0, Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000090 RID: 144
		private sealed class MethodInfoStoreGeneric_CreateGet_Public_Virtual_Func_2_T_Object_PropertyInfo_0<T>
		{
			// Token: 0x0400058A RID: 1418
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Virtual_Func_2_T_Object_PropertyInfo_0, Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000091 RID: 145
		private sealed class MethodInfoStoreGeneric_CreateGet_Public_Virtual_Func_2_T_Object_FieldInfo_0<T>
		{
			// Token: 0x0400058B RID: 1419
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateGet_Public_Virtual_Func_2_T_Object_FieldInfo_0, Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000092 RID: 146
		private sealed class MethodInfoStoreGeneric_CreateSet_Public_Virtual_Action_2_T_Object_FieldInfo_0<T>
		{
			// Token: 0x0400058C RID: 1420
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Virtual_Action_2_T_Object_FieldInfo_0, Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000093 RID: 147
		private sealed class MethodInfoStoreGeneric_CreateSet_Public_Virtual_Action_2_T_Object_PropertyInfo_0<T>
		{
			// Token: 0x0400058D RID: 1421
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(LateBoundReflectionDelegateFactory.NativeMethodInfoPtr_CreateSet_Public_Virtual_Action_2_T_Object_PropertyInfo_0, Il2CppClassPointerStore<LateBoundReflectionDelegateFactory>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
