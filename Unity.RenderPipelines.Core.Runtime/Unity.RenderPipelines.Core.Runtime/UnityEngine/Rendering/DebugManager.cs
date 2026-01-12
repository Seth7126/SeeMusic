using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Collections.ObjectModel;
using UnityEngine.Rendering.UI;

namespace UnityEngine.Rendering
{
	// Token: 0x020000C7 RID: 199
	public sealed class DebugManager : Object
	{
		// Token: 0x0600093F RID: 2367 RVA: 0x0002CB7C File Offset: 0x0002AD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929178, XrefRangeEnd = 929335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterActions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_RegisterActions_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0002CBC0 File Offset: 0x0002ADC0
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnableInputActions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_EnableInputActions_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0002CC04 File Offset: 0x0002AE04
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 929353, RefRangeEnd = 929362, XrefRangeStart = 929335, XrefRangeEnd = 929353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AddAction(DebugAction action, DebugActionDesc desc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(desc);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_AddAction_Private_Void_DebugAction_DebugActionDesc_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0002CC70 File Offset: 0x0002AE70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929385, RefRangeEnd = 929386, XrefRangeStart = 929362, XrefRangeEnd = 929385, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SampleAction(int actionIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref actionIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_SampleAction_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002CCC4 File Offset: 0x0002AEC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929386, XrefRangeEnd = 929387, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateAction(int actionIndex)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref actionIndex;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_UpdateAction_Private_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0002CD18 File Offset: 0x0002AF18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929390, RefRangeEnd = 929391, XrefRangeStart = 929387, XrefRangeEnd = 929390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateActions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_UpdateActions_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0002CD5C File Offset: 0x0002AF5C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 929391, RefRangeEnd = 929401, XrefRangeStart = 929391, XrefRangeEnd = 929391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe float GetAction(DebugAction action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref action;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_GetAction_Internal_Single_DebugAction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x0002CDC0 File Offset: 0x0002AFC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929413, RefRangeEnd = 929414, XrefRangeStart = 929401, XrefRangeEnd = 929413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetActionToggleDebugMenuWithTouch()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_GetActionToggleDebugMenuWithTouch_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0002CE10 File Offset: 0x0002B010
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929418, RefRangeEnd = 929419, XrefRangeStart = 929414, XrefRangeEnd = 929418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetActionReleaseScrollTarget()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_GetActionReleaseScrollTarget_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x0002CE60 File Offset: 0x0002B060
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterInputs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_RegisterInputs_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0002CEA4 File Offset: 0x0002B0A4
		public unsafe static DebugManager instance
		{
			[CallerCount(47)]
			[CachedScanResults(RefRangeStart = 929427, RefRangeEnd = 929474, XrefRangeStart = 929419, XrefRangeEnd = 929427, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_get_instance_Public_Static_get_DebugManager_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugManager>(intPtr3) : null;
			}
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x0002CEEC File Offset: 0x0002B0EC
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 929503, RefRangeEnd = 929506, XrefRangeStart = 929474, XrefRangeEnd = 929503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateReadOnlyCollection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_UpdateReadOnlyCollection_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x0002CF30 File Offset: 0x0002B130
		public unsafe ReadOnlyCollection<DebugUI.Panel> panels
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 929507, RefRangeEnd = 929508, XrefRangeStart = 929506, XrefRangeEnd = 929507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_get_panels_Public_get_ReadOnlyCollection_1_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<DebugUI.Panel>>(intPtr3) : null;
			}
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002CF88 File Offset: 0x0002B188
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929508, XrefRangeEnd = 929513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onDisplayRuntimeUIChanged(Action<bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_add_onDisplayRuntimeUIChanged_Public_add_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0002CFE4 File Offset: 0x0002B1E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929513, XrefRangeEnd = 929518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onDisplayRuntimeUIChanged(Action<bool> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_remove_onDisplayRuntimeUIChanged_Public_rem_Void_Action_1_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0002D040 File Offset: 0x0002B240
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929518, XrefRangeEnd = 929522, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_onSetDirty(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_add_onSetDirty_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x0002D09C File Offset: 0x0002B29C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929522, XrefRangeEnd = 929526, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_onSetDirty(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_remove_onSetDirty_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x0002D0F8 File Offset: 0x0002B2F8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929526, XrefRangeEnd = 929530, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_resetData(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_add_resetData_Private_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x0002D154 File Offset: 0x0002B354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929530, XrefRangeEnd = 929534, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_resetData(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_remove_resetData_Private_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000952 RID: 2386 RVA: 0x0002D1B0 File Offset: 0x0002B3B0
		public unsafe bool displayEditorUI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_get_displayEditorUI_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x0002D200 File Offset: 0x0002B400
		[CallerCount(0)]
		public unsafe void ToggleEditorUI(bool open)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref open;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_ToggleEditorUI_Public_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000954 RID: 2388 RVA: 0x0002D254 File Offset: 0x0002B454
		// (set) Token: 0x06000955 RID: 2389 RVA: 0x0002D2A4 File Offset: 0x0002B4A4
		public unsafe bool enableRuntimeUI
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_get_enableRuntimeUI_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929534, XrefRangeEnd = 929535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_set_enableRuntimeUI_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000956 RID: 2390 RVA: 0x0002D2F8 File Offset: 0x0002B4F8
		// (set) Token: 0x06000957 RID: 2391 RVA: 0x0002D348 File Offset: 0x0002B548
		public unsafe bool displayRuntimeUI
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 929539, RefRangeEnd = 929547, XrefRangeStart = 929535, XrefRangeEnd = 929539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_get_displayRuntimeUI_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 929581, RefRangeEnd = 929584, XrefRangeStart = 929547, XrefRangeEnd = 929581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_set_displayRuntimeUI_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002A8 RID: 680
		// (get) Token: 0x06000958 RID: 2392 RVA: 0x0002D39C File Offset: 0x0002B59C
		// (set) Token: 0x06000959 RID: 2393 RVA: 0x0002D3EC File Offset: 0x0002B5EC
		public unsafe bool displayPersistentRuntimeUI
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929584, XrefRangeEnd = 929588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_get_displayPersistentRuntimeUI_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 929595, RefRangeEnd = 929597, XrefRangeStart = 929588, XrefRangeEnd = 929595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_set_displayPersistentRuntimeUI_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600095A RID: 2394 RVA: 0x0002D440 File Offset: 0x0002B640
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929637, RefRangeEnd = 929638, XrefRangeStart = 929597, XrefRangeEnd = 929637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600095B RID: 2395 RVA: 0x0002D48C File Offset: 0x0002B68C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929638, RefRangeEnd = 929640, XrefRangeStart = 929638, XrefRangeEnd = 929638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RefreshEditor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_RefreshEditor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600095C RID: 2396 RVA: 0x0002D4D0 File Offset: 0x0002B6D0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929642, RefRangeEnd = 929644, XrefRangeStart = 929640, XrefRangeEnd = 929642, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_Reset_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600095D RID: 2397 RVA: 0x0002D514 File Offset: 0x0002B714
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 929646, RefRangeEnd = 929650, XrefRangeStart = 929644, XrefRangeEnd = 929646, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReDrawOnScreenDebug()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_ReDrawOnScreenDebug_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600095E RID: 2398 RVA: 0x0002D558 File Offset: 0x0002B758
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929657, RefRangeEnd = 929659, XrefRangeStart = 929650, XrefRangeEnd = 929657, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterData(IDebugData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_RegisterData_Public_Void_IDebugData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600095F RID: 2399 RVA: 0x0002D5B4 File Offset: 0x0002B7B4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929666, RefRangeEnd = 929667, XrefRangeStart = 929659, XrefRangeEnd = 929666, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UnregisterData(IDebugData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_UnregisterData_Public_Void_IDebugData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000960 RID: 2400 RVA: 0x0002D610 File Offset: 0x0002B810
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929681, RefRangeEnd = 929683, XrefRangeStart = 929667, XrefRangeEnd = 929681, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe int GetState()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_GetState_Public_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000961 RID: 2401 RVA: 0x0002D660 File Offset: 0x0002B860
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929687, RefRangeEnd = 929688, XrefRangeStart = 929683, XrefRangeEnd = 929687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RegisterRootCanvas(DebugUIHandlerCanvas root)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_RegisterRootCanvas_Internal_Void_DebugUIHandlerCanvas_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000962 RID: 2402 RVA: 0x0002D6BC File Offset: 0x0002B8BC
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 929690, RefRangeEnd = 929699, XrefRangeStart = 929688, XrefRangeEnd = 929690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ChangeSelection(DebugUIHandlerWidget widget, bool fromNext)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref fromNext;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_ChangeSelection_Internal_Void_DebugUIHandlerWidget_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x0002D728 File Offset: 0x0002B928
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929704, RefRangeEnd = 929706, XrefRangeStart = 929699, XrefRangeEnd = 929704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScrollTarget(DebugUIHandlerWidget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x0002D784 File Offset: 0x0002B984
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929742, RefRangeEnd = 929744, XrefRangeStart = 929706, XrefRangeEnd = 929742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsurePersistentCanvas()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_EnsurePersistentCanvas_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0002D7C8 File Offset: 0x0002B9C8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 929754, RefRangeEnd = 929755, XrefRangeStart = 929744, XrefRangeEnd = 929754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void TogglePersistent(DebugUI.Widget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_TogglePersistent_Internal_Void_Widget_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000966 RID: 2406 RVA: 0x0002D824 File Offset: 0x0002BA24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929755, XrefRangeEnd = 929756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnPanelDirty(DebugUI.Panel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_OnPanelDirty_Private_Void_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000967 RID: 2407 RVA: 0x0002D880 File Offset: 0x0002BA80
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 929759, RefRangeEnd = 929762, XrefRangeStart = 929756, XrefRangeEnd = 929759, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RequestEditorWindowPanelIndex(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_RequestEditorWindowPanelIndex_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000968 RID: 2408 RVA: 0x0002D8D4 File Offset: 0x0002BAD4
		[CallerCount(0)]
		public unsafe Nullable<int> GetRequestedEditorWindowPanelIndex()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_GetRequestedEditorWindowPanelIndex_Internal_Nullable_1_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new Nullable<int>(intPtr);
		}

		// Token: 0x06000969 RID: 2409 RVA: 0x0002D920 File Offset: 0x0002BB20
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 929783, RefRangeEnd = 929789, XrefRangeStart = 929762, XrefRangeEnd = 929783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUI.Panel GetPanel(string displayName, bool createIfNull = false, int groupIndex = 0, bool overrideIfExist = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref createIfNull;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref groupIndex;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref overrideIfExist;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_GetPanel_Public_Panel_String_Boolean_Int32_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Panel>(intPtr3) : null;
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002D9C8 File Offset: 0x0002BBC8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 929817, RefRangeEnd = 929820, XrefRangeStart = 929789, XrefRangeEnd = 929817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemovePanel(string displayName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(displayName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_RemovePanel_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002DA24 File Offset: 0x0002BC24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929820, XrefRangeEnd = 929824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemovePanel(DebugUI.Panel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_RemovePanel_Public_Void_Panel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0002DA80 File Offset: 0x0002BC80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929824, XrefRangeEnd = 929835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUI.Widget GetItem(string queryPath)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(queryPath);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_GetItem_Public_Widget_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0002DAF0 File Offset: 0x0002BCF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 929857, RefRangeEnd = 929859, XrefRangeStart = 929835, XrefRangeEnd = 929857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUI.Widget GetItem(string queryPath, DebugUI.IContainer container)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(queryPath);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(container);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.NativeMethodInfoPtr_GetItem_Private_Widget_String_IContainer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugUI.Widget>(intPtr3) : null;
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0002DB78 File Offset: 0x0002BD78
		// Note: this type is marked as 'beforefieldinit'.
		static DebugManager()
		{
			Il2CppClassPointerStore<DebugManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DebugManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugManager>.NativeClassPtr);
			DebugManager.NativeFieldInfoPtr_kEnableDebugBtn1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kEnableDebugBtn1");
			DebugManager.NativeFieldInfoPtr_kEnableDebugBtn2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kEnableDebugBtn2");
			DebugManager.NativeFieldInfoPtr_kDebugPreviousBtn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kDebugPreviousBtn");
			DebugManager.NativeFieldInfoPtr_kDebugNextBtn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kDebugNextBtn");
			DebugManager.NativeFieldInfoPtr_kValidateBtn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kValidateBtn");
			DebugManager.NativeFieldInfoPtr_kPersistentBtn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kPersistentBtn");
			DebugManager.NativeFieldInfoPtr_kDPadVertical = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kDPadVertical");
			DebugManager.NativeFieldInfoPtr_kDPadHorizontal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kDPadHorizontal");
			DebugManager.NativeFieldInfoPtr_kMultiplierBtn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kMultiplierBtn");
			DebugManager.NativeFieldInfoPtr_kResetBtn = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kResetBtn");
			DebugManager.NativeFieldInfoPtr_kEnableDebug = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "kEnableDebug");
			DebugManager.NativeFieldInfoPtr_m_DebugActions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_DebugActions");
			DebugManager.NativeFieldInfoPtr_m_DebugActionStates = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_DebugActionStates");
			DebugManager.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "s_Instance");
			DebugManager.NativeFieldInfoPtr_m_ReadOnlyPanels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_ReadOnlyPanels");
			DebugManager.NativeFieldInfoPtr_m_Panels = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_Panels");
			DebugManager.NativeFieldInfoPtr_onDisplayRuntimeUIChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "onDisplayRuntimeUIChanged");
			DebugManager.NativeFieldInfoPtr_onSetDirty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "onSetDirty");
			DebugManager.NativeFieldInfoPtr_resetData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "resetData");
			DebugManager.NativeFieldInfoPtr_refreshEditorRequested = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "refreshEditorRequested");
			DebugManager.NativeFieldInfoPtr_m_RequestedPanelIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_RequestedPanelIndex");
			DebugManager.NativeFieldInfoPtr_m_Root = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_Root");
			DebugManager.NativeFieldInfoPtr_m_RootUICanvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_RootUICanvas");
			DebugManager.NativeFieldInfoPtr_m_PersistentRoot = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_PersistentRoot");
			DebugManager.NativeFieldInfoPtr_m_RootUIPersistentCanvas = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_RootUIPersistentCanvas");
			DebugManager.NativeFieldInfoPtr_m_EditorOpen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_EditorOpen");
			DebugManager.NativeFieldInfoPtr_m_EnableRuntimeUI = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "m_EnableRuntimeUI");
			DebugManager.NativeMethodInfoPtr_RegisterActions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664224);
			DebugManager.NativeMethodInfoPtr_EnableInputActions_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664225);
			DebugManager.NativeMethodInfoPtr_AddAction_Private_Void_DebugAction_DebugActionDesc_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664226);
			DebugManager.NativeMethodInfoPtr_SampleAction_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664227);
			DebugManager.NativeMethodInfoPtr_UpdateAction_Private_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664228);
			DebugManager.NativeMethodInfoPtr_UpdateActions_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664229);
			DebugManager.NativeMethodInfoPtr_GetAction_Internal_Single_DebugAction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664230);
			DebugManager.NativeMethodInfoPtr_GetActionToggleDebugMenuWithTouch_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664231);
			DebugManager.NativeMethodInfoPtr_GetActionReleaseScrollTarget_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664232);
			DebugManager.NativeMethodInfoPtr_RegisterInputs_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664233);
			DebugManager.NativeMethodInfoPtr_get_instance_Public_Static_get_DebugManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664234);
			DebugManager.NativeMethodInfoPtr_UpdateReadOnlyCollection_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664235);
			DebugManager.NativeMethodInfoPtr_get_panels_Public_get_ReadOnlyCollection_1_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664236);
			DebugManager.NativeMethodInfoPtr_add_onDisplayRuntimeUIChanged_Public_add_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664237);
			DebugManager.NativeMethodInfoPtr_remove_onDisplayRuntimeUIChanged_Public_rem_Void_Action_1_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664238);
			DebugManager.NativeMethodInfoPtr_add_onSetDirty_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664239);
			DebugManager.NativeMethodInfoPtr_remove_onSetDirty_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664240);
			DebugManager.NativeMethodInfoPtr_add_resetData_Private_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664241);
			DebugManager.NativeMethodInfoPtr_remove_resetData_Private_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664242);
			DebugManager.NativeMethodInfoPtr_get_displayEditorUI_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664243);
			DebugManager.NativeMethodInfoPtr_ToggleEditorUI_Public_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664244);
			DebugManager.NativeMethodInfoPtr_get_enableRuntimeUI_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664245);
			DebugManager.NativeMethodInfoPtr_set_enableRuntimeUI_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664246);
			DebugManager.NativeMethodInfoPtr_get_displayRuntimeUI_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664247);
			DebugManager.NativeMethodInfoPtr_set_displayRuntimeUI_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664248);
			DebugManager.NativeMethodInfoPtr_get_displayPersistentRuntimeUI_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664249);
			DebugManager.NativeMethodInfoPtr_set_displayPersistentRuntimeUI_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664250);
			DebugManager.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664251);
			DebugManager.NativeMethodInfoPtr_RefreshEditor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664252);
			DebugManager.NativeMethodInfoPtr_Reset_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664253);
			DebugManager.NativeMethodInfoPtr_ReDrawOnScreenDebug_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664254);
			DebugManager.NativeMethodInfoPtr_RegisterData_Public_Void_IDebugData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664255);
			DebugManager.NativeMethodInfoPtr_UnregisterData_Public_Void_IDebugData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664256);
			DebugManager.NativeMethodInfoPtr_GetState_Public_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664257);
			DebugManager.NativeMethodInfoPtr_RegisterRootCanvas_Internal_Void_DebugUIHandlerCanvas_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664258);
			DebugManager.NativeMethodInfoPtr_ChangeSelection_Internal_Void_DebugUIHandlerWidget_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664259);
			DebugManager.NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664260);
			DebugManager.NativeMethodInfoPtr_EnsurePersistentCanvas_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664261);
			DebugManager.NativeMethodInfoPtr_TogglePersistent_Internal_Void_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664262);
			DebugManager.NativeMethodInfoPtr_OnPanelDirty_Private_Void_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664263);
			DebugManager.NativeMethodInfoPtr_RequestEditorWindowPanelIndex_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664264);
			DebugManager.NativeMethodInfoPtr_GetRequestedEditorWindowPanelIndex_Internal_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664265);
			DebugManager.NativeMethodInfoPtr_GetPanel_Public_Panel_String_Boolean_Int32_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664266);
			DebugManager.NativeMethodInfoPtr_RemovePanel_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664267);
			DebugManager.NativeMethodInfoPtr_RemovePanel_Public_Void_Panel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664268);
			DebugManager.NativeMethodInfoPtr_GetItem_Public_Widget_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664269);
			DebugManager.NativeMethodInfoPtr_GetItem_Private_Widget_String_IContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, 100664270);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public DebugManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000970 RID: 2416 RVA: 0x0002E170 File Offset: 0x0002C370
		// (set) Token: 0x06000971 RID: 2417 RVA: 0x0002E190 File Offset: 0x0002C390
		public unsafe static string kEnableDebugBtn1
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kEnableDebugBtn1, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kEnableDebugBtn1, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0002E1A8 File Offset: 0x0002C3A8
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0002E1C8 File Offset: 0x0002C3C8
		public unsafe static string kEnableDebugBtn2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kEnableDebugBtn2, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kEnableDebugBtn2, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0002E1E0 File Offset: 0x0002C3E0
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0002E200 File Offset: 0x0002C400
		public unsafe static string kDebugPreviousBtn
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kDebugPreviousBtn, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kDebugPreviousBtn, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0002E218 File Offset: 0x0002C418
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0002E238 File Offset: 0x0002C438
		public unsafe static string kDebugNextBtn
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kDebugNextBtn, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kDebugNextBtn, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x0002E250 File Offset: 0x0002C450
		// (set) Token: 0x06000979 RID: 2425 RVA: 0x0002E270 File Offset: 0x0002C470
		public unsafe static string kValidateBtn
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kValidateBtn, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kValidateBtn, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0002E288 File Offset: 0x0002C488
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0002E2A8 File Offset: 0x0002C4A8
		public unsafe static string kPersistentBtn
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kPersistentBtn, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kPersistentBtn, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0002E2C0 File Offset: 0x0002C4C0
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x0002E2E0 File Offset: 0x0002C4E0
		public unsafe static string kDPadVertical
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kDPadVertical, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kDPadVertical, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0002E2F8 File Offset: 0x0002C4F8
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0002E318 File Offset: 0x0002C518
		public unsafe static string kDPadHorizontal
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kDPadHorizontal, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kDPadHorizontal, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x0002E330 File Offset: 0x0002C530
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x0002E350 File Offset: 0x0002C550
		public unsafe static string kMultiplierBtn
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kMultiplierBtn, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kMultiplierBtn, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x0002E368 File Offset: 0x0002C568
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x0002E388 File Offset: 0x0002C588
		public unsafe static string kResetBtn
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kResetBtn, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kResetBtn, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x0002E3A0 File Offset: 0x0002C5A0
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x0002E3C0 File Offset: 0x0002C5C0
		public unsafe static string kEnableDebug
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_kEnableDebug, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_kEnableDebug, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x0002E3D8 File Offset: 0x0002C5D8
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x0002E40C File Offset: 0x0002C60C
		public unsafe Il2CppReferenceArray<DebugActionDesc> m_DebugActions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_DebugActions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DebugActionDesc>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_DebugActions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x0002E434 File Offset: 0x0002C634
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x0002E468 File Offset: 0x0002C668
		public unsafe Il2CppReferenceArray<DebugActionState> m_DebugActionStates
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_DebugActionStates);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<DebugActionState>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_DebugActionStates), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x0002E490 File Offset: 0x0002C690
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x0002E4BB File Offset: 0x0002C6BB
		public unsafe static Lazy<DebugManager> s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugManager.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Lazy<DebugManager>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugManager.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0002E4D0 File Offset: 0x0002C6D0
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x0002E504 File Offset: 0x0002C704
		public unsafe ReadOnlyCollection<DebugUI.Panel> m_ReadOnlyPanels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_ReadOnlyPanels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ReadOnlyCollection<DebugUI.Panel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_ReadOnlyPanels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x0002E52C File Offset: 0x0002C72C
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x0002E560 File Offset: 0x0002C760
		public unsafe List<DebugUI.Panel> m_Panels
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_Panels);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<DebugUI.Panel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_Panels), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x0002E588 File Offset: 0x0002C788
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x0002E5BC File Offset: 0x0002C7BC
		public unsafe Action<bool> onDisplayRuntimeUIChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_onDisplayRuntimeUIChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_onDisplayRuntimeUIChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x0002E5E4 File Offset: 0x0002C7E4
		// (set) Token: 0x06000993 RID: 2451 RVA: 0x0002E618 File Offset: 0x0002C818
		public unsafe Action onSetDirty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_onSetDirty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_onSetDirty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06000994 RID: 2452 RVA: 0x0002E640 File Offset: 0x0002C840
		// (set) Token: 0x06000995 RID: 2453 RVA: 0x0002E674 File Offset: 0x0002C874
		public unsafe Action resetData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_resetData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_resetData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06000996 RID: 2454 RVA: 0x0002E69C File Offset: 0x0002C89C
		// (set) Token: 0x06000997 RID: 2455 RVA: 0x0002E6C4 File Offset: 0x0002C8C4
		public unsafe bool refreshEditorRequested
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_refreshEditorRequested);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_refreshEditorRequested)) = value;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06000998 RID: 2456 RVA: 0x0002E6E8 File Offset: 0x0002C8E8
		// (set) Token: 0x06000999 RID: 2457 RVA: 0x0002E71C File Offset: 0x0002C91C
		public unsafe Nullable<int> m_RequestedPanelIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_RequestedPanelIndex);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Nullable<int>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_RequestedPanelIndex), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x0002E744 File Offset: 0x0002C944
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x0002E778 File Offset: 0x0002C978
		public unsafe GameObject m_Root
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_Root);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_Root), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x0002E7A0 File Offset: 0x0002C9A0
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x0002E7D4 File Offset: 0x0002C9D4
		public unsafe DebugUIHandlerCanvas m_RootUICanvas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_RootUICanvas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerCanvas>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_RootUICanvas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x0002E7FC File Offset: 0x0002C9FC
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x0002E830 File Offset: 0x0002CA30
		public unsafe GameObject m_PersistentRoot
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_PersistentRoot);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_PersistentRoot), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0002E858 File Offset: 0x0002CA58
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x0002E88C File Offset: 0x0002CA8C
		public unsafe DebugUIHandlerPersistentCanvas m_RootUIPersistentCanvas
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_RootUIPersistentCanvas);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerPersistentCanvas>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_RootUIPersistentCanvas), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x0002E8B4 File Offset: 0x0002CAB4
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x0002E8DC File Offset: 0x0002CADC
		public unsafe bool m_EditorOpen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_EditorOpen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_EditorOpen)) = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x0002E900 File Offset: 0x0002CB00
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x0002E928 File Offset: 0x0002CB28
		public unsafe bool m_EnableRuntimeUI
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_EnableRuntimeUI);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugManager.NativeFieldInfoPtr_m_EnableRuntimeUI)) = value;
			}
		}

		// Token: 0x040006C7 RID: 1735
		private static readonly IntPtr NativeFieldInfoPtr_kEnableDebugBtn1;

		// Token: 0x040006C8 RID: 1736
		private static readonly IntPtr NativeFieldInfoPtr_kEnableDebugBtn2;

		// Token: 0x040006C9 RID: 1737
		private static readonly IntPtr NativeFieldInfoPtr_kDebugPreviousBtn;

		// Token: 0x040006CA RID: 1738
		private static readonly IntPtr NativeFieldInfoPtr_kDebugNextBtn;

		// Token: 0x040006CB RID: 1739
		private static readonly IntPtr NativeFieldInfoPtr_kValidateBtn;

		// Token: 0x040006CC RID: 1740
		private static readonly IntPtr NativeFieldInfoPtr_kPersistentBtn;

		// Token: 0x040006CD RID: 1741
		private static readonly IntPtr NativeFieldInfoPtr_kDPadVertical;

		// Token: 0x040006CE RID: 1742
		private static readonly IntPtr NativeFieldInfoPtr_kDPadHorizontal;

		// Token: 0x040006CF RID: 1743
		private static readonly IntPtr NativeFieldInfoPtr_kMultiplierBtn;

		// Token: 0x040006D0 RID: 1744
		private static readonly IntPtr NativeFieldInfoPtr_kResetBtn;

		// Token: 0x040006D1 RID: 1745
		private static readonly IntPtr NativeFieldInfoPtr_kEnableDebug;

		// Token: 0x040006D2 RID: 1746
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugActions;

		// Token: 0x040006D3 RID: 1747
		private static readonly IntPtr NativeFieldInfoPtr_m_DebugActionStates;

		// Token: 0x040006D4 RID: 1748
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x040006D5 RID: 1749
		private static readonly IntPtr NativeFieldInfoPtr_m_ReadOnlyPanels;

		// Token: 0x040006D6 RID: 1750
		private static readonly IntPtr NativeFieldInfoPtr_m_Panels;

		// Token: 0x040006D7 RID: 1751
		private static readonly IntPtr NativeFieldInfoPtr_onDisplayRuntimeUIChanged;

		// Token: 0x040006D8 RID: 1752
		private static readonly IntPtr NativeFieldInfoPtr_onSetDirty;

		// Token: 0x040006D9 RID: 1753
		private static readonly IntPtr NativeFieldInfoPtr_resetData;

		// Token: 0x040006DA RID: 1754
		private static readonly IntPtr NativeFieldInfoPtr_refreshEditorRequested;

		// Token: 0x040006DB RID: 1755
		private static readonly IntPtr NativeFieldInfoPtr_m_RequestedPanelIndex;

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeFieldInfoPtr_m_Root;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeFieldInfoPtr_m_RootUICanvas;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeFieldInfoPtr_m_PersistentRoot;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeFieldInfoPtr_m_RootUIPersistentCanvas;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeFieldInfoPtr_m_EditorOpen;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeFieldInfoPtr_m_EnableRuntimeUI;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeMethodInfoPtr_RegisterActions_Private_Void_0;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeMethodInfoPtr_EnableInputActions_Internal_Void_0;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeMethodInfoPtr_AddAction_Private_Void_DebugAction_DebugActionDesc_0;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeMethodInfoPtr_SampleAction_Private_Void_Int32_0;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAction_Private_Void_Int32_0;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeMethodInfoPtr_UpdateActions_Internal_Void_0;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeMethodInfoPtr_GetAction_Internal_Single_DebugAction_0;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeMethodInfoPtr_GetActionToggleDebugMenuWithTouch_Internal_Boolean_0;

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeMethodInfoPtr_GetActionReleaseScrollTarget_Internal_Boolean_0;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeMethodInfoPtr_RegisterInputs_Private_Void_0;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeMethodInfoPtr_get_instance_Public_Static_get_DebugManager_0;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeMethodInfoPtr_UpdateReadOnlyCollection_Private_Void_0;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeMethodInfoPtr_get_panels_Public_get_ReadOnlyCollection_1_Panel_0;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeMethodInfoPtr_add_onDisplayRuntimeUIChanged_Public_add_Void_Action_1_Boolean_0;

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeMethodInfoPtr_remove_onDisplayRuntimeUIChanged_Public_rem_Void_Action_1_Boolean_0;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeMethodInfoPtr_add_onSetDirty_Public_add_Void_Action_0;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeMethodInfoPtr_remove_onSetDirty_Public_rem_Void_Action_0;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeMethodInfoPtr_add_resetData_Private_add_Void_Action_0;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeMethodInfoPtr_remove_resetData_Private_rem_Void_Action_0;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeMethodInfoPtr_get_displayEditorUI_Public_get_Boolean_0;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeMethodInfoPtr_ToggleEditorUI_Public_Void_Boolean_0;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeMethodInfoPtr_get_enableRuntimeUI_Public_get_Boolean_0;

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeMethodInfoPtr_set_enableRuntimeUI_Public_set_Void_Boolean_0;

		// Token: 0x040006F9 RID: 1785
		private static readonly IntPtr NativeMethodInfoPtr_get_displayRuntimeUI_Public_get_Boolean_0;

		// Token: 0x040006FA RID: 1786
		private static readonly IntPtr NativeMethodInfoPtr_set_displayRuntimeUI_Public_set_Void_Boolean_0;

		// Token: 0x040006FB RID: 1787
		private static readonly IntPtr NativeMethodInfoPtr_get_displayPersistentRuntimeUI_Public_get_Boolean_0;

		// Token: 0x040006FC RID: 1788
		private static readonly IntPtr NativeMethodInfoPtr_set_displayPersistentRuntimeUI_Public_set_Void_Boolean_0;

		// Token: 0x040006FD RID: 1789
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040006FE RID: 1790
		private static readonly IntPtr NativeMethodInfoPtr_RefreshEditor_Public_Void_0;

		// Token: 0x040006FF RID: 1791
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Public_Void_0;

		// Token: 0x04000700 RID: 1792
		private static readonly IntPtr NativeMethodInfoPtr_ReDrawOnScreenDebug_Public_Void_0;

		// Token: 0x04000701 RID: 1793
		private static readonly IntPtr NativeMethodInfoPtr_RegisterData_Public_Void_IDebugData_0;

		// Token: 0x04000702 RID: 1794
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterData_Public_Void_IDebugData_0;

		// Token: 0x04000703 RID: 1795
		private static readonly IntPtr NativeMethodInfoPtr_GetState_Public_Int32_0;

		// Token: 0x04000704 RID: 1796
		private static readonly IntPtr NativeMethodInfoPtr_RegisterRootCanvas_Internal_Void_DebugUIHandlerCanvas_0;

		// Token: 0x04000705 RID: 1797
		private static readonly IntPtr NativeMethodInfoPtr_ChangeSelection_Internal_Void_DebugUIHandlerWidget_Boolean_0;

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeMethodInfoPtr_SetScrollTarget_Internal_Void_DebugUIHandlerWidget_0;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeMethodInfoPtr_EnsurePersistentCanvas_Private_Void_0;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeMethodInfoPtr_TogglePersistent_Internal_Void_Widget_0;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeMethodInfoPtr_OnPanelDirty_Private_Void_Panel_0;

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeMethodInfoPtr_RequestEditorWindowPanelIndex_Public_Void_Int32_0;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeMethodInfoPtr_GetRequestedEditorWindowPanelIndex_Internal_Nullable_1_Int32_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr_GetPanel_Public_Panel_String_Boolean_Int32_Boolean_0;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeMethodInfoPtr_RemovePanel_Public_Void_String_0;

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr_RemovePanel_Public_Void_Panel_0;

		// Token: 0x0400070F RID: 1807
		private static readonly IntPtr NativeMethodInfoPtr_GetItem_Public_Widget_String_0;

		// Token: 0x04000710 RID: 1808
		private static readonly IntPtr NativeMethodInfoPtr_GetItem_Private_Widget_String_IContainer_0;

		// Token: 0x020000C8 RID: 200
		[ObfuscatedName("UnityEngine.Rendering.DebugManager/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique : Object
		{
			// Token: 0x060009A6 RID: 2470 RVA: 0x0002E94C File Offset: 0x0002CB4C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009A7 RID: 2471 RVA: 0x0002E998 File Offset: 0x0002CB98
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__60_0(bool <p0>)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref <p0>;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeMethodInfoPtr___ctor_b__60_0_Internal_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060009A8 RID: 2472 RVA: 0x0002E9EC File Offset: 0x0002CBEC
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __ctor_b__60_1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeMethodInfoPtr___ctor_b__60_1_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060009A9 RID: 2473 RVA: 0x0002EA30 File Offset: 0x0002CC30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 929174, XrefRangeEnd = 929178, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe DebugManager __cctor_b__80_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeMethodInfoPtr___cctor_b__80_0_Internal_DebugManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DebugManager>(intPtr3) : null;
			}

			// Token: 0x060009AA RID: 2474 RVA: 0x0002EA88 File Offset: 0x0002CC88
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique()
			{
				Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugManager>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr);
				DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr, "<>9");
				DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9__60_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr, "<>9__60_0");
				DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9__60_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr, "<>9__60_1");
				DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr, 100664273);
				DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeMethodInfoPtr___ctor_b__60_0_Internal_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr, 100664274);
				DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeMethodInfoPtr___ctor_b__60_1_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr, 100664275);
				DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeMethodInfoPtr___cctor_b__80_0_Internal_DebugManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>.NativeClassPtr, 100664276);
			}

			// Token: 0x060009AB RID: 2475 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002A9 RID: 681
			// (get) Token: 0x060009AC RID: 2476 RVA: 0x0002EB40 File Offset: 0x0002CD40
			// (set) Token: 0x060009AD RID: 2477 RVA: 0x0002EB6B File Offset: 0x0002CD6B
			public unsafe static DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002AA RID: 682
			// (get) Token: 0x060009AE RID: 2478 RVA: 0x0002EB80 File Offset: 0x0002CD80
			// (set) Token: 0x060009AF RID: 2479 RVA: 0x0002EBAB File Offset: 0x0002CDAB
			public unsafe static Action<bool> __9__60_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9__60_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9__60_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002AB RID: 683
			// (get) Token: 0x060009B0 RID: 2480 RVA: 0x0002EBC0 File Offset: 0x0002CDC0
			// (set) Token: 0x060009B1 RID: 2481 RVA: 0x0002EBEB File Offset: 0x0002CDEB
			public unsafe static Action __9__60_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9__60_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DebugManager.ObjectCompilerGeneratedNPrivateSealedObAc1BoAcUnique.NativeFieldInfoPtr___9__60_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000711 RID: 1809
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000712 RID: 1810
			private static readonly IntPtr NativeFieldInfoPtr___9__60_0;

			// Token: 0x04000713 RID: 1811
			private static readonly IntPtr NativeFieldInfoPtr___9__60_1;

			// Token: 0x04000714 RID: 1812
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000715 RID: 1813
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__60_0_Internal_Void_Boolean_0;

			// Token: 0x04000716 RID: 1814
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__60_1_Internal_Void_0;

			// Token: 0x04000717 RID: 1815
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__80_0_Internal_DebugManager_0;
		}
	}
}
