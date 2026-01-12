using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;

namespace UnityEngine
{
	// Token: 0x020003B6 RID: 950
	public sealed class LightProbeProxyVolume : Behaviour
	{
		// Token: 0x060011EF RID: 4591 RVA: 0x00031194 File Offset: 0x0002F394
		// Note: this type is marked as 'beforefieldinit'.
		static LightProbeProxyVolume()
		{
			Il2CppClassPointerStore<LightProbeProxyVolume>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "LightProbeProxyVolume");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightProbeProxyVolume>.NativeClassPtr);
			LightProbeProxyVolume.get_isFeatureSupportedDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_isFeatureSupportedDelegate>("UnityEngine.LightProbeProxyVolume::get_isFeatureSupported");
			LightProbeProxyVolume.get_probeDensityDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_probeDensityDelegate>("UnityEngine.LightProbeProxyVolume::get_probeDensity");
			LightProbeProxyVolume.set_probeDensityDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_probeDensityDelegate>("UnityEngine.LightProbeProxyVolume::set_probeDensity");
			LightProbeProxyVolume.get_gridResolutionXDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_gridResolutionXDelegate>("UnityEngine.LightProbeProxyVolume::get_gridResolutionX");
			LightProbeProxyVolume.set_gridResolutionXDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_gridResolutionXDelegate>("UnityEngine.LightProbeProxyVolume::set_gridResolutionX");
			LightProbeProxyVolume.get_gridResolutionYDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_gridResolutionYDelegate>("UnityEngine.LightProbeProxyVolume::get_gridResolutionY");
			LightProbeProxyVolume.set_gridResolutionYDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_gridResolutionYDelegate>("UnityEngine.LightProbeProxyVolume::set_gridResolutionY");
			LightProbeProxyVolume.get_gridResolutionZDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_gridResolutionZDelegate>("UnityEngine.LightProbeProxyVolume::get_gridResolutionZ");
			LightProbeProxyVolume.set_gridResolutionZDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_gridResolutionZDelegate>("UnityEngine.LightProbeProxyVolume::set_gridResolutionZ");
			LightProbeProxyVolume.get_boundingBoxModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_boundingBoxModeDelegate>("UnityEngine.LightProbeProxyVolume::get_boundingBoxMode");
			LightProbeProxyVolume.set_boundingBoxModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_boundingBoxModeDelegate>("UnityEngine.LightProbeProxyVolume::set_boundingBoxMode");
			LightProbeProxyVolume.get_resolutionModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_resolutionModeDelegate>("UnityEngine.LightProbeProxyVolume::get_resolutionMode");
			LightProbeProxyVolume.set_resolutionModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_resolutionModeDelegate>("UnityEngine.LightProbeProxyVolume::set_resolutionMode");
			LightProbeProxyVolume.get_probePositionModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_probePositionModeDelegate>("UnityEngine.LightProbeProxyVolume::get_probePositionMode");
			LightProbeProxyVolume.set_probePositionModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_probePositionModeDelegate>("UnityEngine.LightProbeProxyVolume::set_probePositionMode");
			LightProbeProxyVolume.get_refreshModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_refreshModeDelegate>("UnityEngine.LightProbeProxyVolume::get_refreshMode");
			LightProbeProxyVolume.set_refreshModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_refreshModeDelegate>("UnityEngine.LightProbeProxyVolume::set_refreshMode");
			LightProbeProxyVolume.get_qualityModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_qualityModeDelegate>("UnityEngine.LightProbeProxyVolume::get_qualityMode");
			LightProbeProxyVolume.set_qualityModeDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_qualityModeDelegate>("UnityEngine.LightProbeProxyVolume::set_qualityMode");
			LightProbeProxyVolume.get_dataFormatDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_dataFormatDelegate>("UnityEngine.LightProbeProxyVolume::get_dataFormat");
			LightProbeProxyVolume.set_dataFormatDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_dataFormatDelegate>("UnityEngine.LightProbeProxyVolume::set_dataFormat");
			LightProbeProxyVolume.SetDirtyFlagDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.SetDirtyFlagDelegate>("UnityEngine.LightProbeProxyVolume::SetDirtyFlag");
			LightProbeProxyVolume.get_boundsGlobal_InjectedDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_boundsGlobal_InjectedDelegate>("UnityEngine.LightProbeProxyVolume::get_boundsGlobal_Injected");
			LightProbeProxyVolume.get_sizeCustom_InjectedDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_sizeCustom_InjectedDelegate>("UnityEngine.LightProbeProxyVolume::get_sizeCustom_Injected");
			LightProbeProxyVolume.set_sizeCustom_InjectedDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_sizeCustom_InjectedDelegate>("UnityEngine.LightProbeProxyVolume::set_sizeCustom_Injected");
			LightProbeProxyVolume.get_originCustom_InjectedDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.get_originCustom_InjectedDelegate>("UnityEngine.LightProbeProxyVolume::get_originCustom_Injected");
			LightProbeProxyVolume.set_originCustom_InjectedDelegateField = IL2CPP.ResolveICall<LightProbeProxyVolume.set_originCustom_InjectedDelegate>("UnityEngine.LightProbeProxyVolume::set_originCustom_Injected");
		}

		// Token: 0x060011F0 RID: 4592 RVA: 0x000133D1 File Offset: 0x000115D1
		public LightProbeProxyVolume(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x00031359 File Offset: 0x0002F559
		public static bool isFeatureSupported
		{
			get
			{
				return LightProbeProxyVolume.get_isFeatureSupportedDelegateField();
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x00031368 File Offset: 0x0002F568
		public Bounds boundsGlobal
		{
			get
			{
				Bounds bounds;
				this.get_boundsGlobal_Injected(out bounds);
				return bounds;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x00031380 File Offset: 0x0002F580
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x00031396 File Offset: 0x0002F596
		public Vector3 sizeCustom
		{
			get
			{
				Vector3 vector;
				this.get_sizeCustom_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_sizeCustom_Injected(ref value);
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x000313A0 File Offset: 0x0002F5A0
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x000313B6 File Offset: 0x0002F5B6
		public Vector3 originCustom
		{
			get
			{
				Vector3 vector;
				this.get_originCustom_Injected(out vector);
				return vector;
			}
			set
			{
				this.set_originCustom_Injected(ref value);
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x000313C0 File Offset: 0x0002F5C0
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x000313D2 File Offset: 0x0002F5D2
		public float probeDensity
		{
			get
			{
				return LightProbeProxyVolume.get_probeDensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_probeDensityDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x000313E8 File Offset: 0x0002F5E8
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x000313FA File Offset: 0x0002F5FA
		public int gridResolutionX
		{
			get
			{
				return LightProbeProxyVolume.get_gridResolutionXDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_gridResolutionXDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x00031410 File Offset: 0x0002F610
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x00031422 File Offset: 0x0002F622
		public int gridResolutionY
		{
			get
			{
				return LightProbeProxyVolume.get_gridResolutionYDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_gridResolutionYDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x00031438 File Offset: 0x0002F638
		// (set) Token: 0x060011FE RID: 4606 RVA: 0x0003144A File Offset: 0x0002F64A
		public int gridResolutionZ
		{
			get
			{
				return LightProbeProxyVolume.get_gridResolutionZDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_gridResolutionZDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x00031460 File Offset: 0x0002F660
		// (set) Token: 0x06001200 RID: 4608 RVA: 0x00031472 File Offset: 0x0002F672
		public LightProbeProxyVolume.BoundingBoxMode boundingBoxMode
		{
			get
			{
				return LightProbeProxyVolume.get_boundingBoxModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_boundingBoxModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x00031488 File Offset: 0x0002F688
		// (set) Token: 0x06001202 RID: 4610 RVA: 0x0003149A File Offset: 0x0002F69A
		public LightProbeProxyVolume.ResolutionMode resolutionMode
		{
			get
			{
				return LightProbeProxyVolume.get_resolutionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_resolutionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x000314B0 File Offset: 0x0002F6B0
		// (set) Token: 0x06001204 RID: 4612 RVA: 0x000314C2 File Offset: 0x0002F6C2
		public LightProbeProxyVolume.ProbePositionMode probePositionMode
		{
			get
			{
				return LightProbeProxyVolume.get_probePositionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_probePositionModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x000314D8 File Offset: 0x0002F6D8
		// (set) Token: 0x06001206 RID: 4614 RVA: 0x000314EA File Offset: 0x0002F6EA
		public LightProbeProxyVolume.RefreshMode refreshMode
		{
			get
			{
				return LightProbeProxyVolume.get_refreshModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_refreshModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x00031500 File Offset: 0x0002F700
		// (set) Token: 0x06001208 RID: 4616 RVA: 0x00031512 File Offset: 0x0002F712
		public LightProbeProxyVolume.QualityMode qualityMode
		{
			get
			{
				return LightProbeProxyVolume.get_qualityModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_qualityModeDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06001209 RID: 4617 RVA: 0x00031528 File Offset: 0x0002F728
		// (set) Token: 0x0600120A RID: 4618 RVA: 0x0003153A File Offset: 0x0002F73A
		public LightProbeProxyVolume.DataFormat dataFormat
		{
			get
			{
				return LightProbeProxyVolume.get_dataFormatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			}
			set
			{
				LightProbeProxyVolume.set_dataFormatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), value);
			}
		}

		// Token: 0x0600120B RID: 4619 RVA: 0x00031550 File Offset: 0x0002F750
		public void Update()
		{
			this.SetDirtyFlag(true);
		}

		// Token: 0x0600120C RID: 4620 RVA: 0x0003155B File Offset: 0x0002F75B
		public void SetDirtyFlag(bool flag)
		{
			LightProbeProxyVolume.SetDirtyFlagDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), flag);
		}

		// Token: 0x0600120D RID: 4621 RVA: 0x00031571 File Offset: 0x0002F771
		public void get_boundsGlobal_Injected(out Bounds ret)
		{
			LightProbeProxyVolume.get_boundsGlobal_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600120E RID: 4622 RVA: 0x00031587 File Offset: 0x0002F787
		public void get_sizeCustom_Injected(out Vector3 ret)
		{
			LightProbeProxyVolume.get_sizeCustom_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x0600120F RID: 4623 RVA: 0x0003159D File Offset: 0x0002F79D
		public void set_sizeCustom_Injected(ref Vector3 value)
		{
			LightProbeProxyVolume.set_sizeCustom_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x06001210 RID: 4624 RVA: 0x000315B3 File Offset: 0x0002F7B3
		public void get_originCustom_Injected(out Vector3 ret)
		{
			LightProbeProxyVolume.get_originCustom_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), out ret);
		}

		// Token: 0x06001211 RID: 4625 RVA: 0x000315C9 File Offset: 0x0002F7C9
		public void set_originCustom_Injected(ref Vector3 value)
		{
			LightProbeProxyVolume.set_originCustom_InjectedDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), ref value);
		}

		// Token: 0x04000A1F RID: 2591
		private static readonly LightProbeProxyVolume.get_isFeatureSupportedDelegate get_isFeatureSupportedDelegateField;

		// Token: 0x04000A20 RID: 2592
		private static readonly LightProbeProxyVolume.get_probeDensityDelegate get_probeDensityDelegateField;

		// Token: 0x04000A21 RID: 2593
		private static readonly LightProbeProxyVolume.set_probeDensityDelegate set_probeDensityDelegateField;

		// Token: 0x04000A22 RID: 2594
		private static readonly LightProbeProxyVolume.get_gridResolutionXDelegate get_gridResolutionXDelegateField;

		// Token: 0x04000A23 RID: 2595
		private static readonly LightProbeProxyVolume.set_gridResolutionXDelegate set_gridResolutionXDelegateField;

		// Token: 0x04000A24 RID: 2596
		private static readonly LightProbeProxyVolume.get_gridResolutionYDelegate get_gridResolutionYDelegateField;

		// Token: 0x04000A25 RID: 2597
		private static readonly LightProbeProxyVolume.set_gridResolutionYDelegate set_gridResolutionYDelegateField;

		// Token: 0x04000A26 RID: 2598
		private static readonly LightProbeProxyVolume.get_gridResolutionZDelegate get_gridResolutionZDelegateField;

		// Token: 0x04000A27 RID: 2599
		private static readonly LightProbeProxyVolume.set_gridResolutionZDelegate set_gridResolutionZDelegateField;

		// Token: 0x04000A28 RID: 2600
		private static readonly LightProbeProxyVolume.get_boundingBoxModeDelegate get_boundingBoxModeDelegateField;

		// Token: 0x04000A29 RID: 2601
		private static readonly LightProbeProxyVolume.set_boundingBoxModeDelegate set_boundingBoxModeDelegateField;

		// Token: 0x04000A2A RID: 2602
		private static readonly LightProbeProxyVolume.get_resolutionModeDelegate get_resolutionModeDelegateField;

		// Token: 0x04000A2B RID: 2603
		private static readonly LightProbeProxyVolume.set_resolutionModeDelegate set_resolutionModeDelegateField;

		// Token: 0x04000A2C RID: 2604
		private static readonly LightProbeProxyVolume.get_probePositionModeDelegate get_probePositionModeDelegateField;

		// Token: 0x04000A2D RID: 2605
		private static readonly LightProbeProxyVolume.set_probePositionModeDelegate set_probePositionModeDelegateField;

		// Token: 0x04000A2E RID: 2606
		private static readonly LightProbeProxyVolume.get_refreshModeDelegate get_refreshModeDelegateField;

		// Token: 0x04000A2F RID: 2607
		private static readonly LightProbeProxyVolume.set_refreshModeDelegate set_refreshModeDelegateField;

		// Token: 0x04000A30 RID: 2608
		private static readonly LightProbeProxyVolume.get_qualityModeDelegate get_qualityModeDelegateField;

		// Token: 0x04000A31 RID: 2609
		private static readonly LightProbeProxyVolume.set_qualityModeDelegate set_qualityModeDelegateField;

		// Token: 0x04000A32 RID: 2610
		private static readonly LightProbeProxyVolume.get_dataFormatDelegate get_dataFormatDelegateField;

		// Token: 0x04000A33 RID: 2611
		private static readonly LightProbeProxyVolume.set_dataFormatDelegate set_dataFormatDelegateField;

		// Token: 0x04000A34 RID: 2612
		private static readonly LightProbeProxyVolume.SetDirtyFlagDelegate SetDirtyFlagDelegateField;

		// Token: 0x04000A35 RID: 2613
		private static readonly LightProbeProxyVolume.get_boundsGlobal_InjectedDelegate get_boundsGlobal_InjectedDelegateField;

		// Token: 0x04000A36 RID: 2614
		private static readonly LightProbeProxyVolume.get_sizeCustom_InjectedDelegate get_sizeCustom_InjectedDelegateField;

		// Token: 0x04000A37 RID: 2615
		private static readonly LightProbeProxyVolume.set_sizeCustom_InjectedDelegate set_sizeCustom_InjectedDelegateField;

		// Token: 0x04000A38 RID: 2616
		private static readonly LightProbeProxyVolume.get_originCustom_InjectedDelegate get_originCustom_InjectedDelegateField;

		// Token: 0x04000A39 RID: 2617
		private static readonly LightProbeProxyVolume.set_originCustom_InjectedDelegate set_originCustom_InjectedDelegateField;

		// Token: 0x020003B7 RID: 951
		public enum ResolutionMode
		{
			// Token: 0x04000A3B RID: 2619
			Automatic,
			// Token: 0x04000A3C RID: 2620
			Custom
		}

		// Token: 0x020003B8 RID: 952
		public enum BoundingBoxMode
		{
			// Token: 0x04000A3E RID: 2622
			AutomaticLocal,
			// Token: 0x04000A3F RID: 2623
			AutomaticWorld,
			// Token: 0x04000A40 RID: 2624
			Custom
		}

		// Token: 0x020003B9 RID: 953
		public enum ProbePositionMode
		{
			// Token: 0x04000A42 RID: 2626
			CellCorner,
			// Token: 0x04000A43 RID: 2627
			CellCenter
		}

		// Token: 0x020003BA RID: 954
		public enum RefreshMode
		{
			// Token: 0x04000A45 RID: 2629
			Automatic,
			// Token: 0x04000A46 RID: 2630
			EveryFrame,
			// Token: 0x04000A47 RID: 2631
			ViaScripting
		}

		// Token: 0x020003BB RID: 955
		public enum QualityMode
		{
			// Token: 0x04000A49 RID: 2633
			Low,
			// Token: 0x04000A4A RID: 2634
			Normal
		}

		// Token: 0x020003BC RID: 956
		public enum DataFormat
		{
			// Token: 0x04000A4C RID: 2636
			HalfFloat,
			// Token: 0x04000A4D RID: 2637
			Float
		}

		// Token: 0x020003BD RID: 957
		// (Invoke) Token: 0x06001213 RID: 4627
		private delegate bool get_isFeatureSupportedDelegate();

		// Token: 0x020003BE RID: 958
		// (Invoke) Token: 0x06001215 RID: 4629
		private delegate float get_probeDensityDelegate(IntPtr @this);

		// Token: 0x020003BF RID: 959
		// (Invoke) Token: 0x06001217 RID: 4631
		private delegate void set_probeDensityDelegate(IntPtr @this, float value);

		// Token: 0x020003C0 RID: 960
		// (Invoke) Token: 0x06001219 RID: 4633
		private delegate int get_gridResolutionXDelegate(IntPtr @this);

		// Token: 0x020003C1 RID: 961
		// (Invoke) Token: 0x0600121B RID: 4635
		private delegate void set_gridResolutionXDelegate(IntPtr @this, int value);

		// Token: 0x020003C2 RID: 962
		// (Invoke) Token: 0x0600121D RID: 4637
		private delegate int get_gridResolutionYDelegate(IntPtr @this);

		// Token: 0x020003C3 RID: 963
		// (Invoke) Token: 0x0600121F RID: 4639
		private delegate void set_gridResolutionYDelegate(IntPtr @this, int value);

		// Token: 0x020003C4 RID: 964
		// (Invoke) Token: 0x06001221 RID: 4641
		private delegate int get_gridResolutionZDelegate(IntPtr @this);

		// Token: 0x020003C5 RID: 965
		// (Invoke) Token: 0x06001223 RID: 4643
		private delegate void set_gridResolutionZDelegate(IntPtr @this, int value);

		// Token: 0x020003C6 RID: 966
		// (Invoke) Token: 0x06001225 RID: 4645
		private delegate LightProbeProxyVolume.BoundingBoxMode get_boundingBoxModeDelegate(IntPtr @this);

		// Token: 0x020003C7 RID: 967
		// (Invoke) Token: 0x06001227 RID: 4647
		private delegate void set_boundingBoxModeDelegate(IntPtr @this, LightProbeProxyVolume.BoundingBoxMode value);

		// Token: 0x020003C8 RID: 968
		// (Invoke) Token: 0x06001229 RID: 4649
		private delegate LightProbeProxyVolume.ResolutionMode get_resolutionModeDelegate(IntPtr @this);

		// Token: 0x020003C9 RID: 969
		// (Invoke) Token: 0x0600122B RID: 4651
		private delegate void set_resolutionModeDelegate(IntPtr @this, LightProbeProxyVolume.ResolutionMode value);

		// Token: 0x020003CA RID: 970
		// (Invoke) Token: 0x0600122D RID: 4653
		private delegate LightProbeProxyVolume.ProbePositionMode get_probePositionModeDelegate(IntPtr @this);

		// Token: 0x020003CB RID: 971
		// (Invoke) Token: 0x0600122F RID: 4655
		private delegate void set_probePositionModeDelegate(IntPtr @this, LightProbeProxyVolume.ProbePositionMode value);

		// Token: 0x020003CC RID: 972
		// (Invoke) Token: 0x06001231 RID: 4657
		private delegate LightProbeProxyVolume.RefreshMode get_refreshModeDelegate(IntPtr @this);

		// Token: 0x020003CD RID: 973
		// (Invoke) Token: 0x06001233 RID: 4659
		private delegate void set_refreshModeDelegate(IntPtr @this, LightProbeProxyVolume.RefreshMode value);

		// Token: 0x020003CE RID: 974
		// (Invoke) Token: 0x06001235 RID: 4661
		private delegate LightProbeProxyVolume.QualityMode get_qualityModeDelegate(IntPtr @this);

		// Token: 0x020003CF RID: 975
		// (Invoke) Token: 0x06001237 RID: 4663
		private delegate void set_qualityModeDelegate(IntPtr @this, LightProbeProxyVolume.QualityMode value);

		// Token: 0x020003D0 RID: 976
		// (Invoke) Token: 0x06001239 RID: 4665
		private delegate LightProbeProxyVolume.DataFormat get_dataFormatDelegate(IntPtr @this);

		// Token: 0x020003D1 RID: 977
		// (Invoke) Token: 0x0600123B RID: 4667
		private delegate void set_dataFormatDelegate(IntPtr @this, LightProbeProxyVolume.DataFormat value);

		// Token: 0x020003D2 RID: 978
		// (Invoke) Token: 0x0600123D RID: 4669
		private delegate void SetDirtyFlagDelegate(IntPtr @this, bool flag);

		// Token: 0x020003D3 RID: 979
		// (Invoke) Token: 0x0600123F RID: 4671
		private delegate void get_boundsGlobal_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020003D4 RID: 980
		// (Invoke) Token: 0x06001241 RID: 4673
		private delegate void get_sizeCustom_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020003D5 RID: 981
		// (Invoke) Token: 0x06001243 RID: 4675
		private delegate void set_sizeCustom_InjectedDelegate(IntPtr @this, IntPtr value);

		// Token: 0x020003D6 RID: 982
		// (Invoke) Token: 0x06001245 RID: 4677
		private delegate void get_originCustom_InjectedDelegate(IntPtr @this, [Out] IntPtr ret);

		// Token: 0x020003D7 RID: 983
		// (Invoke) Token: 0x06001247 RID: 4679
		private delegate void set_originCustom_InjectedDelegate(IntPtr @this, IntPtr value);
	}
}
