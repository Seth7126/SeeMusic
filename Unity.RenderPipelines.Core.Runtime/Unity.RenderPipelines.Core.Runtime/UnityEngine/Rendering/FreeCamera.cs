using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.Rendering
{
	// Token: 0x02000079 RID: 121
	public class FreeCamera : MonoBehaviour
	{
		// Token: 0x06000715 RID: 1813 RVA: 0x000216EC File Offset: 0x0001F8EC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCamera.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x00021730 File Offset: 0x0001F930
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterInputs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCamera.NativeMethodInfoPtr_RegisterInputs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x00021774 File Offset: 0x0001F974
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 927934, RefRangeEnd = 927935, XrefRangeStart = 927908, XrefRangeEnd = 927934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateInputs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCamera.NativeMethodInfoPtr_UpdateInputs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x000217B8 File Offset: 0x0001F9B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927935, XrefRangeEnd = 927967, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCamera.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x000217FC File Offset: 0x0001F9FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 927967, XrefRangeEnd = 927968, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe FreeCamera()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(FreeCamera.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00021848 File Offset: 0x0001FA48
		// Note: this type is marked as 'beforefieldinit'.
		static FreeCamera()
		{
			Il2CppClassPointerStore<FreeCamera>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "FreeCamera");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr);
			FreeCamera.NativeFieldInfoPtr_k_MouseSensitivityMultiplier = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "k_MouseSensitivityMultiplier");
			FreeCamera.NativeFieldInfoPtr_m_LookSpeedController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "m_LookSpeedController");
			FreeCamera.NativeFieldInfoPtr_m_LookSpeedMouse = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "m_LookSpeedMouse");
			FreeCamera.NativeFieldInfoPtr_m_MoveSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "m_MoveSpeed");
			FreeCamera.NativeFieldInfoPtr_m_MoveSpeedIncrement = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "m_MoveSpeedIncrement");
			FreeCamera.NativeFieldInfoPtr_m_Turbo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "m_Turbo");
			FreeCamera.NativeFieldInfoPtr_kMouseX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "kMouseX");
			FreeCamera.NativeFieldInfoPtr_kMouseY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "kMouseY");
			FreeCamera.NativeFieldInfoPtr_kRightStickX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "kRightStickX");
			FreeCamera.NativeFieldInfoPtr_kRightStickY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "kRightStickY");
			FreeCamera.NativeFieldInfoPtr_kVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "kVertical");
			FreeCamera.NativeFieldInfoPtr_kHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "kHorizontal");
			FreeCamera.NativeFieldInfoPtr_kYAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "kYAxis");
			FreeCamera.NativeFieldInfoPtr_kSpeedAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "kSpeedAxis");
			FreeCamera.NativeFieldInfoPtr_inputRotateAxisX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "inputRotateAxisX");
			FreeCamera.NativeFieldInfoPtr_inputRotateAxisY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "inputRotateAxisY");
			FreeCamera.NativeFieldInfoPtr_inputChangeSpeed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "inputChangeSpeed");
			FreeCamera.NativeFieldInfoPtr_inputVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "inputVertical");
			FreeCamera.NativeFieldInfoPtr_inputHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "inputHorizontal");
			FreeCamera.NativeFieldInfoPtr_inputYAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "inputYAxis");
			FreeCamera.NativeFieldInfoPtr_leftShiftBoost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "leftShiftBoost");
			FreeCamera.NativeFieldInfoPtr_leftShift = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "leftShift");
			FreeCamera.NativeFieldInfoPtr_fire1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, "fire1");
			FreeCamera.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, 100663967);
			FreeCamera.NativeMethodInfoPtr_RegisterInputs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, 100663968);
			FreeCamera.NativeMethodInfoPtr_UpdateInputs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, 100663969);
			FreeCamera.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, 100663970);
			FreeCamera.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<FreeCamera>.NativeClassPtr, 100663971);
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x000022B8 File Offset: 0x000004B8
		public FreeCamera(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00021AA8 File Offset: 0x0001FCA8
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00021AC6 File Offset: 0x0001FCC6
		public unsafe static float k_MouseSensitivityMultiplier
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_k_MouseSensitivityMultiplier, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_k_MouseSensitivityMultiplier, (void*)(&value));
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x00021AD8 File Offset: 0x0001FCD8
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x00021B00 File Offset: 0x0001FD00
		public unsafe float m_LookSpeedController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_LookSpeedController);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_LookSpeedController)) = value;
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x00021B24 File Offset: 0x0001FD24
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x00021B4C File Offset: 0x0001FD4C
		public unsafe float m_LookSpeedMouse
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_LookSpeedMouse);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_LookSpeedMouse)) = value;
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x00021B70 File Offset: 0x0001FD70
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x00021B98 File Offset: 0x0001FD98
		public unsafe float m_MoveSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_MoveSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_MoveSpeed)) = value;
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x00021BBC File Offset: 0x0001FDBC
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x00021BE4 File Offset: 0x0001FDE4
		public unsafe float m_MoveSpeedIncrement
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_MoveSpeedIncrement);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_MoveSpeedIncrement)) = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x00021C08 File Offset: 0x0001FE08
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x00021C30 File Offset: 0x0001FE30
		public unsafe float m_Turbo
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_Turbo);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_m_Turbo)) = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00021C54 File Offset: 0x0001FE54
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x00021C74 File Offset: 0x0001FE74
		public unsafe static string kMouseX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_kMouseX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_kMouseX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00021C8C File Offset: 0x0001FE8C
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x00021CAC File Offset: 0x0001FEAC
		public unsafe static string kMouseY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_kMouseY, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_kMouseY, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00021CC4 File Offset: 0x0001FEC4
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x00021CE4 File Offset: 0x0001FEE4
		public unsafe static string kRightStickX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_kRightStickX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_kRightStickX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00021CFC File Offset: 0x0001FEFC
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x00021D1C File Offset: 0x0001FF1C
		public unsafe static string kRightStickY
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_kRightStickY, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_kRightStickY, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00021D34 File Offset: 0x0001FF34
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x00021D54 File Offset: 0x0001FF54
		public unsafe static string kVertical
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_kVertical, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_kVertical, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x00021D6C File Offset: 0x0001FF6C
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x00021D8C File Offset: 0x0001FF8C
		public unsafe static string kHorizontal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_kHorizontal, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_kHorizontal, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x00021DA4 File Offset: 0x0001FFA4
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x00021DC4 File Offset: 0x0001FFC4
		public unsafe static string kYAxis
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_kYAxis, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_kYAxis, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x00021DDC File Offset: 0x0001FFDC
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x00021DFC File Offset: 0x0001FFFC
		public unsafe static string kSpeedAxis
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(FreeCamera.NativeFieldInfoPtr_kSpeedAxis, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(FreeCamera.NativeFieldInfoPtr_kSpeedAxis, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00021E14 File Offset: 0x00020014
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x00021E3C File Offset: 0x0002003C
		public unsafe float inputRotateAxisX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputRotateAxisX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputRotateAxisX)) = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x00021E60 File Offset: 0x00020060
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x00021E88 File Offset: 0x00020088
		public unsafe float inputRotateAxisY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputRotateAxisY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputRotateAxisY)) = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x00021EAC File Offset: 0x000200AC
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x00021ED4 File Offset: 0x000200D4
		public unsafe float inputChangeSpeed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputChangeSpeed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputChangeSpeed)) = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x00021EF8 File Offset: 0x000200F8
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x00021F20 File Offset: 0x00020120
		public unsafe float inputVertical
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputVertical);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputVertical)) = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00021F44 File Offset: 0x00020144
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x00021F6C File Offset: 0x0002016C
		public unsafe float inputHorizontal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputHorizontal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputHorizontal)) = value;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00021F90 File Offset: 0x00020190
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x00021FB8 File Offset: 0x000201B8
		public unsafe float inputYAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputYAxis);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_inputYAxis)) = value;
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x00021FDC File Offset: 0x000201DC
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x00022004 File Offset: 0x00020204
		public unsafe bool leftShiftBoost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_leftShiftBoost);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_leftShiftBoost)) = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x00022028 File Offset: 0x00020228
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x00022050 File Offset: 0x00020250
		public unsafe bool leftShift
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_leftShift);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_leftShift)) = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00022074 File Offset: 0x00020274
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x0002209C File Offset: 0x0002029C
		public unsafe bool fire1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_fire1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(FreeCamera.NativeFieldInfoPtr_fire1)) = value;
			}
		}

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeFieldInfoPtr_k_MouseSensitivityMultiplier;

		// Token: 0x04000502 RID: 1282
		private static readonly IntPtr NativeFieldInfoPtr_m_LookSpeedController;

		// Token: 0x04000503 RID: 1283
		private static readonly IntPtr NativeFieldInfoPtr_m_LookSpeedMouse;

		// Token: 0x04000504 RID: 1284
		private static readonly IntPtr NativeFieldInfoPtr_m_MoveSpeed;

		// Token: 0x04000505 RID: 1285
		private static readonly IntPtr NativeFieldInfoPtr_m_MoveSpeedIncrement;

		// Token: 0x04000506 RID: 1286
		private static readonly IntPtr NativeFieldInfoPtr_m_Turbo;

		// Token: 0x04000507 RID: 1287
		private static readonly IntPtr NativeFieldInfoPtr_kMouseX;

		// Token: 0x04000508 RID: 1288
		private static readonly IntPtr NativeFieldInfoPtr_kMouseY;

		// Token: 0x04000509 RID: 1289
		private static readonly IntPtr NativeFieldInfoPtr_kRightStickX;

		// Token: 0x0400050A RID: 1290
		private static readonly IntPtr NativeFieldInfoPtr_kRightStickY;

		// Token: 0x0400050B RID: 1291
		private static readonly IntPtr NativeFieldInfoPtr_kVertical;

		// Token: 0x0400050C RID: 1292
		private static readonly IntPtr NativeFieldInfoPtr_kHorizontal;

		// Token: 0x0400050D RID: 1293
		private static readonly IntPtr NativeFieldInfoPtr_kYAxis;

		// Token: 0x0400050E RID: 1294
		private static readonly IntPtr NativeFieldInfoPtr_kSpeedAxis;

		// Token: 0x0400050F RID: 1295
		private static readonly IntPtr NativeFieldInfoPtr_inputRotateAxisX;

		// Token: 0x04000510 RID: 1296
		private static readonly IntPtr NativeFieldInfoPtr_inputRotateAxisY;

		// Token: 0x04000511 RID: 1297
		private static readonly IntPtr NativeFieldInfoPtr_inputChangeSpeed;

		// Token: 0x04000512 RID: 1298
		private static readonly IntPtr NativeFieldInfoPtr_inputVertical;

		// Token: 0x04000513 RID: 1299
		private static readonly IntPtr NativeFieldInfoPtr_inputHorizontal;

		// Token: 0x04000514 RID: 1300
		private static readonly IntPtr NativeFieldInfoPtr_inputYAxis;

		// Token: 0x04000515 RID: 1301
		private static readonly IntPtr NativeFieldInfoPtr_leftShiftBoost;

		// Token: 0x04000516 RID: 1302
		private static readonly IntPtr NativeFieldInfoPtr_leftShift;

		// Token: 0x04000517 RID: 1303
		private static readonly IntPtr NativeFieldInfoPtr_fire1;

		// Token: 0x04000518 RID: 1304
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000519 RID: 1305
		private static readonly IntPtr NativeMethodInfoPtr_RegisterInputs_Private_Void_0;

		// Token: 0x0400051A RID: 1306
		private static readonly IntPtr NativeMethodInfoPtr_UpdateInputs_Private_Void_0;

		// Token: 0x0400051B RID: 1307
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
