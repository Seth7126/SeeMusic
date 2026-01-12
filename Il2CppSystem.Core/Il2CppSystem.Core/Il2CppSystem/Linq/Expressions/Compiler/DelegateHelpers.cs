using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Dynamic;

namespace Il2CppSystem.Linq.Expressions.Compiler
{
	// Token: 0x020002FD RID: 765
	public static class DelegateHelpers : Object
	{
		// Token: 0x06001907 RID: 6407 RVA: 0x0008BF24 File Offset: 0x0008A124
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 871371, RefRangeEnd = 871374, XrefRangeStart = 871354, XrefRangeEnd = 871371, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static DelegateHelpers.TypeInfo NextTypeInfo(Type initialArg, DelegateHelpers.TypeInfo curTypeInfo)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(initialArg);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(curTypeInfo);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_NextTypeInfo_Private_Static_TypeInfo_Type_TypeInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DelegateHelpers.TypeInfo>(intPtr3) : null;
		}

		// Token: 0x06001908 RID: 6408 RVA: 0x0008BF9C File Offset: 0x0008A19C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871374, XrefRangeEnd = 871411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type TryMakeVBStyledCallSite(Il2CppReferenceArray<Type> types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_TryMakeVBStyledCallSite_Private_Static_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x06001909 RID: 6409 RVA: 0x0008BFFC File Offset: 0x0008A1FC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 871426, RefRangeEnd = 871427, XrefRangeStart = 871411, XrefRangeEnd = 871426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type MakeNewDelegate(Il2CppReferenceArray<Type> types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_MakeNewDelegate_Internal_Static_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x0008C05C File Offset: 0x0008A25C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 871481, RefRangeEnd = 871483, XrefRangeStart = 871427, XrefRangeEnd = 871481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetFuncType(Il2CppReferenceArray<Type> types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_GetFuncType_Internal_Static_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600190B RID: 6411 RVA: 0x0008C0BC File Offset: 0x0008A2BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 871539, RefRangeEnd = 871540, XrefRangeStart = 871483, XrefRangeEnd = 871539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetActionType(Il2CppReferenceArray<Type> types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_GetActionType_Internal_Static_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x0008C11C File Offset: 0x0008A31C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 871596, RefRangeEnd = 871597, XrefRangeStart = 871540, XrefRangeEnd = 871596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type MakeDeferredSiteDelegate(Il2CppReferenceArray<DynamicMetaObject> args, Type returnType)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(args);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(returnType);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_MakeDeferredSiteDelegate_Internal_Static_Type_Il2CppReferenceArray_1_DynamicMetaObject_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x0008C194 File Offset: 0x0008A394
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871597, XrefRangeEnd = 871600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsByRef(DynamicMetaObject mo)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mo);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_IsByRef_Private_Static_Boolean_DynamicMetaObject_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x0008C1EC File Offset: 0x0008A3EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871600, XrefRangeEnd = 871606, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type MakeNewCustomDelegate(Il2CppReferenceArray<Type> types)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(types);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.NativeMethodInfoPtr_MakeNewCustomDelegate_Private_Static_Type_Il2CppReferenceArray_1_Type_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
			}
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x0008C24C File Offset: 0x0008A44C
		// Note: this type is marked as 'beforefieldinit'.
		static DelegateHelpers()
		{
			Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Core.dll", "System.Linq.Expressions.Compiler", "DelegateHelpers");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr);
			DelegateHelpers.NativeFieldInfoPtr__DelegateCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "_DelegateCache");
			DelegateHelpers.NativeMethodInfoPtr_NextTypeInfo_Private_Static_TypeInfo_Type_TypeInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666357);
			DelegateHelpers.NativeMethodInfoPtr_TryMakeVBStyledCallSite_Private_Static_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666358);
			DelegateHelpers.NativeMethodInfoPtr_MakeNewDelegate_Internal_Static_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666359);
			DelegateHelpers.NativeMethodInfoPtr_GetFuncType_Internal_Static_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666360);
			DelegateHelpers.NativeMethodInfoPtr_GetActionType_Internal_Static_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666361);
			DelegateHelpers.NativeMethodInfoPtr_MakeDeferredSiteDelegate_Internal_Static_Type_Il2CppReferenceArray_1_DynamicMetaObject_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666362);
			DelegateHelpers.NativeMethodInfoPtr_IsByRef_Private_Static_Boolean_DynamicMetaObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666363);
			DelegateHelpers.NativeMethodInfoPtr_MakeNewCustomDelegate_Private_Static_Type_Il2CppReferenceArray_1_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, 100666364);
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x00002075 File Offset: 0x00000275
		public DelegateHelpers(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x0008C330 File Offset: 0x0008A530
		// (set) Token: 0x06001912 RID: 6418 RVA: 0x0008C35B File Offset: 0x0008A55B
		public unsafe static DelegateHelpers.TypeInfo _DelegateCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DelegateHelpers.NativeFieldInfoPtr__DelegateCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DelegateHelpers.TypeInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DelegateHelpers.NativeFieldInfoPtr__DelegateCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040010DB RID: 4315
		private static readonly IntPtr NativeFieldInfoPtr__DelegateCache;

		// Token: 0x040010DC RID: 4316
		private static readonly IntPtr NativeMethodInfoPtr_NextTypeInfo_Private_Static_TypeInfo_Type_TypeInfo_0;

		// Token: 0x040010DD RID: 4317
		private static readonly IntPtr NativeMethodInfoPtr_TryMakeVBStyledCallSite_Private_Static_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040010DE RID: 4318
		private static readonly IntPtr NativeMethodInfoPtr_MakeNewDelegate_Internal_Static_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040010DF RID: 4319
		private static readonly IntPtr NativeMethodInfoPtr_GetFuncType_Internal_Static_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040010E0 RID: 4320
		private static readonly IntPtr NativeMethodInfoPtr_GetActionType_Internal_Static_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x040010E1 RID: 4321
		private static readonly IntPtr NativeMethodInfoPtr_MakeDeferredSiteDelegate_Internal_Static_Type_Il2CppReferenceArray_1_DynamicMetaObject_Type_0;

		// Token: 0x040010E2 RID: 4322
		private static readonly IntPtr NativeMethodInfoPtr_IsByRef_Private_Static_Boolean_DynamicMetaObject_0;

		// Token: 0x040010E3 RID: 4323
		private static readonly IntPtr NativeMethodInfoPtr_MakeNewCustomDelegate_Private_Static_Type_Il2CppReferenceArray_1_Type_0;

		// Token: 0x020002FE RID: 766
		public class TypeInfo : Object
		{
			// Token: 0x06001913 RID: 6419 RVA: 0x0008C370 File Offset: 0x0008A570
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TypeInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.TypeInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.TypeInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001914 RID: 6420 RVA: 0x0008C3BC File Offset: 0x0008A5BC
			// Note: this type is marked as 'beforefieldinit'.
			static TypeInfo()
			{
				Il2CppClassPointerStore<DelegateHelpers.TypeInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "TypeInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DelegateHelpers.TypeInfo>.NativeClassPtr);
				DelegateHelpers.TypeInfo.NativeFieldInfoPtr_DelegateType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateHelpers.TypeInfo>.NativeClassPtr, "DelegateType");
				DelegateHelpers.TypeInfo.NativeFieldInfoPtr_TypeChain = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DelegateHelpers.TypeInfo>.NativeClassPtr, "TypeChain");
				DelegateHelpers.TypeInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.TypeInfo>.NativeClassPtr, 100666366);
			}

			// Token: 0x06001915 RID: 6421 RVA: 0x00002075 File Offset: 0x00000275
			public TypeInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000658 RID: 1624
			// (get) Token: 0x06001916 RID: 6422 RVA: 0x0008C424 File Offset: 0x0008A624
			// (set) Token: 0x06001917 RID: 6423 RVA: 0x0008C458 File Offset: 0x0008A658
			public unsafe Type DelegateType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateHelpers.TypeInfo.NativeFieldInfoPtr_DelegateType);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateHelpers.TypeInfo.NativeFieldInfoPtr_DelegateType), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000659 RID: 1625
			// (get) Token: 0x06001918 RID: 6424 RVA: 0x0008C480 File Offset: 0x0008A680
			// (set) Token: 0x06001919 RID: 6425 RVA: 0x0008C4B4 File Offset: 0x0008A6B4
			public unsafe Dictionary<Type, DelegateHelpers.TypeInfo> TypeChain
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateHelpers.TypeInfo.NativeFieldInfoPtr_TypeChain);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<Type, DelegateHelpers.TypeInfo>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DelegateHelpers.TypeInfo.NativeFieldInfoPtr_TypeChain), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040010E4 RID: 4324
			private static readonly IntPtr NativeFieldInfoPtr_DelegateType;

			// Token: 0x040010E5 RID: 4325
			private static readonly IntPtr NativeFieldInfoPtr_TypeChain;

			// Token: 0x040010E6 RID: 4326
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020002FF RID: 767
		public sealed class VBCallSiteDelegate0<T> : MulticastDelegate
		{
			// Token: 0x0600191A RID: 6426 RVA: 0x0008C4DC File Offset: 0x0008A6DC
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 871282, RefRangeEnd = 871292, XrefRangeStart = 871270, XrefRangeEnd = 871282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBCallSiteDelegate0(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate0<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate0<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600191B RID: 6427 RVA: 0x0008C554 File Offset: 0x0008A754
			[CallerCount(0)]
			public unsafe Object Invoke(T callSite, Object instance)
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
						T t = callSite;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref callSite;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate0<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				IntPtr intPtr4 = intPtr2;
				return (intPtr4 != 0) ? Il2CppObjectPool.Get<Object>(intPtr4) : null;
			}

			// Token: 0x0600191C RID: 6428 RVA: 0x0008C618 File Offset: 0x0008A818
			// Note: this type is marked as 'beforefieldinit'.
			static VBCallSiteDelegate0()
			{
				Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate0<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "VBCallSiteDelegate0`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DelegateHelpers.VBCallSiteDelegate0<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate0<T>>.NativeClassPtr, 100666367);
				DelegateHelpers.VBCallSiteDelegate0<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate0<T>>.NativeClassPtr, 100666368);
			}

			// Token: 0x0600191D RID: 6429 RVA: 0x000032D6 File Offset: 0x000014D6
			public VBCallSiteDelegate0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600191E RID: 6430 RVA: 0x0008C69C File Offset: 0x0008A89C
			public static implicit operator DelegateHelpers.VBCallSiteDelegate0<T>(Func<T, Object, Object> A_0)
			{
				return DelegateSupport.ConvertDelegate<DelegateHelpers.VBCallSiteDelegate0<T>>(A_0);
			}

			// Token: 0x0600191F RID: 6431 RVA: 0x0008C6A4 File Offset: 0x0008A8A4
			public static DelegateHelpers.VBCallSiteDelegate0<T>operator +(DelegateHelpers.VBCallSiteDelegate0<T> A_0, DelegateHelpers.VBCallSiteDelegate0<T> A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<DelegateHelpers.VBCallSiteDelegate0<T>>();
			}

			// Token: 0x06001920 RID: 6432 RVA: 0x0008C6B2 File Offset: 0x0008A8B2
			public static DelegateHelpers.VBCallSiteDelegate0<T>operator -(DelegateHelpers.VBCallSiteDelegate0<T> A_0, DelegateHelpers.VBCallSiteDelegate0<T> A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<DelegateHelpers.VBCallSiteDelegate0<T>>();
				}
				return delegate2;
			}

			// Token: 0x040010E7 RID: 4327
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010E8 RID: 4328
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_0;
		}

		// Token: 0x02000300 RID: 768
		public sealed class VBCallSiteDelegate1<T> : MulticastDelegate
		{
			// Token: 0x06001921 RID: 6433 RVA: 0x0008C6C4 File Offset: 0x0008A8C4
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 871304, RefRangeEnd = 871306, XrefRangeStart = 871292, XrefRangeEnd = 871304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBCallSiteDelegate1(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate1<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate1<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001922 RID: 6434 RVA: 0x0008C73C File Offset: 0x0008A93C
			[CallerCount(0)]
			public unsafe Object Invoke(T callSite, Object instance, ref Object arg1)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = callSite;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref callSite;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr3 = &intPtr2;
				IntPtr intPtr4;
				IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate1<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
				Il2CppException.RaiseExceptionIfNecessary(intPtr4);
				IntPtr intPtr5 = intPtr2;
				arg1 = ((intPtr5 == 0) ? null : new Object(intPtr5));
				IntPtr intPtr6 = intPtr3;
				return (intPtr6 != 0) ? Il2CppObjectPool.Get<Object>(intPtr6) : null;
			}

			// Token: 0x06001923 RID: 6435 RVA: 0x0008C838 File Offset: 0x0008AA38
			// Note: this type is marked as 'beforefieldinit'.
			static VBCallSiteDelegate1()
			{
				Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate1<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "VBCallSiteDelegate1`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DelegateHelpers.VBCallSiteDelegate1<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate1<T>>.NativeClassPtr, 100666369);
				DelegateHelpers.VBCallSiteDelegate1<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate1<T>>.NativeClassPtr, 100666370);
			}

			// Token: 0x06001924 RID: 6436 RVA: 0x000032D6 File Offset: 0x000014D6
			public VBCallSiteDelegate1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040010E9 RID: 4329
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010EA RID: 4330
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_0;
		}

		// Token: 0x02000301 RID: 769
		public sealed class VBCallSiteDelegate2<T> : MulticastDelegate
		{
			// Token: 0x06001925 RID: 6437 RVA: 0x0008C8BC File Offset: 0x0008AABC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871306, XrefRangeEnd = 871318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBCallSiteDelegate2(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate2<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate2<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001926 RID: 6438 RVA: 0x0008C934 File Offset: 0x0008AB34
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 560413, RefRangeEnd = 560416, XrefRangeStart = 560413, XrefRangeEnd = 560416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Object Invoke(T callSite, Object instance, ref Object arg1, ref Object arg2)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = callSite;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref callSite;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr3 = &intPtr2;
				ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr(arg2);
				ptr4 = &intPtr3;
				IntPtr intPtr5;
				IntPtr intPtr4 = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate2<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr5);
				Il2CppException.RaiseExceptionIfNecessary(intPtr5);
				IntPtr intPtr6 = intPtr2;
				arg1 = ((intPtr6 == 0) ? null : new Object(intPtr6));
				IntPtr intPtr7 = intPtr3;
				arg2 = ((intPtr7 == 0) ? null : new Object(intPtr7));
				IntPtr intPtr8 = intPtr4;
				return (intPtr8 != 0) ? Il2CppObjectPool.Get<Object>(intPtr8) : null;
			}

			// Token: 0x06001927 RID: 6439 RVA: 0x0008CA68 File Offset: 0x0008AC68
			// Note: this type is marked as 'beforefieldinit'.
			static VBCallSiteDelegate2()
			{
				Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate2<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "VBCallSiteDelegate2`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DelegateHelpers.VBCallSiteDelegate2<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate2<T>>.NativeClassPtr, 100666371);
				DelegateHelpers.VBCallSiteDelegate2<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate2<T>>.NativeClassPtr, 100666372);
			}

			// Token: 0x06001928 RID: 6440 RVA: 0x000032D6 File Offset: 0x000014D6
			public VBCallSiteDelegate2(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040010EB RID: 4331
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010EC RID: 4332
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_0;
		}

		// Token: 0x02000302 RID: 770
		public sealed class VBCallSiteDelegate3<T> : MulticastDelegate
		{
			// Token: 0x06001929 RID: 6441 RVA: 0x0008CAEC File Offset: 0x0008ACEC
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 605792, RefRangeEnd = 605794, XrefRangeStart = 605792, XrefRangeEnd = 605794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBCallSiteDelegate3(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate3<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate3<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600192A RID: 6442 RVA: 0x0008CB64 File Offset: 0x0008AD64
			[CallerCount(0)]
			public unsafe Object Invoke(T callSite, Object instance, ref Object arg1, ref Object arg2, ref Object arg3)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = callSite;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref callSite;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr3 = &intPtr2;
				ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr(arg2);
				ptr4 = &intPtr3;
				ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(arg3);
				ptr5 = &intPtr4;
				IntPtr intPtr6;
				IntPtr intPtr5 = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate3<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr6);
				Il2CppException.RaiseExceptionIfNecessary(intPtr6);
				IntPtr intPtr7 = intPtr2;
				arg1 = ((intPtr7 == 0) ? null : new Object(intPtr7));
				IntPtr intPtr8 = intPtr3;
				arg2 = ((intPtr8 == 0) ? null : new Object(intPtr8));
				IntPtr intPtr9 = intPtr4;
				arg3 = ((intPtr9 == 0) ? null : new Object(intPtr9));
				IntPtr intPtr10 = intPtr5;
				return (intPtr10 != 0) ? Il2CppObjectPool.Get<Object>(intPtr10) : null;
			}

			// Token: 0x0600192B RID: 6443 RVA: 0x0008CCD0 File Offset: 0x0008AED0
			// Note: this type is marked as 'beforefieldinit'.
			static VBCallSiteDelegate3()
			{
				Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate3<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "VBCallSiteDelegate3`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DelegateHelpers.VBCallSiteDelegate3<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate3<T>>.NativeClassPtr, 100666373);
				DelegateHelpers.VBCallSiteDelegate3<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate3<T>>.NativeClassPtr, 100666374);
			}

			// Token: 0x0600192C RID: 6444 RVA: 0x000032D6 File Offset: 0x000014D6
			public VBCallSiteDelegate3(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040010ED RID: 4333
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010EE RID: 4334
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_0;
		}

		// Token: 0x02000303 RID: 771
		public sealed class VBCallSiteDelegate4<T> : MulticastDelegate
		{
			// Token: 0x0600192D RID: 6445 RVA: 0x0008CD54 File Offset: 0x0008AF54
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871318, XrefRangeEnd = 871330, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBCallSiteDelegate4(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate4<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate4<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600192E RID: 6446 RVA: 0x0008CDCC File Offset: 0x0008AFCC
			[CallerCount(0)]
			public unsafe Object Invoke(T callSite, Object instance, ref Object arg1, ref Object arg2, ref Object arg3, ref Object arg4)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = callSite;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref callSite;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr3 = &intPtr2;
				ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr(arg2);
				ptr4 = &intPtr3;
				ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(arg3);
				ptr5 = &intPtr4;
				ref IntPtr ptr6 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr5 = IL2CPP.Il2CppObjectBaseToPtr(arg4);
				ptr6 = &intPtr5;
				IntPtr intPtr7;
				IntPtr intPtr6 = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate4<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr7);
				Il2CppException.RaiseExceptionIfNecessary(intPtr7);
				IntPtr intPtr8 = intPtr2;
				arg1 = ((intPtr8 == 0) ? null : new Object(intPtr8));
				IntPtr intPtr9 = intPtr3;
				arg2 = ((intPtr9 == 0) ? null : new Object(intPtr9));
				IntPtr intPtr10 = intPtr4;
				arg3 = ((intPtr10 == 0) ? null : new Object(intPtr10));
				IntPtr intPtr11 = intPtr5;
				arg4 = ((intPtr11 == 0) ? null : new Object(intPtr11));
				IntPtr intPtr12 = intPtr6;
				return (intPtr12 != 0) ? Il2CppObjectPool.Get<Object>(intPtr12) : null;
			}

			// Token: 0x0600192F RID: 6447 RVA: 0x0008CF70 File Offset: 0x0008B170
			// Note: this type is marked as 'beforefieldinit'.
			static VBCallSiteDelegate4()
			{
				Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate4<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "VBCallSiteDelegate4`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DelegateHelpers.VBCallSiteDelegate4<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate4<T>>.NativeClassPtr, 100666375);
				DelegateHelpers.VBCallSiteDelegate4<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate4<T>>.NativeClassPtr, 100666376);
			}

			// Token: 0x06001930 RID: 6448 RVA: 0x000032D6 File Offset: 0x000014D6
			public VBCallSiteDelegate4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040010EF RID: 4335
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010F0 RID: 4336
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_0;
		}

		// Token: 0x02000304 RID: 772
		public sealed class VBCallSiteDelegate5<T> : MulticastDelegate
		{
			// Token: 0x06001931 RID: 6449 RVA: 0x0008CFF4 File Offset: 0x0008B1F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871330, XrefRangeEnd = 871342, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBCallSiteDelegate5(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate5<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate5<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001932 RID: 6450 RVA: 0x0008D06C File Offset: 0x0008B26C
			[CallerCount(0)]
			public unsafe Object Invoke(T callSite, Object instance, ref Object arg1, ref Object arg2, ref Object arg3, ref Object arg4, ref Object arg5)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = callSite;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref callSite;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr3 = &intPtr2;
				ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr(arg2);
				ptr4 = &intPtr3;
				ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(arg3);
				ptr5 = &intPtr4;
				ref IntPtr ptr6 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr5 = IL2CPP.Il2CppObjectBaseToPtr(arg4);
				ptr6 = &intPtr5;
				ref IntPtr ptr7 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr6 = IL2CPP.Il2CppObjectBaseToPtr(arg5);
				ptr7 = &intPtr6;
				IntPtr intPtr8;
				IntPtr intPtr7 = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate5<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr8);
				Il2CppException.RaiseExceptionIfNecessary(intPtr8);
				IntPtr intPtr9 = intPtr2;
				arg1 = ((intPtr9 == 0) ? null : new Object(intPtr9));
				IntPtr intPtr10 = intPtr3;
				arg2 = ((intPtr10 == 0) ? null : new Object(intPtr10));
				IntPtr intPtr11 = intPtr4;
				arg3 = ((intPtr11 == 0) ? null : new Object(intPtr11));
				IntPtr intPtr12 = intPtr5;
				arg4 = ((intPtr12 == 0) ? null : new Object(intPtr12));
				IntPtr intPtr13 = intPtr6;
				arg5 = ((intPtr13 == 0) ? null : new Object(intPtr13));
				IntPtr intPtr14 = intPtr7;
				return (intPtr14 != 0) ? Il2CppObjectPool.Get<Object>(intPtr14) : null;
			}

			// Token: 0x06001933 RID: 6451 RVA: 0x0008D248 File Offset: 0x0008B448
			// Note: this type is marked as 'beforefieldinit'.
			static VBCallSiteDelegate5()
			{
				Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate5<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "VBCallSiteDelegate5`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DelegateHelpers.VBCallSiteDelegate5<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate5<T>>.NativeClassPtr, 100666377);
				DelegateHelpers.VBCallSiteDelegate5<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate5<T>>.NativeClassPtr, 100666378);
			}

			// Token: 0x06001934 RID: 6452 RVA: 0x000032D6 File Offset: 0x000014D6
			public VBCallSiteDelegate5(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040010F1 RID: 4337
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010F2 RID: 4338
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0;
		}

		// Token: 0x02000305 RID: 773
		public sealed class VBCallSiteDelegate6<T> : MulticastDelegate
		{
			// Token: 0x06001935 RID: 6453 RVA: 0x0008D2CC File Offset: 0x0008B4CC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 871342, XrefRangeEnd = 871354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBCallSiteDelegate6(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate6<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate6<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001936 RID: 6454 RVA: 0x0008D344 File Offset: 0x0008B544
			[CallerCount(0)]
			public unsafe Object Invoke(T callSite, Object instance, ref Object arg1, ref Object arg2, ref Object arg3, ref Object arg4, ref Object arg5, ref Object arg6)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = callSite;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref callSite;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr3 = &intPtr2;
				ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr(arg2);
				ptr4 = &intPtr3;
				ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(arg3);
				ptr5 = &intPtr4;
				ref IntPtr ptr6 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr5 = IL2CPP.Il2CppObjectBaseToPtr(arg4);
				ptr6 = &intPtr5;
				ref IntPtr ptr7 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr6 = IL2CPP.Il2CppObjectBaseToPtr(arg5);
				ptr7 = &intPtr6;
				ref IntPtr ptr8 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr7 = IL2CPP.Il2CppObjectBaseToPtr(arg6);
				ptr8 = &intPtr7;
				IntPtr intPtr9;
				IntPtr intPtr8 = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate6<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr9);
				Il2CppException.RaiseExceptionIfNecessary(intPtr9);
				IntPtr intPtr10 = intPtr2;
				arg1 = ((intPtr10 == 0) ? null : new Object(intPtr10));
				IntPtr intPtr11 = intPtr3;
				arg2 = ((intPtr11 == 0) ? null : new Object(intPtr11));
				IntPtr intPtr12 = intPtr4;
				arg3 = ((intPtr12 == 0) ? null : new Object(intPtr12));
				IntPtr intPtr13 = intPtr5;
				arg4 = ((intPtr13 == 0) ? null : new Object(intPtr13));
				IntPtr intPtr14 = intPtr6;
				arg5 = ((intPtr14 == 0) ? null : new Object(intPtr14));
				IntPtr intPtr15 = intPtr7;
				arg6 = ((intPtr15 == 0) ? null : new Object(intPtr15));
				IntPtr intPtr16 = intPtr8;
				return (intPtr16 != 0) ? Il2CppObjectPool.Get<Object>(intPtr16) : null;
			}

			// Token: 0x06001937 RID: 6455 RVA: 0x0008D558 File Offset: 0x0008B758
			// Note: this type is marked as 'beforefieldinit'.
			static VBCallSiteDelegate6()
			{
				Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate6<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "VBCallSiteDelegate6`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DelegateHelpers.VBCallSiteDelegate6<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate6<T>>.NativeClassPtr, 100666379);
				DelegateHelpers.VBCallSiteDelegate6<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate6<T>>.NativeClassPtr, 100666380);
			}

			// Token: 0x06001938 RID: 6456 RVA: 0x000032D6 File Offset: 0x000014D6
			public VBCallSiteDelegate6(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040010F3 RID: 4339
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010F4 RID: 4340
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0;
		}

		// Token: 0x02000306 RID: 774
		public sealed class VBCallSiteDelegate7<T> : MulticastDelegate
		{
			// Token: 0x06001939 RID: 6457 RVA: 0x0008D5DC File Offset: 0x0008B7DC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe VBCallSiteDelegate7(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate7<T>>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate7<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600193A RID: 6458 RVA: 0x0008D654 File Offset: 0x0008B854
			[CallerCount(0)]
			public unsafe Object Invoke(T callSite, Object instance, ref Object arg1, ref Object arg2, ref Object arg3, ref Object arg4, ref Object arg5, ref Object arg6, ref Object arg7)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)9) * (UIntPtr)sizeof(IntPtr)];
					ref IntPtr ptr2 = ref *ptr;
					IntPtr intPtr;
					if (!typeof(T).IsValueType)
					{
						T t = callSite;
						intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
					}
					else
					{
						intPtr = ref callSite;
					}
					ptr2 = intPtr;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(instance);
				ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(arg1);
				ptr3 = &intPtr2;
				ref IntPtr ptr4 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr3 = IL2CPP.Il2CppObjectBaseToPtr(arg2);
				ptr4 = &intPtr3;
				ref IntPtr ptr5 = ref ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(arg3);
				ptr5 = &intPtr4;
				ref IntPtr ptr6 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr5 = IL2CPP.Il2CppObjectBaseToPtr(arg4);
				ptr6 = &intPtr5;
				ref IntPtr ptr7 = ref ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr6 = IL2CPP.Il2CppObjectBaseToPtr(arg5);
				ptr7 = &intPtr6;
				ref IntPtr ptr8 = ref ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr7 = IL2CPP.Il2CppObjectBaseToPtr(arg6);
				ptr8 = &intPtr7;
				ref IntPtr ptr9 = ref ptr[checked(unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
				IntPtr intPtr8 = IL2CPP.Il2CppObjectBaseToPtr(arg7);
				ptr9 = &intPtr8;
				IntPtr intPtr10;
				IntPtr intPtr9 = IL2CPP.il2cpp_runtime_invoke(DelegateHelpers.VBCallSiteDelegate7<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr10);
				Il2CppException.RaiseExceptionIfNecessary(intPtr10);
				IntPtr intPtr11 = intPtr2;
				arg1 = ((intPtr11 == 0) ? null : new Object(intPtr11));
				IntPtr intPtr12 = intPtr3;
				arg2 = ((intPtr12 == 0) ? null : new Object(intPtr12));
				IntPtr intPtr13 = intPtr4;
				arg3 = ((intPtr13 == 0) ? null : new Object(intPtr13));
				IntPtr intPtr14 = intPtr5;
				arg4 = ((intPtr14 == 0) ? null : new Object(intPtr14));
				IntPtr intPtr15 = intPtr6;
				arg5 = ((intPtr15 == 0) ? null : new Object(intPtr15));
				IntPtr intPtr16 = intPtr7;
				arg6 = ((intPtr16 == 0) ? null : new Object(intPtr16));
				IntPtr intPtr17 = intPtr8;
				arg7 = ((intPtr17 == 0) ? null : new Object(intPtr17));
				IntPtr intPtr18 = intPtr9;
				return (intPtr18 != 0) ? Il2CppObjectPool.Get<Object>(intPtr18) : null;
			}

			// Token: 0x0600193B RID: 6459 RVA: 0x0008D8A0 File Offset: 0x0008BAA0
			// Note: this type is marked as 'beforefieldinit'.
			static VBCallSiteDelegate7()
			{
				Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate7<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DelegateHelpers>.NativeClassPtr, "VBCallSiteDelegate7`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				DelegateHelpers.VBCallSiteDelegate7<T>.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate7<T>>.NativeClassPtr, 100666381);
				DelegateHelpers.VBCallSiteDelegate7<T>.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DelegateHelpers.VBCallSiteDelegate7<T>>.NativeClassPtr, 100666382);
			}

			// Token: 0x0600193C RID: 6460 RVA: 0x000032D6 File Offset: 0x000014D6
			public VBCallSiteDelegate7(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040010F5 RID: 4341
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x040010F6 RID: 4342
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Object_T_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_byref_Object_0;
		}
	}
}
