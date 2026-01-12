using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.Purchasing.Extension
{
	// Token: 0x02000049 RID: 73
	public class AbstractPurchasingModule : Object
	{
		// Token: 0x06000259 RID: 601 RVA: 0x0000CCE4 File Offset: 0x0000AEE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1159392, XrefRangeEnd = 1159393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Configure(IPurchasingBinder binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractPurchasingModule.NativeMethodInfoPtr_Configure_Public_Virtual_Final_New_Void_IPurchasingBinder_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000CD40 File Offset: 0x0000AF40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1159396, RefRangeEnd = 1159397, XrefRangeStart = 1159393, XrefRangeEnd = 1159396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterStore(string name, IStore store)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(store);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractPurchasingModule.NativeMethodInfoPtr_RegisterStore_Protected_Void_String_IStore_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000CDB4 File Offset: 0x0000AFB4
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1159399, RefRangeEnd = 1159418, XrefRangeStart = 1159397, XrefRangeEnd = 1159399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindExtension<T>(T instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = instance;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref instance;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AbstractPurchasingModule.MethodInfoStoreGeneric_BindExtension_Protected_Void_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000CE4C File Offset: 0x0000B04C
		[CallerCount(19)]
		[CachedScanResults(RefRangeStart = 1159399, RefRangeEnd = 1159418, XrefRangeStart = 1159399, XrefRangeEnd = 1159418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void BindConfiguration<T>(T instance)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = instance;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref instance;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(AbstractPurchasingModule.MethodInfoStoreGeneric_BindConfiguration_Protected_Void_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		[CallerCount(0)]
		public unsafe virtual void Configure()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), AbstractPurchasingModule.NativeMethodInfoPtr_Configure_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000CF34 File Offset: 0x0000B134
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AbstractPurchasingModule()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AbstractPurchasingModule.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000CF80 File Offset: 0x0000B180
		// Note: this type is marked as 'beforefieldinit'.
		static AbstractPurchasingModule()
		{
			Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.dll", "UnityEngine.Purchasing.Extension", "AbstractPurchasingModule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr);
			AbstractPurchasingModule.NativeFieldInfoPtr_m_Binder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr, "m_Binder");
			AbstractPurchasingModule.NativeMethodInfoPtr_Configure_Public_Virtual_Final_New_Void_IPurchasingBinder_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr, 100663532);
			AbstractPurchasingModule.NativeMethodInfoPtr_RegisterStore_Protected_Void_String_IStore_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr, 100663533);
			AbstractPurchasingModule.NativeMethodInfoPtr_BindExtension_Protected_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr, 100663534);
			AbstractPurchasingModule.NativeMethodInfoPtr_BindConfiguration_Protected_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr, 100663535);
			AbstractPurchasingModule.NativeMethodInfoPtr_Configure_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr, 100663536);
			AbstractPurchasingModule.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr, 100663537);
		}

		// Token: 0x06000260 RID: 608 RVA: 0x000027B0 File Offset: 0x000009B0
		public AbstractPurchasingModule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000261 RID: 609 RVA: 0x0000D03C File Offset: 0x0000B23C
		// (set) Token: 0x06000262 RID: 610 RVA: 0x0000D070 File Offset: 0x0000B270
		public unsafe IPurchasingBinder m_Binder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractPurchasingModule.NativeFieldInfoPtr_m_Binder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPurchasingBinder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AbstractPurchasingModule.NativeFieldInfoPtr_m_Binder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeFieldInfoPtr_m_Binder;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Virtual_Final_New_Void_IPurchasingBinder_0;

		// Token: 0x04000185 RID: 389
		private static readonly IntPtr NativeMethodInfoPtr_RegisterStore_Protected_Void_String_IStore_0;

		// Token: 0x04000186 RID: 390
		private static readonly IntPtr NativeMethodInfoPtr_BindExtension_Protected_Void_T_0;

		// Token: 0x04000187 RID: 391
		private static readonly IntPtr NativeMethodInfoPtr_BindConfiguration_Protected_Void_T_0;

		// Token: 0x04000188 RID: 392
		private static readonly IntPtr NativeMethodInfoPtr_Configure_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x04000189 RID: 393
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0200004A RID: 74
		private sealed class MethodInfoStoreGeneric_BindExtension_Protected_Void_T_0<T>
		{
			// Token: 0x0400018A RID: 394
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AbstractPurchasingModule.NativeMethodInfoPtr_BindExtension_Protected_Void_T_0, Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200004B RID: 75
		private sealed class MethodInfoStoreGeneric_BindConfiguration_Protected_Void_T_0<T>
		{
			// Token: 0x0400018B RID: 395
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(AbstractPurchasingModule.NativeMethodInfoPtr_BindConfiguration_Protected_Void_T_0, Il2CppClassPointerStore<AbstractPurchasingModule>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
