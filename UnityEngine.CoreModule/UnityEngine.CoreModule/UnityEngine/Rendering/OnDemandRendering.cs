using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x0200085B RID: 2139
	public class OnDemandRendering : Object
	{
		// Token: 0x17000658 RID: 1624
		// (get) Token: 0x06002AFB RID: 11003 RVA: 0x00088984 File Offset: 0x00086B84
		// (set) Token: 0x06002B02 RID: 11010 RVA: 0x00088ADC File Offset: 0x00086CDC
		public unsafe static int renderFrameInterval
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841531, XrefRangeEnd = 841535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnDemandRendering.NativeMethodInfoPtr_get_renderFrameInterval_Public_Static_get_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				OnDemandRendering.m_RenderFrameInterval = Math.Max(1, value);
			}
		}

		// Token: 0x06002AFC RID: 11004 RVA: 0x000889C8 File Offset: 0x00086BC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 841535, XrefRangeEnd = 841542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetRenderFrameInterval(out int frameInterval)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &frameInterval;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnDemandRendering.NativeMethodInfoPtr_GetRenderFrameInterval_Internal_Static_Void_byref_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002AFD RID: 11005 RVA: 0x00088A10 File Offset: 0x00086C10
		// Note: this type is marked as 'beforefieldinit'.
		static OnDemandRendering()
		{
			Il2CppClassPointerStore<OnDemandRendering>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine.Rendering", "OnDemandRendering");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnDemandRendering>.NativeClassPtr);
			OnDemandRendering.NativeFieldInfoPtr_m_RenderFrameInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<OnDemandRendering>.NativeClassPtr, "m_RenderFrameInterval");
			OnDemandRendering.NativeMethodInfoPtr_get_renderFrameInterval_Public_Static_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnDemandRendering>.NativeClassPtr, 100666434);
			OnDemandRendering.NativeMethodInfoPtr_GetRenderFrameInterval_Internal_Static_Void_byref_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnDemandRendering>.NativeClassPtr, 100666435);
			OnDemandRendering.GetEffectiveRenderFrameRateDelegateField = IL2CPP.ResolveICall<OnDemandRendering.GetEffectiveRenderFrameRateDelegate>("UnityEngine.Rendering.OnDemandRendering::GetEffectiveRenderFrameRate");
		}

		// Token: 0x06002AFE RID: 11006 RVA: 0x000039F2 File Offset: 0x00001BF2
		public OnDemandRendering(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000657 RID: 1623
		// (get) Token: 0x06002AFF RID: 11007 RVA: 0x00088A8C File Offset: 0x00086C8C
		// (set) Token: 0x06002B00 RID: 11008 RVA: 0x00088AAA File Offset: 0x00086CAA
		public unsafe static int m_RenderFrameInterval
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(OnDemandRendering.NativeFieldInfoPtr_m_RenderFrameInterval, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(OnDemandRendering.NativeFieldInfoPtr_m_RenderFrameInterval, (void*)(&value));
			}
		}

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06002B01 RID: 11009 RVA: 0x00088ABC File Offset: 0x00086CBC
		public static bool willCurrentFrameRender
		{
			get
			{
				return Time.frameCount % OnDemandRendering.renderFrameInterval == 0;
			}
		}

		// Token: 0x06002B03 RID: 11011 RVA: 0x00088AEB File Offset: 0x00086CEB
		public static float GetEffectiveRenderFrameRate()
		{
			return OnDemandRendering.GetEffectiveRenderFrameRateDelegateField();
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06002B04 RID: 11012 RVA: 0x00088AF8 File Offset: 0x00086CF8
		public static int effectiveRenderFrameRate
		{
			get
			{
				float effectiveRenderFrameRate = OnDemandRendering.GetEffectiveRenderFrameRate();
				bool flag = (double)effectiveRenderFrameRate <= 0.0;
				int num;
				if (flag)
				{
					num = (int)effectiveRenderFrameRate;
				}
				else
				{
					num = (int)(effectiveRenderFrameRate + 0.5f);
				}
				return num;
			}
		}

		// Token: 0x04001A91 RID: 6801
		private static readonly IntPtr NativeFieldInfoPtr_m_RenderFrameInterval;

		// Token: 0x04001A92 RID: 6802
		private static readonly IntPtr NativeMethodInfoPtr_get_renderFrameInterval_Public_Static_get_Int32_0;

		// Token: 0x04001A93 RID: 6803
		private static readonly IntPtr NativeMethodInfoPtr_GetRenderFrameInterval_Internal_Static_Void_byref_Int32_0;

		// Token: 0x04001A94 RID: 6804
		private static readonly OnDemandRendering.GetEffectiveRenderFrameRateDelegate GetEffectiveRenderFrameRateDelegateField;

		// Token: 0x0200085C RID: 2140
		// (Invoke) Token: 0x06002B06 RID: 11014
		private delegate float GetEffectiveRenderFrameRateDelegate();
	}
}
