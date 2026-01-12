using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering
{
	// Token: 0x02000126 RID: 294
	[StructLayout(2)]
	public struct RTHandleProperties
	{
		// Token: 0x06000DCD RID: 3533 RVA: 0x00041D94 File Offset: 0x0003FF94
		// Note: this type is marked as 'beforefieldinit'.
		static RTHandleProperties()
		{
			Il2CppClassPointerStore<RTHandleProperties>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "RTHandleProperties");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RTHandleProperties>.NativeClassPtr);
			RTHandleProperties.NativeFieldInfoPtr_previousViewportSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandleProperties>.NativeClassPtr, "previousViewportSize");
			RTHandleProperties.NativeFieldInfoPtr_previousRenderTargetSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandleProperties>.NativeClassPtr, "previousRenderTargetSize");
			RTHandleProperties.NativeFieldInfoPtr_currentViewportSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandleProperties>.NativeClassPtr, "currentViewportSize");
			RTHandleProperties.NativeFieldInfoPtr_currentRenderTargetSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandleProperties>.NativeClassPtr, "currentRenderTargetSize");
			RTHandleProperties.NativeFieldInfoPtr_rtHandleScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RTHandleProperties>.NativeClassPtr, "rtHandleScale");
		}

		// Token: 0x06000DCE RID: 3534 RVA: 0x00041E28 File Offset: 0x00040028
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<RTHandleProperties>.NativeClassPtr, ref this));
		}

		// Token: 0x04000A0E RID: 2574
		private static readonly IntPtr NativeFieldInfoPtr_previousViewportSize;

		// Token: 0x04000A0F RID: 2575
		private static readonly IntPtr NativeFieldInfoPtr_previousRenderTargetSize;

		// Token: 0x04000A10 RID: 2576
		private static readonly IntPtr NativeFieldInfoPtr_currentViewportSize;

		// Token: 0x04000A11 RID: 2577
		private static readonly IntPtr NativeFieldInfoPtr_currentRenderTargetSize;

		// Token: 0x04000A12 RID: 2578
		private static readonly IntPtr NativeFieldInfoPtr_rtHandleScale;

		// Token: 0x04000A13 RID: 2579
		[FieldOffset(0)]
		public Vector2Int previousViewportSize;

		// Token: 0x04000A14 RID: 2580
		[FieldOffset(8)]
		public Vector2Int previousRenderTargetSize;

		// Token: 0x04000A15 RID: 2581
		[FieldOffset(16)]
		public Vector2Int currentViewportSize;

		// Token: 0x04000A16 RID: 2582
		[FieldOffset(24)]
		public Vector2Int currentRenderTargetSize;

		// Token: 0x04000A17 RID: 2583
		[FieldOffset(32)]
		public Vector4 rtHandleScale;
	}
}
