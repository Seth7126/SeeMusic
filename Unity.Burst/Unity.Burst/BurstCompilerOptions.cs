using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace Unity.Burst
{
	// Token: 0x02000007 RID: 7
	public sealed class BurstCompilerOptions : Object
	{
		// Token: 0x06000018 RID: 24 RVA: 0x00002460 File Offset: 0x00000660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174852, XrefRangeEnd = 1174862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BurstCompilerOptions(bool isGlobal)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref isGlobal;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerOptions.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000024C0 File Offset: 0x000006C0
		public unsafe bool IsGlobal
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerOptions.NativeMethodInfoPtr_get_IsGlobal_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700000E RID: 14
		// (set) Token: 0x0600001A RID: 26 RVA: 0x00002510 File Offset: 0x00000710
		public unsafe bool EnableBurstCompilation
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1174862, XrefRangeEnd = 1174871, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerOptions.NativeMethodInfoPtr_set_EnableBurstCompilation_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (set) Token: 0x0600001B RID: 27 RVA: 0x00002564 File Offset: 0x00000764
		public unsafe bool EnableBurstSafetyChecks
		{
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerOptions.NativeMethodInfoPtr_set_EnableBurstSafetyChecks_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000025B8 File Offset: 0x000007B8
		public unsafe Action OptionsChanged
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerOptions.NativeMethodInfoPtr_get_OptionsChanged_Internal_get_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002610 File Offset: 0x00000810
		[CallerCount(0)]
		public unsafe void OnOptionsChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerOptions.NativeMethodInfoPtr_OnOptionsChanged_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x00002654 File Offset: 0x00000854
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MaybeTriggerRecompilation()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerOptions.NativeMethodInfoPtr_MaybeTriggerRecompilation_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002698 File Offset: 0x00000898
		[CallerCount(256)]
		[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CheckIsSecondaryUnityProcess()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BurstCompilerOptions.NativeMethodInfoPtr_CheckIsSecondaryUnityProcess_Private_Static_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000020 RID: 32 RVA: 0x000026DC File Offset: 0x000008DC
		// Note: this type is marked as 'beforefieldinit'.
		static BurstCompilerOptions()
		{
			Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.Burst.dll", "Unity.Burst", "BurstCompilerOptions");
			BurstCompilerOptions.NativeFieldInfoPtr_ForceDisableBurstCompilation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, "ForceDisableBurstCompilation");
			BurstCompilerOptions.NativeFieldInfoPtr_ForceBurstCompilationSynchronously = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, "ForceBurstCompilationSynchronously");
			BurstCompilerOptions.NativeFieldInfoPtr_IsSecondaryUnityProcess = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, "IsSecondaryUnityProcess");
			BurstCompilerOptions.NativeFieldInfoPtr__enableBurstCompilation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, "_enableBurstCompilation");
			BurstCompilerOptions.NativeFieldInfoPtr__enableBurstSafetyChecks = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, "_enableBurstSafetyChecks");
			BurstCompilerOptions.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, "<IsGlobal>k__BackingField");
			BurstCompilerOptions.NativeFieldInfoPtr_field_Private_Action_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, "<OptionsChanged>k__BackingField");
			BurstCompilerOptions.NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, 100663303);
			BurstCompilerOptions.NativeMethodInfoPtr_get_IsGlobal_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, 100663304);
			BurstCompilerOptions.NativeMethodInfoPtr_set_EnableBurstCompilation_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, 100663305);
			BurstCompilerOptions.NativeMethodInfoPtr_set_EnableBurstSafetyChecks_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, 100663306);
			BurstCompilerOptions.NativeMethodInfoPtr_get_OptionsChanged_Internal_get_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, 100663307);
			BurstCompilerOptions.NativeMethodInfoPtr_OnOptionsChanged_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, 100663308);
			BurstCompilerOptions.NativeMethodInfoPtr_MaybeTriggerRecompilation_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, 100663309);
			BurstCompilerOptions.NativeMethodInfoPtr_CheckIsSecondaryUnityProcess_Private_Static_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BurstCompilerOptions>.NativeClassPtr, 100663311);
		}

		// Token: 0x06000021 RID: 33 RVA: 0x0000229C File Offset: 0x0000049C
		public BurstCompilerOptions(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002830 File Offset: 0x00000A30
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000284E File Offset: 0x00000A4E
		public unsafe static bool ForceDisableBurstCompilation
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BurstCompilerOptions.NativeFieldInfoPtr_ForceDisableBurstCompilation, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstCompilerOptions.NativeFieldInfoPtr_ForceDisableBurstCompilation, (void*)(&value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002860 File Offset: 0x00000A60
		// (set) Token: 0x06000025 RID: 37 RVA: 0x0000287E File Offset: 0x00000A7E
		public unsafe static bool ForceBurstCompilationSynchronously
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BurstCompilerOptions.NativeFieldInfoPtr_ForceBurstCompilationSynchronously, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstCompilerOptions.NativeFieldInfoPtr_ForceBurstCompilationSynchronously, (void*)(&value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002890 File Offset: 0x00000A90
		// (set) Token: 0x06000027 RID: 39 RVA: 0x000028AE File Offset: 0x00000AAE
		public unsafe static bool IsSecondaryUnityProcess
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(BurstCompilerOptions.NativeFieldInfoPtr_IsSecondaryUnityProcess, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BurstCompilerOptions.NativeFieldInfoPtr_IsSecondaryUnityProcess, (void*)(&value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000028 RID: 40 RVA: 0x000028C0 File Offset: 0x00000AC0
		// (set) Token: 0x06000029 RID: 41 RVA: 0x000028E8 File Offset: 0x00000AE8
		public unsafe bool _enableBurstCompilation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompilerOptions.NativeFieldInfoPtr__enableBurstCompilation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompilerOptions.NativeFieldInfoPtr__enableBurstCompilation)) = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000290C File Offset: 0x00000B0C
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002934 File Offset: 0x00000B34
		public unsafe bool _enableBurstSafetyChecks
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompilerOptions.NativeFieldInfoPtr__enableBurstSafetyChecks);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompilerOptions.NativeFieldInfoPtr__enableBurstSafetyChecks)) = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002958 File Offset: 0x00000B58
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002980 File Offset: 0x00000B80
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompilerOptions.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompilerOptions.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000029A4 File Offset: 0x00000BA4
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000029D8 File Offset: 0x00000BD8
		public unsafe Action field_Private_Action_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompilerOptions.NativeFieldInfoPtr_field_Private_Action_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BurstCompilerOptions.NativeFieldInfoPtr_field_Private_Action_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_ForceDisableBurstCompilation;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_ForceBurstCompilationSynchronously;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_IsSecondaryUnityProcess;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeFieldInfoPtr__enableBurstCompilation;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeFieldInfoPtr__enableBurstSafetyChecks;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Action_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_Boolean_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_get_IsGlobal_Private_get_Boolean_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_set_EnableBurstCompilation_Public_set_Void_Boolean_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr_set_EnableBurstSafetyChecks_Public_set_Void_Boolean_0;

		// Token: 0x04000015 RID: 21
		private static readonly IntPtr NativeMethodInfoPtr_get_OptionsChanged_Internal_get_Action_0;

		// Token: 0x04000016 RID: 22
		private static readonly IntPtr NativeMethodInfoPtr_OnOptionsChanged_Private_Void_0;

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeMethodInfoPtr_MaybeTriggerRecompilation_Private_Void_0;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeMethodInfoPtr_CheckIsSecondaryUnityProcess_Private_Static_Boolean_0;
	}
}
