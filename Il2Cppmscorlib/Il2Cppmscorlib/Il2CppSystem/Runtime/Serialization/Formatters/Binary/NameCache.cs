using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections.Concurrent;

namespace Il2CppSystem.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000510 RID: 1296
	public sealed class NameCache : Object
	{
		// Token: 0x060040B0 RID: 16560 RVA: 0x00160498 File Offset: 0x0015E698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333912, XrefRangeEnd = 1333920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Object GetCachedValue(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameCache.NativeMethodInfoPtr_GetCachedValue_Internal_Object_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x060040B1 RID: 16561 RVA: 0x00160508 File Offset: 0x0015E708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1333920, XrefRangeEnd = 1333939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCachedValue(Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameCache.NativeMethodInfoPtr_SetCachedValue_Internal_Void_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060040B2 RID: 16562 RVA: 0x00160564 File Offset: 0x0015E764
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NameCache()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NameCache>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NameCache.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060040B3 RID: 16563 RVA: 0x001605B0 File Offset: 0x0015E7B0
		// Note: this type is marked as 'beforefieldinit'.
		static NameCache()
		{
			Il2CppClassPointerStore<NameCache>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Serialization.Formatters.Binary", "NameCache");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NameCache>.NativeClassPtr);
			NameCache.NativeFieldInfoPtr_ht = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameCache>.NativeClassPtr, "ht");
			NameCache.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NameCache>.NativeClassPtr, "name");
			NameCache.NativeMethodInfoPtr_GetCachedValue_Internal_Object_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameCache>.NativeClassPtr, 100671972);
			NameCache.NativeMethodInfoPtr_SetCachedValue_Internal_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameCache>.NativeClassPtr, 100671973);
			NameCache.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NameCache>.NativeClassPtr, 100671974);
		}

		// Token: 0x060040B4 RID: 16564 RVA: 0x0000215C File Offset: 0x0000035C
		public NameCache(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x060040B5 RID: 16565 RVA: 0x00160644 File Offset: 0x0015E844
		// (set) Token: 0x060040B6 RID: 16566 RVA: 0x0016066F File Offset: 0x0015E86F
		public unsafe static ConcurrentDictionary<string, Object> ht
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NameCache.NativeFieldInfoPtr_ht, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ConcurrentDictionary<string, Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NameCache.NativeFieldInfoPtr_ht, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x060040B7 RID: 16567 RVA: 0x00160684 File Offset: 0x0015E884
		// (set) Token: 0x060040B8 RID: 16568 RVA: 0x001606AD File Offset: 0x0015E8AD
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameCache.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NameCache.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04003633 RID: 13875
		private static readonly IntPtr NativeFieldInfoPtr_ht;

		// Token: 0x04003634 RID: 13876
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x04003635 RID: 13877
		private static readonly IntPtr NativeMethodInfoPtr_GetCachedValue_Internal_Object_String_0;

		// Token: 0x04003636 RID: 13878
		private static readonly IntPtr NativeMethodInfoPtr_SetCachedValue_Internal_Void_Object_0;

		// Token: 0x04003637 RID: 13879
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
