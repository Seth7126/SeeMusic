using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Diagnostics;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace Better.StreamingAssets
{
	// Token: 0x0200009E RID: 158
	public class BSA_TestSceneGUI : MonoBehaviour
	{
		// Token: 0x06000A8C RID: 2700 RVA: 0x0003202C File Offset: 0x0003022C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040440, XrefRangeEnd = 1040442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x00032070 File Offset: 0x00030270
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040442, XrefRangeEnd = 1040444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_OnDisable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x000320B4 File Offset: 0x000302B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040444, XrefRangeEnd = 1040732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_OnGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000A8F RID: 2703 RVA: 0x000320F8 File Offset: 0x000302F8
		public unsafe string StreamingAssetsPath
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1040791, RefRangeEnd = 1040792, XrefRangeStart = 1040732, XrefRangeEnd = 1040791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_get_StreamingAssetsPath_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x00032144 File Offset: 0x00030344
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1040826, RefRangeEnd = 1040827, XrefRangeStart = 1040792, XrefRangeEnd = 1040826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Initialize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_Initialize_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A91 RID: 2705 RVA: 0x00032188 File Offset: 0x00030388
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1040835, RefRangeEnd = 1040837, XrefRangeStart = 1040827, XrefRangeEnd = 1040835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoTestTypeToggle(BSA_TestSceneGUI.TestType testMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref testMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_DoTestTypeToggle_Private_Void_TestType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A92 RID: 2706 RVA: 0x000321DC File Offset: 0x000303DC
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1040845, RefRangeEnd = 1040849, XrefRangeStart = 1040837, XrefRangeEnd = 1040845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoReadModeToggle(BSA_TestSceneGUI.ReadMode readMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_DoReadModeToggle_Private_Void_ReadMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00032230 File Offset: 0x00030430
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040849, XrefRangeEnd = 1040856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator TestAllCoroutine(IEnumerable<string> paths, int attempts, BSA_TestSceneGUI.ReadMode readModes, BSA_TestSceneGUI.TestType testTypes, List<BSA_TestSceneGUI.TestInfo> results)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(paths);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attempts;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref readModes;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref testTypes;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(results);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_TestAllCoroutine_Private_IEnumerator_IEnumerable_1_String_Int32_ReadMode_TestType_List_1_TestInfo_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x000322F0 File Offset: 0x000304F0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1040869, RefRangeEnd = 1040871, XrefRangeStart = 1040856, XrefRangeEnd = 1040869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LogWorkProgress(string status)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(status);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_LogWorkProgress_Private_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x0003234C File Offset: 0x0003054C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1040878, RefRangeEnd = 1040879, XrefRangeStart = 1040871, XrefRangeEnd = 1040878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator ErrorCatchingCoroutine(IEnumerator inner, Action<Exception> onError)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(inner);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onError);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_ErrorCatchingCoroutine_Private_IEnumerator_IEnumerator_Action_1_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x000323D4 File Offset: 0x000305D4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1040886, RefRangeEnd = 1040887, XrefRangeStart = 1040879, XrefRangeEnd = 1040886, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator TestHarness(BSA_TestSceneGUI.ReadMode readMode, string path, BSA_TestSceneGUI.TestType testType, int attempts, BSA_TestSceneGUI.TestResultDelegate callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref readMode;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(path);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref testType;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref attempts;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr_TestHarness_Private_IEnumerator_ReadMode_String_TestType_Int32_TestResultDelegate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00032494 File Offset: 0x00030694
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040887, XrefRangeEnd = 1040914, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BSA_TestSceneGUI()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x000324E0 File Offset: 0x000306E0
		// Note: this type is marked as 'beforefieldinit'.
		static BSA_TestSceneGUI()
		{
			Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Better.StreamingAssets", "BSA_TestSceneGUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr);
			BSA_TestSceneGUI.NativeFieldInfoPtr_InProgressText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "InProgressText");
			BSA_TestSceneGUI.NativeFieldInfoPtr_EditorApkPath = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "EditorApkPath");
			BSA_TestSceneGUI.NativeFieldInfoPtr_RepetitionCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "RepetitionCount");
			BSA_TestSceneGUI.NativeFieldInfoPtr_LogToFile = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "LogToFile");
			BSA_TestSceneGUI.NativeFieldInfoPtr_m_status = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "m_status");
			BSA_TestSceneGUI.NativeFieldInfoPtr_m_testModes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "m_testModes");
			BSA_TestSceneGUI.NativeFieldInfoPtr_m_readModes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "m_readModes");
			BSA_TestSceneGUI.NativeFieldInfoPtr_coroutineHost = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "coroutineHost");
			BSA_TestSceneGUI.NativeFieldInfoPtr_m_assetsScroll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "m_assetsScroll");
			BSA_TestSceneGUI.NativeFieldInfoPtr_m_resultsScroll = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "m_resultsScroll");
			BSA_TestSceneGUI.NativeFieldInfoPtr_m_allStreamingAssets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "m_allStreamingAssets");
			BSA_TestSceneGUI.NativeFieldInfoPtr_m_results = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "m_results");
			BSA_TestSceneGUI.NativeFieldInfoPtr_m_selectedPaths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "m_selectedPaths");
			BSA_TestSceneGUI.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664432);
			BSA_TestSceneGUI.NativeMethodInfoPtr_OnDisable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664433);
			BSA_TestSceneGUI.NativeMethodInfoPtr_OnGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664434);
			BSA_TestSceneGUI.NativeMethodInfoPtr_get_StreamingAssetsPath_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664435);
			BSA_TestSceneGUI.NativeMethodInfoPtr_Initialize_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664436);
			BSA_TestSceneGUI.NativeMethodInfoPtr_DoTestTypeToggle_Private_Void_TestType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664437);
			BSA_TestSceneGUI.NativeMethodInfoPtr_DoReadModeToggle_Private_Void_ReadMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664438);
			BSA_TestSceneGUI.NativeMethodInfoPtr_TestAllCoroutine_Private_IEnumerator_IEnumerable_1_String_Int32_ReadMode_TestType_List_1_TestInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664439);
			BSA_TestSceneGUI.NativeMethodInfoPtr_LogWorkProgress_Private_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664440);
			BSA_TestSceneGUI.NativeMethodInfoPtr_ErrorCatchingCoroutine_Private_IEnumerator_IEnumerator_Action_1_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664441);
			BSA_TestSceneGUI.NativeMethodInfoPtr_TestHarness_Private_IEnumerator_ReadMode_String_TestType_Int32_TestResultDelegate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664442);
			BSA_TestSceneGUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, 100664443);
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00002F80 File Offset: 0x00001180
		public BSA_TestSceneGUI(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000375 RID: 885
		// (get) Token: 0x06000A9A RID: 2714 RVA: 0x00032704 File Offset: 0x00030904
		// (set) Token: 0x06000A9B RID: 2715 RVA: 0x00032738 File Offset: 0x00030938
		public unsafe Text InProgressText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_InProgressText);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Text>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_InProgressText), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000376 RID: 886
		// (get) Token: 0x06000A9C RID: 2716 RVA: 0x00032760 File Offset: 0x00030960
		// (set) Token: 0x06000A9D RID: 2717 RVA: 0x00032789 File Offset: 0x00030989
		public unsafe string EditorApkPath
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_EditorApkPath);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_EditorApkPath), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000A9E RID: 2718 RVA: 0x000327B0 File Offset: 0x000309B0
		// (set) Token: 0x06000A9F RID: 2719 RVA: 0x000327D8 File Offset: 0x000309D8
		public unsafe int RepetitionCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_RepetitionCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_RepetitionCount)) = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x000327FC File Offset: 0x000309FC
		// (set) Token: 0x06000AA1 RID: 2721 RVA: 0x00032824 File Offset: 0x00030A24
		public unsafe bool LogToFile
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_LogToFile);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_LogToFile)) = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00032848 File Offset: 0x00030A48
		// (set) Token: 0x06000AA3 RID: 2723 RVA: 0x00032871 File Offset: 0x00030A71
		public unsafe string m_status
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_status);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_status), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00032898 File Offset: 0x00030A98
		// (set) Token: 0x06000AA5 RID: 2725 RVA: 0x000328C0 File Offset: 0x00030AC0
		public unsafe BSA_TestSceneGUI.TestType m_testModes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_testModes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_testModes)) = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x000328E4 File Offset: 0x00030AE4
		// (set) Token: 0x06000AA7 RID: 2727 RVA: 0x0003290C File Offset: 0x00030B0C
		public unsafe BSA_TestSceneGUI.ReadMode m_readModes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_readModes);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_readModes)) = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00032930 File Offset: 0x00030B30
		// (set) Token: 0x06000AA9 RID: 2729 RVA: 0x00032964 File Offset: 0x00030B64
		public unsafe BSA_TestSceneGUI.CoroutineHost coroutineHost
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_coroutineHost);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BSA_TestSceneGUI.CoroutineHost>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_coroutineHost), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x0003298C File Offset: 0x00030B8C
		// (set) Token: 0x06000AAB RID: 2731 RVA: 0x000329B4 File Offset: 0x00030BB4
		public unsafe Vector2 m_assetsScroll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_assetsScroll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_assetsScroll)) = value;
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x000329D8 File Offset: 0x00030BD8
		// (set) Token: 0x06000AAD RID: 2733 RVA: 0x00032A00 File Offset: 0x00030C00
		public unsafe Vector2 m_resultsScroll
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_resultsScroll);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_resultsScroll)) = value;
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000AAE RID: 2734 RVA: 0x00032A24 File Offset: 0x00030C24
		// (set) Token: 0x06000AAF RID: 2735 RVA: 0x00032A58 File Offset: 0x00030C58
		public unsafe Il2CppStringArray m_allStreamingAssets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_allStreamingAssets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_allStreamingAssets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000AB0 RID: 2736 RVA: 0x00032A80 File Offset: 0x00030C80
		// (set) Token: 0x06000AB1 RID: 2737 RVA: 0x00032AB4 File Offset: 0x00030CB4
		public unsafe List<BSA_TestSceneGUI.TestInfo> m_results
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_results);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BSA_TestSceneGUI.TestInfo>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_results), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000AB2 RID: 2738 RVA: 0x00032ADC File Offset: 0x00030CDC
		// (set) Token: 0x06000AB3 RID: 2739 RVA: 0x00032B10 File Offset: 0x00030D10
		public unsafe HashSet<string> m_selectedPaths
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_selectedPaths);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.NativeFieldInfoPtr_m_selectedPaths), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000778 RID: 1912
		private static readonly IntPtr NativeFieldInfoPtr_InProgressText;

		// Token: 0x04000779 RID: 1913
		private static readonly IntPtr NativeFieldInfoPtr_EditorApkPath;

		// Token: 0x0400077A RID: 1914
		private static readonly IntPtr NativeFieldInfoPtr_RepetitionCount;

		// Token: 0x0400077B RID: 1915
		private static readonly IntPtr NativeFieldInfoPtr_LogToFile;

		// Token: 0x0400077C RID: 1916
		private static readonly IntPtr NativeFieldInfoPtr_m_status;

		// Token: 0x0400077D RID: 1917
		private static readonly IntPtr NativeFieldInfoPtr_m_testModes;

		// Token: 0x0400077E RID: 1918
		private static readonly IntPtr NativeFieldInfoPtr_m_readModes;

		// Token: 0x0400077F RID: 1919
		private static readonly IntPtr NativeFieldInfoPtr_coroutineHost;

		// Token: 0x04000780 RID: 1920
		private static readonly IntPtr NativeFieldInfoPtr_m_assetsScroll;

		// Token: 0x04000781 RID: 1921
		private static readonly IntPtr NativeFieldInfoPtr_m_resultsScroll;

		// Token: 0x04000782 RID: 1922
		private static readonly IntPtr NativeFieldInfoPtr_m_allStreamingAssets;

		// Token: 0x04000783 RID: 1923
		private static readonly IntPtr NativeFieldInfoPtr_m_results;

		// Token: 0x04000784 RID: 1924
		private static readonly IntPtr NativeFieldInfoPtr_m_selectedPaths;

		// Token: 0x04000785 RID: 1925
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x04000786 RID: 1926
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Private_Void_0;

		// Token: 0x04000787 RID: 1927
		private static readonly IntPtr NativeMethodInfoPtr_OnGUI_Private_Void_0;

		// Token: 0x04000788 RID: 1928
		private static readonly IntPtr NativeMethodInfoPtr_get_StreamingAssetsPath_Private_get_String_0;

		// Token: 0x04000789 RID: 1929
		private static readonly IntPtr NativeMethodInfoPtr_Initialize_Private_Void_0;

		// Token: 0x0400078A RID: 1930
		private static readonly IntPtr NativeMethodInfoPtr_DoTestTypeToggle_Private_Void_TestType_0;

		// Token: 0x0400078B RID: 1931
		private static readonly IntPtr NativeMethodInfoPtr_DoReadModeToggle_Private_Void_ReadMode_0;

		// Token: 0x0400078C RID: 1932
		private static readonly IntPtr NativeMethodInfoPtr_TestAllCoroutine_Private_IEnumerator_IEnumerable_1_String_Int32_ReadMode_TestType_List_1_TestInfo_0;

		// Token: 0x0400078D RID: 1933
		private static readonly IntPtr NativeMethodInfoPtr_LogWorkProgress_Private_Void_String_0;

		// Token: 0x0400078E RID: 1934
		private static readonly IntPtr NativeMethodInfoPtr_ErrorCatchingCoroutine_Private_IEnumerator_IEnumerator_Action_1_Exception_0;

		// Token: 0x0400078F RID: 1935
		private static readonly IntPtr NativeMethodInfoPtr_TestHarness_Private_IEnumerator_ReadMode_String_TestType_Int32_TestResultDelegate_0;

		// Token: 0x04000790 RID: 1936
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200009F RID: 159
		public class CoroutineHost : MonoBehaviour
		{
			// Token: 0x06000AB4 RID: 2740 RVA: 0x00032B38 File Offset: 0x00030D38
			[CallerCount(28)]
			[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe CoroutineHost()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BSA_TestSceneGUI.CoroutineHost>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.CoroutineHost.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AB5 RID: 2741 RVA: 0x00032B83 File Offset: 0x00030D83
			// Note: this type is marked as 'beforefieldinit'.
			static CoroutineHost()
			{
				Il2CppClassPointerStore<BSA_TestSceneGUI.CoroutineHost>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "CoroutineHost");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BSA_TestSceneGUI.CoroutineHost>.NativeClassPtr);
				BSA_TestSceneGUI.CoroutineHost.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.CoroutineHost>.NativeClassPtr, 100664444);
			}

			// Token: 0x06000AB6 RID: 2742 RVA: 0x00002F80 File Offset: 0x00001180
			public CoroutineHost(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000791 RID: 1937
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000A0 RID: 160
		public class TestInfo : global::Il2CppSystem.Object
		{
			// Token: 0x06000AB7 RID: 2743 RVA: 0x00032BB8 File Offset: 0x00030DB8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TestInfo()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.TestInfo.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AB8 RID: 2744 RVA: 0x00032C04 File Offset: 0x00030E04
			// Note: this type is marked as 'beforefieldinit'.
			static TestInfo()
			{
				Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "TestInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr);
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_readMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "readMode");
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_testType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "testType");
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "path");
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_attempts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "attempts");
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_error = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "error");
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_duration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "duration");
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_bytesRead = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "bytesRead");
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_memoryPeak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "memoryPeak");
				BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_maxMemoryPeak = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, "maxMemoryPeak");
				BSA_TestSceneGUI.TestInfo.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.TestInfo>.NativeClassPtr, 100664445);
			}

			// Token: 0x06000AB9 RID: 2745 RVA: 0x000027A0 File Offset: 0x000009A0
			public TestInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000383 RID: 899
			// (get) Token: 0x06000ABA RID: 2746 RVA: 0x00032CF8 File Offset: 0x00030EF8
			// (set) Token: 0x06000ABB RID: 2747 RVA: 0x00032D20 File Offset: 0x00030F20
			public unsafe BSA_TestSceneGUI.ReadMode readMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_readMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_readMode)) = value;
				}
			}

			// Token: 0x17000384 RID: 900
			// (get) Token: 0x06000ABC RID: 2748 RVA: 0x00032D44 File Offset: 0x00030F44
			// (set) Token: 0x06000ABD RID: 2749 RVA: 0x00032D6C File Offset: 0x00030F6C
			public unsafe BSA_TestSceneGUI.TestType testType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_testType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_testType)) = value;
				}
			}

			// Token: 0x17000385 RID: 901
			// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00032D90 File Offset: 0x00030F90
			// (set) Token: 0x06000ABF RID: 2751 RVA: 0x00032DB9 File Offset: 0x00030FB9
			public unsafe string path
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_path);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000386 RID: 902
			// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x00032DE0 File Offset: 0x00030FE0
			// (set) Token: 0x06000AC1 RID: 2753 RVA: 0x00032E08 File Offset: 0x00031008
			public unsafe int attempts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_attempts);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_attempts)) = value;
				}
			}

			// Token: 0x17000387 RID: 903
			// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x00032E2C File Offset: 0x0003102C
			// (set) Token: 0x06000AC3 RID: 2755 RVA: 0x00032E60 File Offset: 0x00031060
			public unsafe Exception error
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_error);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Exception>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_error), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000388 RID: 904
			// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x00032E88 File Offset: 0x00031088
			// (set) Token: 0x06000AC5 RID: 2757 RVA: 0x00032EB0 File Offset: 0x000310B0
			public unsafe TimeSpan duration
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_duration);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_duration)) = value;
				}
			}

			// Token: 0x17000389 RID: 905
			// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00032ED4 File Offset: 0x000310D4
			// (set) Token: 0x06000AC7 RID: 2759 RVA: 0x00032EFC File Offset: 0x000310FC
			public unsafe long bytesRead
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_bytesRead);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_bytesRead)) = value;
				}
			}

			// Token: 0x1700038A RID: 906
			// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x00032F20 File Offset: 0x00031120
			// (set) Token: 0x06000AC9 RID: 2761 RVA: 0x00032F48 File Offset: 0x00031148
			public unsafe long memoryPeak
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_memoryPeak);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_memoryPeak)) = value;
				}
			}

			// Token: 0x1700038B RID: 907
			// (get) Token: 0x06000ACA RID: 2762 RVA: 0x00032F6C File Offset: 0x0003116C
			// (set) Token: 0x06000ACB RID: 2763 RVA: 0x00032F94 File Offset: 0x00031194
			public unsafe long maxMemoryPeak
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_maxMemoryPeak);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.TestInfo.NativeFieldInfoPtr_maxMemoryPeak)) = value;
				}
			}

			// Token: 0x04000792 RID: 1938
			private static readonly IntPtr NativeFieldInfoPtr_readMode;

			// Token: 0x04000793 RID: 1939
			private static readonly IntPtr NativeFieldInfoPtr_testType;

			// Token: 0x04000794 RID: 1940
			private static readonly IntPtr NativeFieldInfoPtr_path;

			// Token: 0x04000795 RID: 1941
			private static readonly IntPtr NativeFieldInfoPtr_attempts;

			// Token: 0x04000796 RID: 1942
			private static readonly IntPtr NativeFieldInfoPtr_error;

			// Token: 0x04000797 RID: 1943
			private static readonly IntPtr NativeFieldInfoPtr_duration;

			// Token: 0x04000798 RID: 1944
			private static readonly IntPtr NativeFieldInfoPtr_bytesRead;

			// Token: 0x04000799 RID: 1945
			private static readonly IntPtr NativeFieldInfoPtr_memoryPeak;

			// Token: 0x0400079A RID: 1946
			private static readonly IntPtr NativeFieldInfoPtr_maxMemoryPeak;

			// Token: 0x0400079B RID: 1947
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000A1 RID: 161
		public sealed class TestResultDelegate : MulticastDelegate
		{
			// Token: 0x06000ACC RID: 2764 RVA: 0x00032FB8 File Offset: 0x000311B8
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1040077, RefRangeEnd = 1040078, XrefRangeStart = 1040071, XrefRangeEnd = 1040077, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe TestResultDelegate(global::Il2CppSystem.Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BSA_TestSceneGUI.TestResultDelegate>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.TestResultDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ACD RID: 2765 RVA: 0x00033030 File Offset: 0x00031230
			[CallerCount(0)]
			public unsafe void Invoke(TimeSpan avgDuration, long avgBytesRead, long avgMemoryPeak, long maxMemoryPeak, Il2CppStringArray assetNames)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref avgDuration;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avgBytesRead;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avgMemoryPeak;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxMemoryPeak;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assetNames);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.TestResultDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ACE RID: 2766 RVA: 0x000330D8 File Offset: 0x000312D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040078, XrefRangeEnd = 1040089, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IAsyncResult BeginInvoke(TimeSpan avgDuration, long avgBytesRead, long avgMemoryPeak, long maxMemoryPeak, Il2CppStringArray assetNames, AsyncCallback callback, global::Il2CppSystem.Object @object)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref avgDuration;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avgBytesRead;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref avgMemoryPeak;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxMemoryPeak;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(assetNames);
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(callback);
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(@object);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.TestResultDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_AsyncCallback_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IAsyncResult>(intPtr3) : null;
			}

			// Token: 0x06000ACF RID: 2767 RVA: 0x000331C4 File Offset: 0x000313C4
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.TestResultDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000AD0 RID: 2768 RVA: 0x00033220 File Offset: 0x00031420
			// Note: this type is marked as 'beforefieldinit'.
			static TestResultDelegate()
			{
				Il2CppClassPointerStore<BSA_TestSceneGUI.TestResultDelegate>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "TestResultDelegate");
				BSA_TestSceneGUI.TestResultDelegate.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.TestResultDelegate>.NativeClassPtr, 100664446);
				BSA_TestSceneGUI.TestResultDelegate.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.TestResultDelegate>.NativeClassPtr, 100664447);
				BSA_TestSceneGUI.TestResultDelegate.NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_AsyncCallback_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.TestResultDelegate>.NativeClassPtr, 100664448);
				BSA_TestSceneGUI.TestResultDelegate.NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.TestResultDelegate>.NativeClassPtr, 100664449);
			}

			// Token: 0x06000AD1 RID: 2769 RVA: 0x000197D5 File Offset: 0x000179D5
			public TestResultDelegate(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000AD2 RID: 2770 RVA: 0x00033291 File Offset: 0x00031491
			public static implicit operator BSA_TestSceneGUI.TestResultDelegate(Action<TimeSpan, long, long, long, Il2CppStringArray> A_0)
			{
				return DelegateSupport.ConvertDelegate<BSA_TestSceneGUI.TestResultDelegate>(A_0);
			}

			// Token: 0x06000AD3 RID: 2771 RVA: 0x00033299 File Offset: 0x00031499
			public static BSA_TestSceneGUI.TestResultDelegate operator +(BSA_TestSceneGUI.TestResultDelegate A_0, BSA_TestSceneGUI.TestResultDelegate A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<BSA_TestSceneGUI.TestResultDelegate>();
			}

			// Token: 0x06000AD4 RID: 2772 RVA: 0x000332A7 File Offset: 0x000314A7
			public static BSA_TestSceneGUI.TestResultDelegate operator -(BSA_TestSceneGUI.TestResultDelegate A_0, BSA_TestSceneGUI.TestResultDelegate A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<BSA_TestSceneGUI.TestResultDelegate>();
				}
				return delegate2;
			}

			// Token: 0x0400079C RID: 1948
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x0400079D RID: 1949
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_0;

			// Token: 0x0400079E RID: 1950
			private static readonly IntPtr NativeMethodInfoPtr_BeginInvoke_Public_Virtual_New_IAsyncResult_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_AsyncCallback_Object_0;

			// Token: 0x0400079F RID: 1951
			private static readonly IntPtr NativeMethodInfoPtr_EndInvoke_Public_Virtual_New_Void_IAsyncResult_0;
		}

		// Token: 0x020000A2 RID: 162
		[Flags]
		public enum ReadMode
		{
			// Token: 0x040007A1 RID: 1953
			EnumValue1 = 1,
			// Token: 0x040007A2 RID: 1954
			EnumValue2 = 2,
			// Token: 0x040007A3 RID: 1955
			Direct = 32,
			// Token: 0x040007A4 RID: 1956
			UnityWebRequest = 64
		}

		// Token: 0x020000A3 RID: 163
		[Flags]
		public enum TestType
		{
			// Token: 0x040007A6 RID: 1958
			CheckIfExists = 1,
			// Token: 0x040007A7 RID: 1959
			LoadBytes = 2
		}

		// Token: 0x020000A4 RID: 164
		[ObfuscatedName("Better.StreamingAssets.BSA_TestSceneGUI/<>c__DisplayClass26_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTeteUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000AD5 RID: 2773 RVA: 0x000332B8 File Offset: 0x000314B8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTeteUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AD6 RID: 2774 RVA: 0x00033304 File Offset: 0x00031504
			[CallerCount(0)]
			public unsafe void _TestAllCoroutine_b__0(TimeSpan duration, long bytes, long memory, long maxMemory, Il2CppStringArray names)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref duration;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref bytes;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref memory;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxMemory;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(names);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeMethodInfoPtr__TestAllCoroutine_b__0_Internal_Void_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AD7 RID: 2775 RVA: 0x000333AC File Offset: 0x000315AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040089, XrefRangeEnd = 1040091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _TestAllCoroutine_b__1(Exception ex)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ex);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeMethodInfoPtr__TestAllCoroutine_b__1_Internal_Void_Exception_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000AD8 RID: 2776 RVA: 0x00033408 File Offset: 0x00031608
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTeteUnique()
			{
				Il2CppClassPointerStore<BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "<>c__DisplayClass26_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique>.NativeClassPtr);
				BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeFieldInfoPtr_testInfo = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique>.NativeClassPtr, "testInfo");
				BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique>.NativeClassPtr, 100664450);
				BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeMethodInfoPtr__TestAllCoroutine_b__0_Internal_Void_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique>.NativeClassPtr, 100664451);
				BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeMethodInfoPtr__TestAllCoroutine_b__1_Internal_Void_Exception_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique>.NativeClassPtr, 100664452);
			}

			// Token: 0x06000AD9 RID: 2777 RVA: 0x000027A0 File Offset: 0x000009A0
			public ObjectCompilerGeneratedNPrivateSealedTeteUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700038C RID: 908
			// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00033484 File Offset: 0x00031684
			// (set) Token: 0x06000ADB RID: 2779 RVA: 0x000334B8 File Offset: 0x000316B8
			public unsafe BSA_TestSceneGUI.TestInfo testInfo
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeFieldInfoPtr_testInfo);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BSA_TestSceneGUI.TestInfo>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique.NativeFieldInfoPtr_testInfo), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007A8 RID: 1960
			private static readonly IntPtr NativeFieldInfoPtr_testInfo;

			// Token: 0x040007A9 RID: 1961
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040007AA RID: 1962
			private static readonly IntPtr NativeMethodInfoPtr__TestAllCoroutine_b__0_Internal_Void_TimeSpan_Int64_Int64_Int64_Il2CppStringArray_0;

			// Token: 0x040007AB RID: 1963
			private static readonly IntPtr NativeMethodInfoPtr__TestAllCoroutine_b__1_Internal_Void_Exception_0;
		}

		// Token: 0x020000A5 RID: 165
		[ObfuscatedName("Better.StreamingAssets.BSA_TestSceneGUI/<TestAllCoroutine>d__26")]
		public sealed class _TestAllCoroutine_d__26 : global::Il2CppSystem.Object
		{
			// Token: 0x06000ADC RID: 2780 RVA: 0x000334E0 File Offset: 0x000316E0
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TestAllCoroutine_d__26(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000ADD RID: 2781 RVA: 0x00033540 File Offset: 0x00031740
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040091, XrefRangeEnd = 1040117, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000ADE RID: 2782 RVA: 0x00033584 File Offset: 0x00031784
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040117, XrefRangeEnd = 1040246, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000ADF RID: 2783 RVA: 0x000335D4 File Offset: 0x000317D4
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 1040308, RefRangeEnd = 1040314, XrefRangeStart = 1040246, XrefRangeEnd = 1040308, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AE0 RID: 2784 RVA: 0x00033618 File Offset: 0x00031818
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040314, XrefRangeEnd = 1040317, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally2()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr___m__Finally2_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AE1 RID: 2785 RVA: 0x0003365C File Offset: 0x0003185C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040317, XrefRangeEnd = 1040322, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally3()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr___m__Finally3_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000AE2 RID: 2786 RVA: 0x000336A0 File Offset: 0x000318A0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040322, XrefRangeEnd = 1040327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally4()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr___m__Finally4_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700039C RID: 924
			// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x000336E4 File Offset: 0x000318E4
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000AE4 RID: 2788 RVA: 0x0003373C File Offset: 0x0003193C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040327, XrefRangeEnd = 1040333, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700039D RID: 925
			// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00033780 File Offset: 0x00031980
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000AE6 RID: 2790 RVA: 0x000337D8 File Offset: 0x000319D8
			// Note: this type is marked as 'beforefieldinit'.
			static _TestAllCoroutine_d__26()
			{
				Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "<TestAllCoroutine>d__26");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<>1__state");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<>2__current");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<>4__this");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_results = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "results");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_paths = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "paths");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_readModes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "readModes");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_testTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "testTypes");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_attempts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "attempts");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___8__1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<>8__1");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__logPath_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<logPath>5__2");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<>7__wrap2");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__path_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<path>5__4");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<>7__wrap4");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__readMode_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<readMode>5__6");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, "<>7__wrap6");
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664453);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664454);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664455);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664456);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr___m__Finally2_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664457);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr___m__Finally3_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664458);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr___m__Finally4_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664459);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664460);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664461);
				BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestAllCoroutine_d__26>.NativeClassPtr, 100664462);
			}

			// Token: 0x06000AE7 RID: 2791 RVA: 0x000027A0 File Offset: 0x000009A0
			public _TestAllCoroutine_d__26(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700038D RID: 909
			// (get) Token: 0x06000AE8 RID: 2792 RVA: 0x000339F8 File Offset: 0x00031BF8
			// (set) Token: 0x06000AE9 RID: 2793 RVA: 0x00033A20 File Offset: 0x00031C20
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700038E RID: 910
			// (get) Token: 0x06000AEA RID: 2794 RVA: 0x00033A44 File Offset: 0x00031C44
			// (set) Token: 0x06000AEB RID: 2795 RVA: 0x00033A78 File Offset: 0x00031C78
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700038F RID: 911
			// (get) Token: 0x06000AEC RID: 2796 RVA: 0x00033AA0 File Offset: 0x00031CA0
			// (set) Token: 0x06000AED RID: 2797 RVA: 0x00033AD4 File Offset: 0x00031CD4
			public unsafe BSA_TestSceneGUI field_Public_BSA_TestSceneGUI_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BSA_TestSceneGUI>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000390 RID: 912
			// (get) Token: 0x06000AEE RID: 2798 RVA: 0x00033AFC File Offset: 0x00031CFC
			// (set) Token: 0x06000AEF RID: 2799 RVA: 0x00033B30 File Offset: 0x00031D30
			public unsafe List<BSA_TestSceneGUI.TestInfo> results
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_results);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<BSA_TestSceneGUI.TestInfo>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_results), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000391 RID: 913
			// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00033B58 File Offset: 0x00031D58
			// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x00033B8C File Offset: 0x00031D8C
			public unsafe IEnumerable<string> paths
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_paths);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerable<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_paths), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000392 RID: 914
			// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00033BB4 File Offset: 0x00031DB4
			// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x00033BDC File Offset: 0x00031DDC
			public unsafe BSA_TestSceneGUI.ReadMode readModes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_readModes);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_readModes)) = value;
				}
			}

			// Token: 0x17000393 RID: 915
			// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00033C00 File Offset: 0x00031E00
			// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x00033C28 File Offset: 0x00031E28
			public unsafe BSA_TestSceneGUI.TestType testTypes
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_testTypes);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_testTypes)) = value;
				}
			}

			// Token: 0x17000394 RID: 916
			// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x00033C4C File Offset: 0x00031E4C
			// (set) Token: 0x06000AF7 RID: 2807 RVA: 0x00033C74 File Offset: 0x00031E74
			public unsafe int attempts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_attempts);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr_attempts)) = value;
				}
			}

			// Token: 0x17000395 RID: 917
			// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x00033C98 File Offset: 0x00031E98
			// (set) Token: 0x06000AF9 RID: 2809 RVA: 0x00033CCC File Offset: 0x00031ECC
			public unsafe BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique __8__1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___8__1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BSA_TestSceneGUI.ObjectCompilerGeneratedNPrivateSealedTeteUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___8__1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000396 RID: 918
			// (get) Token: 0x06000AFA RID: 2810 RVA: 0x00033CF4 File Offset: 0x00031EF4
			// (set) Token: 0x06000AFB RID: 2811 RVA: 0x00033D1D File Offset: 0x00031F1D
			public unsafe string _logPath_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__logPath_5__2);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__logPath_5__2), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000397 RID: 919
			// (get) Token: 0x06000AFC RID: 2812 RVA: 0x00033D44 File Offset: 0x00031F44
			// (set) Token: 0x06000AFD RID: 2813 RVA: 0x00033D78 File Offset: 0x00031F78
			public unsafe IEnumerator<string> __7__wrap2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator<string>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000398 RID: 920
			// (get) Token: 0x06000AFE RID: 2814 RVA: 0x00033DA0 File Offset: 0x00031FA0
			// (set) Token: 0x06000AFF RID: 2815 RVA: 0x00033DC9 File Offset: 0x00031FC9
			public unsafe string _path_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__path_5__4);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__path_5__4), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000399 RID: 921
			// (get) Token: 0x06000B00 RID: 2816 RVA: 0x00033DF0 File Offset: 0x00031FF0
			// (set) Token: 0x06000B01 RID: 2817 RVA: 0x00033E24 File Offset: 0x00032024
			public unsafe IEnumerator __7__wrap4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap4);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap4), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700039A RID: 922
			// (get) Token: 0x06000B02 RID: 2818 RVA: 0x00033E4C File Offset: 0x0003204C
			// (set) Token: 0x06000B03 RID: 2819 RVA: 0x00033E74 File Offset: 0x00032074
			public unsafe BSA_TestSceneGUI.ReadMode _readMode_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__readMode_5__6);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr__readMode_5__6)) = value;
				}
			}

			// Token: 0x1700039B RID: 923
			// (get) Token: 0x06000B04 RID: 2820 RVA: 0x00033E98 File Offset: 0x00032098
			// (set) Token: 0x06000B05 RID: 2821 RVA: 0x00033ECC File Offset: 0x000320CC
			public unsafe IEnumerator __7__wrap6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap6);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestAllCoroutine_d__26.NativeFieldInfoPtr___7__wrap6), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007AC RID: 1964
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040007AD RID: 1965
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040007AE RID: 1966
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0;

			// Token: 0x040007AF RID: 1967
			private static readonly IntPtr NativeFieldInfoPtr_results;

			// Token: 0x040007B0 RID: 1968
			private static readonly IntPtr NativeFieldInfoPtr_paths;

			// Token: 0x040007B1 RID: 1969
			private static readonly IntPtr NativeFieldInfoPtr_readModes;

			// Token: 0x040007B2 RID: 1970
			private static readonly IntPtr NativeFieldInfoPtr_testTypes;

			// Token: 0x040007B3 RID: 1971
			private static readonly IntPtr NativeFieldInfoPtr_attempts;

			// Token: 0x040007B4 RID: 1972
			private static readonly IntPtr NativeFieldInfoPtr___8__1;

			// Token: 0x040007B5 RID: 1973
			private static readonly IntPtr NativeFieldInfoPtr__logPath_5__2;

			// Token: 0x040007B6 RID: 1974
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap2;

			// Token: 0x040007B7 RID: 1975
			private static readonly IntPtr NativeFieldInfoPtr__path_5__4;

			// Token: 0x040007B8 RID: 1976
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap4;

			// Token: 0x040007B9 RID: 1977
			private static readonly IntPtr NativeFieldInfoPtr__readMode_5__6;

			// Token: 0x040007BA RID: 1978
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap6;

			// Token: 0x040007BB RID: 1979
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040007BC RID: 1980
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040007BD RID: 1981
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040007BE RID: 1982
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040007BF RID: 1983
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally2_Private_Void_0;

			// Token: 0x040007C0 RID: 1984
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally3_Private_Void_0;

			// Token: 0x040007C1 RID: 1985
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally4_Private_Void_0;

			// Token: 0x040007C2 RID: 1986
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040007C3 RID: 1987
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040007C4 RID: 1988
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020000A6 RID: 166
		[ObfuscatedName("Better.StreamingAssets.BSA_TestSceneGUI/<ErrorCatchingCoroutine>d__28")]
		public sealed class _ErrorCatchingCoroutine_d__28 : global::Il2CppSystem.Object
		{
			// Token: 0x06000B06 RID: 2822 RVA: 0x00033EF4 File Offset: 0x000320F4
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _ErrorCatchingCoroutine_d__28(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B07 RID: 2823 RVA: 0x00033F54 File Offset: 0x00032154
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B08 RID: 2824 RVA: 0x00033F98 File Offset: 0x00032198
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040333, XrefRangeEnd = 1040343, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170003A3 RID: 931
			// (get) Token: 0x06000B09 RID: 2825 RVA: 0x00033FE8 File Offset: 0x000321E8
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B0A RID: 2826 RVA: 0x00034040 File Offset: 0x00032240
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040343, XrefRangeEnd = 1040349, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170003A4 RID: 932
			// (get) Token: 0x06000B0B RID: 2827 RVA: 0x00034084 File Offset: 0x00032284
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B0C RID: 2828 RVA: 0x000340DC File Offset: 0x000322DC
			// Note: this type is marked as 'beforefieldinit'.
			static _ErrorCatchingCoroutine_d__28()
			{
				Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "<ErrorCatchingCoroutine>d__28");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr);
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, "<>1__state");
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, "<>2__current");
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, "<>4__this");
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_inner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, "inner");
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_onError = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, "onError");
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, 100664463);
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, 100664464);
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, 100664465);
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, 100664466);
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, 100664467);
				BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28>.NativeClassPtr, 100664468);
			}

			// Token: 0x06000B0D RID: 2829 RVA: 0x000027A0 File Offset: 0x000009A0
			public _ErrorCatchingCoroutine_d__28(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700039E RID: 926
			// (get) Token: 0x06000B0E RID: 2830 RVA: 0x000341E4 File Offset: 0x000323E4
			// (set) Token: 0x06000B0F RID: 2831 RVA: 0x0003420C File Offset: 0x0003240C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700039F RID: 927
			// (get) Token: 0x06000B10 RID: 2832 RVA: 0x00034230 File Offset: 0x00032430
			// (set) Token: 0x06000B11 RID: 2833 RVA: 0x00034264 File Offset: 0x00032464
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003A0 RID: 928
			// (get) Token: 0x06000B12 RID: 2834 RVA: 0x0003428C File Offset: 0x0003248C
			// (set) Token: 0x06000B13 RID: 2835 RVA: 0x000342C0 File Offset: 0x000324C0
			public unsafe BSA_TestSceneGUI field_Public_BSA_TestSceneGUI_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BSA_TestSceneGUI>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003A1 RID: 929
			// (get) Token: 0x06000B14 RID: 2836 RVA: 0x000342E8 File Offset: 0x000324E8
			// (set) Token: 0x06000B15 RID: 2837 RVA: 0x0003431C File Offset: 0x0003251C
			public unsafe IEnumerator inner
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_inner);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_inner), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003A2 RID: 930
			// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00034344 File Offset: 0x00032544
			// (set) Token: 0x06000B17 RID: 2839 RVA: 0x00034378 File Offset: 0x00032578
			public unsafe Action<Exception> onError
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_onError);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Exception>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._ErrorCatchingCoroutine_d__28.NativeFieldInfoPtr_onError), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007C5 RID: 1989
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040007C6 RID: 1990
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040007C7 RID: 1991
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0;

			// Token: 0x040007C8 RID: 1992
			private static readonly IntPtr NativeFieldInfoPtr_inner;

			// Token: 0x040007C9 RID: 1993
			private static readonly IntPtr NativeFieldInfoPtr_onError;

			// Token: 0x040007CA RID: 1994
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040007CB RID: 1995
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040007CC RID: 1996
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040007CD RID: 1997
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040007CE RID: 1998
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040007CF RID: 1999
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020000A7 RID: 167
		[ObfuscatedName("Better.StreamingAssets.BSA_TestSceneGUI/<TestHarness>d__29")]
		public sealed class _TestHarness_d__29 : global::Il2CppSystem.Object
		{
			// Token: 0x06000B18 RID: 2840 RVA: 0x000343A0 File Offset: 0x000325A0
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _TestHarness_d__29(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B19 RID: 2841 RVA: 0x00034400 File Offset: 0x00032600
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B1A RID: 2842 RVA: 0x00034444 File Offset: 0x00032644
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040349, XrefRangeEnd = 1040434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170003B8 RID: 952
			// (get) Token: 0x06000B1B RID: 2843 RVA: 0x00034494 File Offset: 0x00032694
			public unsafe global::Il2CppSystem.Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B1C RID: 2844 RVA: 0x000344EC File Offset: 0x000326EC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1040434, XrefRangeEnd = 1040440, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170003B9 RID: 953
			// (get) Token: 0x06000B1D RID: 2845 RVA: 0x00034530 File Offset: 0x00032730
			public unsafe global::Il2CppSystem.Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B1E RID: 2846 RVA: 0x00034588 File Offset: 0x00032788
			// Note: this type is marked as 'beforefieldinit'.
			static _TestHarness_d__29()
			{
				Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BSA_TestSceneGUI>.NativeClassPtr, "<TestHarness>d__29");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr);
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<>1__state");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<>2__current");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<>4__this");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_path = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "path");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_readMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "readMode");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_testType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "testType");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_attempts = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "attempts");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_callback = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "callback");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__stopwatch_5__2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<stopwatch>5__2");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__assetNames_5__3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<assetNames>5__3");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__streamingAssetsUrl_5__4 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<streamingAssetsUrl>5__4");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__bytesRead_5__5 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<bytesRead>5__5");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__maxMemoryPeak_5__6 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<maxMemoryPeak>5__6");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__totalMemoryPeaks_5__7 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<totalMemoryPeaks>5__7");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__i_5__8 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<i>5__8");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__toDispose_5__9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<toDispose>5__9");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__memoryUnityBefore_5__10 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<memoryUnityBefore>5__10");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__www_5__11 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<www>5__11");
				BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__www_5__12 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, "<www>5__12");
				BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, 100664469);
				BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, 100664470);
				BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, 100664471);
				BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, 100664472);
				BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, 100664473);
				BSA_TestSceneGUI._TestHarness_d__29.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BSA_TestSceneGUI._TestHarness_d__29>.NativeClassPtr, 100664474);
			}

			// Token: 0x06000B1F RID: 2847 RVA: 0x000027A0 File Offset: 0x000009A0
			public _TestHarness_d__29(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170003A5 RID: 933
			// (get) Token: 0x06000B20 RID: 2848 RVA: 0x000347A8 File Offset: 0x000329A8
			// (set) Token: 0x06000B21 RID: 2849 RVA: 0x000347D0 File Offset: 0x000329D0
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170003A6 RID: 934
			// (get) Token: 0x06000B22 RID: 2850 RVA: 0x000347F4 File Offset: 0x000329F4
			// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00034828 File Offset: 0x00032A28
			public unsafe global::Il2CppSystem.Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<global::Il2CppSystem.Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003A7 RID: 935
			// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00034850 File Offset: 0x00032A50
			// (set) Token: 0x06000B25 RID: 2853 RVA: 0x00034884 File Offset: 0x00032A84
			public unsafe BSA_TestSceneGUI field_Public_BSA_TestSceneGUI_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BSA_TestSceneGUI>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003A8 RID: 936
			// (get) Token: 0x06000B26 RID: 2854 RVA: 0x000348AC File Offset: 0x00032AAC
			// (set) Token: 0x06000B27 RID: 2855 RVA: 0x000348D5 File Offset: 0x00032AD5
			public unsafe string path
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_path);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_path), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170003A9 RID: 937
			// (get) Token: 0x06000B28 RID: 2856 RVA: 0x000348FC File Offset: 0x00032AFC
			// (set) Token: 0x06000B29 RID: 2857 RVA: 0x00034924 File Offset: 0x00032B24
			public unsafe BSA_TestSceneGUI.ReadMode readMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_readMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_readMode)) = value;
				}
			}

			// Token: 0x170003AA RID: 938
			// (get) Token: 0x06000B2A RID: 2858 RVA: 0x00034948 File Offset: 0x00032B48
			// (set) Token: 0x06000B2B RID: 2859 RVA: 0x00034970 File Offset: 0x00032B70
			public unsafe BSA_TestSceneGUI.TestType testType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_testType);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_testType)) = value;
				}
			}

			// Token: 0x170003AB RID: 939
			// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00034994 File Offset: 0x00032B94
			// (set) Token: 0x06000B2D RID: 2861 RVA: 0x000349BC File Offset: 0x00032BBC
			public unsafe int attempts
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_attempts);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_attempts)) = value;
				}
			}

			// Token: 0x170003AC RID: 940
			// (get) Token: 0x06000B2E RID: 2862 RVA: 0x000349E0 File Offset: 0x00032BE0
			// (set) Token: 0x06000B2F RID: 2863 RVA: 0x00034A14 File Offset: 0x00032C14
			public unsafe BSA_TestSceneGUI.TestResultDelegate callback
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_callback);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BSA_TestSceneGUI.TestResultDelegate>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr_callback), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003AD RID: 941
			// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00034A3C File Offset: 0x00032C3C
			// (set) Token: 0x06000B31 RID: 2865 RVA: 0x00034A70 File Offset: 0x00032C70
			public unsafe Stopwatch _stopwatch_5__2
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__stopwatch_5__2);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Stopwatch>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__stopwatch_5__2), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003AE RID: 942
			// (get) Token: 0x06000B32 RID: 2866 RVA: 0x00034A98 File Offset: 0x00032C98
			// (set) Token: 0x06000B33 RID: 2867 RVA: 0x00034ACC File Offset: 0x00032CCC
			public unsafe Il2CppStringArray _assetNames_5__3
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__assetNames_5__3);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__assetNames_5__3), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003AF RID: 943
			// (get) Token: 0x06000B34 RID: 2868 RVA: 0x00034AF4 File Offset: 0x00032CF4
			// (set) Token: 0x06000B35 RID: 2869 RVA: 0x00034B1D File Offset: 0x00032D1D
			public unsafe string _streamingAssetsUrl_5__4
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__streamingAssetsUrl_5__4);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__streamingAssetsUrl_5__4), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x170003B0 RID: 944
			// (get) Token: 0x06000B36 RID: 2870 RVA: 0x00034B44 File Offset: 0x00032D44
			// (set) Token: 0x06000B37 RID: 2871 RVA: 0x00034B6C File Offset: 0x00032D6C
			public unsafe long _bytesRead_5__5
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__bytesRead_5__5);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__bytesRead_5__5)) = value;
				}
			}

			// Token: 0x170003B1 RID: 945
			// (get) Token: 0x06000B38 RID: 2872 RVA: 0x00034B90 File Offset: 0x00032D90
			// (set) Token: 0x06000B39 RID: 2873 RVA: 0x00034BB8 File Offset: 0x00032DB8
			public unsafe long _maxMemoryPeak_5__6
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__maxMemoryPeak_5__6);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__maxMemoryPeak_5__6)) = value;
				}
			}

			// Token: 0x170003B2 RID: 946
			// (get) Token: 0x06000B3A RID: 2874 RVA: 0x00034BDC File Offset: 0x00032DDC
			// (set) Token: 0x06000B3B RID: 2875 RVA: 0x00034C04 File Offset: 0x00032E04
			public unsafe long _totalMemoryPeaks_5__7
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__totalMemoryPeaks_5__7);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__totalMemoryPeaks_5__7)) = value;
				}
			}

			// Token: 0x170003B3 RID: 947
			// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00034C28 File Offset: 0x00032E28
			// (set) Token: 0x06000B3D RID: 2877 RVA: 0x00034C50 File Offset: 0x00032E50
			public unsafe int _i_5__8
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__i_5__8);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__i_5__8)) = value;
				}
			}

			// Token: 0x170003B4 RID: 948
			// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00034C74 File Offset: 0x00032E74
			// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00034CA8 File Offset: 0x00032EA8
			public unsafe IDisposable _toDispose_5__9
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__toDispose_5__9);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDisposable>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__toDispose_5__9), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003B5 RID: 949
			// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00034CD0 File Offset: 0x00032ED0
			// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00034CF8 File Offset: 0x00032EF8
			public unsafe long _memoryUnityBefore_5__10
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__memoryUnityBefore_5__10);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__memoryUnityBefore_5__10)) = value;
				}
			}

			// Token: 0x170003B6 RID: 950
			// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00034D1C File Offset: 0x00032F1C
			// (set) Token: 0x06000B43 RID: 2883 RVA: 0x00034D50 File Offset: 0x00032F50
			public unsafe CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique _www_5__11
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__www_5__11);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<CustomYieldInstructionPublicIDisposableUn_uBybySterteSturBoUnique>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__www_5__11), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170003B7 RID: 951
			// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00034D78 File Offset: 0x00032F78
			// (set) Token: 0x06000B45 RID: 2885 RVA: 0x00034DAC File Offset: 0x00032FAC
			public unsafe UnityWebRequest _www_5__12
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__www_5__12);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityWebRequest>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BSA_TestSceneGUI._TestHarness_d__29.NativeFieldInfoPtr__www_5__12), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040007D0 RID: 2000
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040007D1 RID: 2001
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x040007D2 RID: 2002
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_BSA_TestSceneGUI_0;

			// Token: 0x040007D3 RID: 2003
			private static readonly IntPtr NativeFieldInfoPtr_path;

			// Token: 0x040007D4 RID: 2004
			private static readonly IntPtr NativeFieldInfoPtr_readMode;

			// Token: 0x040007D5 RID: 2005
			private static readonly IntPtr NativeFieldInfoPtr_testType;

			// Token: 0x040007D6 RID: 2006
			private static readonly IntPtr NativeFieldInfoPtr_attempts;

			// Token: 0x040007D7 RID: 2007
			private static readonly IntPtr NativeFieldInfoPtr_callback;

			// Token: 0x040007D8 RID: 2008
			private static readonly IntPtr NativeFieldInfoPtr__stopwatch_5__2;

			// Token: 0x040007D9 RID: 2009
			private static readonly IntPtr NativeFieldInfoPtr__assetNames_5__3;

			// Token: 0x040007DA RID: 2010
			private static readonly IntPtr NativeFieldInfoPtr__streamingAssetsUrl_5__4;

			// Token: 0x040007DB RID: 2011
			private static readonly IntPtr NativeFieldInfoPtr__bytesRead_5__5;

			// Token: 0x040007DC RID: 2012
			private static readonly IntPtr NativeFieldInfoPtr__maxMemoryPeak_5__6;

			// Token: 0x040007DD RID: 2013
			private static readonly IntPtr NativeFieldInfoPtr__totalMemoryPeaks_5__7;

			// Token: 0x040007DE RID: 2014
			private static readonly IntPtr NativeFieldInfoPtr__i_5__8;

			// Token: 0x040007DF RID: 2015
			private static readonly IntPtr NativeFieldInfoPtr__toDispose_5__9;

			// Token: 0x040007E0 RID: 2016
			private static readonly IntPtr NativeFieldInfoPtr__memoryUnityBefore_5__10;

			// Token: 0x040007E1 RID: 2017
			private static readonly IntPtr NativeFieldInfoPtr__www_5__11;

			// Token: 0x040007E2 RID: 2018
			private static readonly IntPtr NativeFieldInfoPtr__www_5__12;

			// Token: 0x040007E3 RID: 2019
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040007E4 RID: 2020
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040007E5 RID: 2021
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040007E6 RID: 2022
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040007E7 RID: 2023
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040007E8 RID: 2024
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
