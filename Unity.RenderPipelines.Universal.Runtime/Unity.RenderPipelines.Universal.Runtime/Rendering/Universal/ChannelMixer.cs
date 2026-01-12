using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x020000FE RID: 254
	[Serializable]
	public sealed class ChannelMixer : VolumeComponent
	{
		// Token: 0x06000F68 RID: 3944 RVA: 0x0004714C File Offset: 0x0004534C
		[CallerCount(0)]
		public unsafe bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelMixer.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F69 RID: 3945 RVA: 0x0004719C File Offset: 0x0004539C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTileCompatible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelMixer.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F6A RID: 3946 RVA: 0x000471EC File Offset: 0x000453EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733796, XrefRangeEnd = 733835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ChannelMixer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ChannelMixer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00047238 File Offset: 0x00045438
		// Note: this type is marked as 'beforefieldinit'.
		static ChannelMixer()
		{
			Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ChannelMixer");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr);
			ChannelMixer.NativeFieldInfoPtr_redOutRedIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "redOutRedIn");
			ChannelMixer.NativeFieldInfoPtr_redOutGreenIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "redOutGreenIn");
			ChannelMixer.NativeFieldInfoPtr_redOutBlueIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "redOutBlueIn");
			ChannelMixer.NativeFieldInfoPtr_greenOutRedIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "greenOutRedIn");
			ChannelMixer.NativeFieldInfoPtr_greenOutGreenIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "greenOutGreenIn");
			ChannelMixer.NativeFieldInfoPtr_greenOutBlueIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "greenOutBlueIn");
			ChannelMixer.NativeFieldInfoPtr_blueOutRedIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "blueOutRedIn");
			ChannelMixer.NativeFieldInfoPtr_blueOutGreenIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "blueOutGreenIn");
			ChannelMixer.NativeFieldInfoPtr_blueOutBlueIn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, "blueOutBlueIn");
			ChannelMixer.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, 100664824);
			ChannelMixer.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, 100664825);
			ChannelMixer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ChannelMixer>.NativeClassPtr, 100664826);
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x00046E04 File Offset: 0x00045004
		public ChannelMixer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00047358 File Offset: 0x00045558
		// (set) Token: 0x06000F6E RID: 3950 RVA: 0x0004738C File Offset: 0x0004558C
		public unsafe ClampedFloatParameter redOutRedIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_redOutRedIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_redOutRedIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x06000F6F RID: 3951 RVA: 0x000473B4 File Offset: 0x000455B4
		// (set) Token: 0x06000F70 RID: 3952 RVA: 0x000473E8 File Offset: 0x000455E8
		public unsafe ClampedFloatParameter redOutGreenIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_redOutGreenIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_redOutGreenIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x06000F71 RID: 3953 RVA: 0x00047410 File Offset: 0x00045610
		// (set) Token: 0x06000F72 RID: 3954 RVA: 0x00047444 File Offset: 0x00045644
		public unsafe ClampedFloatParameter redOutBlueIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_redOutBlueIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_redOutBlueIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x06000F73 RID: 3955 RVA: 0x0004746C File Offset: 0x0004566C
		// (set) Token: 0x06000F74 RID: 3956 RVA: 0x000474A0 File Offset: 0x000456A0
		public unsafe ClampedFloatParameter greenOutRedIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_greenOutRedIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_greenOutRedIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x000474C8 File Offset: 0x000456C8
		// (set) Token: 0x06000F76 RID: 3958 RVA: 0x000474FC File Offset: 0x000456FC
		public unsafe ClampedFloatParameter greenOutGreenIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_greenOutGreenIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_greenOutGreenIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x00047524 File Offset: 0x00045724
		// (set) Token: 0x06000F78 RID: 3960 RVA: 0x00047558 File Offset: 0x00045758
		public unsafe ClampedFloatParameter greenOutBlueIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_greenOutBlueIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_greenOutBlueIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x00047580 File Offset: 0x00045780
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x000475B4 File Offset: 0x000457B4
		public unsafe ClampedFloatParameter blueOutRedIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_blueOutRedIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_blueOutRedIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x000475DC File Offset: 0x000457DC
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x00047610 File Offset: 0x00045810
		public unsafe ClampedFloatParameter blueOutGreenIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_blueOutGreenIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_blueOutGreenIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x00047638 File Offset: 0x00045838
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x0004766C File Offset: 0x0004586C
		public unsafe ClampedFloatParameter blueOutBlueIn
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_blueOutBlueIn);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ClampedFloatParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ChannelMixer.NativeFieldInfoPtr_blueOutBlueIn), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B14 RID: 2836
		private static readonly IntPtr NativeFieldInfoPtr_redOutRedIn;

		// Token: 0x04000B15 RID: 2837
		private static readonly IntPtr NativeFieldInfoPtr_redOutGreenIn;

		// Token: 0x04000B16 RID: 2838
		private static readonly IntPtr NativeFieldInfoPtr_redOutBlueIn;

		// Token: 0x04000B17 RID: 2839
		private static readonly IntPtr NativeFieldInfoPtr_greenOutRedIn;

		// Token: 0x04000B18 RID: 2840
		private static readonly IntPtr NativeFieldInfoPtr_greenOutGreenIn;

		// Token: 0x04000B19 RID: 2841
		private static readonly IntPtr NativeFieldInfoPtr_greenOutBlueIn;

		// Token: 0x04000B1A RID: 2842
		private static readonly IntPtr NativeFieldInfoPtr_blueOutRedIn;

		// Token: 0x04000B1B RID: 2843
		private static readonly IntPtr NativeFieldInfoPtr_blueOutGreenIn;

		// Token: 0x04000B1C RID: 2844
		private static readonly IntPtr NativeFieldInfoPtr_blueOutBlueIn;

		// Token: 0x04000B1D RID: 2845
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B1E RID: 2846
		private static readonly IntPtr NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B1F RID: 2847
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
