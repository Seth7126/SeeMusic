using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace MakeIt.Random
{
	// Token: 0x02000004 RID: 4
	public static class MIRandom : Object
	{
		// Token: 0x0600001D RID: 29 RVA: 0x00002AC4 File Offset: 0x00000CC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976423, XrefRangeEnd = 976439, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitializeStaticFields()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_InitializeStaticFields_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002AF8 File Offset: 0x00000CF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 976477, RefRangeEnd = 976478, XrefRangeStart = 976439, XrefRangeEnd = 976477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FindStandardCreator()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_FindStandardCreator_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002B2C File Offset: 0x00000D2C
		// (set) Token: 0x06000020 RID: 32 RVA: 0x00002B74 File Offset: 0x00000D74
		public unsafe static IRandom shared
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976478, XrefRangeEnd = 976480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_get_shared_Public_Static_get_IRandom_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976480, XrefRangeEnd = 976490, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_set_shared_Public_Static_set_Void_IRandom_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002BC0 File Offset: 0x00000DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976490, XrefRangeEnd = 976505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CreateShared()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_CreateShared_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002BF4 File Offset: 0x00000DF4
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 976513, RefRangeEnd = 976534, XrefRangeStart = 976505, XrefRangeEnd = 976513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRandom CreateStandard()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr3) : null;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x00002C3C File Offset: 0x00000E3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976534, XrefRangeEnd = 976542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRandom CreateStandard(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002C98 File Offset: 0x00000E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976542, XrefRangeEnd = 976550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRandom CreateStandard(Il2CppStructArray<int> seed = null)
		{
			if (seed == null)
			{
				seed = new Il2CppStructArray<int>(0L);
			}
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_Il2CppStructArray_1_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002D0C File Offset: 0x00000F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976550, XrefRangeEnd = 976558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRandom CreateStandard(string seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(seed);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000026 RID: 38 RVA: 0x00002D6C File Offset: 0x00000F6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 976558, XrefRangeEnd = 976566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IRandom CreateStandard(IBitGenerator bitGenerator)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bitGenerator);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_IBitGenerator_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr3) : null;
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002DCA File Offset: 0x00000FCA
		public static IRandom CreateStandard(params int[] seed)
		{
			return MIRandom.CreateStandard(new Il2CppStructArray<int>(seed));
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002DDC File Offset: 0x00000FDC
		// Note: this type is marked as 'beforefieldinit'.
		static MIRandom()
		{
			Il2CppClassPointerStore<MIRandom>.NativeClassPtr = IL2CPP.GetIl2CppClass("MakeIt.Random.dll", "MakeIt.Random", "MIRandom");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MIRandom>.NativeClassPtr);
			MIRandom.NativeFieldInfoPtr__standardType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, "_standardType");
			MIRandom.NativeFieldInfoPtr__standardCreator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, "_standardCreator");
			MIRandom.NativeFieldInfoPtr__standardCreatorParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, "_standardCreatorParameters");
			MIRandom.NativeFieldInfoPtr__shared = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, "_shared");
			MIRandom.NativeMethodInfoPtr_InitializeStaticFields_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663319);
			MIRandom.NativeMethodInfoPtr_FindStandardCreator_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663320);
			MIRandom.NativeMethodInfoPtr_get_shared_Public_Static_get_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663321);
			MIRandom.NativeMethodInfoPtr_set_shared_Public_Static_set_Void_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663322);
			MIRandom.NativeMethodInfoPtr_CreateShared_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663323);
			MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663324);
			MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663325);
			MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_Il2CppStructArray_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663326);
			MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663327);
			MIRandom.NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_IBitGenerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MIRandom>.NativeClassPtr, 100663328);
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002F24 File Offset: 0x00001124
		public MIRandom(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002F30 File Offset: 0x00001130
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002F5B File Offset: 0x0000115B
		public unsafe static Type _standardType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MIRandom.NativeFieldInfoPtr__standardType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MIRandom.NativeFieldInfoPtr__standardType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002F70 File Offset: 0x00001170
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002F9B File Offset: 0x0000119B
		public unsafe static MethodInfo _standardCreator
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MIRandom.NativeFieldInfoPtr__standardCreator, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MethodInfo>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MIRandom.NativeFieldInfoPtr__standardCreator, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002FB0 File Offset: 0x000011B0
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002FDB File Offset: 0x000011DB
		public unsafe static Il2CppReferenceArray<Object> _standardCreatorParameters
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MIRandom.NativeFieldInfoPtr__standardCreatorParameters, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Object>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MIRandom.NativeFieldInfoPtr__standardCreatorParameters, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002FF0 File Offset: 0x000011F0
		// (set) Token: 0x06000031 RID: 49 RVA: 0x0000301B File Offset: 0x0000121B
		public unsafe static IRandom _shared
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MIRandom.NativeFieldInfoPtr__shared, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IRandom>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MIRandom.NativeFieldInfoPtr__shared, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr__standardType;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr__standardCreator;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeFieldInfoPtr__standardCreatorParameters;

		// Token: 0x0400001A RID: 26
		private static readonly IntPtr NativeFieldInfoPtr__shared;

		// Token: 0x0400001B RID: 27
		private static readonly IntPtr NativeMethodInfoPtr_InitializeStaticFields_Private_Static_Void_0;

		// Token: 0x0400001C RID: 28
		private static readonly IntPtr NativeMethodInfoPtr_FindStandardCreator_Private_Static_Void_0;

		// Token: 0x0400001D RID: 29
		private static readonly IntPtr NativeMethodInfoPtr_get_shared_Public_Static_get_IRandom_0;

		// Token: 0x0400001E RID: 30
		private static readonly IntPtr NativeMethodInfoPtr_set_shared_Public_Static_set_Void_IRandom_0;

		// Token: 0x0400001F RID: 31
		private static readonly IntPtr NativeMethodInfoPtr_CreateShared_Private_Static_Void_0;

		// Token: 0x04000020 RID: 32
		private static readonly IntPtr NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_0;

		// Token: 0x04000021 RID: 33
		private static readonly IntPtr NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_Int32_0;

		// Token: 0x04000022 RID: 34
		private static readonly IntPtr NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_Il2CppStructArray_1_Int32_0;

		// Token: 0x04000023 RID: 35
		private static readonly IntPtr NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_String_0;

		// Token: 0x04000024 RID: 36
		private static readonly IntPtr NativeMethodInfoPtr_CreateStandard_Public_Static_IRandom_IBitGenerator_0;
	}
}
