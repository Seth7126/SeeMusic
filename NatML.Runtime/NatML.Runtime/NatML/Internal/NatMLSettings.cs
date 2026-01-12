using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace NatML.Internal
{
	// Token: 0x02000027 RID: 39
	public sealed class NatMLSettings : ScriptableObject
	{
		// Token: 0x060001BE RID: 446 RVA: 0x0000A09C File Offset: 0x0000829C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121025, XrefRangeEnd = 1121030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatMLSettings.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000A0E0 File Offset: 0x000082E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1121030, XrefRangeEnd = 1121038, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NatMLSettings()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatMLSettings.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000A12C File Offset: 0x0000832C
		// Note: this type is marked as 'beforefieldinit'.
		static NatMLSettings()
		{
			Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.Internal", "NatMLSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr);
			NatMLSettings.NativeFieldInfoPtr_accessKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr, "accessKey");
			NatMLSettings.NativeFieldInfoPtr_embeds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr, "embeds");
			NatMLSettings.NativeFieldInfoPtr_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr, "Instance");
			NatMLSettings.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr, 100663470);
			NatMLSettings.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr, 100663471);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00006760 File Offset: 0x00004960
		public NatMLSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x0000A1C0 File Offset: 0x000083C0
		// (set) Token: 0x060001C3 RID: 451 RVA: 0x0000A1E9 File Offset: 0x000083E9
		public unsafe string accessKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLSettings.NativeFieldInfoPtr_accessKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLSettings.NativeFieldInfoPtr_accessKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000A210 File Offset: 0x00008410
		// (set) Token: 0x060001C5 RID: 453 RVA: 0x0000A244 File Offset: 0x00008444
		public unsafe Il2CppReferenceArray<NatMLSettings.Embed> embeds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLSettings.NativeFieldInfoPtr_embeds);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<NatMLSettings.Embed>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLSettings.NativeFieldInfoPtr_embeds), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x0000A26C File Offset: 0x0000846C
		// (set) Token: 0x060001C7 RID: 455 RVA: 0x0000A297 File Offset: 0x00008497
		public unsafe static NatMLSettings Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(NatMLSettings.NativeFieldInfoPtr_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<NatMLSettings>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(NatMLSettings.NativeFieldInfoPtr_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000110 RID: 272
		private static readonly IntPtr NativeFieldInfoPtr_accessKey;

		// Token: 0x04000111 RID: 273
		private static readonly IntPtr NativeFieldInfoPtr_embeds;

		// Token: 0x04000112 RID: 274
		private static readonly IntPtr NativeFieldInfoPtr_Instance;

		// Token: 0x04000113 RID: 275
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000114 RID: 276
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000028 RID: 40
		[Serializable]
		public class Embed : global::Il2CppSystem.Object
		{
			// Token: 0x060001C8 RID: 456 RVA: 0x0000A2AC File Offset: 0x000084AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Embed()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NatMLSettings.Embed>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NatMLSettings.Embed.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060001C9 RID: 457 RVA: 0x0000A2F8 File Offset: 0x000084F8
			// Note: this type is marked as 'beforefieldinit'.
			static Embed()
			{
				Il2CppClassPointerStore<NatMLSettings.Embed>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<NatMLSettings>.NativeClassPtr, "Embed");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NatMLSettings.Embed>.NativeClassPtr);
				NatMLSettings.Embed.NativeFieldInfoPtr_fingerprint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLSettings.Embed>.NativeClassPtr, "fingerprint");
				NatMLSettings.Embed.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<NatMLSettings.Embed>.NativeClassPtr, "data");
				NatMLSettings.Embed.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NatMLSettings.Embed>.NativeClassPtr, 100663472);
			}

			// Token: 0x060001CA RID: 458 RVA: 0x00002833 File Offset: 0x00000A33
			public Embed(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001CB RID: 459 RVA: 0x0000A360 File Offset: 0x00008560
			// (set) Token: 0x060001CC RID: 460 RVA: 0x0000A389 File Offset: 0x00008589
			public unsafe string fingerprint
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLSettings.Embed.NativeFieldInfoPtr_fingerprint);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLSettings.Embed.NativeFieldInfoPtr_fingerprint), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700007A RID: 122
			// (get) Token: 0x060001CD RID: 461 RVA: 0x0000A3B0 File Offset: 0x000085B0
			// (set) Token: 0x060001CE RID: 462 RVA: 0x0000A3E4 File Offset: 0x000085E4
			public unsafe Il2CppStructArray<byte> data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLSettings.Embed.NativeFieldInfoPtr_data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(NatMLSettings.Embed.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000115 RID: 277
			private static readonly IntPtr NativeFieldInfoPtr_fingerprint;

			// Token: 0x04000116 RID: 278
			private static readonly IntPtr NativeFieldInfoPtr_data;

			// Token: 0x04000117 RID: 279
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
