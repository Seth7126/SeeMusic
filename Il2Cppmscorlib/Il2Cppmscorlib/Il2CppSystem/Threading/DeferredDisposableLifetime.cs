using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace Il2CppSystem.Threading
{
	// Token: 0x0200025E RID: 606
	public sealed class DeferredDisposableLifetime<T> : ValueType where T : class
	{
		// Token: 0x06001D53 RID: 7507 RVA: 0x000AF7D0 File Offset: 0x000AD9D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1289359, RefRangeEnd = 1289361, XrefRangeStart = 1289356, XrefRangeEnd = 1289359, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddRef(T obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DeferredDisposableLifetime<T>.NativeMethodInfoPtr_AddRef_Public_Boolean_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
				return *IL2CPP.il2cpp_object_unbox(intPtr2);
			}
		}

		// Token: 0x06001D54 RID: 7508 RVA: 0x000AF87C File Offset: 0x000ADA7C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1289366, RefRangeEnd = 1289370, XrefRangeStart = 1289361, XrefRangeEnd = 1289366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release(T obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DeferredDisposableLifetime<T>.NativeMethodInfoPtr_Release_Public_Void_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06001D55 RID: 7509 RVA: 0x000AF918 File Offset: 0x000ADB18
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1289375, RefRangeEnd = 1289378, XrefRangeStart = 1289370, XrefRangeEnd = 1289375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Dispose(T obj)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				IntPtr intPtr;
				if (!typeof(T).IsValueType)
				{
					T t = obj;
					intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
				}
				else
				{
					intPtr = ref obj;
				}
				ptr2 = intPtr;
				IntPtr intPtr3;
				IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DeferredDisposableLifetime<T>.NativeMethodInfoPtr_Dispose_Public_Void_T_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr3);
				Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			}
		}

		// Token: 0x06001D56 RID: 7510 RVA: 0x000AF9B4 File Offset: 0x000ADBB4
		// Note: this type is marked as 'beforefieldinit'.
		static DeferredDisposableLifetime()
		{
			Il2CppClassPointerStore<DeferredDisposableLifetime<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Threading", "DeferredDisposableLifetime`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
			DeferredDisposableLifetime<T>.NativeFieldInfoPtr__count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DeferredDisposableLifetime<T>>.NativeClassPtr, "_count");
			DeferredDisposableLifetime<T>.NativeMethodInfoPtr_AddRef_Public_Boolean_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredDisposableLifetime<T>>.NativeClassPtr, 100667832);
			DeferredDisposableLifetime<T>.NativeMethodInfoPtr_Release_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredDisposableLifetime<T>>.NativeClassPtr, 100667833);
			DeferredDisposableLifetime<T>.NativeMethodInfoPtr_Dispose_Public_Void_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DeferredDisposableLifetime<T>>.NativeClassPtr, 100667834);
		}

		// Token: 0x06001D57 RID: 7511 RVA: 0x00007B0B File Offset: 0x00005D0B
		public DeferredDisposableLifetime(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001D58 RID: 7512 RVA: 0x000AFA65 File Offset: 0x000ADC65
		public DeferredDisposableLifetime()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DeferredDisposableLifetime<T>>.NativeClassPtr))
		{
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x06001D59 RID: 7513 RVA: 0x000AFA78 File Offset: 0x000ADC78
		// (set) Token: 0x06001D5A RID: 7514 RVA: 0x000AFAA0 File Offset: 0x000ADCA0
		public unsafe int _count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredDisposableLifetime<T>.NativeFieldInfoPtr__count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DeferredDisposableLifetime<T>.NativeFieldInfoPtr__count)) = value;
			}
		}

		// Token: 0x04001CCC RID: 7372
		private static readonly IntPtr NativeFieldInfoPtr__count;

		// Token: 0x04001CCD RID: 7373
		private static readonly IntPtr NativeMethodInfoPtr_AddRef_Public_Boolean_T_0;

		// Token: 0x04001CCE RID: 7374
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_T_0;

		// Token: 0x04001CCF RID: 7375
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Void_T_0;
	}
}
