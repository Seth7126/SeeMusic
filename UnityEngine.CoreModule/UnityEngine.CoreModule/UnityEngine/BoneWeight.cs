using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x0200043E RID: 1086
	[Serializable]
	[StructLayout(2)]
	public struct BoneWeight
	{
		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x000376C4 File Offset: 0x000358C4
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x00037B92 File Offset: 0x00035D92
		public unsafe float weight0
		{
			[CallerCount(423)]
			[CachedScanResults(RefRangeStart = 749476, RefRangeEnd = 749899, XrefRangeStart = 749476, XrefRangeEnd = 749899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_get_weight0_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Weight0 = value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x00037708 File Offset: 0x00035908
		// (set) Token: 0x06001450 RID: 5200 RVA: 0x00037B9C File Offset: 0x00035D9C
		public unsafe float weight1
		{
			[CallerCount(451)]
			[CachedScanResults(RefRangeStart = 749950, RefRangeEnd = 750401, XrefRangeStart = 749950, XrefRangeEnd = 750401, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_get_weight1_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Weight1 = value;
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x0003774C File Offset: 0x0003594C
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x00037BA6 File Offset: 0x00035DA6
		public unsafe float weight2
		{
			[CallerCount(1004)]
			[CachedScanResults(RefRangeStart = 750401, RefRangeEnd = 751405, XrefRangeStart = 750401, XrefRangeEnd = 751405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_get_weight2_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Weight2 = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06001445 RID: 5189 RVA: 0x00037790 File Offset: 0x00035990
		// (set) Token: 0x06001452 RID: 5202 RVA: 0x00037BB0 File Offset: 0x00035DB0
		public unsafe float weight3
		{
			[CallerCount(976)]
			[CachedScanResults(RefRangeStart = 751405, RefRangeEnd = 752381, XrefRangeStart = 751405, XrefRangeEnd = 752381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_get_weight3_Public_get_Single_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_Weight3 = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x000377D4 File Offset: 0x000359D4
		// (set) Token: 0x06001453 RID: 5203 RVA: 0x00037BBA File Offset: 0x00035DBA
		public unsafe int boneIndex0
		{
			[CallerCount(37)]
			[CachedScanResults(RefRangeStart = 659993, RefRangeEnd = 660030, XrefRangeStart = 659993, XrefRangeEnd = 660030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_get_boneIndex0_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_BoneIndex0 = value;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x00037818 File Offset: 0x00035A18
		// (set) Token: 0x06001454 RID: 5204 RVA: 0x00037BC4 File Offset: 0x00035DC4
		public unsafe int boneIndex1
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 661230, RefRangeEnd = 661237, XrefRangeStart = 661230, XrefRangeEnd = 661237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_get_boneIndex1_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_BoneIndex1 = value;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x0003785C File Offset: 0x00035A5C
		// (set) Token: 0x06001455 RID: 5205 RVA: 0x00037BCE File Offset: 0x00035DCE
		public unsafe int boneIndex2
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 623728, RefRangeEnd = 623783, XrefRangeStart = 623728, XrefRangeEnd = 623783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_get_boneIndex2_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_BoneIndex2 = value;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06001449 RID: 5193 RVA: 0x000378A0 File Offset: 0x00035AA0
		// (set) Token: 0x06001456 RID: 5206 RVA: 0x00037BD8 File Offset: 0x00035DD8
		public unsafe int boneIndex3
		{
			[CallerCount(0)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_get_boneIndex3_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_BoneIndex3 = value;
			}
		}

		// Token: 0x0600144A RID: 5194 RVA: 0x000378E4 File Offset: 0x00035AE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769110, XrefRangeEnd = 769118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x00037928 File Offset: 0x00035B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 769118, XrefRangeEnd = 769122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00037980 File Offset: 0x00035B80
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 769126, RefRangeEnd = 769127, XrefRangeStart = 769122, XrefRangeEnd = 769126, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(BoneWeight other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BoneWeight.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_BoneWeight_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x000379D4 File Offset: 0x00035BD4
		// Note: this type is marked as 'beforefieldinit'.
		static BoneWeight()
		{
			Il2CppClassPointerStore<BoneWeight>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "BoneWeight");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr);
			BoneWeight.NativeFieldInfoPtr_m_Weight0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, "m_Weight0");
			BoneWeight.NativeFieldInfoPtr_m_Weight1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, "m_Weight1");
			BoneWeight.NativeFieldInfoPtr_m_Weight2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, "m_Weight2");
			BoneWeight.NativeFieldInfoPtr_m_Weight3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, "m_Weight3");
			BoneWeight.NativeFieldInfoPtr_m_BoneIndex0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, "m_BoneIndex0");
			BoneWeight.NativeFieldInfoPtr_m_BoneIndex1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, "m_BoneIndex1");
			BoneWeight.NativeFieldInfoPtr_m_BoneIndex2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, "m_BoneIndex2");
			BoneWeight.NativeFieldInfoPtr_m_BoneIndex3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, "m_BoneIndex3");
			BoneWeight.NativeMethodInfoPtr_get_weight0_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664454);
			BoneWeight.NativeMethodInfoPtr_get_weight1_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664455);
			BoneWeight.NativeMethodInfoPtr_get_weight2_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664456);
			BoneWeight.NativeMethodInfoPtr_get_weight3_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664457);
			BoneWeight.NativeMethodInfoPtr_get_boneIndex0_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664458);
			BoneWeight.NativeMethodInfoPtr_get_boneIndex1_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664459);
			BoneWeight.NativeMethodInfoPtr_get_boneIndex2_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664460);
			BoneWeight.NativeMethodInfoPtr_get_boneIndex3_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664461);
			BoneWeight.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664462);
			BoneWeight.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664463);
			BoneWeight.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_BoneWeight_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, 100664464);
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x00037B80 File Offset: 0x00035D80
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<BoneWeight>.NativeClassPtr, ref this));
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x00037BE4 File Offset: 0x00035DE4
		public static bool operator ==(BoneWeight lhs, BoneWeight rhs)
		{
			return lhs.boneIndex0 == rhs.boneIndex0 && lhs.boneIndex1 == rhs.boneIndex1 && lhs.boneIndex2 == rhs.boneIndex2 && lhs.boneIndex3 == rhs.boneIndex3 && new Vector4(lhs.weight0, lhs.weight1, lhs.weight2, lhs.weight3) == new Vector4(rhs.weight0, rhs.weight1, rhs.weight2, rhs.weight3);
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x00037C80 File Offset: 0x00035E80
		public static bool operator !=(BoneWeight lhs, BoneWeight rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeFieldInfoPtr_m_Weight0;

		// Token: 0x04000B31 RID: 2865
		private static readonly IntPtr NativeFieldInfoPtr_m_Weight1;

		// Token: 0x04000B32 RID: 2866
		private static readonly IntPtr NativeFieldInfoPtr_m_Weight2;

		// Token: 0x04000B33 RID: 2867
		private static readonly IntPtr NativeFieldInfoPtr_m_Weight3;

		// Token: 0x04000B34 RID: 2868
		private static readonly IntPtr NativeFieldInfoPtr_m_BoneIndex0;

		// Token: 0x04000B35 RID: 2869
		private static readonly IntPtr NativeFieldInfoPtr_m_BoneIndex1;

		// Token: 0x04000B36 RID: 2870
		private static readonly IntPtr NativeFieldInfoPtr_m_BoneIndex2;

		// Token: 0x04000B37 RID: 2871
		private static readonly IntPtr NativeFieldInfoPtr_m_BoneIndex3;

		// Token: 0x04000B38 RID: 2872
		private static readonly IntPtr NativeMethodInfoPtr_get_weight0_Public_get_Single_0;

		// Token: 0x04000B39 RID: 2873
		private static readonly IntPtr NativeMethodInfoPtr_get_weight1_Public_get_Single_0;

		// Token: 0x04000B3A RID: 2874
		private static readonly IntPtr NativeMethodInfoPtr_get_weight2_Public_get_Single_0;

		// Token: 0x04000B3B RID: 2875
		private static readonly IntPtr NativeMethodInfoPtr_get_weight3_Public_get_Single_0;

		// Token: 0x04000B3C RID: 2876
		private static readonly IntPtr NativeMethodInfoPtr_get_boneIndex0_Public_get_Int32_0;

		// Token: 0x04000B3D RID: 2877
		private static readonly IntPtr NativeMethodInfoPtr_get_boneIndex1_Public_get_Int32_0;

		// Token: 0x04000B3E RID: 2878
		private static readonly IntPtr NativeMethodInfoPtr_get_boneIndex2_Public_get_Int32_0;

		// Token: 0x04000B3F RID: 2879
		private static readonly IntPtr NativeMethodInfoPtr_get_boneIndex3_Public_get_Int32_0;

		// Token: 0x04000B40 RID: 2880
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04000B41 RID: 2881
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000B42 RID: 2882
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_BoneWeight_0;

		// Token: 0x04000B43 RID: 2883
		[FieldOffset(0)]
		public float m_Weight0;

		// Token: 0x04000B44 RID: 2884
		[FieldOffset(4)]
		public float m_Weight1;

		// Token: 0x04000B45 RID: 2885
		[FieldOffset(8)]
		public float m_Weight2;

		// Token: 0x04000B46 RID: 2886
		[FieldOffset(12)]
		public float m_Weight3;

		// Token: 0x04000B47 RID: 2887
		[FieldOffset(16)]
		public int m_BoneIndex0;

		// Token: 0x04000B48 RID: 2888
		[FieldOffset(20)]
		public int m_BoneIndex1;

		// Token: 0x04000B49 RID: 2889
		[FieldOffset(24)]
		public int m_BoneIndex2;

		// Token: 0x04000B4A RID: 2890
		[FieldOffset(28)]
		public int m_BoneIndex3;
	}
}
