using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering.Universal
{
	// Token: 0x02000101 RID: 257
	[Serializable]
	public sealed class ColorCurves : VolumeComponent
	{
		// Token: 0x06000F95 RID: 3989 RVA: 0x00047BE4 File Offset: 0x00045DE4
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsActive()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorCurves.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F96 RID: 3990 RVA: 0x00047C34 File Offset: 0x00045E34
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 33370, RefRangeEnd = 33391, XrefRangeStart = 33370, XrefRangeEnd = 33391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsTileCompatible()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorCurves.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000F97 RID: 3991 RVA: 0x00047C84 File Offset: 0x00045E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 733879, XrefRangeEnd = 733963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ColorCurves()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ColorCurves.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000F98 RID: 3992 RVA: 0x00047CD0 File Offset: 0x00045ED0
		// Note: this type is marked as 'beforefieldinit'.
		static ColorCurves()
		{
			Il2CppClassPointerStore<ColorCurves>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Universal.Runtime.dll", "UnityEngine.Rendering.Universal", "ColorCurves");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr);
			ColorCurves.NativeFieldInfoPtr_master = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, "master");
			ColorCurves.NativeFieldInfoPtr_red = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, "red");
			ColorCurves.NativeFieldInfoPtr_green = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, "green");
			ColorCurves.NativeFieldInfoPtr_blue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, "blue");
			ColorCurves.NativeFieldInfoPtr_hueVsHue = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, "hueVsHue");
			ColorCurves.NativeFieldInfoPtr_hueVsSat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, "hueVsSat");
			ColorCurves.NativeFieldInfoPtr_satVsSat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, "satVsSat");
			ColorCurves.NativeFieldInfoPtr_lumVsSat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, "lumVsSat");
			ColorCurves.NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, 100664833);
			ColorCurves.NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, 100664834);
			ColorCurves.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ColorCurves>.NativeClassPtr, 100664835);
		}

		// Token: 0x06000F99 RID: 3993 RVA: 0x00046E04 File Offset: 0x00045004
		public ColorCurves(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06000F9A RID: 3994 RVA: 0x00047DDC File Offset: 0x00045FDC
		// (set) Token: 0x06000F9B RID: 3995 RVA: 0x00047E10 File Offset: 0x00046010
		public unsafe TextureCurveParameter master
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_master);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureCurveParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_master), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06000F9C RID: 3996 RVA: 0x00047E38 File Offset: 0x00046038
		// (set) Token: 0x06000F9D RID: 3997 RVA: 0x00047E6C File Offset: 0x0004606C
		public unsafe TextureCurveParameter red
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_red);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureCurveParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_red), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06000F9E RID: 3998 RVA: 0x00047E94 File Offset: 0x00046094
		// (set) Token: 0x06000F9F RID: 3999 RVA: 0x00047EC8 File Offset: 0x000460C8
		public unsafe TextureCurveParameter green
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_green);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureCurveParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_green), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000FA0 RID: 4000 RVA: 0x00047EF0 File Offset: 0x000460F0
		// (set) Token: 0x06000FA1 RID: 4001 RVA: 0x00047F24 File Offset: 0x00046124
		public unsafe TextureCurveParameter blue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_blue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureCurveParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_blue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000FA2 RID: 4002 RVA: 0x00047F4C File Offset: 0x0004614C
		// (set) Token: 0x06000FA3 RID: 4003 RVA: 0x00047F80 File Offset: 0x00046180
		public unsafe TextureCurveParameter hueVsHue
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_hueVsHue);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureCurveParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_hueVsHue), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x00047FA8 File Offset: 0x000461A8
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x00047FDC File Offset: 0x000461DC
		public unsafe TextureCurveParameter hueVsSat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_hueVsSat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureCurveParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_hueVsSat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x00048004 File Offset: 0x00046204
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x00048038 File Offset: 0x00046238
		public unsafe TextureCurveParameter satVsSat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_satVsSat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureCurveParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_satVsSat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x00048060 File Offset: 0x00046260
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x00048094 File Offset: 0x00046294
		public unsafe TextureCurveParameter lumVsSat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_lumVsSat);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TextureCurveParameter>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ColorCurves.NativeFieldInfoPtr_lumVsSat), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000B2C RID: 2860
		private static readonly IntPtr NativeFieldInfoPtr_master;

		// Token: 0x04000B2D RID: 2861
		private static readonly IntPtr NativeFieldInfoPtr_red;

		// Token: 0x04000B2E RID: 2862
		private static readonly IntPtr NativeFieldInfoPtr_green;

		// Token: 0x04000B2F RID: 2863
		private static readonly IntPtr NativeFieldInfoPtr_blue;

		// Token: 0x04000B30 RID: 2864
		private static readonly IntPtr NativeFieldInfoPtr_hueVsHue;

		// Token: 0x04000B31 RID: 2865
		private static readonly IntPtr NativeFieldInfoPtr_hueVsSat;

		// Token: 0x04000B32 RID: 2866
		private static readonly IntPtr NativeFieldInfoPtr_satVsSat;

		// Token: 0x04000B33 RID: 2867
		private static readonly IntPtr NativeFieldInfoPtr_lumVsSat;

		// Token: 0x04000B34 RID: 2868
		private static readonly IntPtr NativeMethodInfoPtr_IsActive_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B35 RID: 2869
		private static readonly IntPtr NativeMethodInfoPtr_IsTileCompatible_Public_Virtual_Final_New_Boolean_0;

		// Token: 0x04000B36 RID: 2870
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
