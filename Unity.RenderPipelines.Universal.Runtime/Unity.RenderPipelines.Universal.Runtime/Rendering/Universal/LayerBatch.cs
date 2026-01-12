using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000040 RID: 64
	[StructLayout(2)]
	public struct LayerBatch
	{
		// Token: 0x0600039F RID: 927 RVA: 0x0001394C File Offset: 0x00011B4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 724051, RefRangeEnd = 724053, XrefRangeStart = 724042, XrefRangeEnd = 724051, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InitRTIds(int index)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerBatch.NativeMethodInfoPtr_InitRTIds_Public_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00013994 File Offset: 0x00011B94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724053, XrefRangeEnd = 724055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderTargetIdentifier GetRTId(CommandBuffer cmd, RenderTextureDescriptor desc, int index)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desc;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref index;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerBatch.NativeMethodInfoPtr_GetRTId_Public_RenderTargetIdentifier_CommandBuffer_RenderTextureDescriptor_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00013A14 File Offset: 0x00011C14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 724055, XrefRangeEnd = 724056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseRT(CommandBuffer cmd)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cmd);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayerBatch.NativeMethodInfoPtr_ReleaseRT_Public_Void_CommandBuffer_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00013A60 File Offset: 0x00011C60
		// Note: this type is marked as 'beforefieldinit'.
		static LayerBatch()
		{
			Il2CppClassPointerStore<LayerBatch>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "LayerBatch");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr);
			LayerBatch.NativeFieldInfoPtr_startLayerID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, "startLayerID");
			LayerBatch.NativeFieldInfoPtr_endLayerValue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, "endLayerValue");
			LayerBatch.NativeFieldInfoPtr_layerRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, "layerRange");
			LayerBatch.NativeFieldInfoPtr_lightStats = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, "lightStats");
			LayerBatch.NativeFieldInfoPtr_renderTargetIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, "renderTargetIds");
			LayerBatch.NativeFieldInfoPtr_renderTargetUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, "renderTargetUsed");
			LayerBatch.NativeMethodInfoPtr_InitRTIds_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, 100663711);
			LayerBatch.NativeMethodInfoPtr_GetRTId_Public_RenderTargetIdentifier_CommandBuffer_RenderTextureDescriptor_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, 100663712);
			LayerBatch.NativeMethodInfoPtr_ReleaseRT_Public_Void_CommandBuffer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, 100663713);
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x00013B44 File Offset: 0x00011D44
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, ref this));
		}

		// Token: 0x040002F7 RID: 759
		private static readonly IntPtr NativeFieldInfoPtr_startLayerID;

		// Token: 0x040002F8 RID: 760
		private static readonly IntPtr NativeFieldInfoPtr_endLayerValue;

		// Token: 0x040002F9 RID: 761
		private static readonly IntPtr NativeFieldInfoPtr_layerRange;

		// Token: 0x040002FA RID: 762
		private static readonly IntPtr NativeFieldInfoPtr_lightStats;

		// Token: 0x040002FB RID: 763
		private static readonly IntPtr NativeFieldInfoPtr_renderTargetIds;

		// Token: 0x040002FC RID: 764
		private static readonly IntPtr NativeFieldInfoPtr_renderTargetUsed;

		// Token: 0x040002FD RID: 765
		private static readonly IntPtr NativeMethodInfoPtr_InitRTIds_Public_Void_Int32_0;

		// Token: 0x040002FE RID: 766
		private static readonly IntPtr NativeMethodInfoPtr_GetRTId_Public_RenderTargetIdentifier_CommandBuffer_RenderTextureDescriptor_Int32_0;

		// Token: 0x040002FF RID: 767
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseRT_Public_Void_CommandBuffer_0;

		// Token: 0x04000300 RID: 768
		[FieldOffset(0)]
		public int startLayerID;

		// Token: 0x04000301 RID: 769
		[FieldOffset(4)]
		public int endLayerValue;

		// Token: 0x04000302 RID: 770
		[FieldOffset(8)]
		public SortingLayerRange layerRange;

		// Token: 0x04000303 RID: 771
		[FieldOffset(12)]
		public LightStats lightStats;

		// Token: 0x04000304 RID: 772
		[FieldOffset(32)]
		public LayerBatch._renderTargetIds_e__FixedBuffer renderTargetIds;

		// Token: 0x04000305 RID: 773
		[FieldOffset(48)]
		public LayerBatch._renderTargetUsed_e__FixedBuffer renderTargetUsed;

		// Token: 0x02000041 RID: 65
		[ObfuscatedName("UnityEngine.Rendering.Universal.LayerBatch/<renderTargetIds>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _renderTargetIds_e__FixedBuffer
		{
			// Token: 0x060003A4 RID: 932 RVA: 0x00013B56 File Offset: 0x00011D56
			// Note: this type is marked as 'beforefieldinit'.
			static _renderTargetIds_e__FixedBuffer()
			{
				Il2CppClassPointerStore<LayerBatch._renderTargetIds_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, "<renderTargetIds>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerBatch._renderTargetIds_e__FixedBuffer>.NativeClassPtr);
				LayerBatch._renderTargetIds_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBatch._renderTargetIds_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x060003A5 RID: 933 RVA: 0x00013B8A File Offset: 0x00011D8A
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LayerBatch._renderTargetIds_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04000306 RID: 774
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04000307 RID: 775
			[FieldOffset(0)]
			public int FixedElementField;
		}

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("UnityEngine.Rendering.Universal.LayerBatch/<renderTargetUsed>e__FixedBuffer")]
		[StructLayout(2)]
		public struct _renderTargetUsed_e__FixedBuffer
		{
			// Token: 0x060003A6 RID: 934 RVA: 0x00013B9C File Offset: 0x00011D9C
			// Note: this type is marked as 'beforefieldinit'.
			static _renderTargetUsed_e__FixedBuffer()
			{
				Il2CppClassPointerStore<LayerBatch._renderTargetUsed_e__FixedBuffer>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LayerBatch>.NativeClassPtr, "<renderTargetUsed>e__FixedBuffer");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayerBatch._renderTargetUsed_e__FixedBuffer>.NativeClassPtr);
				LayerBatch._renderTargetUsed_e__FixedBuffer.NativeFieldInfoPtr_FixedElementField = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayerBatch._renderTargetUsed_e__FixedBuffer>.NativeClassPtr, "FixedElementField");
			}

			// Token: 0x060003A7 RID: 935 RVA: 0x00013BD0 File Offset: 0x00011DD0
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<LayerBatch._renderTargetUsed_e__FixedBuffer>.NativeClassPtr, ref this));
			}

			// Token: 0x04000308 RID: 776
			private static readonly IntPtr NativeFieldInfoPtr_FixedElementField;

			// Token: 0x04000309 RID: 777
			[FieldOffset(0)]
			[MarshalAs(4)]
			public bool FixedElementField;
		}
	}
}
