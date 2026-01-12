using System;
using Function;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using NatML.API;
using UnityEngine;

namespace VideoKit.Internal
{
	// Token: 0x02000045 RID: 69
	public sealed class VideoKitSettings : ScriptableObject
	{
		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0001078C File Offset: 0x0000E98C
		public unsafe VideoKitClient client
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111204, XrefRangeEnd = 1111213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_get_client_Public_get_VideoKitClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VideoKitClient>(intPtr3) : null;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x06000321 RID: 801 RVA: 0x000107E4 File Offset: 0x0000E9E4
		public unsafe global::Function.Function fxn
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1111217, RefRangeEnd = 1111222, XrefRangeStart = 1111213, XrefRangeEnd = 1111217, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_get_fxn_Public_get_Function_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Function.Function>(intPtr3) : null;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0001083C File Offset: 0x0000EA3C
		public unsafe NatMLClient natml
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1111224, RefRangeEnd = 1111225, XrefRangeStart = 1111222, XrefRangeEnd = 1111224, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_get_natml_Public_get_NatMLClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<NatMLClient>(intPtr3) : null;
			}
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00010894 File Offset: 0x0000EA94
		// (set) Token: 0x06000324 RID: 804 RVA: 0x000108DC File Offset: 0x0000EADC
		public unsafe static VideoKitSettings Instance
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111225, XrefRangeEnd = 1111227, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_get_Instance_Public_Static_get_VideoKitSettings_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VideoKitSettings>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111227, XrefRangeEnd = 1111231, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_VideoKitSettings_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00010928 File Offset: 0x0000EB28
		public unsafe static string BundleId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111231, XrefRangeEnd = 1111240, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_get_BundleId_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00010964 File Offset: 0x0000EB64
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1111254, RefRangeEnd = 1111258, XrefRangeStart = 1111240, XrefRangeEnd = 1111254, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<VideoKit.Status> CheckSession()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_CheckSession_Public_Task_1_Status_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<VideoKit.Status>>(intPtr3) : null;
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000327 RID: 807 RVA: 0x000109BC File Offset: 0x0000EBBC
		public unsafe static string FallbackAccessKey
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111258, XrefRangeEnd = 1111260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_get_FallbackAccessKey_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000109F8 File Offset: 0x0000EBF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111260, XrefRangeEnd = 1111266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00010A3C File Offset: 0x0000EC3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111266, XrefRangeEnd = 1111273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string ToPlatform(RuntimePlatform platform)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref platform;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr_ToPlatform_Private_Static_String_RuntimePlatform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00010A8C File Offset: 0x0000EC8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111273, XrefRangeEnd = 1111281, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VideoKitSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00010AD8 File Offset: 0x0000ECD8
		// Note: this type is marked as 'beforefieldinit'.
		static VideoKitSettings()
		{
			Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("VideoKit.Runtime.dll", "VideoKit.Internal", "VideoKitSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr);
			VideoKitSettings.NativeFieldInfoPtr_field_Private_Static_VideoKitSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "<Instance>k__BackingField");
			VideoKitSettings.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "accessKey");
			VideoKitSettings.NativeFieldInfoPtr_buildToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "buildToken");
			VideoKitSettings.NativeFieldInfoPtr_sessionToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "sessionToken");
			VideoKitSettings.NativeFieldInfoPtr__client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "_client");
			VideoKitSettings.NativeFieldInfoPtr__fxn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "_fxn");
			VideoKitSettings.NativeFieldInfoPtr__natml = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "_natml");
			VideoKitSettings.NativeMethodInfoPtr_get_client_Public_get_VideoKitClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663609);
			VideoKitSettings.NativeMethodInfoPtr_get_fxn_Public_get_Function_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663610);
			VideoKitSettings.NativeMethodInfoPtr_get_natml_Public_get_NatMLClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663611);
			VideoKitSettings.NativeMethodInfoPtr_get_Instance_Public_Static_get_VideoKitSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663612);
			VideoKitSettings.NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_VideoKitSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663613);
			VideoKitSettings.NativeMethodInfoPtr_get_BundleId_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663614);
			VideoKitSettings.NativeMethodInfoPtr_CheckSession_Public_Task_1_Status_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663615);
			VideoKitSettings.NativeMethodInfoPtr_get_FallbackAccessKey_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663616);
			VideoKitSettings.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663617);
			VideoKitSettings.NativeMethodInfoPtr_ToPlatform_Private_Static_String_RuntimePlatform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663618);
			VideoKitSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, 100663619);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x00010C70 File Offset: 0x0000EE70
		public VideoKitSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x0600032D RID: 813 RVA: 0x00010C7C File Offset: 0x0000EE7C
		// (set) Token: 0x0600032E RID: 814 RVA: 0x00010CA7 File Offset: 0x0000EEA7
		public unsafe static VideoKitSettings field_Private_Static_VideoKitSettings_0
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(VideoKitSettings.NativeFieldInfoPtr_field_Private_Static_VideoKitSettings_0, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(VideoKitSettings.NativeFieldInfoPtr_field_Private_Static_VideoKitSettings_0, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600032F RID: 815 RVA: 0x00010CBC File Offset: 0x0000EEBC
		// (set) Token: 0x06000330 RID: 816 RVA: 0x00010CE5 File Offset: 0x0000EEE5
		public unsafe string accessKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr_accessKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr_accessKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000331 RID: 817 RVA: 0x00010D0C File Offset: 0x0000EF0C
		// (set) Token: 0x06000332 RID: 818 RVA: 0x00010D35 File Offset: 0x0000EF35
		public unsafe string buildToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr_buildToken);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr_buildToken), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00010D5C File Offset: 0x0000EF5C
		// (set) Token: 0x06000334 RID: 820 RVA: 0x00010D85 File Offset: 0x0000EF85
		public unsafe string sessionToken
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr_sessionToken);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr_sessionToken), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00010DAC File Offset: 0x0000EFAC
		// (set) Token: 0x06000336 RID: 822 RVA: 0x00010DE0 File Offset: 0x0000EFE0
		public unsafe VideoKitClient _client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr__client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr__client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000337 RID: 823 RVA: 0x00010E08 File Offset: 0x0000F008
		// (set) Token: 0x06000338 RID: 824 RVA: 0x00010E3C File Offset: 0x0000F03C
		public unsafe global::Function.Function _fxn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr__fxn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Function.Function>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr__fxn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00010E64 File Offset: 0x0000F064
		// (set) Token: 0x0600033A RID: 826 RVA: 0x00010E98 File Offset: 0x0000F098
		public unsafe NatMLClient _natml
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr__natml);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NatMLClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings.NativeFieldInfoPtr__natml), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400027C RID: 636
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Static_VideoKitSettings_0;

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeFieldInfoPtr_accessKey;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeFieldInfoPtr_buildToken;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeFieldInfoPtr_sessionToken;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeFieldInfoPtr__client;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeFieldInfoPtr__fxn;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeFieldInfoPtr__natml;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeMethodInfoPtr_get_client_Public_get_VideoKitClient_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeMethodInfoPtr_get_fxn_Public_get_Function_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeMethodInfoPtr_get_natml_Public_get_NatMLClient_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_VideoKitSettings_0;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeMethodInfoPtr_set_Instance_Internal_Static_set_Void_VideoKitSettings_0;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeMethodInfoPtr_get_BundleId_Public_Static_get_String_0;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeMethodInfoPtr_CheckSession_Public_Task_1_Status_0;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeMethodInfoPtr_get_FallbackAccessKey_Internal_Static_get_String_0;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeMethodInfoPtr_ToPlatform_Private_Static_String_RuntimePlatform_0;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000046 RID: 70
		[ObfuscatedName("VideoKit.Internal.VideoKitSettings/<CheckSession>d__12")]
		public sealed class _CheckSession_d__12 : ValueType
		{
			// Token: 0x0600033B RID: 827 RVA: 0x00010EC0 File Offset: 0x0000F0C0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111106, XrefRangeEnd = 1111175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings._CheckSession_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600033C RID: 828 RVA: 0x00010F08 File Offset: 0x0000F108
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111175, XrefRangeEnd = 1111181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings._CheckSession_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600033D RID: 829 RVA: 0x00010F68 File Offset: 0x0000F168
			// Note: this type is marked as 'beforefieldinit'.
			static _CheckSession_d__12()
			{
				Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "<CheckSession>d__12");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr);
				VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr, "<>1__state");
				VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr, "<>t__builder");
				VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr_field_Public_VideoKitSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr, "<>4__this");
				VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr, "<>u__1");
				VideoKitSettings._CheckSession_d__12.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr, 100663620);
				VideoKitSettings._CheckSession_d__12.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr, 100663621);
			}

			// Token: 0x0600033E RID: 830 RVA: 0x000033EF File Offset: 0x000015EF
			public _CheckSession_d__12(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600033F RID: 831 RVA: 0x0001100B File Offset: 0x0000F20B
			public _CheckSession_d__12()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitSettings._CheckSession_d__12>.NativeClassPtr))
			{
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x06000340 RID: 832 RVA: 0x00011020 File Offset: 0x0000F220
			// (set) Token: 0x06000341 RID: 833 RVA: 0x00011048 File Offset: 0x0000F248
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x06000342 RID: 834 RVA: 0x0001106C File Offset: 0x0000F26C
			// (set) Token: 0x06000343 RID: 835 RVA: 0x000110A0 File Offset: 0x0000F2A0
			public unsafe AsyncTaskMethodBuilder<VideoKit.Status> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<VideoKit.Status>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x06000344 RID: 836 RVA: 0x000110C8 File Offset: 0x0000F2C8
			// (set) Token: 0x06000345 RID: 837 RVA: 0x000110FC File Offset: 0x0000F2FC
			public unsafe VideoKitSettings field_Public_VideoKitSettings_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr_field_Public_VideoKitSettings_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitSettings>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr_field_Public_VideoKitSettings_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x06000346 RID: 838 RVA: 0x00011124 File Offset: 0x0000F324
			// (set) Token: 0x06000347 RID: 839 RVA: 0x00011158 File Offset: 0x0000F358
			public unsafe TaskAwaiter<string> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._CheckSession_d__12.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400028E RID: 654
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x0400028F RID: 655
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000290 RID: 656
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitSettings_0;

			// Token: 0x04000291 RID: 657
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000292 RID: 658
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000293 RID: 659
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000047 RID: 71
		[ObfuscatedName("VideoKit.Internal.VideoKitSettings/<Awake>d__21")]
		public sealed class _Awake_d__21 : ValueType
		{
			// Token: 0x06000348 RID: 840 RVA: 0x00011180 File Offset: 0x0000F380
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1111181, XrefRangeEnd = 1111204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings._Awake_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000349 RID: 841 RVA: 0x000111C8 File Offset: 0x0000F3C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VideoKitSettings._Awake_d__21.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600034A RID: 842 RVA: 0x00011228 File Offset: 0x0000F428
			// Note: this type is marked as 'beforefieldinit'.
			static _Awake_d__21()
			{
				Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VideoKitSettings>.NativeClassPtr, "<Awake>d__21");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr);
				VideoKitSettings._Awake_d__21.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr, "<>1__state");
				VideoKitSettings._Awake_d__21.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr, "<>t__builder");
				VideoKitSettings._Awake_d__21.NativeFieldInfoPtr_field_Public_VideoKitSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr, "<>4__this");
				VideoKitSettings._Awake_d__21.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr, "<>u__1");
				VideoKitSettings._Awake_d__21.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr, 100663622);
				VideoKitSettings._Awake_d__21.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr, 100663623);
			}

			// Token: 0x0600034B RID: 843 RVA: 0x000033EF File Offset: 0x000015EF
			public _Awake_d__21(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600034C RID: 844 RVA: 0x000112CB File Offset: 0x0000F4CB
			public _Awake_d__21()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VideoKitSettings._Awake_d__21>.NativeClassPtr))
			{
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x0600034D RID: 845 RVA: 0x000112E0 File Offset: 0x0000F4E0
			// (set) Token: 0x0600034E RID: 846 RVA: 0x00011308 File Offset: 0x0000F508
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._Awake_d__21.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._Awake_d__21.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x0600034F RID: 847 RVA: 0x0001132C File Offset: 0x0000F52C
			// (set) Token: 0x06000350 RID: 848 RVA: 0x0001135E File Offset: 0x0000F55E
			public AsyncVoidMethodBuilder __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._Awake_d__21.NativeFieldInfoPtr___t__builder);
					return new AsyncVoidMethodBuilder(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._Awake_d__21.NativeFieldInfoPtr___t__builder), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<AsyncVoidMethodBuilder>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x06000351 RID: 849 RVA: 0x00011394 File Offset: 0x0000F594
			// (set) Token: 0x06000352 RID: 850 RVA: 0x000113C8 File Offset: 0x0000F5C8
			public unsafe VideoKitSettings field_Public_VideoKitSettings_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._Awake_d__21.NativeFieldInfoPtr_field_Public_VideoKitSettings_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VideoKitSettings>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._Awake_d__21.NativeFieldInfoPtr_field_Public_VideoKitSettings_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x06000353 RID: 851 RVA: 0x000113F0 File Offset: 0x0000F5F0
			// (set) Token: 0x06000354 RID: 852 RVA: 0x00011424 File Offset: 0x0000F624
			public unsafe TaskAwaiter<VideoKit.Status> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._Awake_d__21.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<VideoKit.Status>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VideoKitSettings._Awake_d__21.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000294 RID: 660
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x04000295 RID: 661
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x04000296 RID: 662
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VideoKitSettings_0;

			// Token: 0x04000297 RID: 663
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x04000298 RID: 664
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000299 RID: 665
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}
	}
}
