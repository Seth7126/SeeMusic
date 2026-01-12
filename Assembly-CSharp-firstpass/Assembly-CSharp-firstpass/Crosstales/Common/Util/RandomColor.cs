using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Crosstales.Common.Util
{
	// Token: 0x02000084 RID: 132
	public class RandomColor : MonoBehaviour
	{
		// Token: 0x06000843 RID: 2115 RVA: 0x000281C0 File Offset: 0x000263C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036559, XrefRangeEnd = 1036577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomColor.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x00028204 File Offset: 0x00026404
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036577, XrefRangeEnd = 1036602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomColor.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00028248 File Offset: 0x00026448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036602, XrefRangeEnd = 1036603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomColor()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomColor>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomColor.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000846 RID: 2118 RVA: 0x00028294 File Offset: 0x00026494
		// Note: this type is marked as 'beforefieldinit'.
		static RandomColor()
		{
			Il2CppClassPointerStore<RandomColor>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "RandomColor");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomColor>.NativeClassPtr);
			RandomColor.NativeFieldInfoPtr_UseInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "UseInterval");
			RandomColor.NativeFieldInfoPtr_ChangeInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "ChangeInterval");
			RandomColor.NativeFieldInfoPtr_HueRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "HueRange");
			RandomColor.NativeFieldInfoPtr_SaturationRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "SaturationRange");
			RandomColor.NativeFieldInfoPtr_ValueRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "ValueRange");
			RandomColor.NativeFieldInfoPtr_AlphaRange = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "AlphaRange");
			RandomColor.NativeFieldInfoPtr_GrayScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "GrayScale");
			RandomColor.NativeFieldInfoPtr_Material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "Material");
			RandomColor.NativeFieldInfoPtr_RandomColorAtStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "RandomColorAtStart");
			RandomColor.NativeFieldInfoPtr__elapsedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "_elapsedTime");
			RandomColor.NativeFieldInfoPtr__changeTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "_changeTime");
			RandomColor.NativeFieldInfoPtr__currentRenderer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "_currentRenderer");
			RandomColor.NativeFieldInfoPtr__startColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "_startColor");
			RandomColor.NativeFieldInfoPtr__endColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "_endColor");
			RandomColor.NativeFieldInfoPtr__lerpProgress = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "_lerpProgress");
			RandomColor.NativeFieldInfoPtr__existsMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "_existsMaterial");
			RandomColor.NativeFieldInfoPtr_COLOR_ID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, "COLOR_ID");
			RandomColor.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, 100664188);
			RandomColor.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, 100664189);
			RandomColor.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomColor>.NativeClassPtr, 100664190);
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00002F80 File Offset: 0x00001180
		public RandomColor(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x00028454 File Offset: 0x00026654
		// (set) Token: 0x06000849 RID: 2121 RVA: 0x0002847C File Offset: 0x0002667C
		public unsafe bool UseInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_UseInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_UseInterval)) = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x000284A0 File Offset: 0x000266A0
		// (set) Token: 0x0600084B RID: 2123 RVA: 0x000284C8 File Offset: 0x000266C8
		public unsafe Vector2 ChangeInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_ChangeInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_ChangeInterval)) = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x000284EC File Offset: 0x000266EC
		// (set) Token: 0x0600084D RID: 2125 RVA: 0x00028514 File Offset: 0x00026714
		public unsafe Vector2 HueRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_HueRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_HueRange)) = value;
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x0600084E RID: 2126 RVA: 0x00028538 File Offset: 0x00026738
		// (set) Token: 0x0600084F RID: 2127 RVA: 0x00028560 File Offset: 0x00026760
		public unsafe Vector2 SaturationRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_SaturationRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_SaturationRange)) = value;
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000850 RID: 2128 RVA: 0x00028584 File Offset: 0x00026784
		// (set) Token: 0x06000851 RID: 2129 RVA: 0x000285AC File Offset: 0x000267AC
		public unsafe Vector2 ValueRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_ValueRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_ValueRange)) = value;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000852 RID: 2130 RVA: 0x000285D0 File Offset: 0x000267D0
		// (set) Token: 0x06000853 RID: 2131 RVA: 0x000285F8 File Offset: 0x000267F8
		public unsafe Vector2 AlphaRange
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_AlphaRange);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_AlphaRange)) = value;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000854 RID: 2132 RVA: 0x0002861C File Offset: 0x0002681C
		// (set) Token: 0x06000855 RID: 2133 RVA: 0x00028644 File Offset: 0x00026844
		public unsafe bool GrayScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_GrayScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_GrayScale)) = value;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000856 RID: 2134 RVA: 0x00028668 File Offset: 0x00026868
		// (set) Token: 0x06000857 RID: 2135 RVA: 0x0002869C File Offset: 0x0002689C
		public unsafe Material Material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_Material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_Material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x000286C4 File Offset: 0x000268C4
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x000286EC File Offset: 0x000268EC
		public unsafe bool RandomColorAtStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_RandomColorAtStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr_RandomColorAtStart)) = value;
			}
		}

		// Token: 0x170002A9 RID: 681
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x00028710 File Offset: 0x00026910
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x00028738 File Offset: 0x00026938
		public unsafe float _elapsedTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__elapsedTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__elapsedTime)) = value;
			}
		}

		// Token: 0x170002AA RID: 682
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x0002875C File Offset: 0x0002695C
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x00028784 File Offset: 0x00026984
		public unsafe float _changeTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__changeTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__changeTime)) = value;
			}
		}

		// Token: 0x170002AB RID: 683
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x000287A8 File Offset: 0x000269A8
		// (set) Token: 0x0600085F RID: 2143 RVA: 0x000287DC File Offset: 0x000269DC
		public unsafe Renderer _currentRenderer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__currentRenderer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Renderer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__currentRenderer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x00028804 File Offset: 0x00026A04
		// (set) Token: 0x06000861 RID: 2145 RVA: 0x0002882C File Offset: 0x00026A2C
		public unsafe Color32 _startColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__startColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__startColor)) = value;
			}
		}

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x00028850 File Offset: 0x00026A50
		// (set) Token: 0x06000863 RID: 2147 RVA: 0x00028878 File Offset: 0x00026A78
		public unsafe Color32 _endColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__endColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__endColor)) = value;
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x0002889C File Offset: 0x00026A9C
		// (set) Token: 0x06000865 RID: 2149 RVA: 0x000288C4 File Offset: 0x00026AC4
		public unsafe float _lerpProgress
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__lerpProgress);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__lerpProgress)) = value;
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x000288E8 File Offset: 0x00026AE8
		// (set) Token: 0x06000867 RID: 2151 RVA: 0x00028910 File Offset: 0x00026B10
		public unsafe bool _existsMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__existsMaterial);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomColor.NativeFieldInfoPtr__existsMaterial)) = value;
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00028934 File Offset: 0x00026B34
		// (set) Token: 0x06000869 RID: 2153 RVA: 0x00028952 File Offset: 0x00026B52
		public unsafe static int COLOR_ID
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(RandomColor.NativeFieldInfoPtr_COLOR_ID, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(RandomColor.NativeFieldInfoPtr_COLOR_ID, (void*)(&value));
			}
		}

		// Token: 0x040005E9 RID: 1513
		private static readonly IntPtr NativeFieldInfoPtr_UseInterval;

		// Token: 0x040005EA RID: 1514
		private static readonly IntPtr NativeFieldInfoPtr_ChangeInterval;

		// Token: 0x040005EB RID: 1515
		private static readonly IntPtr NativeFieldInfoPtr_HueRange;

		// Token: 0x040005EC RID: 1516
		private static readonly IntPtr NativeFieldInfoPtr_SaturationRange;

		// Token: 0x040005ED RID: 1517
		private static readonly IntPtr NativeFieldInfoPtr_ValueRange;

		// Token: 0x040005EE RID: 1518
		private static readonly IntPtr NativeFieldInfoPtr_AlphaRange;

		// Token: 0x040005EF RID: 1519
		private static readonly IntPtr NativeFieldInfoPtr_GrayScale;

		// Token: 0x040005F0 RID: 1520
		private static readonly IntPtr NativeFieldInfoPtr_Material;

		// Token: 0x040005F1 RID: 1521
		private static readonly IntPtr NativeFieldInfoPtr_RandomColorAtStart;

		// Token: 0x040005F2 RID: 1522
		private static readonly IntPtr NativeFieldInfoPtr__elapsedTime;

		// Token: 0x040005F3 RID: 1523
		private static readonly IntPtr NativeFieldInfoPtr__changeTime;

		// Token: 0x040005F4 RID: 1524
		private static readonly IntPtr NativeFieldInfoPtr__currentRenderer;

		// Token: 0x040005F5 RID: 1525
		private static readonly IntPtr NativeFieldInfoPtr__startColor;

		// Token: 0x040005F6 RID: 1526
		private static readonly IntPtr NativeFieldInfoPtr__endColor;

		// Token: 0x040005F7 RID: 1527
		private static readonly IntPtr NativeFieldInfoPtr__lerpProgress;

		// Token: 0x040005F8 RID: 1528
		private static readonly IntPtr NativeFieldInfoPtr__existsMaterial;

		// Token: 0x040005F9 RID: 1529
		private static readonly IntPtr NativeFieldInfoPtr_COLOR_ID;

		// Token: 0x040005FA RID: 1530
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040005FB RID: 1531
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x040005FC RID: 1532
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
