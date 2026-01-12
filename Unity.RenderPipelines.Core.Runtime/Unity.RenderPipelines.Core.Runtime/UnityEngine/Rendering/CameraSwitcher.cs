using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000078 RID: 120
	public class CameraSwitcher : MonoBehaviour
	{
		// Token: 0x060006F5 RID: 1781 RVA: 0x00020EBC File Offset: 0x0001F0BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927762, XrefRangeEnd = 927874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x00020F00 File Offset: 0x0001F100
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927874, XrefRangeEnd = 927877, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x00020F44 File Offset: 0x0001F144
		[CallerCount(0)]
		public unsafe int GetCameraCount()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr_GetCameraCount_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x00020F94 File Offset: 0x0001F194
		[CallerCount(0)]
		public unsafe Camera GetNextCamera()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr_GetNextCamera_Private_Camera_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr3) : null;
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x00020FEC File Offset: 0x0001F1EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927905, RefRangeEnd = 927906, XrefRangeStart = 927877, XrefRangeEnd = 927905, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetCameraIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr_SetCameraIndex_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x00021040 File Offset: 0x0001F240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927906, XrefRangeEnd = 927907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CameraSwitcher()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0002108C File Offset: 0x0001F28C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int _OnEnable_b__10_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr__OnEnable_b__10_0_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x000210DC File Offset: 0x0001F2DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927907, XrefRangeEnd = 927908, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _OnEnable_b__10_1(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr__OnEnable_b__10_1_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x00021130 File Offset: 0x0001F330
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 498374, RefRangeEnd = 498375, XrefRangeStart = 498374, XrefRangeEnd = 498375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int _OnEnable_b__10_2()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr__OnEnable_b__10_2_Private_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x00021180 File Offset: 0x0001F380
		[CallerCount(0)]
		public unsafe void _OnEnable_b__10_3(int value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CameraSwitcher.NativeMethodInfoPtr__OnEnable_b__10_3_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x000211D4 File Offset: 0x0001F3D4
		// Note: this type is marked as 'beforefieldinit'.
		static CameraSwitcher()
		{
			Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "CameraSwitcher");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr);
			CameraSwitcher.NativeFieldInfoPtr_m_Cameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_Cameras");
			CameraSwitcher.NativeFieldInfoPtr_m_CurrentCameraIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_CurrentCameraIndex");
			CameraSwitcher.NativeFieldInfoPtr_m_OriginalCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_OriginalCamera");
			CameraSwitcher.NativeFieldInfoPtr_m_OriginalCameraPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_OriginalCameraPosition");
			CameraSwitcher.NativeFieldInfoPtr_m_OriginalCameraRotation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_OriginalCameraRotation");
			CameraSwitcher.NativeFieldInfoPtr_m_CurrentCamera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_CurrentCamera");
			CameraSwitcher.NativeFieldInfoPtr_m_CameraNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_CameraNames");
			CameraSwitcher.NativeFieldInfoPtr_m_CameraIndices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_CameraIndices");
			CameraSwitcher.NativeFieldInfoPtr_m_DebugEntry = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_DebugEntry");
			CameraSwitcher.NativeFieldInfoPtr_m_DebugEntryEnumIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, "m_DebugEntryEnumIndex");
			CameraSwitcher.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663957);
			CameraSwitcher.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663958);
			CameraSwitcher.NativeMethodInfoPtr_GetCameraCount_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663959);
			CameraSwitcher.NativeMethodInfoPtr_GetNextCamera_Private_Camera_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663960);
			CameraSwitcher.NativeMethodInfoPtr_SetCameraIndex_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663961);
			CameraSwitcher.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663962);
			CameraSwitcher.NativeMethodInfoPtr__OnEnable_b__10_0_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663963);
			CameraSwitcher.NativeMethodInfoPtr__OnEnable_b__10_1_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663964);
			CameraSwitcher.NativeMethodInfoPtr__OnEnable_b__10_2_Private_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663965);
			CameraSwitcher.NativeMethodInfoPtr__OnEnable_b__10_3_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CameraSwitcher>.NativeClassPtr, 100663966);
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x000022B8 File Offset: 0x000004B8
		public CameraSwitcher(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00021394 File Offset: 0x0001F594
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x000213C8 File Offset: 0x0001F5C8
		public unsafe Il2CppReferenceArray<Camera> m_Cameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_Cameras);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_Cameras), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x000213F0 File Offset: 0x0001F5F0
		// (set) Token: 0x06000704 RID: 1796 RVA: 0x00021418 File Offset: 0x0001F618
		public unsafe int m_CurrentCameraIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_CurrentCameraIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_CurrentCameraIndex)) = value;
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0002143C File Offset: 0x0001F63C
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x00021470 File Offset: 0x0001F670
		public unsafe Camera m_OriginalCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_OriginalCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_OriginalCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00021498 File Offset: 0x0001F698
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x000214C0 File Offset: 0x0001F6C0
		public unsafe Vector3 m_OriginalCameraPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_OriginalCameraPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_OriginalCameraPosition)) = value;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x000214E4 File Offset: 0x0001F6E4
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x0002150C File Offset: 0x0001F70C
		public unsafe Quaternion m_OriginalCameraRotation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_OriginalCameraRotation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_OriginalCameraRotation)) = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00021530 File Offset: 0x0001F730
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x00021564 File Offset: 0x0001F764
		public unsafe Camera m_CurrentCamera
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_CurrentCamera);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_CurrentCamera), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0002158C File Offset: 0x0001F78C
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x000215C0 File Offset: 0x0001F7C0
		public unsafe Il2CppReferenceArray<GUIContent> m_CameraNames
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_CameraNames);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GUIContent>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_CameraNames), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x000215E8 File Offset: 0x0001F7E8
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x0002161C File Offset: 0x0001F81C
		public unsafe Il2CppStructArray<int> m_CameraIndices
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_CameraIndices);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_CameraIndices), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00021644 File Offset: 0x0001F844
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x00021678 File Offset: 0x0001F878
		public unsafe DebugUI.EnumField m_DebugEntry
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_DebugEntry);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUI.EnumField>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_DebugEntry), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x000216A0 File Offset: 0x0001F8A0
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x000216C8 File Offset: 0x0001F8C8
		public unsafe int m_DebugEntryEnumIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_DebugEntryEnumIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(CameraSwitcher.NativeFieldInfoPtr_m_DebugEntryEnumIndex)) = value;
			}
		}

		// Token: 0x040004ED RID: 1261
		private static readonly IntPtr NativeFieldInfoPtr_m_Cameras;

		// Token: 0x040004EE RID: 1262
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentCameraIndex;

		// Token: 0x040004EF RID: 1263
		private static readonly IntPtr NativeFieldInfoPtr_m_OriginalCamera;

		// Token: 0x040004F0 RID: 1264
		private static readonly IntPtr NativeFieldInfoPtr_m_OriginalCameraPosition;

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeFieldInfoPtr_m_OriginalCameraRotation;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentCamera;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraNames;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeFieldInfoPtr_m_CameraIndices;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugEntry;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugEntryEnumIndex;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_GetCameraCount_Private_Int32_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_GetNextCamera_Private_Camera_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_SetCameraIndex_Private_Void_Int32_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr__OnEnable_b__10_0_Private_Int32_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr__OnEnable_b__10_1_Private_Void_Int32_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr__OnEnable_b__10_2_Private_Int32_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr__OnEnable_b__10_3_Private_Void_Int32_0;
	}
}
