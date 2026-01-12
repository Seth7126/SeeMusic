using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.TerrainUtils
{
	// Token: 0x020000A4 RID: 164
	[StructLayout(2)]
	public struct TerrainTileCoord
	{
		// Token: 0x06000256 RID: 598 RVA: 0x00005880 File Offset: 0x00003A80
		[CallerCount(40)]
		[CachedScanResults(RefRangeStart = 506549, RefRangeEnd = 506589, XrefRangeStart = 506549, XrefRangeEnd = 506589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TerrainTileCoord(int tileX, int tileZ)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref tileX;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref tileZ;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TerrainTileCoord.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x000058D8 File Offset: 0x00003AD8
		// Note: this type is marked as 'beforefieldinit'.
		static TerrainTileCoord()
		{
			Il2CppClassPointerStore<TerrainTileCoord>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.TerrainModule.dll", "UnityEngine.TerrainUtils", "TerrainTileCoord");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TerrainTileCoord>.NativeClassPtr);
			TerrainTileCoord.NativeFieldInfoPtr_tileX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainTileCoord>.NativeClassPtr, "tileX");
			TerrainTileCoord.NativeFieldInfoPtr_tileZ = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TerrainTileCoord>.NativeClassPtr, "tileZ");
			TerrainTileCoord.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TerrainTileCoord>.NativeClassPtr, 100663324);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x00005944 File Offset: 0x00003B44
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TerrainTileCoord>.NativeClassPtr, ref this));
		}

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeFieldInfoPtr_tileX;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeFieldInfoPtr_tileZ;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_0;

		// Token: 0x040000D5 RID: 213
		[FieldOffset(0)]
		public readonly int tileX;

		// Token: 0x040000D6 RID: 214
		[FieldOffset(4)]
		public readonly int tileZ;
	}
}
