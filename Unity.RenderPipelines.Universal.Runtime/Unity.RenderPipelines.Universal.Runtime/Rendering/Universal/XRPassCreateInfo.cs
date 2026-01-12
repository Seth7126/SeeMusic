using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000180 RID: 384
	public sealed class XRPassCreateInfo : ValueType
	{
		// Token: 0x0600172C RID: 5932 RVA: 0x000649E4 File Offset: 0x00062BE4
		// Note: this type is marked as 'beforefieldinit'.
		static XRPassCreateInfo()
		{
			Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "XRPassCreateInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr);
			XRPassCreateInfo.NativeFieldInfoPtr_multipassId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr, "multipassId");
			XRPassCreateInfo.NativeFieldInfoPtr_cullingPassId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr, "cullingPassId");
			XRPassCreateInfo.NativeFieldInfoPtr_renderTarget = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr, "renderTarget");
			XRPassCreateInfo.NativeFieldInfoPtr_renderTargetDesc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr, "renderTargetDesc");
			XRPassCreateInfo.NativeFieldInfoPtr_renderTargetIsRenderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr, "renderTargetIsRenderTexture");
			XRPassCreateInfo.NativeFieldInfoPtr_cullingParameters = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr, "cullingParameters");
			XRPassCreateInfo.NativeFieldInfoPtr_customMirrorView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr, "customMirrorView");
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x0001105C File Offset: 0x0000F25C
		public XRPassCreateInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600172E RID: 5934 RVA: 0x00064AA0 File Offset: 0x00062CA0
		public XRPassCreateInfo()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<XRPassCreateInfo>.NativeClassPtr))
		{
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x0600172F RID: 5935 RVA: 0x00064AB4 File Offset: 0x00062CB4
		// (set) Token: 0x06001730 RID: 5936 RVA: 0x00064ADC File Offset: 0x00062CDC
		public unsafe int multipassId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_multipassId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_multipassId)) = value;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06001731 RID: 5937 RVA: 0x00064B00 File Offset: 0x00062D00
		// (set) Token: 0x06001732 RID: 5938 RVA: 0x00064B28 File Offset: 0x00062D28
		public unsafe int cullingPassId
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_cullingPassId);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_cullingPassId)) = value;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06001733 RID: 5939 RVA: 0x00064B4C File Offset: 0x00062D4C
		// (set) Token: 0x06001734 RID: 5940 RVA: 0x00064B80 File Offset: 0x00062D80
		public unsafe RenderTexture renderTarget
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_renderTarget);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_renderTarget), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06001735 RID: 5941 RVA: 0x00064BA8 File Offset: 0x00062DA8
		// (set) Token: 0x06001736 RID: 5942 RVA: 0x00064BD0 File Offset: 0x00062DD0
		public unsafe RenderTextureDescriptor renderTargetDesc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_renderTargetDesc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_renderTargetDesc)) = value;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06001737 RID: 5943 RVA: 0x00064BF4 File Offset: 0x00062DF4
		// (set) Token: 0x06001738 RID: 5944 RVA: 0x00064C1C File Offset: 0x00062E1C
		public unsafe bool renderTargetIsRenderTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_renderTargetIsRenderTexture);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_renderTargetIsRenderTexture)) = value;
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06001739 RID: 5945 RVA: 0x00064C40 File Offset: 0x00062E40
		// (set) Token: 0x0600173A RID: 5946 RVA: 0x00064C68 File Offset: 0x00062E68
		public unsafe ScriptableCullingParameters cullingParameters
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_cullingParameters);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_cullingParameters)) = value;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x0600173B RID: 5947 RVA: 0x00064C8C File Offset: 0x00062E8C
		// (set) Token: 0x0600173C RID: 5948 RVA: 0x00064CC0 File Offset: 0x00062EC0
		public unsafe XRPass.CustomMirrorView customMirrorView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_customMirrorView);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<XRPass.CustomMirrorView>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(XRPassCreateInfo.NativeFieldInfoPtr_customMirrorView), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400108B RID: 4235
		private static readonly IntPtr NativeFieldInfoPtr_multipassId;

		// Token: 0x0400108C RID: 4236
		private static readonly IntPtr NativeFieldInfoPtr_cullingPassId;

		// Token: 0x0400108D RID: 4237
		private static readonly IntPtr NativeFieldInfoPtr_renderTarget;

		// Token: 0x0400108E RID: 4238
		private static readonly IntPtr NativeFieldInfoPtr_renderTargetDesc;

		// Token: 0x0400108F RID: 4239
		private static readonly IntPtr NativeFieldInfoPtr_renderTargetIsRenderTexture;

		// Token: 0x04001090 RID: 4240
		private static readonly IntPtr NativeFieldInfoPtr_cullingParameters;

		// Token: 0x04001091 RID: 4241
		private static readonly IntPtr NativeFieldInfoPtr_customMirrorView;
	}
}
