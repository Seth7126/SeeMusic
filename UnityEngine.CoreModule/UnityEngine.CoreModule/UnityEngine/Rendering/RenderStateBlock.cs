using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x020008EE RID: 2286
	[StructLayout(2)]
	public struct RenderStateBlock
	{
		// Token: 0x06002F8B RID: 12171 RVA: 0x00099194 File Offset: 0x00097394
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 844053, RefRangeEnd = 844058, XrefRangeStart = 844040, XrefRangeEnd = 844053, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RenderStateBlock(RenderStateMask mask)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mask;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr__ctor_Public_Void_RenderStateMask_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06002F9B RID: 12187 RVA: 0x00099760 File Offset: 0x00097960
		// (set) Token: 0x06002F8C RID: 12172 RVA: 0x000991DC File Offset: 0x000973DC
		public unsafe BlendState blendState
		{
			get
			{
				return this.m_BlendState;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844058, RefRangeEnd = 844060, XrefRangeStart = 844058, XrefRangeEnd = 844058, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_set_blendState_Public_set_Void_BlendState_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06002F9C RID: 12188 RVA: 0x00099778 File Offset: 0x00097978
		// (set) Token: 0x06002F8D RID: 12173 RVA: 0x00099224 File Offset: 0x00097424
		public unsafe RasterState rasterState
		{
			get
			{
				return this.m_RasterState;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844060, RefRangeEnd = 844062, XrefRangeStart = 844060, XrefRangeEnd = 844060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_set_rasterState_Public_set_Void_RasterState_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06002F8E RID: 12174 RVA: 0x0009926C File Offset: 0x0009746C
		// (set) Token: 0x06002F8F RID: 12175 RVA: 0x000992B0 File Offset: 0x000974B0
		public unsafe DepthState depthState
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844062, RefRangeEnd = 844063, XrefRangeStart = 844062, XrefRangeEnd = 844062, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_get_depthState_Public_get_DepthState_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 844063, RefRangeEnd = 844066, XrefRangeStart = 844063, XrefRangeEnd = 844063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_set_depthState_Public_set_Void_DepthState_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06002F90 RID: 12176 RVA: 0x000992F8 File Offset: 0x000974F8
		// (set) Token: 0x06002F91 RID: 12177 RVA: 0x0009933C File Offset: 0x0009753C
		public unsafe StencilState stencilState
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 844066, RefRangeEnd = 844068, XrefRangeStart = 844066, XrefRangeEnd = 844066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_get_stencilState_Public_get_StencilState_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 844068, RefRangeEnd = 844074, XrefRangeStart = 844068, XrefRangeEnd = 844068, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_set_stencilState_Public_set_Void_StencilState_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06002F92 RID: 12178 RVA: 0x00099384 File Offset: 0x00097584
		// (set) Token: 0x06002F93 RID: 12179 RVA: 0x000993C8 File Offset: 0x000975C8
		public unsafe int stencilReference
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 844074, RefRangeEnd = 844075, XrefRangeStart = 844074, XrefRangeEnd = 844074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_get_stencilReference_Public_get_Int32_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 54245, RefRangeEnd = 54250, XrefRangeStart = 54245, XrefRangeEnd = 54250, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_set_stencilReference_Public_set_Void_Int32_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06002F94 RID: 12180 RVA: 0x00099410 File Offset: 0x00097610
		// (set) Token: 0x06002F95 RID: 12181 RVA: 0x00099454 File Offset: 0x00097654
		public unsafe RenderStateMask mask
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 661852, RefRangeEnd = 661859, XrefRangeStart = 661852, XrefRangeEnd = 661859, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_get_mask_Public_get_RenderStateMask_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 521105, RefRangeEnd = 521116, XrefRangeStart = 521105, XrefRangeEnd = 521116, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_set_mask_Public_set_Void_RenderStateMask_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06002F96 RID: 12182 RVA: 0x0009949C File Offset: 0x0009769C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 844081, RefRangeEnd = 844082, XrefRangeStart = 844075, XrefRangeEnd = 844081, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(RenderStateBlock other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderStateBlock_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F97 RID: 12183 RVA: 0x000994F0 File Offset: 0x000976F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844082, XrefRangeEnd = 844086, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002F98 RID: 12184 RVA: 0x00099548 File Offset: 0x00097748
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 844086, XrefRangeEnd = 844096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RenderStateBlock.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002F99 RID: 12185 RVA: 0x0009958C File Offset: 0x0009778C
		// Note: this type is marked as 'beforefieldinit'.
		static RenderStateBlock()
		{
			Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "RenderStateBlock");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr);
			RenderStateBlock.NativeFieldInfoPtr_m_BlendState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, "m_BlendState");
			RenderStateBlock.NativeFieldInfoPtr_m_RasterState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, "m_RasterState");
			RenderStateBlock.NativeFieldInfoPtr_m_DepthState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, "m_DepthState");
			RenderStateBlock.NativeFieldInfoPtr_m_StencilState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, "m_StencilState");
			RenderStateBlock.NativeFieldInfoPtr_m_StencilReference = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, "m_StencilReference");
			RenderStateBlock.NativeFieldInfoPtr_m_Mask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, "m_Mask");
			RenderStateBlock.NativeMethodInfoPtr__ctor_Public_Void_RenderStateMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666769);
			RenderStateBlock.NativeMethodInfoPtr_set_blendState_Public_set_Void_BlendState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666770);
			RenderStateBlock.NativeMethodInfoPtr_set_rasterState_Public_set_Void_RasterState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666771);
			RenderStateBlock.NativeMethodInfoPtr_get_depthState_Public_get_DepthState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666772);
			RenderStateBlock.NativeMethodInfoPtr_set_depthState_Public_set_Void_DepthState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666773);
			RenderStateBlock.NativeMethodInfoPtr_get_stencilState_Public_get_StencilState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666774);
			RenderStateBlock.NativeMethodInfoPtr_set_stencilState_Public_set_Void_StencilState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666775);
			RenderStateBlock.NativeMethodInfoPtr_get_stencilReference_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666776);
			RenderStateBlock.NativeMethodInfoPtr_set_stencilReference_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666777);
			RenderStateBlock.NativeMethodInfoPtr_get_mask_Public_get_RenderStateMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666778);
			RenderStateBlock.NativeMethodInfoPtr_set_mask_Public_set_Void_RenderStateMask_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666779);
			RenderStateBlock.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderStateBlock_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666780);
			RenderStateBlock.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666781);
			RenderStateBlock.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, 100666782);
		}

		// Token: 0x06002F9A RID: 12186 RVA: 0x0009974C File Offset: 0x0009794C
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RenderStateBlock>.NativeClassPtr, ref this));
		}

		// Token: 0x06002F9D RID: 12189 RVA: 0x00099790 File Offset: 0x00097990
		public static bool operator ==(RenderStateBlock left, RenderStateBlock right)
		{
			return left.Equals(right);
		}

		// Token: 0x06002F9E RID: 12190 RVA: 0x000997AC File Offset: 0x000979AC
		public static bool operator !=(RenderStateBlock left, RenderStateBlock right)
		{
			return !left.Equals(right);
		}

		// Token: 0x04001DCE RID: 7630
		private static readonly IntPtr NativeFieldInfoPtr_m_BlendState;

		// Token: 0x04001DCF RID: 7631
		private static readonly IntPtr NativeFieldInfoPtr_m_RasterState;

		// Token: 0x04001DD0 RID: 7632
		private static readonly IntPtr NativeFieldInfoPtr_m_DepthState;

		// Token: 0x04001DD1 RID: 7633
		private static readonly IntPtr NativeFieldInfoPtr_m_StencilState;

		// Token: 0x04001DD2 RID: 7634
		private static readonly IntPtr NativeFieldInfoPtr_m_StencilReference;

		// Token: 0x04001DD3 RID: 7635
		private static readonly IntPtr NativeFieldInfoPtr_m_Mask;

		// Token: 0x04001DD4 RID: 7636
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_RenderStateMask_0;

		// Token: 0x04001DD5 RID: 7637
		private static readonly IntPtr NativeMethodInfoPtr_set_blendState_Public_set_Void_BlendState_0;

		// Token: 0x04001DD6 RID: 7638
		private static readonly IntPtr NativeMethodInfoPtr_set_rasterState_Public_set_Void_RasterState_0;

		// Token: 0x04001DD7 RID: 7639
		private static readonly IntPtr NativeMethodInfoPtr_get_depthState_Public_get_DepthState_0;

		// Token: 0x04001DD8 RID: 7640
		private static readonly IntPtr NativeMethodInfoPtr_set_depthState_Public_set_Void_DepthState_0;

		// Token: 0x04001DD9 RID: 7641
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilState_Public_get_StencilState_0;

		// Token: 0x04001DDA RID: 7642
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilState_Public_set_Void_StencilState_0;

		// Token: 0x04001DDB RID: 7643
		private static readonly IntPtr NativeMethodInfoPtr_get_stencilReference_Public_get_Int32_0;

		// Token: 0x04001DDC RID: 7644
		private static readonly IntPtr NativeMethodInfoPtr_set_stencilReference_Public_set_Void_Int32_0;

		// Token: 0x04001DDD RID: 7645
		private static readonly IntPtr NativeMethodInfoPtr_get_mask_Public_get_RenderStateMask_0;

		// Token: 0x04001DDE RID: 7646
		private static readonly IntPtr NativeMethodInfoPtr_set_mask_Public_set_Void_RenderStateMask_0;

		// Token: 0x04001DDF RID: 7647
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_RenderStateBlock_0;

		// Token: 0x04001DE0 RID: 7648
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04001DE1 RID: 7649
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x04001DE2 RID: 7650
		[FieldOffset(0)]
		public BlendState m_BlendState;

		// Token: 0x04001DE3 RID: 7651
		[FieldOffset(68)]
		public RasterState m_RasterState;

		// Token: 0x04001DE4 RID: 7652
		[FieldOffset(84)]
		public DepthState m_DepthState;

		// Token: 0x04001DE5 RID: 7653
		[FieldOffset(86)]
		public StencilState m_StencilState;

		// Token: 0x04001DE6 RID: 7654
		[FieldOffset(100)]
		public int m_StencilReference;

		// Token: 0x04001DE7 RID: 7655
		[FieldOffset(104)]
		public RenderStateMask m_Mask;
	}
}
