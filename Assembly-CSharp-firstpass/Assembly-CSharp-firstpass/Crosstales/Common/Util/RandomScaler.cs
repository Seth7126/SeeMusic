using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Crosstales.Common.Util
{
	// Token: 0x02000086 RID: 134
	public class RandomScaler : MonoBehaviour
	{
		// Token: 0x06000889 RID: 2185 RVA: 0x00028F94 File Offset: 0x00027194
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036640, XrefRangeEnd = 1036644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomScaler.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600088A RID: 2186 RVA: 0x00028FD8 File Offset: 0x000271D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036644, XrefRangeEnd = 1036654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomScaler.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600088B RID: 2187 RVA: 0x0002901C File Offset: 0x0002721C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036654, XrefRangeEnd = 1036655, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomScaler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomScaler.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600088C RID: 2188 RVA: 0x00029068 File Offset: 0x00027268
		// Note: this type is marked as 'beforefieldinit'.
		static RandomScaler()
		{
			Il2CppClassPointerStore<RandomScaler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "RandomScaler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr);
			RandomScaler.NativeFieldInfoPtr_UseInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "UseInterval");
			RandomScaler.NativeFieldInfoPtr_ChangeInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "ChangeInterval");
			RandomScaler.NativeFieldInfoPtr_ScaleMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "ScaleMin");
			RandomScaler.NativeFieldInfoPtr_ScaleMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "ScaleMax");
			RandomScaler.NativeFieldInfoPtr_Uniform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "Uniform");
			RandomScaler.NativeFieldInfoPtr_RandomScaleAtStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "RandomScaleAtStart");
			RandomScaler.NativeFieldInfoPtr__tf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "_tf");
			RandomScaler.NativeFieldInfoPtr__startScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "_startScale");
			RandomScaler.NativeFieldInfoPtr__endScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "_endScale");
			RandomScaler.NativeFieldInfoPtr__elapsedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "_elapsedTime");
			RandomScaler.NativeFieldInfoPtr__changeTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "_changeTime");
			RandomScaler.NativeFieldInfoPtr__lerpTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, "_lerpTime");
			RandomScaler.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, 100664195);
			RandomScaler.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, 100664196);
			RandomScaler.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomScaler>.NativeClassPtr, 100664197);
		}

		// Token: 0x0600088D RID: 2189 RVA: 0x00002F80 File Offset: 0x00001180
		public RandomScaler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x000291C4 File Offset: 0x000273C4
		// (set) Token: 0x0600088F RID: 2191 RVA: 0x000291EC File Offset: 0x000273EC
		public unsafe bool UseInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_UseInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_UseInterval)) = value;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x00029210 File Offset: 0x00027410
		// (set) Token: 0x06000891 RID: 2193 RVA: 0x00029238 File Offset: 0x00027438
		public unsafe Vector2 ChangeInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_ChangeInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_ChangeInterval)) = value;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x0002925C File Offset: 0x0002745C
		// (set) Token: 0x06000893 RID: 2195 RVA: 0x00029284 File Offset: 0x00027484
		public unsafe Vector3 ScaleMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_ScaleMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_ScaleMin)) = value;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000894 RID: 2196 RVA: 0x000292A8 File Offset: 0x000274A8
		// (set) Token: 0x06000895 RID: 2197 RVA: 0x000292D0 File Offset: 0x000274D0
		public unsafe Vector3 ScaleMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_ScaleMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_ScaleMax)) = value;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000896 RID: 2198 RVA: 0x000292F4 File Offset: 0x000274F4
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x0002931C File Offset: 0x0002751C
		public unsafe bool Uniform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_Uniform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_Uniform)) = value;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x00029340 File Offset: 0x00027540
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00029368 File Offset: 0x00027568
		public unsafe bool RandomScaleAtStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_RandomScaleAtStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr_RandomScaleAtStart)) = value;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x0002938C File Offset: 0x0002758C
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x000293C0 File Offset: 0x000275C0
		public unsafe Transform _tf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__tf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__tf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002C5 RID: 709
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x000293E8 File Offset: 0x000275E8
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x00029410 File Offset: 0x00027610
		public unsafe Vector3 _startScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__startScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__startScale)) = value;
			}
		}

		// Token: 0x170002C6 RID: 710
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00029434 File Offset: 0x00027634
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x0002945C File Offset: 0x0002765C
		public unsafe Vector3 _endScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__endScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__endScale)) = value;
			}
		}

		// Token: 0x170002C7 RID: 711
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00029480 File Offset: 0x00027680
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x000294A8 File Offset: 0x000276A8
		public unsafe float _elapsedTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__elapsedTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__elapsedTime)) = value;
			}
		}

		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x000294CC File Offset: 0x000276CC
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x000294F4 File Offset: 0x000276F4
		public unsafe float _changeTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__changeTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__changeTime)) = value;
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x00029518 File Offset: 0x00027718
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x00029540 File Offset: 0x00027740
		public unsafe float _lerpTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__lerpTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomScaler.NativeFieldInfoPtr__lerpTime)) = value;
			}
		}

		// Token: 0x0400060D RID: 1549
		private static readonly IntPtr NativeFieldInfoPtr_UseInterval;

		// Token: 0x0400060E RID: 1550
		private static readonly IntPtr NativeFieldInfoPtr_ChangeInterval;

		// Token: 0x0400060F RID: 1551
		private static readonly IntPtr NativeFieldInfoPtr_ScaleMin;

		// Token: 0x04000610 RID: 1552
		private static readonly IntPtr NativeFieldInfoPtr_ScaleMax;

		// Token: 0x04000611 RID: 1553
		private static readonly IntPtr NativeFieldInfoPtr_Uniform;

		// Token: 0x04000612 RID: 1554
		private static readonly IntPtr NativeFieldInfoPtr_RandomScaleAtStart;

		// Token: 0x04000613 RID: 1555
		private static readonly IntPtr NativeFieldInfoPtr__tf;

		// Token: 0x04000614 RID: 1556
		private static readonly IntPtr NativeFieldInfoPtr__startScale;

		// Token: 0x04000615 RID: 1557
		private static readonly IntPtr NativeFieldInfoPtr__endScale;

		// Token: 0x04000616 RID: 1558
		private static readonly IntPtr NativeFieldInfoPtr__elapsedTime;

		// Token: 0x04000617 RID: 1559
		private static readonly IntPtr NativeFieldInfoPtr__changeTime;

		// Token: 0x04000618 RID: 1560
		private static readonly IntPtr NativeFieldInfoPtr__lerpTime;

		// Token: 0x04000619 RID: 1561
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400061A RID: 1562
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400061B RID: 1563
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
