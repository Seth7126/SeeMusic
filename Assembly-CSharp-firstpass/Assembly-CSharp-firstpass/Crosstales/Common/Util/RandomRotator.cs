using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace Crosstales.Common.Util
{
	// Token: 0x02000085 RID: 133
	public class RandomRotator : MonoBehaviour
	{
		// Token: 0x0600086A RID: 2154 RVA: 0x00028964 File Offset: 0x00026B64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036603, XrefRangeEnd = 1036612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRotator.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600086B RID: 2155 RVA: 0x000289A8 File Offset: 0x00026BA8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036612, XrefRangeEnd = 1036637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRotator.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600086C RID: 2156 RVA: 0x000289EC File Offset: 0x00026BEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1036637, XrefRangeEnd = 1036640, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe RandomRotator()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RandomRotator.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600086D RID: 2157 RVA: 0x00028A38 File Offset: 0x00026C38
		// Note: this type is marked as 'beforefieldinit'.
		static RandomRotator()
		{
			Il2CppClassPointerStore<RandomRotator>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.Common.Util", "RandomRotator");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr);
			RandomRotator.NativeFieldInfoPtr_UseInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "UseInterval");
			RandomRotator.NativeFieldInfoPtr_ChangeInterval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "ChangeInterval");
			RandomRotator.NativeFieldInfoPtr_SpeedMin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "SpeedMin");
			RandomRotator.NativeFieldInfoPtr_SpeedMax = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "SpeedMax");
			RandomRotator.NativeFieldInfoPtr_RandomRotationAtStart = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "RandomRotationAtStart");
			RandomRotator.NativeFieldInfoPtr_RandomChangeIntervalPerAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "RandomChangeIntervalPerAxis");
			RandomRotator.NativeFieldInfoPtr_RandomDirectionPerAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "RandomDirectionPerAxis");
			RandomRotator.NativeFieldInfoPtr__tf = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "_tf");
			RandomRotator.NativeFieldInfoPtr__speed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "_speed");
			RandomRotator.NativeFieldInfoPtr__elapsedTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "_elapsedTime");
			RandomRotator.NativeFieldInfoPtr__changeTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "_changeTime");
			RandomRotator.NativeFieldInfoPtr__elapsedTimeAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "_elapsedTimeAxis");
			RandomRotator.NativeFieldInfoPtr__changeTimeAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, "_changeTimeAxis");
			RandomRotator.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, 100664192);
			RandomRotator.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, 100664193);
			RandomRotator.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RandomRotator>.NativeClassPtr, 100664194);
		}

		// Token: 0x0600086E RID: 2158 RVA: 0x00002F80 File Offset: 0x00001180
		public RandomRotator(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x00028BA8 File Offset: 0x00026DA8
		// (set) Token: 0x06000870 RID: 2160 RVA: 0x00028BD0 File Offset: 0x00026DD0
		public unsafe bool UseInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_UseInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_UseInterval)) = value;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06000871 RID: 2161 RVA: 0x00028BF4 File Offset: 0x00026DF4
		// (set) Token: 0x06000872 RID: 2162 RVA: 0x00028C1C File Offset: 0x00026E1C
		public unsafe Vector2 ChangeInterval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_ChangeInterval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_ChangeInterval)) = value;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000873 RID: 2163 RVA: 0x00028C40 File Offset: 0x00026E40
		// (set) Token: 0x06000874 RID: 2164 RVA: 0x00028C68 File Offset: 0x00026E68
		public unsafe Vector3 SpeedMin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_SpeedMin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_SpeedMin)) = value;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000875 RID: 2165 RVA: 0x00028C8C File Offset: 0x00026E8C
		// (set) Token: 0x06000876 RID: 2166 RVA: 0x00028CB4 File Offset: 0x00026EB4
		public unsafe Vector3 SpeedMax
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_SpeedMax);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_SpeedMax)) = value;
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000877 RID: 2167 RVA: 0x00028CD8 File Offset: 0x00026ED8
		// (set) Token: 0x06000878 RID: 2168 RVA: 0x00028D00 File Offset: 0x00026F00
		public unsafe bool RandomRotationAtStart
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_RandomRotationAtStart);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_RandomRotationAtStart)) = value;
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000879 RID: 2169 RVA: 0x00028D24 File Offset: 0x00026F24
		// (set) Token: 0x0600087A RID: 2170 RVA: 0x00028D4C File Offset: 0x00026F4C
		public unsafe bool RandomChangeIntervalPerAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_RandomChangeIntervalPerAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_RandomChangeIntervalPerAxis)) = value;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x00028D70 File Offset: 0x00026F70
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x00028D98 File Offset: 0x00026F98
		public unsafe bool RandomDirectionPerAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_RandomDirectionPerAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr_RandomDirectionPerAxis)) = value;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x00028DBC File Offset: 0x00026FBC
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x00028DF0 File Offset: 0x00026FF0
		public unsafe Transform _tf
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__tf);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Transform>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__tf), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x00028E18 File Offset: 0x00027018
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x00028E40 File Offset: 0x00027040
		public unsafe Vector3 _speed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__speed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__speed)) = value;
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x00028E64 File Offset: 0x00027064
		// (set) Token: 0x06000882 RID: 2178 RVA: 0x00028E8C File Offset: 0x0002708C
		public unsafe float _elapsedTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__elapsedTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__elapsedTime)) = value;
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x00028EB0 File Offset: 0x000270B0
		// (set) Token: 0x06000884 RID: 2180 RVA: 0x00028ED8 File Offset: 0x000270D8
		public unsafe float _changeTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__changeTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__changeTime)) = value;
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x00028EFC File Offset: 0x000270FC
		// (set) Token: 0x06000886 RID: 2182 RVA: 0x00028F24 File Offset: 0x00027124
		public unsafe Vector3 _elapsedTimeAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__elapsedTimeAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__elapsedTimeAxis)) = value;
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x00028F48 File Offset: 0x00027148
		// (set) Token: 0x06000888 RID: 2184 RVA: 0x00028F70 File Offset: 0x00027170
		public unsafe Vector3 _changeTimeAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__changeTimeAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RandomRotator.NativeFieldInfoPtr__changeTimeAxis)) = value;
			}
		}

		// Token: 0x040005FD RID: 1533
		private static readonly IntPtr NativeFieldInfoPtr_UseInterval;

		// Token: 0x040005FE RID: 1534
		private static readonly IntPtr NativeFieldInfoPtr_ChangeInterval;

		// Token: 0x040005FF RID: 1535
		private static readonly IntPtr NativeFieldInfoPtr_SpeedMin;

		// Token: 0x04000600 RID: 1536
		private static readonly IntPtr NativeFieldInfoPtr_SpeedMax;

		// Token: 0x04000601 RID: 1537
		private static readonly IntPtr NativeFieldInfoPtr_RandomRotationAtStart;

		// Token: 0x04000602 RID: 1538
		private static readonly IntPtr NativeFieldInfoPtr_RandomChangeIntervalPerAxis;

		// Token: 0x04000603 RID: 1539
		private static readonly IntPtr NativeFieldInfoPtr_RandomDirectionPerAxis;

		// Token: 0x04000604 RID: 1540
		private static readonly IntPtr NativeFieldInfoPtr__tf;

		// Token: 0x04000605 RID: 1541
		private static readonly IntPtr NativeFieldInfoPtr__speed;

		// Token: 0x04000606 RID: 1542
		private static readonly IntPtr NativeFieldInfoPtr__elapsedTime;

		// Token: 0x04000607 RID: 1543
		private static readonly IntPtr NativeFieldInfoPtr__changeTime;

		// Token: 0x04000608 RID: 1544
		private static readonly IntPtr NativeFieldInfoPtr__elapsedTimeAxis;

		// Token: 0x04000609 RID: 1545
		private static readonly IntPtr NativeFieldInfoPtr__changeTimeAxis;

		// Token: 0x0400060A RID: 1546
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400060B RID: 1547
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400060C RID: 1548
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
