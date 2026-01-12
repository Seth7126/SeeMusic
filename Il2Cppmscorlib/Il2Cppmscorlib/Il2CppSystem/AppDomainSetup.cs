using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001F7 RID: 503
	[Serializable]
	public sealed class AppDomainSetup : Object
	{
		// Token: 0x060018F1 RID: 6385 RVA: 0x00099080 File Offset: 0x00097280
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe AppDomainSetup()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AppDomainSetup.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060018F2 RID: 6386 RVA: 0x000990CC File Offset: 0x000972CC
		// Note: this type is marked as 'beforefieldinit'.
		static AppDomainSetup()
		{
			Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "AppDomainSetup");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr);
			AppDomainSetup.NativeFieldInfoPtr_application_base = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "application_base");
			AppDomainSetup.NativeFieldInfoPtr_application_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "application_name");
			AppDomainSetup.NativeFieldInfoPtr_cache_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "cache_path");
			AppDomainSetup.NativeFieldInfoPtr_configuration_file = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "configuration_file");
			AppDomainSetup.NativeFieldInfoPtr_dynamic_base = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "dynamic_base");
			AppDomainSetup.NativeFieldInfoPtr_license_file = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "license_file");
			AppDomainSetup.NativeFieldInfoPtr_private_bin_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "private_bin_path");
			AppDomainSetup.NativeFieldInfoPtr_private_bin_path_probe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "private_bin_path_probe");
			AppDomainSetup.NativeFieldInfoPtr_shadow_copy_directories = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "shadow_copy_directories");
			AppDomainSetup.NativeFieldInfoPtr_shadow_copy_files = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "shadow_copy_files");
			AppDomainSetup.NativeFieldInfoPtr_publisher_policy = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "publisher_policy");
			AppDomainSetup.NativeFieldInfoPtr_path_changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "path_changed");
			AppDomainSetup.NativeFieldInfoPtr_loader_optimization = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "loader_optimization");
			AppDomainSetup.NativeFieldInfoPtr_disallow_binding_redirects = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "disallow_binding_redirects");
			AppDomainSetup.NativeFieldInfoPtr_disallow_code_downloads = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "disallow_code_downloads");
			AppDomainSetup.NativeFieldInfoPtr__activationArguments = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "_activationArguments");
			AppDomainSetup.NativeFieldInfoPtr_domain_initializer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "domain_initializer");
			AppDomainSetup.NativeFieldInfoPtr_application_trust = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "application_trust");
			AppDomainSetup.NativeFieldInfoPtr_domain_initializer_args = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "domain_initializer_args");
			AppDomainSetup.NativeFieldInfoPtr_disallow_appbase_probe = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "disallow_appbase_probe");
			AppDomainSetup.NativeFieldInfoPtr_configuration_bytes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "configuration_bytes");
			AppDomainSetup.NativeFieldInfoPtr_serialized_non_primitives = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "serialized_non_primitives");
			AppDomainSetup.NativeFieldInfoPtr_manager_assembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "manager_assembly");
			AppDomainSetup.NativeFieldInfoPtr_manager_type = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "manager_type");
			AppDomainSetup.NativeFieldInfoPtr_partial_visible_assemblies = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "partial_visible_assemblies");
			AppDomainSetup.NativeFieldInfoPtr_field_Private_String_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, "<TargetFrameworkName>k__BackingField");
			AppDomainSetup.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AppDomainSetup>.NativeClassPtr, 100667248);
		}

		// Token: 0x060018F3 RID: 6387 RVA: 0x0000215C File Offset: 0x0000035C
		public AppDomainSetup(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060018F4 RID: 6388 RVA: 0x00099318 File Offset: 0x00097518
		// (set) Token: 0x060018F5 RID: 6389 RVA: 0x00099341 File Offset: 0x00097541
		public unsafe string application_base
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_application_base);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_application_base), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x00099368 File Offset: 0x00097568
		// (set) Token: 0x060018F7 RID: 6391 RVA: 0x00099391 File Offset: 0x00097591
		public unsafe string application_name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_application_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_application_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x000993B8 File Offset: 0x000975B8
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x000993E1 File Offset: 0x000975E1
		public unsafe string cache_path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_cache_path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_cache_path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x00099408 File Offset: 0x00097608
		// (set) Token: 0x060018FB RID: 6395 RVA: 0x00099431 File Offset: 0x00097631
		public unsafe string configuration_file
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_configuration_file);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_configuration_file), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060018FC RID: 6396 RVA: 0x00099458 File Offset: 0x00097658
		// (set) Token: 0x060018FD RID: 6397 RVA: 0x00099481 File Offset: 0x00097681
		public unsafe string dynamic_base
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_dynamic_base);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_dynamic_base), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060018FE RID: 6398 RVA: 0x000994A8 File Offset: 0x000976A8
		// (set) Token: 0x060018FF RID: 6399 RVA: 0x000994D1 File Offset: 0x000976D1
		public unsafe string license_file
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_license_file);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_license_file), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001900 RID: 6400 RVA: 0x000994F8 File Offset: 0x000976F8
		// (set) Token: 0x06001901 RID: 6401 RVA: 0x00099521 File Offset: 0x00097721
		public unsafe string private_bin_path
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_private_bin_path);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_private_bin_path), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001902 RID: 6402 RVA: 0x00099548 File Offset: 0x00097748
		// (set) Token: 0x06001903 RID: 6403 RVA: 0x00099571 File Offset: 0x00097771
		public unsafe string private_bin_path_probe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_private_bin_path_probe);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_private_bin_path_probe), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x00099598 File Offset: 0x00097798
		// (set) Token: 0x06001905 RID: 6405 RVA: 0x000995C1 File Offset: 0x000977C1
		public unsafe string shadow_copy_directories
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_shadow_copy_directories);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_shadow_copy_directories), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x000995E8 File Offset: 0x000977E8
		// (set) Token: 0x06001907 RID: 6407 RVA: 0x00099611 File Offset: 0x00097811
		public unsafe string shadow_copy_files
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_shadow_copy_files);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_shadow_copy_files), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x00099638 File Offset: 0x00097838
		// (set) Token: 0x06001909 RID: 6409 RVA: 0x00099660 File Offset: 0x00097860
		public unsafe bool publisher_policy
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_publisher_policy);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_publisher_policy)) = value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x00099684 File Offset: 0x00097884
		// (set) Token: 0x0600190B RID: 6411 RVA: 0x000996AC File Offset: 0x000978AC
		public unsafe bool path_changed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_path_changed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_path_changed)) = value;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600190C RID: 6412 RVA: 0x000996D0 File Offset: 0x000978D0
		// (set) Token: 0x0600190D RID: 6413 RVA: 0x000996F8 File Offset: 0x000978F8
		public unsafe int loader_optimization
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_loader_optimization);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_loader_optimization)) = value;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600190E RID: 6414 RVA: 0x0009971C File Offset: 0x0009791C
		// (set) Token: 0x0600190F RID: 6415 RVA: 0x00099744 File Offset: 0x00097944
		public unsafe bool disallow_binding_redirects
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_disallow_binding_redirects);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_disallow_binding_redirects)) = value;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001910 RID: 6416 RVA: 0x00099768 File Offset: 0x00097968
		// (set) Token: 0x06001911 RID: 6417 RVA: 0x00099790 File Offset: 0x00097990
		public unsafe bool disallow_code_downloads
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_disallow_code_downloads);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_disallow_code_downloads)) = value;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001912 RID: 6418 RVA: 0x000997B4 File Offset: 0x000979B4
		// (set) Token: 0x06001913 RID: 6419 RVA: 0x000997E8 File Offset: 0x000979E8
		public unsafe Object _activationArguments
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr__activationArguments);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr__activationArguments), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001914 RID: 6420 RVA: 0x00099810 File Offset: 0x00097A10
		// (set) Token: 0x06001915 RID: 6421 RVA: 0x00099844 File Offset: 0x00097A44
		public unsafe Object domain_initializer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_domain_initializer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_domain_initializer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001916 RID: 6422 RVA: 0x0009986C File Offset: 0x00097A6C
		// (set) Token: 0x06001917 RID: 6423 RVA: 0x000998A0 File Offset: 0x00097AA0
		public unsafe Object application_trust
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_application_trust);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_application_trust), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001918 RID: 6424 RVA: 0x000998C8 File Offset: 0x00097AC8
		// (set) Token: 0x06001919 RID: 6425 RVA: 0x000998FC File Offset: 0x00097AFC
		public unsafe Il2CppStringArray domain_initializer_args
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_domain_initializer_args);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_domain_initializer_args), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x0600191A RID: 6426 RVA: 0x00099924 File Offset: 0x00097B24
		// (set) Token: 0x0600191B RID: 6427 RVA: 0x0009994C File Offset: 0x00097B4C
		public unsafe bool disallow_appbase_probe
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_disallow_appbase_probe);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_disallow_appbase_probe)) = value;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x0600191C RID: 6428 RVA: 0x00099970 File Offset: 0x00097B70
		// (set) Token: 0x0600191D RID: 6429 RVA: 0x000999A4 File Offset: 0x00097BA4
		public unsafe Il2CppStructArray<byte> configuration_bytes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_configuration_bytes);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_configuration_bytes), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x0600191E RID: 6430 RVA: 0x000999CC File Offset: 0x00097BCC
		// (set) Token: 0x0600191F RID: 6431 RVA: 0x00099A00 File Offset: 0x00097C00
		public unsafe Il2CppStructArray<byte> serialized_non_primitives
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_serialized_non_primitives);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_serialized_non_primitives), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06001920 RID: 6432 RVA: 0x00099A28 File Offset: 0x00097C28
		// (set) Token: 0x06001921 RID: 6433 RVA: 0x00099A51 File Offset: 0x00097C51
		public unsafe string manager_assembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_manager_assembly);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_manager_assembly), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06001922 RID: 6434 RVA: 0x00099A78 File Offset: 0x00097C78
		// (set) Token: 0x06001923 RID: 6435 RVA: 0x00099AA1 File Offset: 0x00097CA1
		public unsafe string manager_type
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_manager_type);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_manager_type), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001924 RID: 6436 RVA: 0x00099AC8 File Offset: 0x00097CC8
		// (set) Token: 0x06001925 RID: 6437 RVA: 0x00099AFC File Offset: 0x00097CFC
		public unsafe Il2CppStringArray partial_visible_assemblies
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_partial_visible_assemblies);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_partial_visible_assemblies), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x00099B24 File Offset: 0x00097D24
		// (set) Token: 0x06001927 RID: 6439 RVA: 0x00099B4D File Offset: 0x00097D4D
		public unsafe string field_Private_String_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_field_Private_String_0);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(AppDomainSetup.NativeFieldInfoPtr_field_Private_String_0), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04001755 RID: 5973
		private static readonly IntPtr NativeFieldInfoPtr_application_base;

		// Token: 0x04001756 RID: 5974
		private static readonly IntPtr NativeFieldInfoPtr_application_name;

		// Token: 0x04001757 RID: 5975
		private static readonly IntPtr NativeFieldInfoPtr_cache_path;

		// Token: 0x04001758 RID: 5976
		private static readonly IntPtr NativeFieldInfoPtr_configuration_file;

		// Token: 0x04001759 RID: 5977
		private static readonly IntPtr NativeFieldInfoPtr_dynamic_base;

		// Token: 0x0400175A RID: 5978
		private static readonly IntPtr NativeFieldInfoPtr_license_file;

		// Token: 0x0400175B RID: 5979
		private static readonly IntPtr NativeFieldInfoPtr_private_bin_path;

		// Token: 0x0400175C RID: 5980
		private static readonly IntPtr NativeFieldInfoPtr_private_bin_path_probe;

		// Token: 0x0400175D RID: 5981
		private static readonly IntPtr NativeFieldInfoPtr_shadow_copy_directories;

		// Token: 0x0400175E RID: 5982
		private static readonly IntPtr NativeFieldInfoPtr_shadow_copy_files;

		// Token: 0x0400175F RID: 5983
		private static readonly IntPtr NativeFieldInfoPtr_publisher_policy;

		// Token: 0x04001760 RID: 5984
		private static readonly IntPtr NativeFieldInfoPtr_path_changed;

		// Token: 0x04001761 RID: 5985
		private static readonly IntPtr NativeFieldInfoPtr_loader_optimization;

		// Token: 0x04001762 RID: 5986
		private static readonly IntPtr NativeFieldInfoPtr_disallow_binding_redirects;

		// Token: 0x04001763 RID: 5987
		private static readonly IntPtr NativeFieldInfoPtr_disallow_code_downloads;

		// Token: 0x04001764 RID: 5988
		private static readonly IntPtr NativeFieldInfoPtr__activationArguments;

		// Token: 0x04001765 RID: 5989
		private static readonly IntPtr NativeFieldInfoPtr_domain_initializer;

		// Token: 0x04001766 RID: 5990
		private static readonly IntPtr NativeFieldInfoPtr_application_trust;

		// Token: 0x04001767 RID: 5991
		private static readonly IntPtr NativeFieldInfoPtr_domain_initializer_args;

		// Token: 0x04001768 RID: 5992
		private static readonly IntPtr NativeFieldInfoPtr_disallow_appbase_probe;

		// Token: 0x04001769 RID: 5993
		private static readonly IntPtr NativeFieldInfoPtr_configuration_bytes;

		// Token: 0x0400176A RID: 5994
		private static readonly IntPtr NativeFieldInfoPtr_serialized_non_primitives;

		// Token: 0x0400176B RID: 5995
		private static readonly IntPtr NativeFieldInfoPtr_manager_assembly;

		// Token: 0x0400176C RID: 5996
		private static readonly IntPtr NativeFieldInfoPtr_manager_type;

		// Token: 0x0400176D RID: 5997
		private static readonly IntPtr NativeFieldInfoPtr_partial_visible_assemblies;

		// Token: 0x0400176E RID: 5998
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_String_0;

		// Token: 0x0400176F RID: 5999
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
