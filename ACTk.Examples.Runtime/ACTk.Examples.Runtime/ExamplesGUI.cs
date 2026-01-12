using System;
using CodeStage.AntiCheat.Storage;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine;

namespace CodeStage.AntiCheat.Examples
{
	// Token: 0x02000002 RID: 2
	public class ExamplesGUI : MonoBehaviour
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1155523, XrefRangeEnd = 1155562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.NativeMethodInfoPtr_OnGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002094 File Offset: 0x00000294
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1155812, RefRangeEnd = 1155813, XrefRangeStart = 1155562, XrefRangeEnd = 1155812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawObscuredTypesPage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.NativeMethodInfoPtr_DrawObscuredTypesPage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020D8 File Offset: 0x000002D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1156179, RefRangeEnd = 1156180, XrefRangeStart = 1155813, XrefRangeEnd = 1156179, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawObscuredPrefsPage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.NativeMethodInfoPtr_DrawObscuredPrefsPage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000211C File Offset: 0x0000031C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1156505, RefRangeEnd = 1156506, XrefRangeStart = 1156180, XrefRangeEnd = 1156505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawDetectorsPage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.NativeMethodInfoPtr_DrawDetectorsPage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002160 File Offset: 0x00000360
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1156614, RefRangeEnd = 1156615, XrefRangeStart = 1156506, XrefRangeEnd = 1156614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DrawCodeHashingPage()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.NativeMethodInfoPtr_DrawCodeHashingPage_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000021A4 File Offset: 0x000003A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1156665, RefRangeEnd = 1156666, XrefRangeStart = 1156615, XrefRangeEnd = 1156665, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAllSimpleObscuredTypes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.NativeMethodInfoPtr_GetAllSimpleObscuredTypes_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021F0 File Offset: 0x000003F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1156666, XrefRangeEnd = 1156668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string GetAllObscuredPrefsDataTypes()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.NativeMethodInfoPtr_GetAllObscuredPrefsDataTypes_Private_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000223C File Offset: 0x0000043C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1156668, XrefRangeEnd = 1156703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ExamplesGUI()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002288 File Offset: 0x00000488
		// Note: this type is marked as 'beforefieldinit'.
		static ExamplesGUI()
		{
			Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Examples.Runtime.dll", "CodeStage.AntiCheat.Examples", "ExamplesGUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr);
			ExamplesGUI.NativeFieldInfoPtr_RedColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "RedColor");
			ExamplesGUI.NativeFieldInfoPtr_YellowColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "YellowColor");
			ExamplesGUI.NativeFieldInfoPtr_GreenColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "GreenColor");
			ExamplesGUI.NativeFieldInfoPtr_obscuredTypesExamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "obscuredTypesExamples");
			ExamplesGUI.NativeFieldInfoPtr_obscuredPrefsExamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "obscuredPrefsExamples");
			ExamplesGUI.NativeFieldInfoPtr_detectorsExamples = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "detectorsExamples");
			ExamplesGUI.NativeFieldInfoPtr_codeHashExample = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "codeHashExample");
			ExamplesGUI.NativeFieldInfoPtr_tabs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "tabs");
			ExamplesGUI.NativeFieldInfoPtr_currentPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "currentPage");
			ExamplesGUI.NativeFieldInfoPtr_allSimpleObscuredTypes = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "allSimpleObscuredTypes");
			ExamplesGUI.NativeFieldInfoPtr_savesLock = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "savesLock");
			ExamplesGUI.NativeFieldInfoPtr_centeredStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "centeredStyle");
			ExamplesGUI.NativeMethodInfoPtr_OnGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, 100663297);
			ExamplesGUI.NativeMethodInfoPtr_DrawObscuredTypesPage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, 100663298);
			ExamplesGUI.NativeMethodInfoPtr_DrawObscuredPrefsPage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, 100663299);
			ExamplesGUI.NativeMethodInfoPtr_DrawDetectorsPage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, 100663300);
			ExamplesGUI.NativeMethodInfoPtr_DrawCodeHashingPage_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, 100663301);
			ExamplesGUI.NativeMethodInfoPtr_GetAllSimpleObscuredTypes_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, 100663302);
			ExamplesGUI.NativeMethodInfoPtr_GetAllObscuredPrefsDataTypes_Private_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, 100663303);
			ExamplesGUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, 100663304);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002448 File Offset: 0x00000648
		public ExamplesGUI(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000B RID: 11 RVA: 0x00002454 File Offset: 0x00000654
		// (set) Token: 0x0600000C RID: 12 RVA: 0x00002474 File Offset: 0x00000674
		public unsafe static string RedColor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExamplesGUI.NativeFieldInfoPtr_RedColor, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExamplesGUI.NativeFieldInfoPtr_RedColor, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600000D RID: 13 RVA: 0x0000248C File Offset: 0x0000068C
		// (set) Token: 0x0600000E RID: 14 RVA: 0x000024AC File Offset: 0x000006AC
		public unsafe static string YellowColor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExamplesGUI.NativeFieldInfoPtr_YellowColor, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExamplesGUI.NativeFieldInfoPtr_YellowColor, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000024C4 File Offset: 0x000006C4
		// (set) Token: 0x06000010 RID: 16 RVA: 0x000024E4 File Offset: 0x000006E4
		public unsafe static string GreenColor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ExamplesGUI.NativeFieldInfoPtr_GreenColor, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ExamplesGUI.NativeFieldInfoPtr_GreenColor, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000024FC File Offset: 0x000006FC
		// (set) Token: 0x06000012 RID: 18 RVA: 0x00002530 File Offset: 0x00000730
		public unsafe ObscuredTypesExamples obscuredTypesExamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_obscuredTypesExamples);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObscuredTypesExamples>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_obscuredTypesExamples), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002558 File Offset: 0x00000758
		// (set) Token: 0x06000014 RID: 20 RVA: 0x0000258C File Offset: 0x0000078C
		public unsafe ObscuredPrefsExamples obscuredPrefsExamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_obscuredPrefsExamples);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObscuredPrefsExamples>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_obscuredPrefsExamples), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000025B4 File Offset: 0x000007B4
		// (set) Token: 0x06000016 RID: 22 RVA: 0x000025E8 File Offset: 0x000007E8
		public unsafe DetectorsExamples detectorsExamples
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_detectorsExamples);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DetectorsExamples>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_detectorsExamples), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002610 File Offset: 0x00000810
		// (set) Token: 0x06000018 RID: 24 RVA: 0x00002644 File Offset: 0x00000844
		public unsafe CodeHashExample codeHashExample
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_codeHashExample);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<CodeHashExample>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_codeHashExample), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000019 RID: 25 RVA: 0x0000266C File Offset: 0x0000086C
		// (set) Token: 0x0600001A RID: 26 RVA: 0x000026A0 File Offset: 0x000008A0
		public unsafe Il2CppStringArray tabs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_tabs);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_tabs), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001B RID: 27 RVA: 0x000026C8 File Offset: 0x000008C8
		// (set) Token: 0x0600001C RID: 28 RVA: 0x000026F0 File Offset: 0x000008F0
		public unsafe ExamplesGUI.ExamplePage currentPage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_currentPage);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_currentPage)) = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002714 File Offset: 0x00000914
		// (set) Token: 0x0600001E RID: 30 RVA: 0x0000273D File Offset: 0x0000093D
		public unsafe string allSimpleObscuredTypes
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_allSimpleObscuredTypes);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_allSimpleObscuredTypes), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x0600001F RID: 31 RVA: 0x00002764 File Offset: 0x00000964
		// (set) Token: 0x06000020 RID: 32 RVA: 0x0000278C File Offset: 0x0000098C
		public unsafe ObscuredPrefs.DeviceLockLevel savesLock
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_savesLock);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_savesLock)) = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000021 RID: 33 RVA: 0x000027B0 File Offset: 0x000009B0
		// (set) Token: 0x06000022 RID: 34 RVA: 0x000027E4 File Offset: 0x000009E4
		public unsafe GUIStyle centeredStyle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_centeredStyle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUIStyle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.NativeFieldInfoPtr_centeredStyle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000001 RID: 1
		private static readonly IntPtr NativeFieldInfoPtr_RedColor;

		// Token: 0x04000002 RID: 2
		private static readonly IntPtr NativeFieldInfoPtr_YellowColor;

		// Token: 0x04000003 RID: 3
		private static readonly IntPtr NativeFieldInfoPtr_GreenColor;

		// Token: 0x04000004 RID: 4
		private static readonly IntPtr NativeFieldInfoPtr_obscuredTypesExamples;

		// Token: 0x04000005 RID: 5
		private static readonly IntPtr NativeFieldInfoPtr_obscuredPrefsExamples;

		// Token: 0x04000006 RID: 6
		private static readonly IntPtr NativeFieldInfoPtr_detectorsExamples;

		// Token: 0x04000007 RID: 7
		private static readonly IntPtr NativeFieldInfoPtr_codeHashExample;

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeFieldInfoPtr_tabs;

		// Token: 0x04000009 RID: 9
		private static readonly IntPtr NativeFieldInfoPtr_currentPage;

		// Token: 0x0400000A RID: 10
		private static readonly IntPtr NativeFieldInfoPtr_allSimpleObscuredTypes;

		// Token: 0x0400000B RID: 11
		private static readonly IntPtr NativeFieldInfoPtr_savesLock;

		// Token: 0x0400000C RID: 12
		private static readonly IntPtr NativeFieldInfoPtr_centeredStyle;

		// Token: 0x0400000D RID: 13
		private static readonly IntPtr NativeMethodInfoPtr_OnGUI_Private_Void_0;

		// Token: 0x0400000E RID: 14
		private static readonly IntPtr NativeMethodInfoPtr_DrawObscuredTypesPage_Private_Void_0;

		// Token: 0x0400000F RID: 15
		private static readonly IntPtr NativeMethodInfoPtr_DrawObscuredPrefsPage_Private_Void_0;

		// Token: 0x04000010 RID: 16
		private static readonly IntPtr NativeMethodInfoPtr_DrawDetectorsPage_Private_Void_0;

		// Token: 0x04000011 RID: 17
		private static readonly IntPtr NativeMethodInfoPtr_DrawCodeHashingPage_Private_Void_0;

		// Token: 0x04000012 RID: 18
		private static readonly IntPtr NativeMethodInfoPtr_GetAllSimpleObscuredTypes_Private_String_0;

		// Token: 0x04000013 RID: 19
		private static readonly IntPtr NativeMethodInfoPtr_GetAllObscuredPrefsDataTypes_Private_String_0;

		// Token: 0x04000014 RID: 20
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000003 RID: 3
		public enum ExamplePage
		{
			// Token: 0x04000016 RID: 22
			ObscuredTypes,
			// Token: 0x04000017 RID: 23
			ObscuredPrefs,
			// Token: 0x04000018 RID: 24
			Detectors,
			// Token: 0x04000019 RID: 25
			CodeHashing
		}

		// Token: 0x02000004 RID: 4
		[ObfuscatedName("CodeStage.AntiCheat.Examples.ExamplesGUI/<>c__DisplayClass18_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedSttyUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000023 RID: 35 RVA: 0x0000280C File Offset: 0x00000A0C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedSttyUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000024 RID: 36 RVA: 0x00002858 File Offset: 0x00000A58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1155509, XrefRangeEnd = 1155516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _GetAllSimpleObscuredTypes_b__1(Type t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique.NativeMethodInfoPtr__GetAllSimpleObscuredTypes_b__1_Internal_Void_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000025 RID: 37 RVA: 0x000028B4 File Offset: 0x00000AB4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedSttyUnique()
			{
				Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "<>c__DisplayClass18_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique>.NativeClassPtr);
				ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique.NativeFieldInfoPtr_types = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique>.NativeClassPtr, "types");
				ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique>.NativeClassPtr, 100663305);
				ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique.NativeMethodInfoPtr__GetAllSimpleObscuredTypes_b__1_Internal_Void_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique>.NativeClassPtr, 100663306);
			}

			// Token: 0x06000026 RID: 38 RVA: 0x0000291B File Offset: 0x00000B1B
			public ObjectCompilerGeneratedNPrivateSealedSttyUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000D RID: 13
			// (get) Token: 0x06000027 RID: 39 RVA: 0x00002924 File Offset: 0x00000B24
			// (set) Token: 0x06000028 RID: 40 RVA: 0x0000294D File Offset: 0x00000B4D
			public unsafe string types
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique.NativeFieldInfoPtr_types);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedSttyUnique.NativeFieldInfoPtr_types), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x0400001A RID: 26
			private static readonly IntPtr NativeFieldInfoPtr_types;

			// Token: 0x0400001B RID: 27
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400001C RID: 28
			private static readonly IntPtr NativeMethodInfoPtr__GetAllSimpleObscuredTypes_b__1_Internal_Void_Type_0;
		}

		// Token: 0x02000005 RID: 5
		[ObfuscatedName("CodeStage.AntiCheat.Examples.ExamplesGUI/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique : global::Il2CppSystem.Object
		{
			// Token: 0x06000029 RID: 41 RVA: 0x00002974 File Offset: 0x00000B74
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600002A RID: 42 RVA: 0x000029C0 File Offset: 0x00000BC0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1155516, XrefRangeEnd = 1155523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool _GetAllSimpleObscuredTypes_b__18_0(Type t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeMethodInfoPtr__GetAllSimpleObscuredTypes_b__18_0_Internal_Boolean_Type_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600002B RID: 43 RVA: 0x00002A28 File Offset: 0x00000C28
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique()
			{
				Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ExamplesGUI>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr);
				ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr, "<>9");
				ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9__18_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr, "<>9__18_0");
				ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr, 100663308);
				ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeMethodInfoPtr__GetAllSimpleObscuredTypes_b__18_0_Internal_Boolean_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>.NativeClassPtr, 100663309);
			}

			// Token: 0x0600002C RID: 44 RVA: 0x0000291B File Offset: 0x00000B1B
			public ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700000E RID: 14
			// (get) Token: 0x0600002D RID: 45 RVA: 0x00002AA4 File Offset: 0x00000CA4
			// (set) Token: 0x0600002E RID: 46 RVA: 0x00002ACF File Offset: 0x00000CCF
			public unsafe static ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700000F RID: 15
			// (get) Token: 0x0600002F RID: 47 RVA: 0x00002AE4 File Offset: 0x00000CE4
			// (set) Token: 0x06000030 RID: 48 RVA: 0x00002B0F File Offset: 0x00000D0F
			public unsafe static Func<Type, bool> __9__18_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9__18_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Type, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ExamplesGUI.ObjectCompilerGeneratedNPrivateSealedObFu2TyBoUnique.NativeFieldInfoPtr___9__18_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400001D RID: 29
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400001E RID: 30
			private static readonly IntPtr NativeFieldInfoPtr___9__18_0;

			// Token: 0x0400001F RID: 31
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000020 RID: 32
			private static readonly IntPtr NativeMethodInfoPtr__GetAllSimpleObscuredTypes_b__18_0_Internal_Boolean_Type_0;
		}
	}
}
