using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace ForieroEngine.MIDIUnified.Plugins
{
	// Token: 0x0200012E RID: 302
	public static class TimeProviders : Object
	{
		// Token: 0x170005C6 RID: 1478
		// (get) Token: 0x06001333 RID: 4915 RVA: 0x00058030 File Offset: 0x00056230
		// (set) Token: 0x06001334 RID: 4916 RVA: 0x00058078 File Offset: 0x00056278
		public unsafe static ITimeProvider iTimeProvider
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957274, XrefRangeEnd = 957278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeProviders.NativeMethodInfoPtr_get_iTimeProvider_Public_Static_get_ITimeProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITimeProvider>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957278, XrefRangeEnd = 957284, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeProviders.NativeMethodInfoPtr_set_iTimeProvider_Private_Static_set_Void_ITimeProvider_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x000580C4 File Offset: 0x000562C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957284, XrefRangeEnd = 957315, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Register(this ITimeProvider i, bool ignoreNullOrEmptyId = true)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref ignoreNullOrEmptyId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeProviders.NativeMethodInfoPtr_Register_Public_Static_Void_ITimeProvider_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x00058124 File Offset: 0x00056324
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957315, XrefRangeEnd = 957334, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ITimeProvider GetById(string id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeProviders.NativeMethodInfoPtr_GetById_Public_Static_ITimeProvider_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITimeProvider>(intPtr3) : null;
			}
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x00058184 File Offset: 0x00056384
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957334, XrefRangeEnd = 957356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Unregister(this ITimeProvider i)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeProviders.NativeMethodInfoPtr_Unregister_Public_Static_Void_ITimeProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001338 RID: 4920 RVA: 0x000581D0 File Offset: 0x000563D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957356, XrefRangeEnd = 957410, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Init(string id)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(id);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeProviders.NativeMethodInfoPtr_Init_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001339 RID: 4921 RVA: 0x0005821C File Offset: 0x0005641C
		// Note: this type is marked as 'beforefieldinit'.
		static TimeProviders()
		{
			Il2CppClassPointerStore<TimeProviders>.NativeClassPtr = IL2CPP.GetIl2CppClass("MIDIUnified.dll", "ForieroEngine.MIDIUnified.Plugins", "TimeProviders");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr);
			TimeProviders.NativeFieldInfoPtr_field_Private_Static_ITimeProvider_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, "<iTimeProvider>k__BackingField");
			TimeProviders.NativeFieldInfoPtr__providers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, "_providers");
			TimeProviders.NativeMethodInfoPtr_get_iTimeProvider_Public_Static_get_ITimeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, 100665382);
			TimeProviders.NativeMethodInfoPtr_set_iTimeProvider_Private_Static_set_Void_ITimeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, 100665383);
			TimeProviders.NativeMethodInfoPtr_Register_Public_Static_Void_ITimeProvider_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, 100665384);
			TimeProviders.NativeMethodInfoPtr_GetById_Public_Static_ITimeProvider_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, 100665385);
			TimeProviders.NativeMethodInfoPtr_Unregister_Public_Static_Void_ITimeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, 100665386);
			TimeProviders.NativeMethodInfoPtr_Init_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, 100665387);
		}

		// Token: 0x0600133A RID: 4922 RVA: 0x000024BB File Offset: 0x000006BB
		public TimeProviders(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x000582EC File Offset: 0x000564EC
		// (set) Token: 0x0600133C RID: 4924 RVA: 0x00058317 File Offset: 0x00056517
		public unsafe static ITimeProvider field_Private_Static_ITimeProvider_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeProviders.NativeFieldInfoPtr_field_Private_Static_ITimeProvider_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITimeProvider>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeProviders.NativeFieldInfoPtr_field_Private_Static_ITimeProvider_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x0005832C File Offset: 0x0005652C
		// (set) Token: 0x0600133E RID: 4926 RVA: 0x00058357 File Offset: 0x00056557
		public unsafe static List<ITimeProvider> _providers
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeProviders.NativeFieldInfoPtr__providers, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<ITimeProvider>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeProviders.NativeFieldInfoPtr__providers, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000F3F RID: 3903
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_ITimeProvider_0;

		// Token: 0x04000F40 RID: 3904
		private static readonly IntPtr NativeFieldInfoPtr__providers;

		// Token: 0x04000F41 RID: 3905
		private static readonly IntPtr NativeMethodInfoPtr_get_iTimeProvider_Public_Static_get_ITimeProvider_0;

		// Token: 0x04000F42 RID: 3906
		private static readonly IntPtr NativeMethodInfoPtr_set_iTimeProvider_Private_Static_set_Void_ITimeProvider_0;

		// Token: 0x04000F43 RID: 3907
		private static readonly IntPtr NativeMethodInfoPtr_Register_Public_Static_Void_ITimeProvider_Boolean_0;

		// Token: 0x04000F44 RID: 3908
		private static readonly IntPtr NativeMethodInfoPtr_GetById_Public_Static_ITimeProvider_String_0;

		// Token: 0x04000F45 RID: 3909
		private static readonly IntPtr NativeMethodInfoPtr_Unregister_Public_Static_Void_ITimeProvider_0;

		// Token: 0x04000F46 RID: 3910
		private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Static_Void_String_0;

		// Token: 0x0200012F RID: 303
		[ObfuscatedName("ForieroEngine.MIDIUnified.Plugins.TimeProviders/<>c__DisplayClass6_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStidUnique : Object
		{
			// Token: 0x0600133F RID: 4927 RVA: 0x0005836C File Offset: 0x0005656C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStidUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001340 RID: 4928 RVA: 0x000583B8 File Offset: 0x000565B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 957273, XrefRangeEnd = 957274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetById_b__0(ITimeProvider i)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(i);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_ITimeProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001341 RID: 4929 RVA: 0x00058420 File Offset: 0x00056620
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStidUnique()
			{
				Il2CppClassPointerStore<TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeProviders>.NativeClassPtr, "<>c__DisplayClass6_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr);
				TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, "id");
				TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, 100665389);
				TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_ITimeProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique>.NativeClassPtr, 100665390);
			}

			// Token: 0x06001342 RID: 4930 RVA: 0x000024BB File Offset: 0x000006BB
			public ObjectCompilerGeneratedNPrivateSealedStidUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005C7 RID: 1479
			// (get) Token: 0x06001343 RID: 4931 RVA: 0x00058488 File Offset: 0x00056688
			// (set) Token: 0x06001344 RID: 4932 RVA: 0x000584B1 File Offset: 0x000566B1
			public unsafe string id
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeProviders.ObjectCompilerGeneratedNPrivateSealedStidUnique.NativeFieldInfoPtr_id), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000F47 RID: 3911
			private static readonly IntPtr NativeFieldInfoPtr_id;

			// Token: 0x04000F48 RID: 3912
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000F49 RID: 3913
			private static readonly IntPtr NativeMethodInfoPtr__GetById_b__0_Internal_Boolean_ITimeProvider_0;
		}
	}
}
