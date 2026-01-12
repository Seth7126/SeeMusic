using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Parse.Common.Internal;

namespace Parse.Core.Internal
{
	// Token: 0x02000147 RID: 327
	public class ParseCorePlugins : Object
	{
		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000C63 RID: 3171 RVA: 0x00041B64 File Offset: 0x0003FD64
		public unsafe static IParseCorePlugins Instance
		{
			[CallerCount(15)]
			[CachedScanResults(RefRangeStart = 1028004, RefRangeEnd = 1028019, XrefRangeStart = 1027981, XrefRangeEnd = 1028004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_Instance_Public_Static_get_IParseCorePlugins_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCorePlugins>(intPtr3) : null;
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00041BAC File Offset: 0x0003FDAC
		public unsafe virtual IHttpClient HttpClient
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1028028, RefRangeEnd = 1028029, XrefRangeStart = 1028019, XrefRangeEnd = 1028028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_HttpClient_Public_Virtual_Final_New_get_IHttpClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IHttpClient>(intPtr3) : null;
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00041C04 File Offset: 0x0003FE04
		public unsafe virtual IParseCommandRunner CommandRunner
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1028040, RefRangeEnd = 1028047, XrefRangeStart = 1028029, XrefRangeEnd = 1028040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_CommandRunner_Public_Virtual_Final_New_get_IParseCommandRunner_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr3) : null;
			}
		}

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x00041C5C File Offset: 0x0003FE5C
		public unsafe virtual IStorageController StorageController
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1028056, RefRangeEnd = 1028059, XrefRangeStart = 1028047, XrefRangeEnd = 1028056, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_StorageController_Public_Virtual_Final_New_get_IStorageController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStorageController>(intPtr3) : null;
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x00041CB4 File Offset: 0x0003FEB4
		public unsafe virtual IParseCloudCodeController CloudCodeController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028059, XrefRangeEnd = 1028069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_CloudCodeController_Public_Virtual_Final_New_get_IParseCloudCodeController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCloudCodeController>(intPtr3) : null;
			}
		}

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x00041D0C File Offset: 0x0003FF0C
		public unsafe virtual IParseFileController FileController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028069, XrefRangeEnd = 1028079, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_FileController_Public_Virtual_Final_New_get_IParseFileController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseFileController>(intPtr3) : null;
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00041D64 File Offset: 0x0003FF64
		public unsafe virtual IParseConfigController ConfigController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028079, XrefRangeEnd = 1028090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_ConfigController_Public_Virtual_Final_New_get_IParseConfigController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseConfigController>(intPtr3) : null;
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x00041DBC File Offset: 0x0003FFBC
		public unsafe virtual IParseObjectController ObjectController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028090, XrefRangeEnd = 1028100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_ObjectController_Public_Virtual_Final_New_get_IParseObjectController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseObjectController>(intPtr3) : null;
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00041E14 File Offset: 0x00040014
		public unsafe virtual IParseQueryController QueryController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028100, XrefRangeEnd = 1028111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_QueryController_Public_Virtual_Final_New_get_IParseQueryController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseQueryController>(intPtr3) : null;
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00041E6C File Offset: 0x0004006C
		public unsafe virtual IParseSessionController SessionController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028111, XrefRangeEnd = 1028122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_SessionController_Public_Virtual_Final_New_get_IParseSessionController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseSessionController>(intPtr3) : null;
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x00041EC4 File Offset: 0x000400C4
		public unsafe virtual IParseUserController UserController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028122, XrefRangeEnd = 1028133, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_UserController_Public_Virtual_Final_New_get_IParseUserController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseUserController>(intPtr3) : null;
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x00041F1C File Offset: 0x0004011C
		public unsafe virtual IParseCurrentUserController CurrentUserController
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1028154, RefRangeEnd = 1028155, XrefRangeStart = 1028133, XrefRangeEnd = 1028154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_CurrentUserController_Public_Virtual_Final_New_get_IParseCurrentUserController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentUserController>(intPtr3) : null;
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x00041F74 File Offset: 0x00040174
		public unsafe virtual IObjectSubclassingController SubclassingController
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028155, XrefRangeEnd = 1028181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_SubclassingController_Public_Virtual_Final_New_get_IObjectSubclassingController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IObjectSubclassingController>(intPtr3) : null;
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x00041FCC File Offset: 0x000401CC
		public unsafe virtual IInstallationIdController InstallationIdController
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1028191, RefRangeEnd = 1028192, XrefRangeStart = 1028181, XrefRangeEnd = 1028191, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr_get_InstallationIdController_Public_Virtual_Final_New_get_IInstallationIdController_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IInstallationIdController>(intPtr3) : null;
			}
		}

		// Token: 0x06000C71 RID: 3185 RVA: 0x00042024 File Offset: 0x00040224
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028192, XrefRangeEnd = 1028199, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseCorePlugins()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00042070 File Offset: 0x00040270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1028199, XrefRangeEnd = 1028213, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _get_SubclassingController_b__54_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseCorePlugins.NativeMethodInfoPtr__get_SubclassingController_b__54_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000C73 RID: 3187 RVA: 0x000420B4 File Offset: 0x000402B4
		// Note: this type is marked as 'beforefieldinit'.
		static ParseCorePlugins()
		{
			Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse.Core.Internal", "ParseCorePlugins");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr);
			ParseCorePlugins.NativeFieldInfoPtr_instanceMutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "instanceMutex");
			ParseCorePlugins.NativeFieldInfoPtr_instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "instance");
			ParseCorePlugins.NativeFieldInfoPtr_mutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "mutex");
			ParseCorePlugins.NativeFieldInfoPtr_httpClient = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "httpClient");
			ParseCorePlugins.NativeFieldInfoPtr_commandRunner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "commandRunner");
			ParseCorePlugins.NativeFieldInfoPtr_storageController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "storageController");
			ParseCorePlugins.NativeFieldInfoPtr_cloudCodeController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "cloudCodeController");
			ParseCorePlugins.NativeFieldInfoPtr_configController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "configController");
			ParseCorePlugins.NativeFieldInfoPtr_fileController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "fileController");
			ParseCorePlugins.NativeFieldInfoPtr_objectController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "objectController");
			ParseCorePlugins.NativeFieldInfoPtr_queryController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "queryController");
			ParseCorePlugins.NativeFieldInfoPtr_sessionController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "sessionController");
			ParseCorePlugins.NativeFieldInfoPtr_userController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "userController");
			ParseCorePlugins.NativeFieldInfoPtr_subclassingController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "subclassingController");
			ParseCorePlugins.NativeFieldInfoPtr_currentUserController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "currentUserController");
			ParseCorePlugins.NativeFieldInfoPtr_installationIdController = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, "installationIdController");
			ParseCorePlugins.NativeMethodInfoPtr_get_Instance_Public_Static_get_IParseCorePlugins_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664821);
			ParseCorePlugins.NativeMethodInfoPtr_get_HttpClient_Public_Virtual_Final_New_get_IHttpClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664822);
			ParseCorePlugins.NativeMethodInfoPtr_get_CommandRunner_Public_Virtual_Final_New_get_IParseCommandRunner_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664823);
			ParseCorePlugins.NativeMethodInfoPtr_get_StorageController_Public_Virtual_Final_New_get_IStorageController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664824);
			ParseCorePlugins.NativeMethodInfoPtr_get_CloudCodeController_Public_Virtual_Final_New_get_IParseCloudCodeController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664825);
			ParseCorePlugins.NativeMethodInfoPtr_get_FileController_Public_Virtual_Final_New_get_IParseFileController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664826);
			ParseCorePlugins.NativeMethodInfoPtr_get_ConfigController_Public_Virtual_Final_New_get_IParseConfigController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664827);
			ParseCorePlugins.NativeMethodInfoPtr_get_ObjectController_Public_Virtual_Final_New_get_IParseObjectController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664828);
			ParseCorePlugins.NativeMethodInfoPtr_get_QueryController_Public_Virtual_Final_New_get_IParseQueryController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664829);
			ParseCorePlugins.NativeMethodInfoPtr_get_SessionController_Public_Virtual_Final_New_get_IParseSessionController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664830);
			ParseCorePlugins.NativeMethodInfoPtr_get_UserController_Public_Virtual_Final_New_get_IParseUserController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664831);
			ParseCorePlugins.NativeMethodInfoPtr_get_CurrentUserController_Public_Virtual_Final_New_get_IParseCurrentUserController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664832);
			ParseCorePlugins.NativeMethodInfoPtr_get_SubclassingController_Public_Virtual_Final_New_get_IObjectSubclassingController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664833);
			ParseCorePlugins.NativeMethodInfoPtr_get_InstallationIdController_Public_Virtual_Final_New_get_IInstallationIdController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664834);
			ParseCorePlugins.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664835);
			ParseCorePlugins.NativeMethodInfoPtr__get_SubclassingController_b__54_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseCorePlugins>.NativeClassPtr, 100664837);
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x00002409 File Offset: 0x00000609
		public ParseCorePlugins(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000C75 RID: 3189 RVA: 0x00042364 File Offset: 0x00040564
		// (set) Token: 0x06000C76 RID: 3190 RVA: 0x0004238F File Offset: 0x0004058F
		public unsafe static Object instanceMutex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseCorePlugins.NativeFieldInfoPtr_instanceMutex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseCorePlugins.NativeFieldInfoPtr_instanceMutex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000C77 RID: 3191 RVA: 0x000423A4 File Offset: 0x000405A4
		// (set) Token: 0x06000C78 RID: 3192 RVA: 0x000423CF File Offset: 0x000405CF
		public unsafe static IParseCorePlugins instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseCorePlugins.NativeFieldInfoPtr_instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCorePlugins>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseCorePlugins.NativeFieldInfoPtr_instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000C79 RID: 3193 RVA: 0x000423E4 File Offset: 0x000405E4
		// (set) Token: 0x06000C7A RID: 3194 RVA: 0x00042418 File Offset: 0x00040618
		public unsafe Object mutex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_mutex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_mutex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x00042440 File Offset: 0x00040640
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00042474 File Offset: 0x00040674
		public unsafe IHttpClient httpClient
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_httpClient);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IHttpClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_httpClient), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x0004249C File Offset: 0x0004069C
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x000424D0 File Offset: 0x000406D0
		public unsafe IParseCommandRunner commandRunner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_commandRunner);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCommandRunner>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_commandRunner), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x000424F8 File Offset: 0x000406F8
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x0004252C File Offset: 0x0004072C
		public unsafe IStorageController storageController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_storageController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IStorageController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_storageController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00042554 File Offset: 0x00040754
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x00042588 File Offset: 0x00040788
		public unsafe IParseCloudCodeController cloudCodeController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_cloudCodeController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCloudCodeController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_cloudCodeController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x000425B0 File Offset: 0x000407B0
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x000425E4 File Offset: 0x000407E4
		public unsafe IParseConfigController configController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_configController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseConfigController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_configController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x0004260C File Offset: 0x0004080C
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00042640 File Offset: 0x00040840
		public unsafe IParseFileController fileController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_fileController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseFileController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_fileController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00042668 File Offset: 0x00040868
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x0004269C File Offset: 0x0004089C
		public unsafe IParseObjectController objectController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_objectController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseObjectController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_objectController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x000426C4 File Offset: 0x000408C4
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x000426F8 File Offset: 0x000408F8
		public unsafe IParseQueryController queryController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_queryController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseQueryController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_queryController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00042720 File Offset: 0x00040920
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x00042754 File Offset: 0x00040954
		public unsafe IParseSessionController sessionController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_sessionController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseSessionController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_sessionController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x0004277C File Offset: 0x0004097C
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x000427B0 File Offset: 0x000409B0
		public unsafe IParseUserController userController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_userController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseUserController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_userController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x000427D8 File Offset: 0x000409D8
		// (set) Token: 0x06000C90 RID: 3216 RVA: 0x0004280C File Offset: 0x00040A0C
		public unsafe IObjectSubclassingController subclassingController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_subclassingController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IObjectSubclassingController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_subclassingController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00042834 File Offset: 0x00040A34
		// (set) Token: 0x06000C92 RID: 3218 RVA: 0x00042868 File Offset: 0x00040A68
		public unsafe IParseCurrentUserController currentUserController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_currentUserController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IParseCurrentUserController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_currentUserController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000C93 RID: 3219 RVA: 0x00042890 File Offset: 0x00040A90
		// (set) Token: 0x06000C94 RID: 3220 RVA: 0x000428C4 File Offset: 0x00040AC4
		public unsafe IInstallationIdController installationIdController
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_installationIdController);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IInstallationIdController>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseCorePlugins.NativeFieldInfoPtr_installationIdController), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400086D RID: 2157
		private static readonly IntPtr NativeFieldInfoPtr_instanceMutex;

		// Token: 0x0400086E RID: 2158
		private static readonly IntPtr NativeFieldInfoPtr_instance;

		// Token: 0x0400086F RID: 2159
		private static readonly IntPtr NativeFieldInfoPtr_mutex;

		// Token: 0x04000870 RID: 2160
		private static readonly IntPtr NativeFieldInfoPtr_httpClient;

		// Token: 0x04000871 RID: 2161
		private static readonly IntPtr NativeFieldInfoPtr_commandRunner;

		// Token: 0x04000872 RID: 2162
		private static readonly IntPtr NativeFieldInfoPtr_storageController;

		// Token: 0x04000873 RID: 2163
		private static readonly IntPtr NativeFieldInfoPtr_cloudCodeController;

		// Token: 0x04000874 RID: 2164
		private static readonly IntPtr NativeFieldInfoPtr_configController;

		// Token: 0x04000875 RID: 2165
		private static readonly IntPtr NativeFieldInfoPtr_fileController;

		// Token: 0x04000876 RID: 2166
		private static readonly IntPtr NativeFieldInfoPtr_objectController;

		// Token: 0x04000877 RID: 2167
		private static readonly IntPtr NativeFieldInfoPtr_queryController;

		// Token: 0x04000878 RID: 2168
		private static readonly IntPtr NativeFieldInfoPtr_sessionController;

		// Token: 0x04000879 RID: 2169
		private static readonly IntPtr NativeFieldInfoPtr_userController;

		// Token: 0x0400087A RID: 2170
		private static readonly IntPtr NativeFieldInfoPtr_subclassingController;

		// Token: 0x0400087B RID: 2171
		private static readonly IntPtr NativeFieldInfoPtr_currentUserController;

		// Token: 0x0400087C RID: 2172
		private static readonly IntPtr NativeFieldInfoPtr_installationIdController;

		// Token: 0x0400087D RID: 2173
		private static readonly IntPtr NativeMethodInfoPtr_get_Instance_Public_Static_get_IParseCorePlugins_0;

		// Token: 0x0400087E RID: 2174
		private static readonly IntPtr NativeMethodInfoPtr_get_HttpClient_Public_Virtual_Final_New_get_IHttpClient_0;

		// Token: 0x0400087F RID: 2175
		private static readonly IntPtr NativeMethodInfoPtr_get_CommandRunner_Public_Virtual_Final_New_get_IParseCommandRunner_0;

		// Token: 0x04000880 RID: 2176
		private static readonly IntPtr NativeMethodInfoPtr_get_StorageController_Public_Virtual_Final_New_get_IStorageController_0;

		// Token: 0x04000881 RID: 2177
		private static readonly IntPtr NativeMethodInfoPtr_get_CloudCodeController_Public_Virtual_Final_New_get_IParseCloudCodeController_0;

		// Token: 0x04000882 RID: 2178
		private static readonly IntPtr NativeMethodInfoPtr_get_FileController_Public_Virtual_Final_New_get_IParseFileController_0;

		// Token: 0x04000883 RID: 2179
		private static readonly IntPtr NativeMethodInfoPtr_get_ConfigController_Public_Virtual_Final_New_get_IParseConfigController_0;

		// Token: 0x04000884 RID: 2180
		private static readonly IntPtr NativeMethodInfoPtr_get_ObjectController_Public_Virtual_Final_New_get_IParseObjectController_0;

		// Token: 0x04000885 RID: 2181
		private static readonly IntPtr NativeMethodInfoPtr_get_QueryController_Public_Virtual_Final_New_get_IParseQueryController_0;

		// Token: 0x04000886 RID: 2182
		private static readonly IntPtr NativeMethodInfoPtr_get_SessionController_Public_Virtual_Final_New_get_IParseSessionController_0;

		// Token: 0x04000887 RID: 2183
		private static readonly IntPtr NativeMethodInfoPtr_get_UserController_Public_Virtual_Final_New_get_IParseUserController_0;

		// Token: 0x04000888 RID: 2184
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUserController_Public_Virtual_Final_New_get_IParseCurrentUserController_0;

		// Token: 0x04000889 RID: 2185
		private static readonly IntPtr NativeMethodInfoPtr_get_SubclassingController_Public_Virtual_Final_New_get_IObjectSubclassingController_0;

		// Token: 0x0400088A RID: 2186
		private static readonly IntPtr NativeMethodInfoPtr_get_InstallationIdController_Public_Virtual_Final_New_get_IInstallationIdController_0;

		// Token: 0x0400088B RID: 2187
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400088C RID: 2188
		private static readonly IntPtr NativeMethodInfoPtr__get_SubclassingController_b__54_0_Private_Void_0;
	}
}
