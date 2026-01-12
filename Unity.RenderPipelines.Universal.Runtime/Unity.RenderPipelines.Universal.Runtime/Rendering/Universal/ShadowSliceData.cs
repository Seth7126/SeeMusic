using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000144 RID: 324
	[StructLayout(2)]
	public struct ShadowSliceData
	{
		// Token: 0x0600127D RID: 4733 RVA: 0x000536BC File Offset: 0x000518BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 736268, RefRangeEnd = 736270, XrefRangeStart = 736262, XrefRangeEnd = 736268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ShadowSliceData.NativeMethodInfoPtr_Clear_Public_Void_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600127E RID: 4734 RVA: 0x000536F0 File Offset: 0x000518F0
		// Note: this type is marked as 'beforefieldinit'.
		static ShadowSliceData()
		{
			Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ShadowSliceData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr);
			ShadowSliceData.NativeFieldInfoPtr_viewMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, "viewMatrix");
			ShadowSliceData.NativeFieldInfoPtr_projectionMatrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, "projectionMatrix");
			ShadowSliceData.NativeFieldInfoPtr_shadowTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, "shadowTransform");
			ShadowSliceData.NativeFieldInfoPtr_offsetX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, "offsetX");
			ShadowSliceData.NativeFieldInfoPtr_offsetY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, "offsetY");
			ShadowSliceData.NativeFieldInfoPtr_resolution = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, "resolution");
			ShadowSliceData.NativeFieldInfoPtr_splitData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, "splitData");
			ShadowSliceData.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, 100665052);
		}

		// Token: 0x0600127F RID: 4735 RVA: 0x000537C0 File Offset: 0x000519C0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<ShadowSliceData>.NativeClassPtr, ref this));
		}

		// Token: 0x04000D3F RID: 3391
		private static readonly IntPtr NativeFieldInfoPtr_viewMatrix;

		// Token: 0x04000D40 RID: 3392
		private static readonly IntPtr NativeFieldInfoPtr_projectionMatrix;

		// Token: 0x04000D41 RID: 3393
		private static readonly IntPtr NativeFieldInfoPtr_shadowTransform;

		// Token: 0x04000D42 RID: 3394
		private static readonly IntPtr NativeFieldInfoPtr_offsetX;

		// Token: 0x04000D43 RID: 3395
		private static readonly IntPtr NativeFieldInfoPtr_offsetY;

		// Token: 0x04000D44 RID: 3396
		private static readonly IntPtr NativeFieldInfoPtr_resolution;

		// Token: 0x04000D45 RID: 3397
		private static readonly IntPtr NativeFieldInfoPtr_splitData;

		// Token: 0x04000D46 RID: 3398
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x04000D47 RID: 3399
		[FieldOffset(0)]
		public Matrix4x4 viewMatrix;

		// Token: 0x04000D48 RID: 3400
		[FieldOffset(64)]
		public Matrix4x4 projectionMatrix;

		// Token: 0x04000D49 RID: 3401
		[FieldOffset(128)]
		public Matrix4x4 shadowTransform;

		// Token: 0x04000D4A RID: 3402
		[FieldOffset(192)]
		public int offsetX;

		// Token: 0x04000D4B RID: 3403
		[FieldOffset(196)]
		public int offsetY;

		// Token: 0x04000D4C RID: 3404
		[FieldOffset(200)]
		public int resolution;

		// Token: 0x04000D4D RID: 3405
		[FieldOffset(204)]
		public ShadowSplitData splitData;
	}
}
