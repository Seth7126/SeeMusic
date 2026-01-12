using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Runtime.CompilerServices;
using Il2CppSystem.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x0200003B RID: 59
	public class TimeCheatingDetector : ACTkDetectorBase<TimeCheatingDetector>
	{
		// Token: 0x06000503 RID: 1283 RVA: 0x0001E0B8 File Offset: 0x0001C2B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099266, XrefRangeEnd = 1099268, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetComponentName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeCheatingDetector.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001E110 File Offset: 0x0001C310
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1099272, RefRangeEnd = 1099274, XrefRangeStart = 1099268, XrefRangeEnd = 1099272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_CheatChecked(TimeCheatingDetector.TimeCheatingDetectorEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_add_CheatChecked_Public_add_Void_TimeCheatingDetectorEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001E16C File Offset: 0x0001C36C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099274, XrefRangeEnd = 1099278, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_CheatChecked(TimeCheatingDetector.TimeCheatingDetectorEventHandler value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_remove_CheatChecked_Public_rem_Void_TimeCheatingDetectorEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0001E1C8 File Offset: 0x0001C3C8
		// (set) Token: 0x06000507 RID: 1287 RVA: 0x0001E214 File Offset: 0x0001C414
		public unsafe string RequestUrl
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_get_RequestUrl_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099278, XrefRangeEnd = 1099286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_set_RequestUrl_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0001E270 File Offset: 0x0001C470
		// (set) Token: 0x06000509 RID: 1289 RVA: 0x0001E2C0 File Offset: 0x0001C4C0
		public unsafe TimeCheatingDetector.ErrorKind LastError
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498374, RefRangeEnd = 498375, XrefRangeStart = 498374, XrefRangeEnd = 498375, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_get_LastError_Public_get_ErrorKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_set_LastError_Private_set_Void_ErrorKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0001E314 File Offset: 0x0001C514
		// (set) Token: 0x0600050B RID: 1291 RVA: 0x0001E364 File Offset: 0x0001C564
		public unsafe TimeCheatingDetector.CheckResult LastResult
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 498375, RefRangeEnd = 498376, XrefRangeStart = 498375, XrefRangeEnd = 498376, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_get_LastResult_Public_get_CheckResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_set_LastResult_Private_set_Void_CheckResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0001E3B8 File Offset: 0x0001C5B8
		// (set) Token: 0x0600050D RID: 1293 RVA: 0x0001E408 File Offset: 0x0001C608
		public unsafe bool IsCheckingForCheat
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_get_IsCheckingForCheat_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_set_IsCheckingForCheat_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0001E45C File Offset: 0x0001C65C
		[CallerCount(0)]
		public unsafe void OnApplicationPause(bool pauseStatus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pauseStatus;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0001E4B0 File Offset: 0x0001C6B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099286, XrefRangeEnd = 1099289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0001E4F4 File Offset: 0x0001C6F4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099289, XrefRangeEnd = 1099292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeCheatingDetector AddToSceneOrGetExisting()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_TimeCheatingDetector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector>(intPtr3) : null;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001E53C File Offset: 0x0001C73C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099292, XrefRangeEnd = 1099324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeCheatingDetector StartDetection(TimeCheatingDetector.TimeCheatingDetectorEventHandler cheatCheckedEventHandler = null)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(cheatCheckedEventHandler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_TimeCheatingDetector_TimeCheatingDetectorEventHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector>(intPtr3) : null;
			}
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001E59C File Offset: 0x0001C79C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099324, XrefRangeEnd = 1099329, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static TimeCheatingDetector StartDetection(float intervalMinutes, TimeCheatingDetector.TimeCheatingDetectorEventHandler cheatCheckedEventHandler = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref intervalMinutes;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cheatCheckedEventHandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_TimeCheatingDetector_Single_TimeCheatingDetectorEventHandler_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector>(intPtr3) : null;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0001E610 File Offset: 0x0001C810
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099329, XrefRangeEnd = 1099340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StopDetection()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_StopDetection_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0001E644 File Offset: 0x0001C844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099340, XrefRangeEnd = 1099351, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_Dispose_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0001E678 File Offset: 0x0001C878
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099351, XrefRangeEnd = 1099357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator GetOnlineTimeCoroutine(string url, TimeCheatingDetector.OnlineTimeCallback callback, TimeCheatingDetector.RequestMethod method = TimeCheatingDetector.RequestMethod.Head)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTimeCoroutine_Public_Static_IEnumerator_String_OnlineTimeCallback_RequestMethod_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0001E704 File Offset: 0x0001C904
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1099363, RefRangeEnd = 1099365, XrefRangeStart = 1099357, XrefRangeEnd = 1099363, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator GetOnlineTimeCoroutine(Uri uri, TimeCheatingDetector.OnlineTimeCallback callback, TimeCheatingDetector.RequestMethod method = TimeCheatingDetector.RequestMethod.Head)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTimeCoroutine_Public_Static_IEnumerator_Uri_OnlineTimeCallback_RequestMethod_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0001E790 File Offset: 0x0001C990
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099365, XrefRangeEnd = 1099379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TimeCheatingDetector.OnlineTimeResult> GetOnlineTimeTask(string url, TimeCheatingDetector.RequestMethod method = TimeCheatingDetector.RequestMethod.Head)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTimeTask_Public_Static_Task_1_OnlineTimeResult_String_RequestMethod_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TimeCheatingDetector.OnlineTimeResult>>(intPtr3) : null;
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0001E804 File Offset: 0x0001CA04
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099379, XrefRangeEnd = 1099393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<TimeCheatingDetector.OnlineTimeResult> GetOnlineTimeTask(Uri uri, TimeCheatingDetector.RequestMethod method = TimeCheatingDetector.RequestMethod.Head)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTimeTask_Public_Static_Task_1_OnlineTimeResult_Uri_RequestMethod_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TimeCheatingDetector.OnlineTimeResult>>(intPtr3) : null;
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0001E878 File Offset: 0x0001CA78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1099416, RefRangeEnd = 1099418, XrefRangeStart = 1099393, XrefRangeEnd = 1099416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static UnityWebRequest GetWebRequest(Uri uri, TimeCheatingDetector.RequestMethod method)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(uri);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_GetWebRequest_Private_Static_UnityWebRequest_Uri_RequestMethod_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr3) : null;
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0001E8EC File Offset: 0x0001CAEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1099464, RefRangeEnd = 1099466, XrefRangeStart = 1099418, XrefRangeEnd = 1099464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void FillRequestResult(UnityWebRequest request, ref TimeCheatingDetector.OnlineTimeResult result)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(request);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(result);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_FillRequestResult_Private_Static_Void_UnityWebRequest_byref_OnlineTimeResult_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0001E950 File Offset: 0x0001CB50
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1099477, RefRangeEnd = 1099481, XrefRangeStart = 1099466, XrefRangeEnd = 1099477, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Uri UrlToUri(string url)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(url);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_UrlToUri_Private_Static_Uri_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr3) : null;
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0001E9B0 File Offset: 0x0001CBB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1099501, RefRangeEnd = 1099502, XrefRangeStart = 1099481, XrefRangeEnd = 1099501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool TryGetDate(string source, out DateTime date)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(source);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &date;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_TryGetDate_Private_Static_Boolean_String_byref_DateTime_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x0001EA1C File Offset: 0x0001CC1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1099507, RefRangeEnd = 1099509, XrefRangeStart = 1099502, XrefRangeEnd = 1099507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ForceCheck()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_ForceCheck_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0001EA6C File Offset: 0x0001CC6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099509, XrefRangeEnd = 1099514, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator ForceCheckEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_ForceCheckEnumerator_Public_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x0001EAC4 File Offset: 0x0001CCC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099514, XrefRangeEnd = 1099528, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<TimeCheatingDetector.CheckResult> ForceCheckTask()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_ForceCheckTask_Public_Task_1_CheckResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<TimeCheatingDetector.CheckResult>>(intPtr3) : null;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x0001EB1C File Offset: 0x0001CD1C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1099538, RefRangeEnd = 1099542, XrefRangeStart = 1099528, XrefRangeEnd = 1099538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeCheatingDetector StartDetectionInternal(float checkInterval, TimeCheatingDetector.TimeCheatingDetectorEventHandler cheatCheckedEventHandler = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref checkInterval;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cheatCheckedEventHandler);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_StartDetectionInternal_Private_TimeCheatingDetector_Single_TimeCheatingDetectorEventHandler_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector>(intPtr3) : null;
		}

		// Token: 0x06000521 RID: 1313 RVA: 0x0001EB9C File Offset: 0x0001CD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099542, XrefRangeEnd = 1099554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Init(TimeCheatingDetector instance, string detectorName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(instance);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(detectorName);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeCheatingDetector.NativeMethodInfoPtr_Init_Protected_Virtual_Boolean_TimeCheatingDetector_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000522 RID: 1314 RVA: 0x0001EC28 File Offset: 0x0001CE28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099554, XrefRangeEnd = 1099555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StartDetectionAutomatically()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeCheatingDetector.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000523 RID: 1315 RVA: 0x0001EC78 File Offset: 0x0001CE78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099555, XrefRangeEnd = 1099558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool DetectorHasCallbacks()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeCheatingDetector.NativeMethodInfoPtr_DetectorHasCallbacks_Protected_Virtual_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000524 RID: 1316 RVA: 0x0001ECD4 File Offset: 0x0001CED4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099558, XrefRangeEnd = 1099561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PauseDetector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeCheatingDetector.NativeMethodInfoPtr_PauseDetector_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000525 RID: 1317 RVA: 0x0001ED24 File Offset: 0x0001CF24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099561, XrefRangeEnd = 1099566, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StopDetectionInternal()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TimeCheatingDetector.NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0001ED74 File Offset: 0x0001CF74
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1099571, RefRangeEnd = 1099574, XrefRangeStart = 1099566, XrefRangeEnd = 1099571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator CheckForCheat()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_CheckForCheat_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0001EDCC File Offset: 0x0001CFCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1099574, RefRangeEnd = 1099575, XrefRangeStart = 1099574, XrefRangeEnd = 1099574, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReportCheckResult()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_ReportCheckResult_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x0001EE10 File Offset: 0x0001D010
		[CallerCount(0)]
		public unsafe void OnOnlineTimeReceived(TimeCheatingDetector.OnlineTimeResult result)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(result));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_OnOnlineTimeReceived_Public_Void_OnlineTimeResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001EE70 File Offset: 0x0001D070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099575, XrefRangeEnd = 1099580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe double GetLocalSecondsUtc()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_GetLocalSecondsUtc_Private_Double_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x0001EEC0 File Offset: 0x0001D0C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099580, XrefRangeEnd = 1099585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_Error(Action<TimeCheatingDetector.ErrorKind> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_add_Error_Public_add_Void_Action_1_ErrorKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x0001EF1C File Offset: 0x0001D11C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099585, XrefRangeEnd = 1099590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_Error(Action<TimeCheatingDetector.ErrorKind> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_remove_Error_Public_rem_Void_Action_1_ErrorKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052C RID: 1324 RVA: 0x0001EF78 File Offset: 0x0001D178
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099590, XrefRangeEnd = 1099594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_CheckPassed(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_add_CheckPassed_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x0001EFD4 File Offset: 0x0001D1D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099594, XrefRangeEnd = 1099598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_CheckPassed(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_remove_CheckPassed_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x0001F030 File Offset: 0x0001D230
		[CallerCount(0)]
		public unsafe static double GetOnlineTime(string server)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(server);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTime_Public_Static_Double_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600052F RID: 1327 RVA: 0x0001F088 File Offset: 0x0001D288
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetErrorCallback(Action<TimeCheatingDetector.ErrorKind> errorCallback)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(errorCallback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_SetErrorCallback_Public_Static_Void_Action_1_ErrorKind_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000530 RID: 1328 RVA: 0x0001F0D4 File Offset: 0x0001D2D4
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StartDetection(Action detectionCallback, int interval)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(detectionCallback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interval;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_Void_Action_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000531 RID: 1329 RVA: 0x0001F134 File Offset: 0x0001D334
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StartDetection(Action detectionCallback, Action<TimeCheatingDetector.ErrorKind> errorCallback, int interval)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(detectionCallback);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref interval;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_Void_Action_Action_1_ErrorKind_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000532 RID: 1330 RVA: 0x0001F1AC File Offset: 0x0001D3AC
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StartDetection(float interval, Action detectionCallback, Action<TimeCheatingDetector.ErrorKind> errorCallback, Action checkPassedCallback)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref interval;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(detectionCallback);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(errorCallback);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(checkPassedCallback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_Void_Single_Action_Action_1_ErrorKind_Action_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000533 RID: 1331 RVA: 0x0001F23C File Offset: 0x0001D43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099598, XrefRangeEnd = 1099618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TimeCheatingDetector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x0001F288 File Offset: 0x0001D488
		// Note: this type is marked as 'beforefieldinit'.
		static TimeCheatingDetector()
		{
			Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Detectors", "TimeCheatingDetector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr);
			TimeCheatingDetector.NativeFieldInfoPtr_ComponentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "ComponentName");
			TimeCheatingDetector.NativeFieldInfoPtr_FinalLogPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "FinalLogPrefix");
			TimeCheatingDetector.NativeFieldInfoPtr_DefaultTimeoutSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "DefaultTimeoutSeconds");
			TimeCheatingDetector.NativeFieldInfoPtr_CachedEndOfFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "CachedEndOfFrame");
			TimeCheatingDetector.NativeFieldInfoPtr_gettingOnlineTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "gettingOnlineTime");
			TimeCheatingDetector.NativeFieldInfoPtr_CheatChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "CheatChecked");
			TimeCheatingDetector.NativeFieldInfoPtr_requestUrl = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "requestUrl");
			TimeCheatingDetector.NativeFieldInfoPtr_requestMethod = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "requestMethod");
			TimeCheatingDetector.NativeFieldInfoPtr_timeoutSeconds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "timeoutSeconds");
			TimeCheatingDetector.NativeFieldInfoPtr_interval = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "interval");
			TimeCheatingDetector.NativeFieldInfoPtr_realCheatThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "realCheatThreshold");
			TimeCheatingDetector.NativeFieldInfoPtr_wrongTimeThreshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "wrongTimeThreshold");
			TimeCheatingDetector.NativeFieldInfoPtr_ignoreSetCorrectTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "ignoreSetCorrectTime");
			TimeCheatingDetector.NativeFieldInfoPtr_field_Private_ErrorKind_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<LastError>k__BackingField");
			TimeCheatingDetector.NativeFieldInfoPtr_field_Private_CheckResult_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<LastResult>k__BackingField");
			TimeCheatingDetector.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<IsCheckingForCheat>k__BackingField");
			TimeCheatingDetector.NativeFieldInfoPtr_onlineOfflineDifferencePrefsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "onlineOfflineDifferencePrefsKey");
			TimeCheatingDetector.NativeFieldInfoPtr_cachedUri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "cachedUri");
			TimeCheatingDetector.NativeFieldInfoPtr_cheatChecked = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "cheatChecked");
			TimeCheatingDetector.NativeFieldInfoPtr_timeElapsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "timeElapsed");
			TimeCheatingDetector.NativeFieldInfoPtr_updateAfterPause = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "updateAfterPause");
			TimeCheatingDetector.NativeFieldInfoPtr_lastOnlineSecondsUtc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "lastOnlineSecondsUtc");
			TimeCheatingDetector.NativeFieldInfoPtr_serverTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "serverTime");
			TimeCheatingDetector.NativeFieldInfoPtr_Error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "Error");
			TimeCheatingDetector.NativeFieldInfoPtr_CheckPassed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "CheckPassed");
			TimeCheatingDetector.NativeFieldInfoPtr_threshold = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "threshold");
			TimeCheatingDetector.NativeFieldInfoPtr_timeServer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "timeServer");
			TimeCheatingDetector.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664242);
			TimeCheatingDetector.NativeMethodInfoPtr_add_CheatChecked_Public_add_Void_TimeCheatingDetectorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664243);
			TimeCheatingDetector.NativeMethodInfoPtr_remove_CheatChecked_Public_rem_Void_TimeCheatingDetectorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664244);
			TimeCheatingDetector.NativeMethodInfoPtr_get_RequestUrl_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664245);
			TimeCheatingDetector.NativeMethodInfoPtr_set_RequestUrl_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664246);
			TimeCheatingDetector.NativeMethodInfoPtr_get_LastError_Public_get_ErrorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664247);
			TimeCheatingDetector.NativeMethodInfoPtr_set_LastError_Private_set_Void_ErrorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664248);
			TimeCheatingDetector.NativeMethodInfoPtr_get_LastResult_Public_get_CheckResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664249);
			TimeCheatingDetector.NativeMethodInfoPtr_set_LastResult_Private_set_Void_CheckResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664250);
			TimeCheatingDetector.NativeMethodInfoPtr_get_IsCheckingForCheat_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664251);
			TimeCheatingDetector.NativeMethodInfoPtr_set_IsCheckingForCheat_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664252);
			TimeCheatingDetector.NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664253);
			TimeCheatingDetector.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664254);
			TimeCheatingDetector.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_TimeCheatingDetector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664255);
			TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_TimeCheatingDetector_TimeCheatingDetectorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664256);
			TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_TimeCheatingDetector_Single_TimeCheatingDetectorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664257);
			TimeCheatingDetector.NativeMethodInfoPtr_StopDetection_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664258);
			TimeCheatingDetector.NativeMethodInfoPtr_Dispose_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664259);
			TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTimeCoroutine_Public_Static_IEnumerator_String_OnlineTimeCallback_RequestMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664260);
			TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTimeCoroutine_Public_Static_IEnumerator_Uri_OnlineTimeCallback_RequestMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664261);
			TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTimeTask_Public_Static_Task_1_OnlineTimeResult_String_RequestMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664262);
			TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTimeTask_Public_Static_Task_1_OnlineTimeResult_Uri_RequestMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664263);
			TimeCheatingDetector.NativeMethodInfoPtr_GetWebRequest_Private_Static_UnityWebRequest_Uri_RequestMethod_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664264);
			TimeCheatingDetector.NativeMethodInfoPtr_FillRequestResult_Private_Static_Void_UnityWebRequest_byref_OnlineTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664265);
			TimeCheatingDetector.NativeMethodInfoPtr_UrlToUri_Private_Static_Uri_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664266);
			TimeCheatingDetector.NativeMethodInfoPtr_TryGetDate_Private_Static_Boolean_String_byref_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664267);
			TimeCheatingDetector.NativeMethodInfoPtr_ForceCheck_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664268);
			TimeCheatingDetector.NativeMethodInfoPtr_ForceCheckEnumerator_Public_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664269);
			TimeCheatingDetector.NativeMethodInfoPtr_ForceCheckTask_Public_Task_1_CheckResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664270);
			TimeCheatingDetector.NativeMethodInfoPtr_StartDetectionInternal_Private_TimeCheatingDetector_Single_TimeCheatingDetectorEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664271);
			TimeCheatingDetector.NativeMethodInfoPtr_Init_Protected_Virtual_Boolean_TimeCheatingDetector_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664272);
			TimeCheatingDetector.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664273);
			TimeCheatingDetector.NativeMethodInfoPtr_DetectorHasCallbacks_Protected_Virtual_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664274);
			TimeCheatingDetector.NativeMethodInfoPtr_PauseDetector_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664275);
			TimeCheatingDetector.NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664276);
			TimeCheatingDetector.NativeMethodInfoPtr_CheckForCheat_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664277);
			TimeCheatingDetector.NativeMethodInfoPtr_ReportCheckResult_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664278);
			TimeCheatingDetector.NativeMethodInfoPtr_OnOnlineTimeReceived_Public_Void_OnlineTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664279);
			TimeCheatingDetector.NativeMethodInfoPtr_GetLocalSecondsUtc_Private_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664280);
			TimeCheatingDetector.NativeMethodInfoPtr_add_Error_Public_add_Void_Action_1_ErrorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664281);
			TimeCheatingDetector.NativeMethodInfoPtr_remove_Error_Public_rem_Void_Action_1_ErrorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664282);
			TimeCheatingDetector.NativeMethodInfoPtr_add_CheckPassed_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664283);
			TimeCheatingDetector.NativeMethodInfoPtr_remove_CheckPassed_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664284);
			TimeCheatingDetector.NativeMethodInfoPtr_GetOnlineTime_Public_Static_Double_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664285);
			TimeCheatingDetector.NativeMethodInfoPtr_SetErrorCallback_Public_Static_Void_Action_1_ErrorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664286);
			TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_Void_Action_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664287);
			TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_Void_Action_Action_1_ErrorKind_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664288);
			TimeCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_Void_Single_Action_Action_1_ErrorKind_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664289);
			TimeCheatingDetector.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, 100664290);
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x0001F8A8 File Offset: 0x0001DAA8
		public TimeCheatingDetector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x0001F8B4 File Offset: 0x0001DAB4
		// (set) Token: 0x06000537 RID: 1335 RVA: 0x0001F8D4 File Offset: 0x0001DAD4
		public unsafe static string ComponentName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeCheatingDetector.NativeFieldInfoPtr_ComponentName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeCheatingDetector.NativeFieldInfoPtr_ComponentName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0001F8EC File Offset: 0x0001DAEC
		// (set) Token: 0x06000539 RID: 1337 RVA: 0x0001F90C File Offset: 0x0001DB0C
		public unsafe static string FinalLogPrefix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeCheatingDetector.NativeFieldInfoPtr_FinalLogPrefix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeCheatingDetector.NativeFieldInfoPtr_FinalLogPrefix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600053A RID: 1338 RVA: 0x0001F924 File Offset: 0x0001DB24
		// (set) Token: 0x0600053B RID: 1339 RVA: 0x0001F942 File Offset: 0x0001DB42
		public unsafe static int DefaultTimeoutSeconds
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TimeCheatingDetector.NativeFieldInfoPtr_DefaultTimeoutSeconds, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeCheatingDetector.NativeFieldInfoPtr_DefaultTimeoutSeconds, (void*)(&value));
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0001F954 File Offset: 0x0001DB54
		// (set) Token: 0x0600053D RID: 1341 RVA: 0x0001F97F File Offset: 0x0001DB7F
		public unsafe static WaitForEndOfFrame CachedEndOfFrame
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TimeCheatingDetector.NativeFieldInfoPtr_CachedEndOfFrame, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WaitForEndOfFrame>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeCheatingDetector.NativeFieldInfoPtr_CachedEndOfFrame, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0001F994 File Offset: 0x0001DB94
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x0001F9B2 File Offset: 0x0001DBB2
		public unsafe static bool gettingOnlineTime
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(TimeCheatingDetector.NativeFieldInfoPtr_gettingOnlineTime, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TimeCheatingDetector.NativeFieldInfoPtr_gettingOnlineTime, (void*)(&value));
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0001F9C4 File Offset: 0x0001DBC4
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x0001F9F8 File Offset: 0x0001DBF8
		public unsafe TimeCheatingDetector.TimeCheatingDetectorEventHandler CheatChecked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_CheatChecked);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector.TimeCheatingDetectorEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_CheatChecked), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0001FA20 File Offset: 0x0001DC20
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x0001FA49 File Offset: 0x0001DC49
		public unsafe string requestUrl
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_requestUrl);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_requestUrl), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0001FA70 File Offset: 0x0001DC70
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x0001FA98 File Offset: 0x0001DC98
		public unsafe TimeCheatingDetector.RequestMethod requestMethod
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_requestMethod);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_requestMethod)) = value;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0001FABC File Offset: 0x0001DCBC
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0001FAE4 File Offset: 0x0001DCE4
		public unsafe int timeoutSeconds
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_timeoutSeconds);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_timeoutSeconds)) = value;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0001FB08 File Offset: 0x0001DD08
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x0001FB30 File Offset: 0x0001DD30
		public unsafe float interval
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_interval);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_interval)) = value;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0001FB54 File Offset: 0x0001DD54
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x0001FB7C File Offset: 0x0001DD7C
		public unsafe int realCheatThreshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_realCheatThreshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_realCheatThreshold)) = value;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0001FBA0 File Offset: 0x0001DDA0
		// (set) Token: 0x0600054D RID: 1357 RVA: 0x0001FBC8 File Offset: 0x0001DDC8
		public unsafe int wrongTimeThreshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_wrongTimeThreshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_wrongTimeThreshold)) = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0001FBEC File Offset: 0x0001DDEC
		// (set) Token: 0x0600054F RID: 1359 RVA: 0x0001FC14 File Offset: 0x0001DE14
		public unsafe bool ignoreSetCorrectTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_ignoreSetCorrectTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_ignoreSetCorrectTime)) = value;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0001FC38 File Offset: 0x0001DE38
		// (set) Token: 0x06000551 RID: 1361 RVA: 0x0001FC60 File Offset: 0x0001DE60
		public unsafe TimeCheatingDetector.ErrorKind field_Private_ErrorKind_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_field_Private_ErrorKind_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_field_Private_ErrorKind_0)) = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0001FC84 File Offset: 0x0001DE84
		// (set) Token: 0x06000553 RID: 1363 RVA: 0x0001FCAC File Offset: 0x0001DEAC
		public unsafe TimeCheatingDetector.CheckResult field_Private_CheckResult_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_field_Private_CheckResult_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_field_Private_CheckResult_0)) = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000554 RID: 1364 RVA: 0x0001FCD0 File Offset: 0x0001DED0
		// (set) Token: 0x06000555 RID: 1365 RVA: 0x0001FCF8 File Offset: 0x0001DEF8
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x06000556 RID: 1366 RVA: 0x0001FD1C File Offset: 0x0001DF1C
		// (set) Token: 0x06000557 RID: 1367 RVA: 0x0001FD45 File Offset: 0x0001DF45
		public unsafe string onlineOfflineDifferencePrefsKey
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_onlineOfflineDifferencePrefsKey);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_onlineOfflineDifferencePrefsKey), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000558 RID: 1368 RVA: 0x0001FD6C File Offset: 0x0001DF6C
		// (set) Token: 0x06000559 RID: 1369 RVA: 0x0001FDA0 File Offset: 0x0001DFA0
		public unsafe Uri cachedUri
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_cachedUri);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_cachedUri), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600055A RID: 1370 RVA: 0x0001FDC8 File Offset: 0x0001DFC8
		// (set) Token: 0x0600055B RID: 1371 RVA: 0x0001FDFC File Offset: 0x0001DFFC
		public unsafe TimeCheatingDetector.TimeCheatingDetectorEventHandler cheatChecked
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_cheatChecked);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector.TimeCheatingDetectorEventHandler>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_cheatChecked), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001FE24 File Offset: 0x0001E024
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x0001FE4C File Offset: 0x0001E04C
		public unsafe float timeElapsed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_timeElapsed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_timeElapsed)) = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0001FE70 File Offset: 0x0001E070
		// (set) Token: 0x0600055F RID: 1375 RVA: 0x0001FE98 File Offset: 0x0001E098
		public unsafe bool updateAfterPause
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_updateAfterPause);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_updateAfterPause)) = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000560 RID: 1376 RVA: 0x0001FEBC File Offset: 0x0001E0BC
		// (set) Token: 0x06000561 RID: 1377 RVA: 0x0001FEE4 File Offset: 0x0001E0E4
		public unsafe double lastOnlineSecondsUtc
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_lastOnlineSecondsUtc);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_lastOnlineSecondsUtc)) = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000562 RID: 1378 RVA: 0x0001FF08 File Offset: 0x0001E108
		// (set) Token: 0x06000563 RID: 1379 RVA: 0x0001FF30 File Offset: 0x0001E130
		public unsafe DateTime serverTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_serverTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_serverTime)) = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001FF54 File Offset: 0x0001E154
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001FF88 File Offset: 0x0001E188
		public unsafe Action<TimeCheatingDetector.ErrorKind> Error
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_Error);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<TimeCheatingDetector.ErrorKind>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_Error), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0001FFB0 File Offset: 0x0001E1B0
		// (set) Token: 0x06000567 RID: 1383 RVA: 0x0001FFE4 File Offset: 0x0001E1E4
		public unsafe Action CheckPassed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_CheckPassed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_CheckPassed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0002000C File Offset: 0x0001E20C
		// (set) Token: 0x06000569 RID: 1385 RVA: 0x00020034 File Offset: 0x0001E234
		public unsafe int threshold
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_threshold);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_threshold)) = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x00020058 File Offset: 0x0001E258
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x00020081 File Offset: 0x0001E281
		public unsafe string timeServer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_timeServer);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.NativeFieldInfoPtr_timeServer), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400051C RID: 1308
		private static readonly IntPtr NativeFieldInfoPtr_ComponentName;

		// Token: 0x0400051D RID: 1309
		private static readonly IntPtr NativeFieldInfoPtr_FinalLogPrefix;

		// Token: 0x0400051E RID: 1310
		private static readonly IntPtr NativeFieldInfoPtr_DefaultTimeoutSeconds;

		// Token: 0x0400051F RID: 1311
		private static readonly IntPtr NativeFieldInfoPtr_CachedEndOfFrame;

		// Token: 0x04000520 RID: 1312
		private static readonly IntPtr NativeFieldInfoPtr_gettingOnlineTime;

		// Token: 0x04000521 RID: 1313
		private static readonly IntPtr NativeFieldInfoPtr_CheatChecked;

		// Token: 0x04000522 RID: 1314
		private static readonly IntPtr NativeFieldInfoPtr_requestUrl;

		// Token: 0x04000523 RID: 1315
		private static readonly IntPtr NativeFieldInfoPtr_requestMethod;

		// Token: 0x04000524 RID: 1316
		private static readonly IntPtr NativeFieldInfoPtr_timeoutSeconds;

		// Token: 0x04000525 RID: 1317
		private static readonly IntPtr NativeFieldInfoPtr_interval;

		// Token: 0x04000526 RID: 1318
		private static readonly IntPtr NativeFieldInfoPtr_realCheatThreshold;

		// Token: 0x04000527 RID: 1319
		private static readonly IntPtr NativeFieldInfoPtr_wrongTimeThreshold;

		// Token: 0x04000528 RID: 1320
		private static readonly IntPtr NativeFieldInfoPtr_ignoreSetCorrectTime;

		// Token: 0x04000529 RID: 1321
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ErrorKind_0;

		// Token: 0x0400052A RID: 1322
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_CheckResult_0;

		// Token: 0x0400052B RID: 1323
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x0400052C RID: 1324
		private static readonly IntPtr NativeFieldInfoPtr_onlineOfflineDifferencePrefsKey;

		// Token: 0x0400052D RID: 1325
		private static readonly IntPtr NativeFieldInfoPtr_cachedUri;

		// Token: 0x0400052E RID: 1326
		private static readonly IntPtr NativeFieldInfoPtr_cheatChecked;

		// Token: 0x0400052F RID: 1327
		private static readonly IntPtr NativeFieldInfoPtr_timeElapsed;

		// Token: 0x04000530 RID: 1328
		private static readonly IntPtr NativeFieldInfoPtr_updateAfterPause;

		// Token: 0x04000531 RID: 1329
		private static readonly IntPtr NativeFieldInfoPtr_lastOnlineSecondsUtc;

		// Token: 0x04000532 RID: 1330
		private static readonly IntPtr NativeFieldInfoPtr_serverTime;

		// Token: 0x04000533 RID: 1331
		private static readonly IntPtr NativeFieldInfoPtr_Error;

		// Token: 0x04000534 RID: 1332
		private static readonly IntPtr NativeFieldInfoPtr_CheckPassed;

		// Token: 0x04000535 RID: 1333
		private static readonly IntPtr NativeFieldInfoPtr_threshold;

		// Token: 0x04000536 RID: 1334
		private static readonly IntPtr NativeFieldInfoPtr_timeServer;

		// Token: 0x04000537 RID: 1335
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0;

		// Token: 0x04000538 RID: 1336
		private static readonly IntPtr NativeMethodInfoPtr_add_CheatChecked_Public_add_Void_TimeCheatingDetectorEventHandler_0;

		// Token: 0x04000539 RID: 1337
		private static readonly IntPtr NativeMethodInfoPtr_remove_CheatChecked_Public_rem_Void_TimeCheatingDetectorEventHandler_0;

		// Token: 0x0400053A RID: 1338
		private static readonly IntPtr NativeMethodInfoPtr_get_RequestUrl_Public_get_String_0;

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr_set_RequestUrl_Public_set_Void_String_0;

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_get_LastError_Public_get_ErrorKind_0;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr_set_LastError_Private_set_Void_ErrorKind_0;

		// Token: 0x0400053E RID: 1342
		private static readonly IntPtr NativeMethodInfoPtr_get_LastResult_Public_get_CheckResult_0;

		// Token: 0x0400053F RID: 1343
		private static readonly IntPtr NativeMethodInfoPtr_set_LastResult_Private_set_Void_CheckResult_0;

		// Token: 0x04000540 RID: 1344
		private static readonly IntPtr NativeMethodInfoPtr_get_IsCheckingForCheat_Public_get_Boolean_0;

		// Token: 0x04000541 RID: 1345
		private static readonly IntPtr NativeMethodInfoPtr_set_IsCheckingForCheat_Private_set_Void_Boolean_0;

		// Token: 0x04000542 RID: 1346
		private static readonly IntPtr NativeMethodInfoPtr_OnApplicationPause_Private_Void_Boolean_0;

		// Token: 0x04000543 RID: 1347
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x04000544 RID: 1348
		private static readonly IntPtr NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_TimeCheatingDetector_0;

		// Token: 0x04000545 RID: 1349
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_TimeCheatingDetector_TimeCheatingDetectorEventHandler_0;

		// Token: 0x04000546 RID: 1350
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_TimeCheatingDetector_Single_TimeCheatingDetectorEventHandler_0;

		// Token: 0x04000547 RID: 1351
		private static readonly IntPtr NativeMethodInfoPtr_StopDetection_Public_Static_Void_0;

		// Token: 0x04000548 RID: 1352
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Static_Void_0;

		// Token: 0x04000549 RID: 1353
		private static readonly IntPtr NativeMethodInfoPtr_GetOnlineTimeCoroutine_Public_Static_IEnumerator_String_OnlineTimeCallback_RequestMethod_0;

		// Token: 0x0400054A RID: 1354
		private static readonly IntPtr NativeMethodInfoPtr_GetOnlineTimeCoroutine_Public_Static_IEnumerator_Uri_OnlineTimeCallback_RequestMethod_0;

		// Token: 0x0400054B RID: 1355
		private static readonly IntPtr NativeMethodInfoPtr_GetOnlineTimeTask_Public_Static_Task_1_OnlineTimeResult_String_RequestMethod_0;

		// Token: 0x0400054C RID: 1356
		private static readonly IntPtr NativeMethodInfoPtr_GetOnlineTimeTask_Public_Static_Task_1_OnlineTimeResult_Uri_RequestMethod_0;

		// Token: 0x0400054D RID: 1357
		private static readonly IntPtr NativeMethodInfoPtr_GetWebRequest_Private_Static_UnityWebRequest_Uri_RequestMethod_0;

		// Token: 0x0400054E RID: 1358
		private static readonly IntPtr NativeMethodInfoPtr_FillRequestResult_Private_Static_Void_UnityWebRequest_byref_OnlineTimeResult_0;

		// Token: 0x0400054F RID: 1359
		private static readonly IntPtr NativeMethodInfoPtr_UrlToUri_Private_Static_Uri_String_0;

		// Token: 0x04000550 RID: 1360
		private static readonly IntPtr NativeMethodInfoPtr_TryGetDate_Private_Static_Boolean_String_byref_DateTime_0;

		// Token: 0x04000551 RID: 1361
		private static readonly IntPtr NativeMethodInfoPtr_ForceCheck_Public_Boolean_0;

		// Token: 0x04000552 RID: 1362
		private static readonly IntPtr NativeMethodInfoPtr_ForceCheckEnumerator_Public_IEnumerator_0;

		// Token: 0x04000553 RID: 1363
		private static readonly IntPtr NativeMethodInfoPtr_ForceCheckTask_Public_Task_1_CheckResult_0;

		// Token: 0x04000554 RID: 1364
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionInternal_Private_TimeCheatingDetector_Single_TimeCheatingDetectorEventHandler_0;

		// Token: 0x04000555 RID: 1365
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Boolean_TimeCheatingDetector_String_0;

		// Token: 0x04000556 RID: 1366
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0;

		// Token: 0x04000557 RID: 1367
		private static readonly IntPtr NativeMethodInfoPtr_DetectorHasCallbacks_Protected_Virtual_Boolean_0;

		// Token: 0x04000558 RID: 1368
		private static readonly IntPtr NativeMethodInfoPtr_PauseDetector_Protected_Virtual_Void_0;

		// Token: 0x04000559 RID: 1369
		private static readonly IntPtr NativeMethodInfoPtr_StopDetectionInternal_Protected_Virtual_Void_0;

		// Token: 0x0400055A RID: 1370
		private static readonly IntPtr NativeMethodInfoPtr_CheckForCheat_Private_IEnumerator_0;

		// Token: 0x0400055B RID: 1371
		private static readonly IntPtr NativeMethodInfoPtr_ReportCheckResult_Private_Void_0;

		// Token: 0x0400055C RID: 1372
		private static readonly IntPtr NativeMethodInfoPtr_OnOnlineTimeReceived_Public_Void_OnlineTimeResult_0;

		// Token: 0x0400055D RID: 1373
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalSecondsUtc_Private_Double_0;

		// Token: 0x0400055E RID: 1374
		private static readonly IntPtr NativeMethodInfoPtr_add_Error_Public_add_Void_Action_1_ErrorKind_0;

		// Token: 0x0400055F RID: 1375
		private static readonly IntPtr NativeMethodInfoPtr_remove_Error_Public_rem_Void_Action_1_ErrorKind_0;

		// Token: 0x04000560 RID: 1376
		private static readonly IntPtr NativeMethodInfoPtr_add_CheckPassed_Public_add_Void_Action_0;

		// Token: 0x04000561 RID: 1377
		private static readonly IntPtr NativeMethodInfoPtr_remove_CheckPassed_Public_rem_Void_Action_0;

		// Token: 0x04000562 RID: 1378
		private static readonly IntPtr NativeMethodInfoPtr_GetOnlineTime_Public_Static_Double_String_0;

		// Token: 0x04000563 RID: 1379
		private static readonly IntPtr NativeMethodInfoPtr_SetErrorCallback_Public_Static_Void_Action_1_ErrorKind_0;

		// Token: 0x04000564 RID: 1380
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_Void_Action_Int32_0;

		// Token: 0x04000565 RID: 1381
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_Void_Action_Action_1_ErrorKind_Int32_0;

		// Token: 0x04000566 RID: 1382
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_Void_Single_Action_Action_1_ErrorKind_Action_0;

		// Token: 0x04000567 RID: 1383
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200003C RID: 60
		public sealed class OnlineTimeCallback : MulticastDelegate
		{
			// Token: 0x0600056C RID: 1388 RVA: 0x000200A8 File Offset: 0x0001E2A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe OnlineTimeCallback(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeCallback>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600056D RID: 1389 RVA: 0x00020120 File Offset: 0x0001E320
			[CallerCount(0)]
			public unsafe void Invoke(TimeCheatingDetector.OnlineTimeResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(result));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_OnlineTimeResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600056E RID: 1390 RVA: 0x00020180 File Offset: 0x0001E380
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098978, XrefRangeEnd = 1098982, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(TimeCheatingDetector.OnlineTimeResult result, AsyncCallback callback, global::Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(result));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_OnlineTimeResult_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x0600056F RID: 1391 RVA: 0x00020224 File Offset: 0x0001E424
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000570 RID: 1392 RVA: 0x00020280 File Offset: 0x0001E480
			// Note: this type is marked as 'beforefieldinit'.
			static OnlineTimeCallback()
			{
				Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeCallback>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "OnlineTimeCallback");
				TimeCheatingDetector.OnlineTimeCallback.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeCallback>.NativeClassPtr, 100664292);
				TimeCheatingDetector.OnlineTimeCallback.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_OnlineTimeResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeCallback>.NativeClassPtr, 100664293);
				TimeCheatingDetector.OnlineTimeCallback.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_OnlineTimeResult_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeCallback>.NativeClassPtr, 100664294);
				TimeCheatingDetector.OnlineTimeCallback.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeCallback>.NativeClassPtr, 100664295);
			}

			// Token: 0x06000571 RID: 1393 RVA: 0x0001B476 File Offset: 0x00019676
			public OnlineTimeCallback(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000572 RID: 1394 RVA: 0x000202F1 File Offset: 0x0001E4F1
			public static implicit operator TimeCheatingDetector.OnlineTimeCallback(Action<TimeCheatingDetector.OnlineTimeResult> A_0)
			{
				return DelegateSupport.ConvertDelegate<TimeCheatingDetector.OnlineTimeCallback>(A_0);
			}

			// Token: 0x06000573 RID: 1395 RVA: 0x000202F9 File Offset: 0x0001E4F9
			public static TimeCheatingDetector.OnlineTimeCallback operator +(TimeCheatingDetector.OnlineTimeCallback A_0, TimeCheatingDetector.OnlineTimeCallback A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<TimeCheatingDetector.OnlineTimeCallback>();
			}

			// Token: 0x06000574 RID: 1396 RVA: 0x00020307 File Offset: 0x0001E507
			public static TimeCheatingDetector.OnlineTimeCallback operator -(TimeCheatingDetector.OnlineTimeCallback A_0, TimeCheatingDetector.OnlineTimeCallback A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<TimeCheatingDetector.OnlineTimeCallback>();
				}
				return delegate2;
			}

			// Token: 0x04000568 RID: 1384
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000569 RID: 1385
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_OnlineTimeResult_0;

			// Token: 0x0400056A RID: 1386
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_OnlineTimeResult_AsyncCallback_Object_0;

			// Token: 0x0400056B RID: 1387
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200003D RID: 61
		public sealed class TimeCheatingDetectorEventHandler : MulticastDelegate
		{
			// Token: 0x06000575 RID: 1397 RVA: 0x00020318 File Offset: 0x0001E518
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 105488, RefRangeEnd = 105492, XrefRangeStart = 105488, XrefRangeEnd = 105492, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TimeCheatingDetectorEventHandler(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector.TimeCheatingDetectorEventHandler>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.TimeCheatingDetectorEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000576 RID: 1398 RVA: 0x00020390 File Offset: 0x0001E590
			[CallerCount(0)]
			public unsafe void Invoke(TimeCheatingDetector.CheckResult result, TimeCheatingDetector.ErrorKind error)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref error;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.TimeCheatingDetectorEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_CheckResult_ErrorKind_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000577 RID: 1399 RVA: 0x000203F8 File Offset: 0x0001E5F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098982, XrefRangeEnd = 1098989, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(TimeCheatingDetector.CheckResult result, TimeCheatingDetector.ErrorKind error, AsyncCallback callback, global::Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref result;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref error;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.TimeCheatingDetectorEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_CheckResult_ErrorKind_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000578 RID: 1400 RVA: 0x000204A4 File Offset: 0x0001E6A4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void EndInvoke(IAsyncResult result)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(result);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.TimeCheatingDetectorEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000579 RID: 1401 RVA: 0x00020500 File Offset: 0x0001E700
			// Note: this type is marked as 'beforefieldinit'.
			static TimeCheatingDetectorEventHandler()
			{
				Il2CppClassPointerStore<TimeCheatingDetector.TimeCheatingDetectorEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "TimeCheatingDetectorEventHandler");
				TimeCheatingDetector.TimeCheatingDetectorEventHandler.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.TimeCheatingDetectorEventHandler>.NativeClassPtr, 100664296);
				TimeCheatingDetector.TimeCheatingDetectorEventHandler.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_CheckResult_ErrorKind_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.TimeCheatingDetectorEventHandler>.NativeClassPtr, 100664297);
				TimeCheatingDetector.TimeCheatingDetectorEventHandler.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_CheckResult_ErrorKind_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.TimeCheatingDetectorEventHandler>.NativeClassPtr, 100664298);
				TimeCheatingDetector.TimeCheatingDetectorEventHandler.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.TimeCheatingDetectorEventHandler>.NativeClassPtr, 100664299);
			}

			// Token: 0x0600057A RID: 1402 RVA: 0x0001B476 File Offset: 0x00019676
			public TimeCheatingDetectorEventHandler(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x0600057B RID: 1403 RVA: 0x00020571 File Offset: 0x0001E771
			public static implicit operator TimeCheatingDetector.TimeCheatingDetectorEventHandler(Action<TimeCheatingDetector.CheckResult, TimeCheatingDetector.ErrorKind> A_0)
			{
				return DelegateSupport.ConvertDelegate<TimeCheatingDetector.TimeCheatingDetectorEventHandler>(A_0);
			}

			// Token: 0x0600057C RID: 1404 RVA: 0x00020579 File Offset: 0x0001E779
			public static TimeCheatingDetector.TimeCheatingDetectorEventHandler operator +(TimeCheatingDetector.TimeCheatingDetectorEventHandler A_0, TimeCheatingDetector.TimeCheatingDetectorEventHandler A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<TimeCheatingDetector.TimeCheatingDetectorEventHandler>();
			}

			// Token: 0x0600057D RID: 1405 RVA: 0x00020587 File Offset: 0x0001E787
			public static TimeCheatingDetector.TimeCheatingDetectorEventHandler operator -(TimeCheatingDetector.TimeCheatingDetectorEventHandler A_0, TimeCheatingDetector.TimeCheatingDetectorEventHandler A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<TimeCheatingDetector.TimeCheatingDetectorEventHandler>();
				}
				return delegate2;
			}

			// Token: 0x0400056C RID: 1388
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400056D RID: 1389
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_CheckResult_ErrorKind_0;

			// Token: 0x0400056E RID: 1390
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_CheckResult_ErrorKind_AsyncCallback_Object_0;

			// Token: 0x0400056F RID: 1391
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x0200003E RID: 62
		public sealed class OnlineTimeResult : ValueType
		{
			// Token: 0x170000C8 RID: 200
			// (get) Token: 0x0600057E RID: 1406 RVA: 0x00020598 File Offset: 0x0001E798
			public unsafe bool Success
			{
				[CallerCount(32)]
				[CachedScanResults(RefRangeStart = 576869, RefRangeEnd = 576901, XrefRangeStart = 576869, XrefRangeEnd = 576901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_Success_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170000C9 RID: 201
			// (get) Token: 0x0600057F RID: 1407 RVA: 0x000205F0 File Offset: 0x0001E7F0
			public unsafe string Error
			{
				[CallerCount(2)]
				[CachedScanResults(RefRangeStart = 71316, RefRangeEnd = 71318, XrefRangeStart = 71316, XrefRangeEnd = 71318, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_Error_Public_get_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x170000CA RID: 202
			// (get) Token: 0x06000580 RID: 1408 RVA: 0x00020640 File Offset: 0x0001E840
			public unsafe long ErrorResponseCode
			{
				[CallerCount(55)]
				[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_ErrorResponseCode_Public_get_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170000CB RID: 203
			// (get) Token: 0x06000581 RID: 1409 RVA: 0x00020698 File Offset: 0x0001E898
			public unsafe double OnlineSecondsUtc
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_OnlineSecondsUtc_Public_get_Double_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x170000CC RID: 204
			// (get) Token: 0x06000582 RID: 1410 RVA: 0x000206F0 File Offset: 0x0001E8F0
			public unsafe DateTime OnlineDateTimeUtc
			{
				[CallerCount(8)]
				[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_OnlineDateTimeUtc_Public_get_DateTime_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000583 RID: 1411 RVA: 0x00020748 File Offset: 0x0001E948
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098989, XrefRangeEnd = 1098990, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetTime(double secondsUtc, DateTime dateTimeUtc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref secondsUtc;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dateTimeUtc;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_SetTime_Internal_Void_Double_DateTime_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000584 RID: 1412 RVA: 0x000207B4 File Offset: 0x0001E9B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098990, XrefRangeEnd = 1098991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetError(string errorText, long responseCode = -1L)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(errorText);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref responseCode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_SetError_Internal_Void_String_Int64_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000585 RID: 1413 RVA: 0x00020828 File Offset: 0x0001EA28
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098991, XrefRangeEnd = 1098998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override string ToString()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}

			// Token: 0x06000586 RID: 1414 RVA: 0x00020878 File Offset: 0x0001EA78
			// Note: this type is marked as 'beforefieldinit'.
			static OnlineTimeResult()
			{
				Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "OnlineTimeResult");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr);
				TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_success = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, "success");
				TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, "error");
				TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_errorResponseCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, "errorResponseCode");
				TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_onlineSecondsUtc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, "onlineSecondsUtc");
				TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_onlineDateTimeUtc = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, "onlineDateTimeUtc");
				TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_Success_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, 100664300);
				TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_Error_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, 100664301);
				TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_ErrorResponseCode_Public_get_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, 100664302);
				TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_OnlineSecondsUtc_Public_get_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, 100664303);
				TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_get_OnlineDateTimeUtc_Public_get_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, 100664304);
				TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_SetTime_Internal_Void_Double_DateTime_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, 100664305);
				TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_SetError_Internal_Void_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, 100664306);
				TimeCheatingDetector.OnlineTimeResult.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, 100664307);
			}

			// Token: 0x06000587 RID: 1415 RVA: 0x000209A7 File Offset: 0x0001EBA7
			public OnlineTimeResult(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000588 RID: 1416 RVA: 0x000209B0 File Offset: 0x0001EBB0
			public OnlineTimeResult()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr))
			{
			}

			// Token: 0x170000C3 RID: 195
			// (get) Token: 0x06000589 RID: 1417 RVA: 0x000209C4 File Offset: 0x0001EBC4
			// (set) Token: 0x0600058A RID: 1418 RVA: 0x000209EC File Offset: 0x0001EBEC
			public unsafe bool success
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_success);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_success)) = value;
				}
			}

			// Token: 0x170000C4 RID: 196
			// (get) Token: 0x0600058B RID: 1419 RVA: 0x00020A10 File Offset: 0x0001EC10
			// (set) Token: 0x0600058C RID: 1420 RVA: 0x00020A39 File Offset: 0x0001EC39
			public unsafe string error
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_error);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_error), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000C5 RID: 197
			// (get) Token: 0x0600058D RID: 1421 RVA: 0x00020A60 File Offset: 0x0001EC60
			// (set) Token: 0x0600058E RID: 1422 RVA: 0x00020A88 File Offset: 0x0001EC88
			public unsafe long errorResponseCode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_errorResponseCode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_errorResponseCode)) = value;
				}
			}

			// Token: 0x170000C6 RID: 198
			// (get) Token: 0x0600058F RID: 1423 RVA: 0x00020AAC File Offset: 0x0001ECAC
			// (set) Token: 0x06000590 RID: 1424 RVA: 0x00020AD4 File Offset: 0x0001ECD4
			public unsafe double onlineSecondsUtc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_onlineSecondsUtc);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_onlineSecondsUtc)) = value;
				}
			}

			// Token: 0x170000C7 RID: 199
			// (get) Token: 0x06000591 RID: 1425 RVA: 0x00020AF8 File Offset: 0x0001ECF8
			// (set) Token: 0x06000592 RID: 1426 RVA: 0x00020B20 File Offset: 0x0001ED20
			public unsafe DateTime onlineDateTimeUtc
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_onlineDateTimeUtc);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector.OnlineTimeResult.NativeFieldInfoPtr_onlineDateTimeUtc)) = value;
				}
			}

			// Token: 0x04000570 RID: 1392
			private static readonly IntPtr NativeFieldInfoPtr_success;

			// Token: 0x04000571 RID: 1393
			private static readonly IntPtr NativeFieldInfoPtr_error;

			// Token: 0x04000572 RID: 1394
			private static readonly IntPtr NativeFieldInfoPtr_errorResponseCode;

			// Token: 0x04000573 RID: 1395
			private static readonly IntPtr NativeFieldInfoPtr_onlineSecondsUtc;

			// Token: 0x04000574 RID: 1396
			private static readonly IntPtr NativeFieldInfoPtr_onlineDateTimeUtc;

			// Token: 0x04000575 RID: 1397
			private static readonly IntPtr NativeMethodInfoPtr_get_Success_Public_get_Boolean_0;

			// Token: 0x04000576 RID: 1398
			private static readonly IntPtr NativeMethodInfoPtr_get_Error_Public_get_String_0;

			// Token: 0x04000577 RID: 1399
			private static readonly IntPtr NativeMethodInfoPtr_get_ErrorResponseCode_Public_get_Int64_0;

			// Token: 0x04000578 RID: 1400
			private static readonly IntPtr NativeMethodInfoPtr_get_OnlineSecondsUtc_Public_get_Double_0;

			// Token: 0x04000579 RID: 1401
			private static readonly IntPtr NativeMethodInfoPtr_get_OnlineDateTimeUtc_Public_get_DateTime_0;

			// Token: 0x0400057A RID: 1402
			private static readonly IntPtr NativeMethodInfoPtr_SetTime_Internal_Void_Double_DateTime_0;

			// Token: 0x0400057B RID: 1403
			private static readonly IntPtr NativeMethodInfoPtr_SetError_Internal_Void_String_Int64_0;

			// Token: 0x0400057C RID: 1404
			private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;
		}

		// Token: 0x0200003F RID: 63
		public enum CheckResult
		{
			// Token: 0x0400057E RID: 1406
			Unknown,
			// Token: 0x0400057F RID: 1407
			CheckPassed = 5,
			// Token: 0x04000580 RID: 1408
			WrongTimeDetected = 10,
			// Token: 0x04000581 RID: 1409
			CheatDetected = 15,
			// Token: 0x04000582 RID: 1410
			Error = 100
		}

		// Token: 0x02000040 RID: 64
		public enum ErrorKind
		{
			// Token: 0x04000584 RID: 1412
			NoError,
			// Token: 0x04000585 RID: 1413
			IncorrectUri = 3,
			// Token: 0x04000586 RID: 1414
			OnlineTimeError = 5,
			// Token: 0x04000587 RID: 1415
			NotStarted = 10,
			// Token: 0x04000588 RID: 1416
			AlreadyCheckingForCheat = 15,
			// Token: 0x04000589 RID: 1417
			Unknown = 100
		}

		// Token: 0x02000041 RID: 65
		public enum RequestMethod
		{
			// Token: 0x0400058B RID: 1419
			Head,
			// Token: 0x0400058C RID: 1420
			Get
		}

		// Token: 0x02000042 RID: 66
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.TimeCheatingDetector/<GetOnlineTimeCoroutine>d__50")]
		public sealed class _GetOnlineTimeCoroutine_d__50 : global::Il2CppSystem.Object
		{
			// Token: 0x06000593 RID: 1427 RVA: 0x00020B44 File Offset: 0x0001ED44
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetOnlineTimeCoroutine_d__50(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000594 RID: 1428 RVA: 0x00020BA4 File Offset: 0x0001EDA4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000595 RID: 1429 RVA: 0x00020BE8 File Offset: 0x0001EDE8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098998, XrefRangeEnd = 1099004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000D2 RID: 210
			// (get) Token: 0x06000596 RID: 1430 RVA: 0x00020C38 File Offset: 0x0001EE38
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000597 RID: 1431 RVA: 0x00020C90 File Offset: 0x0001EE90
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099004, XrefRangeEnd = 1099010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000D3 RID: 211
			// (get) Token: 0x06000598 RID: 1432 RVA: 0x00020CD4 File Offset: 0x0001EED4
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000599 RID: 1433 RVA: 0x00020D2C File Offset: 0x0001EF2C
			// Note: this type is marked as 'beforefieldinit'.
			static _GetOnlineTimeCoroutine_d__50()
			{
				Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<GetOnlineTimeCoroutine>d__50");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, "<>1__state");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, "<>2__current");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, "url");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, "callback");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, "method");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, 100664308);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, 100664309);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, 100664310);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, 100664311);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, 100664312);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__50>.NativeClassPtr, 100664313);
			}

			// Token: 0x0600059A RID: 1434 RVA: 0x0000222C File Offset: 0x0000042C
			public _GetOnlineTimeCoroutine_d__50(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000CD RID: 205
			// (get) Token: 0x0600059B RID: 1435 RVA: 0x00020E34 File Offset: 0x0001F034
			// (set) Token: 0x0600059C RID: 1436 RVA: 0x00020E5C File Offset: 0x0001F05C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000CE RID: 206
			// (get) Token: 0x0600059D RID: 1437 RVA: 0x00020E80 File Offset: 0x0001F080
			// (set) Token: 0x0600059E RID: 1438 RVA: 0x00020EB4 File Offset: 0x0001F0B4
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000CF RID: 207
			// (get) Token: 0x0600059F RID: 1439 RVA: 0x00020EDC File Offset: 0x0001F0DC
			// (set) Token: 0x060005A0 RID: 1440 RVA: 0x00020F05 File Offset: 0x0001F105
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000D0 RID: 208
			// (get) Token: 0x060005A1 RID: 1441 RVA: 0x00020F2C File Offset: 0x0001F12C
			// (set) Token: 0x060005A2 RID: 1442 RVA: 0x00020F60 File Offset: 0x0001F160
			public unsafe TimeCheatingDetector.OnlineTimeCallback callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector.OnlineTimeCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D1 RID: 209
			// (get) Token: 0x060005A3 RID: 1443 RVA: 0x00020F88 File Offset: 0x0001F188
			// (set) Token: 0x060005A4 RID: 1444 RVA: 0x00020FB0 File Offset: 0x0001F1B0
			public unsafe TimeCheatingDetector.RequestMethod method
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_method);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__50.NativeFieldInfoPtr_method)) = value;
				}
			}

			// Token: 0x0400058D RID: 1421
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400058E RID: 1422
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400058F RID: 1423
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x04000590 RID: 1424
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x04000591 RID: 1425
			private static readonly IntPtr NativeFieldInfoPtr_method;

			// Token: 0x04000592 RID: 1426
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000593 RID: 1427
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000594 RID: 1428
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000595 RID: 1429
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000596 RID: 1430
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000597 RID: 1431
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000043 RID: 67
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.TimeCheatingDetector/<GetOnlineTimeCoroutine>d__51")]
		public sealed class _GetOnlineTimeCoroutine_d__51 : global::Il2CppSystem.Object
		{
			// Token: 0x060005A5 RID: 1445 RVA: 0x00020FD4 File Offset: 0x0001F1D4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetOnlineTimeCoroutine_d__51(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005A6 RID: 1446 RVA: 0x00021034 File Offset: 0x0001F234
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099010, XrefRangeEnd = 1099017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005A7 RID: 1447 RVA: 0x00021078 File Offset: 0x0001F278
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099017, XrefRangeEnd = 1099046, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060005A8 RID: 1448 RVA: 0x000210C8 File Offset: 0x0001F2C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099046, XrefRangeEnd = 1099049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000DB RID: 219
			// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0002110C File Offset: 0x0001F30C
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060005AA RID: 1450 RVA: 0x00021164 File Offset: 0x0001F364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099049, XrefRangeEnd = 1099055, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000DC RID: 220
			// (get) Token: 0x060005AB RID: 1451 RVA: 0x000211A8 File Offset: 0x0001F3A8
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060005AC RID: 1452 RVA: 0x00021200 File Offset: 0x0001F400
			// Note: this type is marked as 'beforefieldinit'.
			static _GetOnlineTimeCoroutine_d__51()
			{
				Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<GetOnlineTimeCoroutine>d__51");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, "<>1__state");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, "<>2__current");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, "uri");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, "method");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, "callback");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr__result_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, "<result>5__2");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr__wr_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, "<wr>5__3");
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, 100664314);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, 100664315);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, 100664316);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, 100664317);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, 100664318);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, 100664319);
				TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeCoroutine_d__51>.NativeClassPtr, 100664320);
			}

			// Token: 0x060005AD RID: 1453 RVA: 0x0000222C File Offset: 0x0000042C
			public _GetOnlineTimeCoroutine_d__51(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000D4 RID: 212
			// (get) Token: 0x060005AE RID: 1454 RVA: 0x00021344 File Offset: 0x0001F544
			// (set) Token: 0x060005AF RID: 1455 RVA: 0x0002136C File Offset: 0x0001F56C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000D5 RID: 213
			// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00021390 File Offset: 0x0001F590
			// (set) Token: 0x060005B1 RID: 1457 RVA: 0x000213C4 File Offset: 0x0001F5C4
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D6 RID: 214
			// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000213EC File Offset: 0x0001F5EC
			// (set) Token: 0x060005B3 RID: 1459 RVA: 0x00021420 File Offset: 0x0001F620
			public unsafe Uri uri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_uri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_uri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D7 RID: 215
			// (get) Token: 0x060005B4 RID: 1460 RVA: 0x00021448 File Offset: 0x0001F648
			// (set) Token: 0x060005B5 RID: 1461 RVA: 0x00021470 File Offset: 0x0001F670
			public unsafe TimeCheatingDetector.RequestMethod method
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_method);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_method)) = value;
				}
			}

			// Token: 0x170000D8 RID: 216
			// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00021494 File Offset: 0x0001F694
			// (set) Token: 0x060005B7 RID: 1463 RVA: 0x000214C8 File Offset: 0x0001F6C8
			public unsafe TimeCheatingDetector.OnlineTimeCallback callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector.OnlineTimeCallback>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000D9 RID: 217
			// (get) Token: 0x060005B8 RID: 1464 RVA: 0x000214F0 File Offset: 0x0001F6F0
			// (set) Token: 0x060005B9 RID: 1465 RVA: 0x00021522 File Offset: 0x0001F722
			public TimeCheatingDetector.OnlineTimeResult _result_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr__result_5__2);
					return new TimeCheatingDetector.OnlineTimeResult(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr__result_5__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000DA RID: 218
			// (get) Token: 0x060005BA RID: 1466 RVA: 0x00021558 File Offset: 0x0001F758
			// (set) Token: 0x060005BB RID: 1467 RVA: 0x0002158C File Offset: 0x0001F78C
			public unsafe UnityWebRequest _wr_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr__wr_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeCoroutine_d__51.NativeFieldInfoPtr__wr_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000598 RID: 1432
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000599 RID: 1433
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x0400059A RID: 1434
			private static readonly IntPtr NativeFieldInfoPtr_uri;

			// Token: 0x0400059B RID: 1435
			private static readonly IntPtr NativeFieldInfoPtr_method;

			// Token: 0x0400059C RID: 1436
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x0400059D RID: 1437
			private static readonly IntPtr NativeFieldInfoPtr__result_5__2;

			// Token: 0x0400059E RID: 1438
			private static readonly IntPtr NativeFieldInfoPtr__wr_5__3;

			// Token: 0x0400059F RID: 1439
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040005A0 RID: 1440
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005A1 RID: 1441
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040005A2 RID: 1442
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040005A3 RID: 1443
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040005A4 RID: 1444
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005A5 RID: 1445
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000044 RID: 68
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.TimeCheatingDetector/<GetOnlineTimeTask>d__52")]
		public sealed class _GetOnlineTimeTask_d__52 : ValueType
		{
			// Token: 0x060005BC RID: 1468 RVA: 0x000215B4 File Offset: 0x0001F7B4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099055, XrefRangeEnd = 1099090, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005BD RID: 1469 RVA: 0x000215FC File Offset: 0x0001F7FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099090, XrefRangeEnd = 1099096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005BE RID: 1470 RVA: 0x0002165C File Offset: 0x0001F85C
			// Note: this type is marked as 'beforefieldinit'.
			static _GetOnlineTimeTask_d__52()
			{
				Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<GetOnlineTimeTask>d__52");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr);
				TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr, "<>1__state");
				TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr, "<>t__builder");
				TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_url = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr, "url");
				TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr, "method");
				TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr, "<>u__1");
				TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr, 100664321);
				TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr, 100664322);
			}

			// Token: 0x060005BF RID: 1471 RVA: 0x000209A7 File Offset: 0x0001EBA7
			public _GetOnlineTimeTask_d__52(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x00021713 File Offset: 0x0001F913
			public _GetOnlineTimeTask_d__52()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__52>.NativeClassPtr))
			{
			}

			// Token: 0x170000DD RID: 221
			// (get) Token: 0x060005C1 RID: 1473 RVA: 0x00021728 File Offset: 0x0001F928
			// (set) Token: 0x060005C2 RID: 1474 RVA: 0x00021750 File Offset: 0x0001F950
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000DE RID: 222
			// (get) Token: 0x060005C3 RID: 1475 RVA: 0x00021774 File Offset: 0x0001F974
			// (set) Token: 0x060005C4 RID: 1476 RVA: 0x000217A8 File Offset: 0x0001F9A8
			public unsafe AsyncTaskMethodBuilder<TimeCheatingDetector.OnlineTimeResult> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<TimeCheatingDetector.OnlineTimeResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000DF RID: 223
			// (get) Token: 0x060005C5 RID: 1477 RVA: 0x000217D0 File Offset: 0x0001F9D0
			// (set) Token: 0x060005C6 RID: 1478 RVA: 0x000217F9 File Offset: 0x0001F9F9
			public unsafe string url
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_url);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_url), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170000E0 RID: 224
			// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00021820 File Offset: 0x0001FA20
			// (set) Token: 0x060005C8 RID: 1480 RVA: 0x00021848 File Offset: 0x0001FA48
			public unsafe TimeCheatingDetector.RequestMethod method
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_method);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr_method)) = value;
				}
			}

			// Token: 0x170000E1 RID: 225
			// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0002186C File Offset: 0x0001FA6C
			// (set) Token: 0x060005CA RID: 1482 RVA: 0x000218A0 File Offset: 0x0001FAA0
			public unsafe TaskAwaiter<TimeCheatingDetector.OnlineTimeResult> __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr___u__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TaskAwaiter<TimeCheatingDetector.OnlineTimeResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__52.NativeFieldInfoPtr___u__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005A6 RID: 1446
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040005A7 RID: 1447
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040005A8 RID: 1448
			private static readonly IntPtr NativeFieldInfoPtr_url;

			// Token: 0x040005A9 RID: 1449
			private static readonly IntPtr NativeFieldInfoPtr_method;

			// Token: 0x040005AA RID: 1450
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040005AB RID: 1451
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005AC RID: 1452
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000045 RID: 69
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.TimeCheatingDetector/<GetOnlineTimeTask>d__53")]
		public sealed class _GetOnlineTimeTask_d__53 : ValueType
		{
			// Token: 0x060005CB RID: 1483 RVA: 0x000218C8 File Offset: 0x0001FAC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099096, XrefRangeEnd = 1099159, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005CC RID: 1484 RVA: 0x00021910 File Offset: 0x0001FB10
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099159, XrefRangeEnd = 1099165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005CD RID: 1485 RVA: 0x00021970 File Offset: 0x0001FB70
			// Note: this type is marked as 'beforefieldinit'.
			static _GetOnlineTimeTask_d__53()
			{
				Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<GetOnlineTimeTask>d__53");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr);
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, "<>1__state");
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, "<>t__builder");
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_uri = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, "uri");
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_method = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, "method");
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__result_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, "<result>5__2");
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, "<>u__1");
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__wr_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, "<wr>5__3");
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__asyncOperation_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, "<asyncOperation>5__4");
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, 100664323);
				TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr, 100664324);
			}

			// Token: 0x060005CE RID: 1486 RVA: 0x000209A7 File Offset: 0x0001EBA7
			public _GetOnlineTimeTask_d__53(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060005CF RID: 1487 RVA: 0x00021A63 File Offset: 0x0001FC63
			public _GetOnlineTimeTask_d__53()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector._GetOnlineTimeTask_d__53>.NativeClassPtr))
			{
			}

			// Token: 0x170000E2 RID: 226
			// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00021A78 File Offset: 0x0001FC78
			// (set) Token: 0x060005D1 RID: 1489 RVA: 0x00021AA0 File Offset: 0x0001FCA0
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000E3 RID: 227
			// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00021AC4 File Offset: 0x0001FCC4
			// (set) Token: 0x060005D3 RID: 1491 RVA: 0x00021AF8 File Offset: 0x0001FCF8
			public unsafe AsyncTaskMethodBuilder<TimeCheatingDetector.OnlineTimeResult> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<TimeCheatingDetector.OnlineTimeResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E4 RID: 228
			// (get) Token: 0x060005D4 RID: 1492 RVA: 0x00021B20 File Offset: 0x0001FD20
			// (set) Token: 0x060005D5 RID: 1493 RVA: 0x00021B54 File Offset: 0x0001FD54
			public unsafe Uri uri
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_uri);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Uri>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_uri), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E5 RID: 229
			// (get) Token: 0x060005D6 RID: 1494 RVA: 0x00021B7C File Offset: 0x0001FD7C
			// (set) Token: 0x060005D7 RID: 1495 RVA: 0x00021BA4 File Offset: 0x0001FDA4
			public unsafe TimeCheatingDetector.RequestMethod method
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_method);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr_method)) = value;
				}
			}

			// Token: 0x170000E6 RID: 230
			// (get) Token: 0x060005D8 RID: 1496 RVA: 0x00021BC8 File Offset: 0x0001FDC8
			// (set) Token: 0x060005D9 RID: 1497 RVA: 0x00021BFA File Offset: 0x0001FDFA
			public TimeCheatingDetector.OnlineTimeResult _result_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__result_5__2);
					return new TimeCheatingDetector.OnlineTimeResult(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__result_5__2), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TimeCheatingDetector.OnlineTimeResult>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x060005DA RID: 1498 RVA: 0x00021C30 File Offset: 0x0001FE30
			// (set) Token: 0x060005DB RID: 1499 RVA: 0x00021C62 File Offset: 0x0001FE62
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x060005DC RID: 1500 RVA: 0x00021C98 File Offset: 0x0001FE98
			// (set) Token: 0x060005DD RID: 1501 RVA: 0x00021CCC File Offset: 0x0001FECC
			public unsafe UnityWebRequest _wr_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__wr_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__wr_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x060005DE RID: 1502 RVA: 0x00021CF4 File Offset: 0x0001FEF4
			// (set) Token: 0x060005DF RID: 1503 RVA: 0x00021D28 File Offset: 0x0001FF28
			public unsafe UnityWebRequestAsyncOperation _asyncOperation_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__asyncOperation_5__4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequestAsyncOperation>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._GetOnlineTimeTask_d__53.NativeFieldInfoPtr__asyncOperation_5__4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005AD RID: 1453
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040005AE RID: 1454
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040005AF RID: 1455
			private static readonly IntPtr NativeFieldInfoPtr_uri;

			// Token: 0x040005B0 RID: 1456
			private static readonly IntPtr NativeFieldInfoPtr_method;

			// Token: 0x040005B1 RID: 1457
			private static readonly IntPtr NativeFieldInfoPtr__result_5__2;

			// Token: 0x040005B2 RID: 1458
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040005B3 RID: 1459
			private static readonly IntPtr NativeFieldInfoPtr__wr_5__3;

			// Token: 0x040005B4 RID: 1460
			private static readonly IntPtr NativeFieldInfoPtr__asyncOperation_5__4;

			// Token: 0x040005B5 RID: 1461
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005B6 RID: 1462
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000046 RID: 70
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.TimeCheatingDetector/<ForceCheckEnumerator>d__59")]
		public sealed class _ForceCheckEnumerator_d__59 : global::Il2CppSystem.Object
		{
			// Token: 0x060005E0 RID: 1504 RVA: 0x00021D50 File Offset: 0x0001FF50
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ForceCheckEnumerator_d__59(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005E1 RID: 1505 RVA: 0x00021DB0 File Offset: 0x0001FFB0
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E2 RID: 1506 RVA: 0x00021DF4 File Offset: 0x0001FFF4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099165, XrefRangeEnd = 1099173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000ED RID: 237
			// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00021E44 File Offset: 0x00020044
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060005E4 RID: 1508 RVA: 0x00021E9C File Offset: 0x0002009C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099173, XrefRangeEnd = 1099179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x060005E5 RID: 1509 RVA: 0x00021EE0 File Offset: 0x000200E0
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060005E6 RID: 1510 RVA: 0x00021F38 File Offset: 0x00020138
			// Note: this type is marked as 'beforefieldinit'.
			static _ForceCheckEnumerator_d__59()
			{
				Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<ForceCheckEnumerator>d__59");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr);
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, "<>1__state");
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, "<>2__current");
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, "<>4__this");
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, 100664325);
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, 100664326);
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, 100664327);
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, 100664328);
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, 100664329);
				TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckEnumerator_d__59>.NativeClassPtr, 100664330);
			}

			// Token: 0x060005E7 RID: 1511 RVA: 0x0000222C File Offset: 0x0000042C
			public _ForceCheckEnumerator_d__59(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x060005E8 RID: 1512 RVA: 0x00022018 File Offset: 0x00020218
			// (set) Token: 0x060005E9 RID: 1513 RVA: 0x00022040 File Offset: 0x00020240
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x060005EA RID: 1514 RVA: 0x00022064 File Offset: 0x00020264
			// (set) Token: 0x060005EB RID: 1515 RVA: 0x00022098 File Offset: 0x00020298
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x060005EC RID: 1516 RVA: 0x000220C0 File Offset: 0x000202C0
			// (set) Token: 0x060005ED RID: 1517 RVA: 0x000220F4 File Offset: 0x000202F4
			public unsafe TimeCheatingDetector field_Public_TimeCheatingDetector_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckEnumerator_d__59.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005B7 RID: 1463
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040005B8 RID: 1464
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040005B9 RID: 1465
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0;

			// Token: 0x040005BA RID: 1466
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040005BB RID: 1467
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005BC RID: 1468
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040005BD RID: 1469
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040005BE RID: 1470
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005BF RID: 1471
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x02000047 RID: 71
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.TimeCheatingDetector/<ForceCheckTask>d__60")]
		public sealed class _ForceCheckTask_d__60 : ValueType
		{
			// Token: 0x060005EE RID: 1518 RVA: 0x0002211C File Offset: 0x0002031C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099179, XrefRangeEnd = 1099229, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._ForceCheckTask_d__60.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005EF RID: 1519 RVA: 0x00022164 File Offset: 0x00020364
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099229, XrefRangeEnd = 1099235, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetStateMachine(IAsyncStateMachine stateMachine)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(stateMachine);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._ForceCheckTask_d__60.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005F0 RID: 1520 RVA: 0x000221C4 File Offset: 0x000203C4
			// Note: this type is marked as 'beforefieldinit'.
			static _ForceCheckTask_d__60()
			{
				Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<ForceCheckTask>d__60");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr);
				TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr_field_Public_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr, "<>1__state");
				TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr___t__builder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr, "<>t__builder");
				TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr, "<>4__this");
				TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr___u__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr, "<>u__1");
				TimeCheatingDetector._ForceCheckTask_d__60.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr, 100664331);
				TimeCheatingDetector._ForceCheckTask_d__60.NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr, 100664332);
			}

			// Token: 0x060005F1 RID: 1521 RVA: 0x000209A7 File Offset: 0x0001EBA7
			public _ForceCheckTask_d__60(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060005F2 RID: 1522 RVA: 0x00022267 File Offset: 0x00020467
			public _ForceCheckTask_d__60()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector._ForceCheckTask_d__60>.NativeClassPtr))
			{
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0002227C File Offset: 0x0002047C
			// (set) Token: 0x060005F4 RID: 1524 RVA: 0x000222A4 File Offset: 0x000204A4
			public unsafe int field_Public_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr_field_Public_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr_field_Public_Int32_0)) = value;
				}
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x060005F5 RID: 1525 RVA: 0x000222C8 File Offset: 0x000204C8
			// (set) Token: 0x060005F6 RID: 1526 RVA: 0x000222FC File Offset: 0x000204FC
			public unsafe AsyncTaskMethodBuilder<TimeCheatingDetector.CheckResult> __t__builder
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr___t__builder);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<AsyncTaskMethodBuilder<TimeCheatingDetector.CheckResult>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr___t__builder), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F1 RID: 241
			// (get) Token: 0x060005F7 RID: 1527 RVA: 0x00022324 File Offset: 0x00020524
			// (set) Token: 0x060005F8 RID: 1528 RVA: 0x00022358 File Offset: 0x00020558
			public unsafe TimeCheatingDetector field_Public_TimeCheatingDetector_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F2 RID: 242
			// (get) Token: 0x060005F9 RID: 1529 RVA: 0x00022380 File Offset: 0x00020580
			// (set) Token: 0x060005FA RID: 1530 RVA: 0x000223B2 File Offset: 0x000205B2
			public TaskAwaiter __u__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr___u__1);
					return new TaskAwaiter(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._ForceCheckTask_d__60.NativeFieldInfoPtr___u__1), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<TaskAwaiter>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040005C0 RID: 1472
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_Int32_0;

			// Token: 0x040005C1 RID: 1473
			private static readonly IntPtr NativeFieldInfoPtr___t__builder;

			// Token: 0x040005C2 RID: 1474
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0;

			// Token: 0x040005C3 RID: 1475
			private static readonly IntPtr NativeFieldInfoPtr___u__1;

			// Token: 0x040005C4 RID: 1476
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005C5 RID: 1477
			private static readonly IntPtr NativeMethodInfoPtr_SetStateMachine_Private_Virtual_Final_New_Void_IAsyncStateMachine_0;
		}

		// Token: 0x02000048 RID: 72
		[ObfuscatedName("CodeStage.AntiCheat.Detectors.TimeCheatingDetector/<CheckForCheat>d__67")]
		public sealed class _CheckForCheat_d__67 : global::Il2CppSystem.Object
		{
			// Token: 0x060005FB RID: 1531 RVA: 0x000223E8 File Offset: 0x000205E8
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _CheckForCheat_d__67(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005FC RID: 1532 RVA: 0x00022448 File Offset: 0x00020648
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005FD RID: 1533 RVA: 0x0002248C File Offset: 0x0002068C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099235, XrefRangeEnd = 1099260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170000F6 RID: 246
			// (get) Token: 0x060005FE RID: 1534 RVA: 0x000224DC File Offset: 0x000206DC
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x060005FF RID: 1535 RVA: 0x00022534 File Offset: 0x00020734
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1099260, XrefRangeEnd = 1099266, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170000F7 RID: 247
			// (get) Token: 0x06000600 RID: 1536 RVA: 0x00022578 File Offset: 0x00020778
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000601 RID: 1537 RVA: 0x000225D0 File Offset: 0x000207D0
			// Note: this type is marked as 'beforefieldinit'.
			static _CheckForCheat_d__67()
			{
				Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TimeCheatingDetector>.NativeClassPtr, "<CheckForCheat>d__67");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr);
				TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, "<>1__state");
				TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, "<>2__current");
				TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, "<>4__this");
				TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, 100664333);
				TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, 100664334);
				TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, 100664335);
				TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, 100664336);
				TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, 100664337);
				TimeCheatingDetector._CheckForCheat_d__67.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TimeCheatingDetector._CheckForCheat_d__67>.NativeClassPtr, 100664338);
			}

			// Token: 0x06000602 RID: 1538 RVA: 0x0000222C File Offset: 0x0000042C
			public _CheckForCheat_d__67(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000F3 RID: 243
			// (get) Token: 0x06000603 RID: 1539 RVA: 0x000226B0 File Offset: 0x000208B0
			// (set) Token: 0x06000604 RID: 1540 RVA: 0x000226D8 File Offset: 0x000208D8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170000F4 RID: 244
			// (get) Token: 0x06000605 RID: 1541 RVA: 0x000226FC File Offset: 0x000208FC
			// (set) Token: 0x06000606 RID: 1542 RVA: 0x00022730 File Offset: 0x00020930
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170000F5 RID: 245
			// (get) Token: 0x06000607 RID: 1543 RVA: 0x00022758 File Offset: 0x00020958
			// (set) Token: 0x06000608 RID: 1544 RVA: 0x0002278C File Offset: 0x0002098C
			public unsafe TimeCheatingDetector field_Public_TimeCheatingDetector_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<TimeCheatingDetector>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TimeCheatingDetector._CheckForCheat_d__67.NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040005C6 RID: 1478
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040005C7 RID: 1479
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040005C8 RID: 1480
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_TimeCheatingDetector_0;

			// Token: 0x040005C9 RID: 1481
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040005CA RID: 1482
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005CB RID: 1483
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040005CC RID: 1484
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040005CD RID: 1485
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040005CE RID: 1486
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
