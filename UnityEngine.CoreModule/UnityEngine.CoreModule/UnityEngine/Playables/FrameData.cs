using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Playables
{
	// Token: 0x0200091C RID: 2332
	[StructLayout(2)]
	public struct FrameData
	{
		// Token: 0x060031DD RID: 12765 RVA: 0x000A1378 File Offset: 0x0009F578
		[CallerCount(0)]
		public unsafe bool HasFlags(FrameData.Flags flag)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref flag;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameData.NativeMethodInfoPtr_HasFlags_Private_Boolean_Flags_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x060031DE RID: 12766 RVA: 0x000A13CC File Offset: 0x0009F5CC
		public unsafe float deltaTime
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 845265, RefRangeEnd = 845266, XrefRangeStart = 845265, XrefRangeEnd = 845265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameData.NativeMethodInfoPtr_get_deltaTime_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x060031DF RID: 12767 RVA: 0x000A1410 File Offset: 0x0009F610
		public unsafe float effectiveSpeed
		{
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 837224, RefRangeEnd = 837230, XrefRangeStart = 837224, XrefRangeEnd = 837230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameData.NativeMethodInfoPtr_get_effectiveSpeed_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x060031E0 RID: 12768 RVA: 0x000A1454 File Offset: 0x0009F654
		public unsafe FrameData.EvaluationType evaluationType
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 845266, RefRangeEnd = 845267, XrefRangeStart = 845266, XrefRangeEnd = 845266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameData.NativeMethodInfoPtr_get_evaluationType_Public_get_EvaluationType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x060031E1 RID: 12769 RVA: 0x000A1498 File Offset: 0x0009F698
		public unsafe bool timeLooped
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 845267, RefRangeEnd = 845272, XrefRangeStart = 845267, XrefRangeEnd = 845267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameData.NativeMethodInfoPtr_get_timeLooped_Public_get_Boolean_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x060031E2 RID: 12770 RVA: 0x000A14DC File Offset: 0x0009F6DC
		public unsafe PlayableOutput output
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 653749, RefRangeEnd = 653756, XrefRangeStart = 653749, XrefRangeEnd = 653756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FrameData.NativeMethodInfoPtr_get_output_Public_get_PlayableOutput_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060031E3 RID: 12771 RVA: 0x000A1520 File Offset: 0x0009F720
		// Note: this type is marked as 'beforefieldinit'.
		static FrameData()
		{
			Il2CppClassPointerStore<FrameData>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Playables", "FrameData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FrameData>.NativeClassPtr);
			FrameData.NativeFieldInfoPtr_m_FrameID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_FrameID");
			FrameData.NativeFieldInfoPtr_m_DeltaTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_DeltaTime");
			FrameData.NativeFieldInfoPtr_m_Weight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_Weight");
			FrameData.NativeFieldInfoPtr_m_EffectiveWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_EffectiveWeight");
			FrameData.NativeFieldInfoPtr_m_EffectiveParentDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_EffectiveParentDelay");
			FrameData.NativeFieldInfoPtr_m_EffectiveParentSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_EffectiveParentSpeed");
			FrameData.NativeFieldInfoPtr_m_EffectiveSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_EffectiveSpeed");
			FrameData.NativeFieldInfoPtr_m_Flags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_Flags");
			FrameData.NativeFieldInfoPtr_m_Output = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FrameData>.NativeClassPtr, "m_Output");
			FrameData.NativeMethodInfoPtr_HasFlags_Private_Boolean_Flags_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameData>.NativeClassPtr, 100666979);
			FrameData.NativeMethodInfoPtr_get_deltaTime_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameData>.NativeClassPtr, 100666980);
			FrameData.NativeMethodInfoPtr_get_effectiveSpeed_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameData>.NativeClassPtr, 100666981);
			FrameData.NativeMethodInfoPtr_get_evaluationType_Public_get_EvaluationType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameData>.NativeClassPtr, 100666982);
			FrameData.NativeMethodInfoPtr_get_timeLooped_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameData>.NativeClassPtr, 100666983);
			FrameData.NativeMethodInfoPtr_get_output_Public_get_PlayableOutput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FrameData>.NativeClassPtr, 100666984);
		}

		// Token: 0x060031E4 RID: 12772 RVA: 0x000A167C File Offset: 0x0009F87C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FrameData>.NativeClassPtr, ref this));
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x060031E5 RID: 12773 RVA: 0x000A1690 File Offset: 0x0009F890
		public ulong frameId
		{
			get
			{
				return this.m_FrameID;
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x060031E6 RID: 12774 RVA: 0x000A16A8 File Offset: 0x0009F8A8
		public float weight
		{
			get
			{
				return this.m_Weight;
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x060031E7 RID: 12775 RVA: 0x000A16C0 File Offset: 0x0009F8C0
		public float effectiveWeight
		{
			get
			{
				return this.m_EffectiveWeight;
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x060031E8 RID: 12776 RVA: 0x000A16D8 File Offset: 0x0009F8D8
		public double effectiveParentDelay
		{
			get
			{
				return this.m_EffectiveParentDelay;
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x060031E9 RID: 12777 RVA: 0x000A16F0 File Offset: 0x0009F8F0
		public float effectiveParentSpeed
		{
			get
			{
				return this.m_EffectiveParentSpeed;
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x060031EA RID: 12778 RVA: 0x000A1708 File Offset: 0x0009F908
		public bool seekOccurred
		{
			get
			{
				return this.HasFlags(FrameData.Flags.SeekOccured);
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x060031EB RID: 12779 RVA: 0x000A1724 File Offset: 0x0009F924
		public bool timeHeld
		{
			get
			{
				return this.HasFlags(FrameData.Flags.Hold);
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x060031EC RID: 12780 RVA: 0x000A1740 File Offset: 0x0009F940
		public PlayState effectivePlayState
		{
			get
			{
				bool flag = this.HasFlags(FrameData.Flags.EffectivePlayStateDelayed);
				PlayState playState;
				if (flag)
				{
					playState = PlayState.Delayed;
				}
				else
				{
					bool flag2 = this.HasFlags(FrameData.Flags.EffectivePlayStatePlaying);
					if (flag2)
					{
						playState = PlayState.Playing;
					}
					else
					{
						playState = PlayState.Paused;
					}
				}
				return playState;
			}
		}

		// Token: 0x04001F9F RID: 8095
		private static readonly IntPtr NativeFieldInfoPtr_m_FrameID;

		// Token: 0x04001FA0 RID: 8096
		private static readonly IntPtr NativeFieldInfoPtr_m_DeltaTime;

		// Token: 0x04001FA1 RID: 8097
		private static readonly IntPtr NativeFieldInfoPtr_m_Weight;

		// Token: 0x04001FA2 RID: 8098
		private static readonly IntPtr NativeFieldInfoPtr_m_EffectiveWeight;

		// Token: 0x04001FA3 RID: 8099
		private static readonly IntPtr NativeFieldInfoPtr_m_EffectiveParentDelay;

		// Token: 0x04001FA4 RID: 8100
		private static readonly IntPtr NativeFieldInfoPtr_m_EffectiveParentSpeed;

		// Token: 0x04001FA5 RID: 8101
		private static readonly IntPtr NativeFieldInfoPtr_m_EffectiveSpeed;

		// Token: 0x04001FA6 RID: 8102
		private static readonly IntPtr NativeFieldInfoPtr_m_Flags;

		// Token: 0x04001FA7 RID: 8103
		private static readonly IntPtr NativeFieldInfoPtr_m_Output;

		// Token: 0x04001FA8 RID: 8104
		private static readonly IntPtr NativeMethodInfoPtr_HasFlags_Private_Boolean_Flags_0;

		// Token: 0x04001FA9 RID: 8105
		private static readonly IntPtr NativeMethodInfoPtr_get_deltaTime_Public_get_Single_0;

		// Token: 0x04001FAA RID: 8106
		private static readonly IntPtr NativeMethodInfoPtr_get_effectiveSpeed_Public_get_Single_0;

		// Token: 0x04001FAB RID: 8107
		private static readonly IntPtr NativeMethodInfoPtr_get_evaluationType_Public_get_EvaluationType_0;

		// Token: 0x04001FAC RID: 8108
		private static readonly IntPtr NativeMethodInfoPtr_get_timeLooped_Public_get_Boolean_0;

		// Token: 0x04001FAD RID: 8109
		private static readonly IntPtr NativeMethodInfoPtr_get_output_Public_get_PlayableOutput_0;

		// Token: 0x04001FAE RID: 8110
		[FieldOffset(0)]
		public ulong m_FrameID;

		// Token: 0x04001FAF RID: 8111
		[FieldOffset(8)]
		public double m_DeltaTime;

		// Token: 0x04001FB0 RID: 8112
		[FieldOffset(16)]
		public float m_Weight;

		// Token: 0x04001FB1 RID: 8113
		[FieldOffset(20)]
		public float m_EffectiveWeight;

		// Token: 0x04001FB2 RID: 8114
		[FieldOffset(24)]
		public double m_EffectiveParentDelay;

		// Token: 0x04001FB3 RID: 8115
		[FieldOffset(32)]
		public float m_EffectiveParentSpeed;

		// Token: 0x04001FB4 RID: 8116
		[FieldOffset(36)]
		public float m_EffectiveSpeed;

		// Token: 0x04001FB5 RID: 8117
		[FieldOffset(40)]
		public FrameData.Flags m_Flags;

		// Token: 0x04001FB6 RID: 8118
		[FieldOffset(48)]
		public PlayableOutput m_Output;

		// Token: 0x0200091D RID: 2333
		[Flags]
		public enum Flags
		{
			// Token: 0x04001FB8 RID: 8120
			Evaluate = 1,
			// Token: 0x04001FB9 RID: 8121
			SeekOccured = 2,
			// Token: 0x04001FBA RID: 8122
			Loop = 4,
			// Token: 0x04001FBB RID: 8123
			Hold = 8,
			// Token: 0x04001FBC RID: 8124
			EffectivePlayStateDelayed = 16,
			// Token: 0x04001FBD RID: 8125
			EffectivePlayStatePlaying = 32
		}

		// Token: 0x0200091E RID: 2334
		public enum EvaluationType
		{
			// Token: 0x04001FBF RID: 8127
			Evaluate,
			// Token: 0x04001FC0 RID: 8128
			Playback
		}
	}
}
