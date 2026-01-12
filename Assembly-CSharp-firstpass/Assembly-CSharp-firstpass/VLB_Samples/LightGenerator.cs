using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace VLB_Samples
{
	// Token: 0x02000039 RID: 57
	public class LightGenerator : MonoBehaviour
	{
		// Token: 0x0600036D RID: 877 RVA: 0x0000F3C0 File Offset: 0x0000D5C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031885, XrefRangeEnd = 1031975, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Generate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightGenerator.NativeMethodInfoPtr_Generate_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000F404 File Offset: 0x0000D604
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031975, XrefRangeEnd = 1031976, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe LightGenerator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LightGenerator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000F450 File Offset: 0x0000D650
		// Note: this type is marked as 'beforefieldinit'.
		static LightGenerator()
		{
			Il2CppClassPointerStore<LightGenerator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB_Samples", "LightGenerator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr);
			LightGenerator.NativeFieldInfoPtr_CountX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr, "CountX");
			LightGenerator.NativeFieldInfoPtr_CountY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr, "CountY");
			LightGenerator.NativeFieldInfoPtr_OffsetUnits = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr, "OffsetUnits");
			LightGenerator.NativeFieldInfoPtr_PositionY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr, "PositionY");
			LightGenerator.NativeFieldInfoPtr_NoiseEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr, "NoiseEnabled");
			LightGenerator.NativeFieldInfoPtr_AddLight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr, "AddLight");
			LightGenerator.NativeMethodInfoPtr_Generate_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr, 100663586);
			LightGenerator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LightGenerator>.NativeClassPtr, 100663587);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00002F80 File Offset: 0x00001180
		public LightGenerator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000F520 File Offset: 0x0000D720
		// (set) Token: 0x06000372 RID: 882 RVA: 0x0000F548 File Offset: 0x0000D748
		public unsafe int CountX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_CountX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_CountX)) = value;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000F56C File Offset: 0x0000D76C
		// (set) Token: 0x06000374 RID: 884 RVA: 0x0000F594 File Offset: 0x0000D794
		public unsafe int CountY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_CountY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_CountY)) = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x06000375 RID: 885 RVA: 0x0000F5B8 File Offset: 0x0000D7B8
		// (set) Token: 0x06000376 RID: 886 RVA: 0x0000F5E0 File Offset: 0x0000D7E0
		public unsafe float OffsetUnits
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_OffsetUnits);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_OffsetUnits)) = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0000F604 File Offset: 0x0000D804
		// (set) Token: 0x06000378 RID: 888 RVA: 0x0000F62C File Offset: 0x0000D82C
		public unsafe float PositionY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_PositionY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_PositionY)) = value;
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000379 RID: 889 RVA: 0x0000F650 File Offset: 0x0000D850
		// (set) Token: 0x0600037A RID: 890 RVA: 0x0000F678 File Offset: 0x0000D878
		public unsafe bool NoiseEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_NoiseEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_NoiseEnabled)) = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600037B RID: 891 RVA: 0x0000F69C File Offset: 0x0000D89C
		// (set) Token: 0x0600037C RID: 892 RVA: 0x0000F6C4 File Offset: 0x0000D8C4
		public unsafe bool AddLight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_AddLight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(LightGenerator.NativeFieldInfoPtr_AddLight)) = value;
			}
		}

		// Token: 0x04000271 RID: 625
		private static readonly IntPtr NativeFieldInfoPtr_CountX;

		// Token: 0x04000272 RID: 626
		private static readonly IntPtr NativeFieldInfoPtr_CountY;

		// Token: 0x04000273 RID: 627
		private static readonly IntPtr NativeFieldInfoPtr_OffsetUnits;

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeFieldInfoPtr_PositionY;

		// Token: 0x04000275 RID: 629
		private static readonly IntPtr NativeFieldInfoPtr_NoiseEnabled;

		// Token: 0x04000276 RID: 630
		private static readonly IntPtr NativeFieldInfoPtr_AddLight;

		// Token: 0x04000277 RID: 631
		private static readonly IntPtr NativeMethodInfoPtr_Generate_Public_Void_0;

		// Token: 0x04000278 RID: 632
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
