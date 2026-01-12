using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000178 RID: 376
	[StructLayout(2)]
	public struct TileData
	{
		// Token: 0x060015EB RID: 5611 RVA: 0x00061334 File Offset: 0x0005F534
		// Note: this type is marked as 'beforefieldinit'.
		static TileData()
		{
			Il2CppClassPointerStore<TileData>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "TileData");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TileData>.NativeClassPtr);
			TileData.NativeFieldInfoPtr_tileID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "tileID");
			TileData.NativeFieldInfoPtr_listBitMask = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "listBitMask");
			TileData.NativeFieldInfoPtr_relLightOffset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "relLightOffset");
			TileData.NativeFieldInfoPtr_unused = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TileData>.NativeClassPtr, "unused");
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000613B4 File Offset: 0x0005F5B4
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TileData>.NativeClassPtr, ref this));
		}

		// Token: 0x04000FAE RID: 4014
		private static readonly IntPtr NativeFieldInfoPtr_tileID;

		// Token: 0x04000FAF RID: 4015
		private static readonly IntPtr NativeFieldInfoPtr_listBitMask;

		// Token: 0x04000FB0 RID: 4016
		private static readonly IntPtr NativeFieldInfoPtr_relLightOffset;

		// Token: 0x04000FB1 RID: 4017
		private static readonly IntPtr NativeFieldInfoPtr_unused;

		// Token: 0x04000FB2 RID: 4018
		[FieldOffset(0)]
		public uint tileID;

		// Token: 0x04000FB3 RID: 4019
		[FieldOffset(4)]
		public uint listBitMask;

		// Token: 0x04000FB4 RID: 4020
		[FieldOffset(8)]
		public uint relLightOffset;

		// Token: 0x04000FB5 RID: 4021
		[FieldOffset(12)]
		public uint unused;
	}
}
