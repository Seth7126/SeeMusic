using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Globalization;
using Il2CppSystem.Reflection;
using Il2CppSystem.Runtime.Serialization;

namespace Il2CppSystem.Resources
{
	// Token: 0x020005D0 RID: 1488
	[Serializable]
	public class ResourceManager : Object
	{
		// Token: 0x0600454E RID: 17742 RVA: 0x00175204 File Offset: 0x00173404
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339283, RefRangeEnd = 1339284, XrefRangeStart = 1339276, XrefRangeEnd = 1339283, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceManager.NativeMethodInfoPtr_Init_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600454F RID: 17743 RVA: 0x00175248 File Offset: 0x00173448
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339284, XrefRangeEnd = 1339303, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ResourceManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceManager.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004550 RID: 17744 RVA: 0x00175294 File Offset: 0x00173494
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339303, XrefRangeEnd = 1339306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserializing(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceManager.NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004551 RID: 17745 RVA: 0x001752F4 File Offset: 0x001734F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339306, XrefRangeEnd = 1339339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDeserialized(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceManager.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004552 RID: 17746 RVA: 0x00175354 File Offset: 0x00173554
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339339, XrefRangeEnd = 1339376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnSerializing(StreamingContext ctx)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(ctx));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceManager.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06004553 RID: 17747 RVA: 0x001753B4 File Offset: 0x001735B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1339395, RefRangeEnd = 1339396, XrefRangeStart = 1339376, XrefRangeEnd = 1339395, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool CompareNames(string asmTypeName1, string typeName2, AssemblyName asmName2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(asmTypeName1);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(typeName2);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(asmName2);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceManager.NativeMethodInfoPtr_CompareNames_Internal_Static_Boolean_String_String_AssemblyName_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06004554 RID: 17748 RVA: 0x0017543C File Offset: 0x0017363C
		// Note: this type is marked as 'beforefieldinit'.
		static ResourceManager()
		{
			Il2CppClassPointerStore<ResourceManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Resources", "ResourceManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr);
			ResourceManager.NativeFieldInfoPtr_ResourceSets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "ResourceSets");
			ResourceManager.NativeFieldInfoPtr__resourceSets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "_resourceSets");
			ResourceManager.NativeFieldInfoPtr_MainAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "MainAssembly");
			ResourceManager.NativeFieldInfoPtr__neutralResourcesCulture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "_neutralResourcesCulture");
			ResourceManager.NativeFieldInfoPtr__lastUsedResourceCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "_lastUsedResourceCache");
			ResourceManager.NativeFieldInfoPtr_UseManifest = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "UseManifest");
			ResourceManager.NativeFieldInfoPtr_UseSatelliteAssem = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "UseSatelliteAssem");
			ResourceManager.NativeFieldInfoPtr__fallbackLoc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "_fallbackLoc");
			ResourceManager.NativeFieldInfoPtr__callingAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "_callingAssembly");
			ResourceManager.NativeFieldInfoPtr_m_callingAssembly = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "m_callingAssembly");
			ResourceManager.NativeFieldInfoPtr_resourceGroveler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "resourceGroveler");
			ResourceManager.NativeFieldInfoPtr_MagicNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "MagicNumber");
			ResourceManager.NativeFieldInfoPtr_HeaderVersionNumber = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "HeaderVersionNumber");
			ResourceManager.NativeFieldInfoPtr__minResourceSet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "_minResourceSet");
			ResourceManager.NativeFieldInfoPtr_ResReaderTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "ResReaderTypeName");
			ResourceManager.NativeFieldInfoPtr_ResSetTypeName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "ResSetTypeName");
			ResourceManager.NativeFieldInfoPtr_MscorlibName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "MscorlibName");
			ResourceManager.NativeFieldInfoPtr_field_Internal_Static_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "DEBUG");
			ResourceManager.NativeMethodInfoPtr_Init_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, 100672448);
			ResourceManager.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, 100672449);
			ResourceManager.NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, 100672450);
			ResourceManager.NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, 100672451);
			ResourceManager.NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, 100672452);
			ResourceManager.NativeMethodInfoPtr_CompareNames_Internal_Static_Boolean_String_String_AssemblyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, 100672453);
		}

		// Token: 0x06004555 RID: 17749 RVA: 0x0000215C File Offset: 0x0000035C
		public ResourceManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06004556 RID: 17750 RVA: 0x0017564C File Offset: 0x0017384C
		// (set) Token: 0x06004557 RID: 17751 RVA: 0x00175680 File Offset: 0x00173880
		public unsafe Hashtable ResourceSets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_ResourceSets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Hashtable>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_ResourceSets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06004558 RID: 17752 RVA: 0x001756A8 File Offset: 0x001738A8
		// (set) Token: 0x06004559 RID: 17753 RVA: 0x001756DC File Offset: 0x001738DC
		public unsafe Dictionary<string, ResourceSet> _resourceSets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__resourceSets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, ResourceSet>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__resourceSets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x0600455A RID: 17754 RVA: 0x00175704 File Offset: 0x00173904
		// (set) Token: 0x0600455B RID: 17755 RVA: 0x00175738 File Offset: 0x00173938
		public unsafe Assembly MainAssembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_MainAssembly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_MainAssembly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x0600455C RID: 17756 RVA: 0x00175760 File Offset: 0x00173960
		// (set) Token: 0x0600455D RID: 17757 RVA: 0x00175794 File Offset: 0x00173994
		public unsafe CultureInfo _neutralResourcesCulture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__neutralResourcesCulture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CultureInfo>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__neutralResourcesCulture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x0600455E RID: 17758 RVA: 0x001757BC File Offset: 0x001739BC
		// (set) Token: 0x0600455F RID: 17759 RVA: 0x001757F0 File Offset: 0x001739F0
		public unsafe ResourceManager.CultureNameResourceSetPair _lastUsedResourceCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__lastUsedResourceCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceManager.CultureNameResourceSetPair>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__lastUsedResourceCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06004560 RID: 17760 RVA: 0x00175818 File Offset: 0x00173A18
		// (set) Token: 0x06004561 RID: 17761 RVA: 0x00175840 File Offset: 0x00173A40
		public unsafe bool UseManifest
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_UseManifest);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_UseManifest)) = value;
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06004562 RID: 17762 RVA: 0x00175864 File Offset: 0x00173A64
		// (set) Token: 0x06004563 RID: 17763 RVA: 0x0017588C File Offset: 0x00173A8C
		public unsafe bool UseSatelliteAssem
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_UseSatelliteAssem);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_UseSatelliteAssem)) = value;
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06004564 RID: 17764 RVA: 0x001758B0 File Offset: 0x00173AB0
		// (set) Token: 0x06004565 RID: 17765 RVA: 0x001758D8 File Offset: 0x00173AD8
		public unsafe UltimateResourceFallbackLocation _fallbackLoc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__fallbackLoc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__fallbackLoc)) = value;
			}
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06004566 RID: 17766 RVA: 0x001758FC File Offset: 0x00173AFC
		// (set) Token: 0x06004567 RID: 17767 RVA: 0x00175930 File Offset: 0x00173B30
		public unsafe Assembly _callingAssembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__callingAssembly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Assembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr__callingAssembly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x06004568 RID: 17768 RVA: 0x00175958 File Offset: 0x00173B58
		// (set) Token: 0x06004569 RID: 17769 RVA: 0x0017598C File Offset: 0x00173B8C
		public unsafe RuntimeAssembly m_callingAssembly
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_m_callingAssembly);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RuntimeAssembly>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_m_callingAssembly), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x0600456A RID: 17770 RVA: 0x001759B4 File Offset: 0x00173BB4
		// (set) Token: 0x0600456B RID: 17771 RVA: 0x001759E8 File Offset: 0x00173BE8
		public unsafe IResourceGroveler resourceGroveler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_resourceGroveler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IResourceGroveler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.NativeFieldInfoPtr_resourceGroveler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x0600456C RID: 17772 RVA: 0x00175A10 File Offset: 0x00173C10
		// (set) Token: 0x0600456D RID: 17773 RVA: 0x00175A2E File Offset: 0x00173C2E
		public unsafe static int MagicNumber
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ResourceManager.NativeFieldInfoPtr_MagicNumber, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceManager.NativeFieldInfoPtr_MagicNumber, (void*)(&value));
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x0600456E RID: 17774 RVA: 0x00175A40 File Offset: 0x00173C40
		// (set) Token: 0x0600456F RID: 17775 RVA: 0x00175A5E File Offset: 0x00173C5E
		public unsafe static int HeaderVersionNumber
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ResourceManager.NativeFieldInfoPtr_HeaderVersionNumber, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceManager.NativeFieldInfoPtr_HeaderVersionNumber, (void*)(&value));
			}
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06004570 RID: 17776 RVA: 0x00175A70 File Offset: 0x00173C70
		// (set) Token: 0x06004571 RID: 17777 RVA: 0x00175A9B File Offset: 0x00173C9B
		public unsafe static Type _minResourceSet
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ResourceManager.NativeFieldInfoPtr__minResourceSet, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceManager.NativeFieldInfoPtr__minResourceSet, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06004572 RID: 17778 RVA: 0x00175AB0 File Offset: 0x00173CB0
		// (set) Token: 0x06004573 RID: 17779 RVA: 0x00175AD0 File Offset: 0x00173CD0
		public unsafe static string ResReaderTypeName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ResourceManager.NativeFieldInfoPtr_ResReaderTypeName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceManager.NativeFieldInfoPtr_ResReaderTypeName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06004574 RID: 17780 RVA: 0x00175AE8 File Offset: 0x00173CE8
		// (set) Token: 0x06004575 RID: 17781 RVA: 0x00175B08 File Offset: 0x00173D08
		public unsafe static string ResSetTypeName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ResourceManager.NativeFieldInfoPtr_ResSetTypeName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceManager.NativeFieldInfoPtr_ResSetTypeName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06004576 RID: 17782 RVA: 0x00175B20 File Offset: 0x00173D20
		// (set) Token: 0x06004577 RID: 17783 RVA: 0x00175B40 File Offset: 0x00173D40
		public unsafe static string MscorlibName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ResourceManager.NativeFieldInfoPtr_MscorlibName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceManager.NativeFieldInfoPtr_MscorlibName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06004578 RID: 17784 RVA: 0x00175B58 File Offset: 0x00173D58
		// (set) Token: 0x06004579 RID: 17785 RVA: 0x00175B76 File Offset: 0x00173D76
		public unsafe static int field_Internal_Static_Int32_0
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(ResourceManager.NativeFieldInfoPtr_field_Internal_Static_Int32_0, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ResourceManager.NativeFieldInfoPtr_field_Internal_Static_Int32_0, (void*)(&value));
			}
		}

		// Token: 0x0400399F RID: 14751
		private static readonly IntPtr NativeFieldInfoPtr_ResourceSets;

		// Token: 0x040039A0 RID: 14752
		private static readonly IntPtr NativeFieldInfoPtr__resourceSets;

		// Token: 0x040039A1 RID: 14753
		private static readonly IntPtr NativeFieldInfoPtr_MainAssembly;

		// Token: 0x040039A2 RID: 14754
		private static readonly IntPtr NativeFieldInfoPtr__neutralResourcesCulture;

		// Token: 0x040039A3 RID: 14755
		private static readonly IntPtr NativeFieldInfoPtr__lastUsedResourceCache;

		// Token: 0x040039A4 RID: 14756
		private static readonly IntPtr NativeFieldInfoPtr_UseManifest;

		// Token: 0x040039A5 RID: 14757
		private static readonly IntPtr NativeFieldInfoPtr_UseSatelliteAssem;

		// Token: 0x040039A6 RID: 14758
		private static readonly IntPtr NativeFieldInfoPtr__fallbackLoc;

		// Token: 0x040039A7 RID: 14759
		private static readonly IntPtr NativeFieldInfoPtr__callingAssembly;

		// Token: 0x040039A8 RID: 14760
		private static readonly IntPtr NativeFieldInfoPtr_m_callingAssembly;

		// Token: 0x040039A9 RID: 14761
		private static readonly IntPtr NativeFieldInfoPtr_resourceGroveler;

		// Token: 0x040039AA RID: 14762
		private static readonly IntPtr NativeFieldInfoPtr_MagicNumber;

		// Token: 0x040039AB RID: 14763
		private static readonly IntPtr NativeFieldInfoPtr_HeaderVersionNumber;

		// Token: 0x040039AC RID: 14764
		private static readonly IntPtr NativeFieldInfoPtr__minResourceSet;

		// Token: 0x040039AD RID: 14765
		private static readonly IntPtr NativeFieldInfoPtr_ResReaderTypeName;

		// Token: 0x040039AE RID: 14766
		private static readonly IntPtr NativeFieldInfoPtr_ResSetTypeName;

		// Token: 0x040039AF RID: 14767
		private static readonly IntPtr NativeFieldInfoPtr_MscorlibName;

		// Token: 0x040039B0 RID: 14768
		private static readonly IntPtr NativeFieldInfoPtr_field_Internal_Static_Int32_0;

		// Token: 0x040039B1 RID: 14769
		private static readonly IntPtr NativeMethodInfoPtr_Init_Private_Void_0;

		// Token: 0x040039B2 RID: 14770
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x040039B3 RID: 14771
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserializing_Private_Void_StreamingContext_0;

		// Token: 0x040039B4 RID: 14772
		private static readonly IntPtr NativeMethodInfoPtr_OnDeserialized_Private_Void_StreamingContext_0;

		// Token: 0x040039B5 RID: 14773
		private static readonly IntPtr NativeMethodInfoPtr_OnSerializing_Private_Void_StreamingContext_0;

		// Token: 0x040039B6 RID: 14774
		private static readonly IntPtr NativeMethodInfoPtr_CompareNames_Internal_Static_Boolean_String_String_AssemblyName_0;

		// Token: 0x020005D1 RID: 1489
		public class CultureNameResourceSetPair : Object
		{
			// Token: 0x0600457A RID: 17786 RVA: 0x00175B88 File Offset: 0x00173D88
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CultureNameResourceSetPair()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceManager.CultureNameResourceSetPair>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceManager.CultureNameResourceSetPair.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600457B RID: 17787 RVA: 0x00175BD3 File Offset: 0x00173DD3
			// Note: this type is marked as 'beforefieldinit'.
			static CultureNameResourceSetPair()
			{
				Il2CppClassPointerStore<ResourceManager.CultureNameResourceSetPair>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "CultureNameResourceSetPair");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceManager.CultureNameResourceSetPair>.NativeClassPtr);
				ResourceManager.CultureNameResourceSetPair.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceManager.CultureNameResourceSetPair>.NativeClassPtr, 100672455);
			}

			// Token: 0x0600457C RID: 17788 RVA: 0x0000215C File Offset: 0x0000035C
			public CultureNameResourceSetPair(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040039B7 RID: 14775
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020005D2 RID: 1490
		public class ResourceManagerMediator : Object
		{
			// Token: 0x0600457D RID: 17789 RVA: 0x00175C08 File Offset: 0x00173E08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1339267, XrefRangeEnd = 1339276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ResourceManagerMediator(ResourceManager rm)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ResourceManager.ResourceManagerMediator>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(rm);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ResourceManager.ResourceManagerMediator.NativeMethodInfoPtr__ctor_Internal_Void_ResourceManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600457E RID: 17790 RVA: 0x00175C6C File Offset: 0x00173E6C
			// Note: this type is marked as 'beforefieldinit'.
			static ResourceManagerMediator()
			{
				Il2CppClassPointerStore<ResourceManager.ResourceManagerMediator>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ResourceManager>.NativeClassPtr, "ResourceManagerMediator");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ResourceManager.ResourceManagerMediator>.NativeClassPtr);
				ResourceManager.ResourceManagerMediator.NativeFieldInfoPtr__rm = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ResourceManager.ResourceManagerMediator>.NativeClassPtr, "_rm");
				ResourceManager.ResourceManagerMediator.NativeMethodInfoPtr__ctor_Internal_Void_ResourceManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ResourceManager.ResourceManagerMediator>.NativeClassPtr, 100672456);
			}

			// Token: 0x0600457F RID: 17791 RVA: 0x0000215C File Offset: 0x0000035C
			public ResourceManagerMediator(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700106C RID: 4204
			// (get) Token: 0x06004580 RID: 17792 RVA: 0x00175CC0 File Offset: 0x00173EC0
			// (set) Token: 0x06004581 RID: 17793 RVA: 0x00175CF4 File Offset: 0x00173EF4
			public unsafe ResourceManager _rm
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.ResourceManagerMediator.NativeFieldInfoPtr__rm);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ResourceManager>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ResourceManager.ResourceManagerMediator.NativeFieldInfoPtr__rm), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040039B8 RID: 14776
			private static readonly IntPtr NativeFieldInfoPtr__rm;

			// Token: 0x040039B9 RID: 14777
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_ResourceManager_0;
		}
	}
}
