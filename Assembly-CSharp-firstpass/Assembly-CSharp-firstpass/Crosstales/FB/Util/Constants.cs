using System;
using Crosstales.Common.Util;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Crosstales.FB.Util
{
	// Token: 0x02000074 RID: 116
	public class Constants : BaseConstants
	{
		// Token: 0x06000729 RID: 1833 RVA: 0x00023DD8 File Offset: 0x00021FD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035903, XrefRangeEnd = 1035907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Constants()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Constants>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Constants.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x00023E24 File Offset: 0x00022024
		// Note: this type is marked as 'beforefieldinit'.
		static Constants()
		{
			Il2CppClassPointerStore<Constants>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Util", "Constants");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Constants>.NativeClassPtr);
			Constants.NativeFieldInfoPtr_ASSET_NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_NAME");
			Constants.NativeFieldInfoPtr_ASSET_NAME_SHORT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_NAME_SHORT");
			Constants.NativeFieldInfoPtr_ASSET_VERSION = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_VERSION");
			Constants.NativeFieldInfoPtr_ASSET_BUILD = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_BUILD");
			Constants.NativeFieldInfoPtr_ASSET_CREATED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_CREATED");
			Constants.NativeFieldInfoPtr_ASSET_CHANGED = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_CHANGED");
			Constants.NativeFieldInfoPtr_ASSET_PRO_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_PRO_URL");
			Constants.NativeFieldInfoPtr_ASSET_UPDATE_CHECK_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_UPDATE_CHECK_URL");
			Constants.NativeFieldInfoPtr_ASSET_CONTACT = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_CONTACT");
			Constants.NativeFieldInfoPtr_ASSET_MANUAL_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_MANUAL_URL");
			Constants.NativeFieldInfoPtr_ASSET_API_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_API_URL");
			Constants.NativeFieldInfoPtr_ASSET_FORUM_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_FORUM_URL");
			Constants.NativeFieldInfoPtr_ASSET_WEB_URL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_WEB_URL");
			Constants.NativeFieldInfoPtr_ASSET_VIDEO_TUTORIAL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_VIDEO_TUTORIAL");
			Constants.NativeFieldInfoPtr_ASSET_3P_RTFB = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_3P_RTFB");
			Constants.NativeFieldInfoPtr_ASSET_3P_WEBGL = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "ASSET_3P_WEBGL");
			Constants.NativeFieldInfoPtr_KEY_PREFIX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "KEY_PREFIX");
			Constants.NativeFieldInfoPtr_KEY_ASSET_PATH = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "KEY_ASSET_PATH");
			Constants.NativeFieldInfoPtr_KEY_DEBUG = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "KEY_DEBUG");
			Constants.NativeFieldInfoPtr_KEY_NATIVE_WINDOWS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "KEY_NATIVE_WINDOWS");
			Constants.NativeFieldInfoPtr_DEFAULT_NATIVE_WINDOWS = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "DEFAULT_NATIVE_WINDOWS");
			Constants.NativeFieldInfoPtr_FB_SCENE_OBJECT_NAME = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Constants>.NativeClassPtr, "FB_SCENE_OBJECT_NAME");
			Constants.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Constants>.NativeClassPtr, 100664100);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x00024020 File Offset: 0x00022220
		public Constants(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0002402C File Offset: 0x0002222C
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0002404C File Offset: 0x0002224C
		public unsafe static string ASSET_NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_NAME, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_NAME, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00024064 File Offset: 0x00022264
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x00024084 File Offset: 0x00022284
		public unsafe static string ASSET_NAME_SHORT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_NAME_SHORT, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_NAME_SHORT, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0002409C File Offset: 0x0002229C
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x000240BC File Offset: 0x000222BC
		public unsafe static string ASSET_VERSION
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_VERSION, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_VERSION, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x000240D4 File Offset: 0x000222D4
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x000240F2 File Offset: 0x000222F2
		public unsafe static int ASSET_BUILD
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_BUILD, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_BUILD, (void*)(&value));
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x00024104 File Offset: 0x00022304
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x00024122 File Offset: 0x00022322
		public unsafe static DateTime ASSET_CREATED
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_CREATED, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_CREATED, (void*)(&value));
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x00024134 File Offset: 0x00022334
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x00024152 File Offset: 0x00022352
		public unsafe static DateTime ASSET_CHANGED
		{
			get
			{
				DateTime dateTime;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_CHANGED, (void*)(&dateTime));
				return dateTime;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_CHANGED, (void*)(&value));
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00024164 File Offset: 0x00022364
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x00024184 File Offset: 0x00022384
		public unsafe static string ASSET_PRO_URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_PRO_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_PRO_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0002419C File Offset: 0x0002239C
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x000241BC File Offset: 0x000223BC
		public unsafe static string ASSET_UPDATE_CHECK_URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_UPDATE_CHECK_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_UPDATE_CHECK_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x000241D4 File Offset: 0x000223D4
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x000241F4 File Offset: 0x000223F4
		public unsafe static string ASSET_CONTACT
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_CONTACT, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_CONTACT, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0002420C File Offset: 0x0002240C
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x0002422C File Offset: 0x0002242C
		public unsafe static string ASSET_MANUAL_URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_MANUAL_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_MANUAL_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00024244 File Offset: 0x00022444
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x00024264 File Offset: 0x00022464
		public unsafe static string ASSET_API_URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_API_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_API_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x0002427C File Offset: 0x0002247C
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x0002429C File Offset: 0x0002249C
		public unsafe static string ASSET_FORUM_URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_FORUM_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_FORUM_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x000242B4 File Offset: 0x000224B4
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x000242D4 File Offset: 0x000224D4
		public unsafe static string ASSET_WEB_URL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_WEB_URL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_WEB_URL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x000242EC File Offset: 0x000224EC
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x0002430C File Offset: 0x0002250C
		public unsafe static string ASSET_VIDEO_TUTORIAL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_VIDEO_TUTORIAL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_VIDEO_TUTORIAL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00024324 File Offset: 0x00022524
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00024344 File Offset: 0x00022544
		public new unsafe static string ASSET_3P_RTFB
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_3P_RTFB, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_3P_RTFB, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0002435C File Offset: 0x0002255C
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x0002437C File Offset: 0x0002257C
		public unsafe static string ASSET_3P_WEBGL
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_ASSET_3P_WEBGL, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_ASSET_3P_WEBGL, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x00024394 File Offset: 0x00022594
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x000243B4 File Offset: 0x000225B4
		public unsafe static string KEY_PREFIX
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_KEY_PREFIX, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_KEY_PREFIX, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x000243CC File Offset: 0x000225CC
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x000243EC File Offset: 0x000225EC
		public unsafe static string KEY_ASSET_PATH
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_KEY_ASSET_PATH, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_KEY_ASSET_PATH, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000249 RID: 585
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00024404 File Offset: 0x00022604
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x00024424 File Offset: 0x00022624
		public unsafe static string KEY_DEBUG
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_KEY_DEBUG, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_KEY_DEBUG, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x0002443C File Offset: 0x0002263C
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x0002445C File Offset: 0x0002265C
		public unsafe static string KEY_NATIVE_WINDOWS
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_KEY_NATIVE_WINDOWS, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_KEY_NATIVE_WINDOWS, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00024474 File Offset: 0x00022674
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x00024492 File Offset: 0x00022692
		public unsafe static bool DEFAULT_NATIVE_WINDOWS
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_DEFAULT_NATIVE_WINDOWS, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_DEFAULT_NATIVE_WINDOWS, (void*)(&value));
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x000244A4 File Offset: 0x000226A4
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x000244C4 File Offset: 0x000226C4
		public unsafe static string FB_SCENE_OBJECT_NAME
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Constants.NativeFieldInfoPtr_FB_SCENE_OBJECT_NAME, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Constants.NativeFieldInfoPtr_FB_SCENE_OBJECT_NAME, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_NAME;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_NAME_SHORT;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_VERSION;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_BUILD;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_CREATED;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_CHANGED;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_PRO_URL;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_UPDATE_CHECK_URL;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_CONTACT;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_MANUAL_URL;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_API_URL;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_FORUM_URL;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_WEB_URL;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_VIDEO_TUTORIAL;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_3P_RTFB;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeFieldInfoPtr_ASSET_3P_WEBGL;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeFieldInfoPtr_KEY_PREFIX;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeFieldInfoPtr_KEY_ASSET_PATH;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeFieldInfoPtr_KEY_DEBUG;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeFieldInfoPtr_KEY_NATIVE_WINDOWS;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeFieldInfoPtr_DEFAULT_NATIVE_WINDOWS;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeFieldInfoPtr_FB_SCENE_OBJECT_NAME;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
