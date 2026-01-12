using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x020000CE RID: 206
	[StructLayout(2)]
	public struct Keyframe
	{
		// Token: 0x06000367 RID: 871 RVA: 0x0000CB84 File Offset: 0x0000AD84
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 749454, RefRangeEnd = 749464, XrefRangeStart = 749454, XrefRangeEnd = 749454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Keyframe(float time, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Keyframe.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000CBDC File Offset: 0x0000ADDC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 749464, RefRangeEnd = 749476, XrefRangeStart = 749464, XrefRangeEnd = 749464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Keyframe(float time, float value, float inTangent, float outTangent)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref time;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inTangent;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref outTangent;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Keyframe.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000CC5C File Offset: 0x0000AE5C
		// (set) Token: 0x0600036A RID: 874 RVA: 0x0000CCA0 File Offset: 0x0000AEA0
		public unsafe float time
		{
			[CallerCount(423)]
			[CachedScanResults(RefRangeStart = 749476, RefRangeEnd = 749899, XrefRangeStart = 749476, XrefRangeEnd = 749476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Keyframe.NativeMethodInfoPtr_get_time_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(51)]
			[CachedScanResults(RefRangeStart = 749899, RefRangeEnd = 749950, XrefRangeStart = 749899, XrefRangeEnd = 749899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Keyframe.NativeMethodInfoPtr_set_time_Public_set_Void_Single_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000CCE8 File Offset: 0x0000AEE8
		// (set) Token: 0x06000370 RID: 880 RVA: 0x0000CF0E File Offset: 0x0000B10E
		public unsafe float value
		{
			[CallerCount(451)]
			[CachedScanResults(RefRangeStart = 749950, RefRangeEnd = 750401, XrefRangeStart = 749950, XrefRangeEnd = 749950, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Keyframe.NativeMethodInfoPtr_get_value_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Value = value;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000CD2C File Offset: 0x0000AF2C
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0000CF18 File Offset: 0x0000B118
		public unsafe float inTangent
		{
			[CallerCount(1004)]
			[CachedScanResults(RefRangeStart = 750401, RefRangeEnd = 751405, XrefRangeStart = 750401, XrefRangeEnd = 750401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Keyframe.NativeMethodInfoPtr_get_inTangent_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_InTangent = value;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0000CD70 File Offset: 0x0000AF70
		// (set) Token: 0x06000372 RID: 882 RVA: 0x0000CF22 File Offset: 0x0000B122
		public unsafe float outTangent
		{
			[CallerCount(976)]
			[CachedScanResults(RefRangeStart = 751405, RefRangeEnd = 752381, XrefRangeStart = 751405, XrefRangeEnd = 751405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Keyframe.NativeMethodInfoPtr_get_outTangent_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_OutTangent = value;
			}
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000CDB4 File Offset: 0x0000AFB4
		// Note: this type is marked as 'beforefieldinit'.
		static Keyframe()
		{
			Il2CppClassPointerStore<Keyframe>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Keyframe");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Keyframe>.NativeClassPtr);
			Keyframe.NativeFieldInfoPtr_m_Time = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, "m_Time");
			Keyframe.NativeFieldInfoPtr_m_Value = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, "m_Value");
			Keyframe.NativeFieldInfoPtr_m_InTangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, "m_InTangent");
			Keyframe.NativeFieldInfoPtr_m_OutTangent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, "m_OutTangent");
			Keyframe.NativeFieldInfoPtr_m_WeightedMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, "m_WeightedMode");
			Keyframe.NativeFieldInfoPtr_m_InWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, "m_InWeight");
			Keyframe.NativeFieldInfoPtr_m_OutWeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, "m_OutWeight");
			Keyframe.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, 100663515);
			Keyframe.NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, 100663516);
			Keyframe.NativeMethodInfoPtr_get_time_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, 100663517);
			Keyframe.NativeMethodInfoPtr_set_time_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, 100663518);
			Keyframe.NativeMethodInfoPtr_get_value_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, 100663519);
			Keyframe.NativeMethodInfoPtr_get_inTangent_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, 100663520);
			Keyframe.NativeMethodInfoPtr_get_outTangent_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, 100663521);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000CEFC File Offset: 0x0000B0FC
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Keyframe>.NativeClassPtr, ref this));
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000CF2C File Offset: 0x0000B12C
		// (set) Token: 0x06000374 RID: 884 RVA: 0x0000CF44 File Offset: 0x0000B144
		public float inWeight
		{
			get
			{
				return this.m_InWeight;
			}
			set
			{
				this.m_InWeight = value;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0000CF50 File Offset: 0x0000B150
		// (set) Token: 0x06000376 RID: 886 RVA: 0x0000CF68 File Offset: 0x0000B168
		public float outWeight
		{
			get
			{
				return this.m_OutWeight;
			}
			set
			{
				this.m_OutWeight = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0000CF74 File Offset: 0x0000B174
		// (set) Token: 0x06000378 RID: 888 RVA: 0x0000CF8C File Offset: 0x0000B18C
		public WeightedMode weightedMode
		{
			get
			{
				return (WeightedMode)this.m_WeightedMode;
			}
			set
			{
				this.m_WeightedMode = (int)value;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000379 RID: 889 RVA: 0x0000CF98 File Offset: 0x0000B198
		// (set) Token: 0x0600037A RID: 890 RVA: 0x0000CFB0 File Offset: 0x0000B1B0
		public int tangentMode
		{
			get
			{
				return this.tangentModeInternal;
			}
			set
			{
				this.tangentModeInternal = value;
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0000CFBC File Offset: 0x0000B1BC
		// (set) Token: 0x0600037C RID: 892 RVA: 0x0000854F File Offset: 0x0000674F
		public int tangentModeInternal
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeFieldInfoPtr_m_Time;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeFieldInfoPtr_m_Value;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeFieldInfoPtr_m_InTangent;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeFieldInfoPtr_m_OutTangent;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeFieldInfoPtr_m_WeightedMode;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeFieldInfoPtr_m_InWeight;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeFieldInfoPtr_m_OutWeight;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_0;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Single_Single_Single_Single_0;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeMethodInfoPtr_get_time_Public_get_Single_0;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeMethodInfoPtr_set_time_Public_set_Void_Single_0;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_get_Single_0;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeMethodInfoPtr_get_inTangent_Public_get_Single_0;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeMethodInfoPtr_get_outTangent_Public_get_Single_0;

		// Token: 0x0400029C RID: 668
		[FieldOffset(0)]
		public float m_Time;

		// Token: 0x0400029D RID: 669
		[FieldOffset(4)]
		public float m_Value;

		// Token: 0x0400029E RID: 670
		[FieldOffset(8)]
		public float m_InTangent;

		// Token: 0x0400029F RID: 671
		[FieldOffset(12)]
		public float m_OutTangent;

		// Token: 0x040002A0 RID: 672
		[FieldOffset(16)]
		public int m_WeightedMode;

		// Token: 0x040002A1 RID: 673
		[FieldOffset(20)]
		public float m_InWeight;

		// Token: 0x040002A2 RID: 674
		[FieldOffset(24)]
		public float m_OutWeight;
	}
}
