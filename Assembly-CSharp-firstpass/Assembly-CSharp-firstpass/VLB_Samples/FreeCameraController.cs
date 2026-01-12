using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace VLB_Samples
{
	// Token: 0x02000038 RID: 56
	public class FreeCameraController : MonoBehaviour
	{
		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0000EF04 File Offset: 0x0000D104
		public unsafe bool useMouseView
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCameraController.NativeMethodInfoPtr_get_useMouseView_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031812, XrefRangeEnd = 1031814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCameraController.NativeMethodInfoPtr_set_useMouseView_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0000EF58 File Offset: 0x0000D158
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031814, XrefRangeEnd = 1031820, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCameraController.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0000EF9C File Offset: 0x0000D19C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031820, XrefRangeEnd = 1031884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCameraController.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0000EFE0 File Offset: 0x0000D1E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1031884, XrefRangeEnd = 1031885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FreeCameraController()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCameraController.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0000F02C File Offset: 0x0000D22C
		// Note: this type is marked as 'beforefieldinit'.
		static FreeCameraController()
		{
			Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "VLB_Samples", "FreeCameraController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr);
			FreeCameraController.NativeFieldInfoPtr_cameraSensitivity = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, "cameraSensitivity");
			FreeCameraController.NativeFieldInfoPtr_speedNormal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, "speedNormal");
			FreeCameraController.NativeFieldInfoPtr_speedFactorSlow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, "speedFactorSlow");
			FreeCameraController.NativeFieldInfoPtr_speedFactorFast = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, "speedFactorFast");
			FreeCameraController.NativeFieldInfoPtr_speedClimb = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, "speedClimb");
			FreeCameraController.NativeFieldInfoPtr_rotationH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, "rotationH");
			FreeCameraController.NativeFieldInfoPtr_rotationV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, "rotationV");
			FreeCameraController.NativeFieldInfoPtr_m_UseMouseView = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, "m_UseMouseView");
			FreeCameraController.NativeMethodInfoPtr_get_useMouseView_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, 100663581);
			FreeCameraController.NativeMethodInfoPtr_set_useMouseView_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, 100663582);
			FreeCameraController.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, 100663583);
			FreeCameraController.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, 100663584);
			FreeCameraController.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCameraController>.NativeClassPtr, 100663585);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x00002F80 File Offset: 0x00001180
		public FreeCameraController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600035D RID: 861 RVA: 0x0000F160 File Offset: 0x0000D360
		// (set) Token: 0x0600035E RID: 862 RVA: 0x0000F188 File Offset: 0x0000D388
		public unsafe float cameraSensitivity
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_cameraSensitivity);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_cameraSensitivity)) = value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600035F RID: 863 RVA: 0x0000F1AC File Offset: 0x0000D3AC
		// (set) Token: 0x06000360 RID: 864 RVA: 0x0000F1D4 File Offset: 0x0000D3D4
		public unsafe float speedNormal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_speedNormal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_speedNormal)) = value;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000361 RID: 865 RVA: 0x0000F1F8 File Offset: 0x0000D3F8
		// (set) Token: 0x06000362 RID: 866 RVA: 0x0000F220 File Offset: 0x0000D420
		public unsafe float speedFactorSlow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_speedFactorSlow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_speedFactorSlow)) = value;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000F244 File Offset: 0x0000D444
		// (set) Token: 0x06000364 RID: 868 RVA: 0x0000F26C File Offset: 0x0000D46C
		public unsafe float speedFactorFast
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_speedFactorFast);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_speedFactorFast)) = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000F290 File Offset: 0x0000D490
		// (set) Token: 0x06000366 RID: 870 RVA: 0x0000F2B8 File Offset: 0x0000D4B8
		public unsafe float speedClimb
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_speedClimb);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_speedClimb)) = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000F2DC File Offset: 0x0000D4DC
		// (set) Token: 0x06000368 RID: 872 RVA: 0x0000F304 File Offset: 0x0000D504
		public unsafe float rotationH
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_rotationH);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_rotationH)) = value;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000369 RID: 873 RVA: 0x0000F328 File Offset: 0x0000D528
		// (set) Token: 0x0600036A RID: 874 RVA: 0x0000F350 File Offset: 0x0000D550
		public unsafe float rotationV
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_rotationV);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_rotationV)) = value;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000F374 File Offset: 0x0000D574
		// (set) Token: 0x0600036C RID: 876 RVA: 0x0000F39C File Offset: 0x0000D59C
		public unsafe bool m_UseMouseView
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_m_UseMouseView);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCameraController.NativeFieldInfoPtr_m_UseMouseView)) = value;
			}
		}

		// Token: 0x04000264 RID: 612
		private static readonly IntPtr NativeFieldInfoPtr_cameraSensitivity;

		// Token: 0x04000265 RID: 613
		private static readonly IntPtr NativeFieldInfoPtr_speedNormal;

		// Token: 0x04000266 RID: 614
		private static readonly IntPtr NativeFieldInfoPtr_speedFactorSlow;

		// Token: 0x04000267 RID: 615
		private static readonly IntPtr NativeFieldInfoPtr_speedFactorFast;

		// Token: 0x04000268 RID: 616
		private static readonly IntPtr NativeFieldInfoPtr_speedClimb;

		// Token: 0x04000269 RID: 617
		private static readonly IntPtr NativeFieldInfoPtr_rotationH;

		// Token: 0x0400026A RID: 618
		private static readonly IntPtr NativeFieldInfoPtr_rotationV;

		// Token: 0x0400026B RID: 619
		private static readonly IntPtr NativeFieldInfoPtr_m_UseMouseView;

		// Token: 0x0400026C RID: 620
		private static readonly IntPtr NativeMethodInfoPtr_get_useMouseView_Private_get_Boolean_0;

		// Token: 0x0400026D RID: 621
		private static readonly IntPtr NativeMethodInfoPtr_set_useMouseView_Private_set_Void_Boolean_0;

		// Token: 0x0400026E RID: 622
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x0400026F RID: 623
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000270 RID: 624
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
