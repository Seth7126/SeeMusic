using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;

namespace UnityEngine.Rendering
{
	// Token: 0x020000F1 RID: 241
	public class DebugUpdater : MonoBehaviour
	{
		// Token: 0x06000B65 RID: 2917 RVA: 0x00036398 File Offset: 0x00034598
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RuntimeInit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_RuntimeInit_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B66 RID: 2918 RVA: 0x000363CC File Offset: 0x000345CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 930815, RefRangeEnd = 930816, XrefRangeStart = 930794, XrefRangeEnd = 930815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetEnabled(bool enabled)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_SetEnabled_Internal_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B67 RID: 2919 RVA: 0x00036414 File Offset: 0x00034614
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930816, XrefRangeEnd = 930845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void EnableRuntime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_EnableRuntime_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x00036448 File Offset: 0x00034648
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930845, XrefRangeEnd = 930866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableRuntime()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_DisableRuntime_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x0003647C File Offset: 0x0003467C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 930874, RefRangeEnd = 930875, XrefRangeStart = 930866, XrefRangeEnd = 930874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void HandleInternalEventSystemComponents(bool uiEnabled)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref uiEnabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_HandleInternalEventSystemComponents_Internal_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x000364C4 File Offset: 0x000346C4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 930920, RefRangeEnd = 930921, XrefRangeStart = 930875, XrefRangeEnd = 930920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void EnsureExactlyOneEventSystem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_EnsureExactlyOneEventSystem_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00036508 File Offset: 0x00034708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930921, XrefRangeEnd = 930926, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator DoAfterInputModuleUpdated(Action action)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(action);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_DoAfterInputModuleUpdated_Private_IEnumerator_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00036578 File Offset: 0x00034778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930926, XrefRangeEnd = 930946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CheckInputModuleExists()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_CheckInputModuleExists_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000365BC File Offset: 0x000347BC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930946, XrefRangeEnd = 930955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CreateDebugEventSystem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_CreateDebugEventSystem_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x00036600 File Offset: 0x00034800
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 930970, RefRangeEnd = 930973, XrefRangeStart = 930955, XrefRangeEnd = 930970, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DestroyDebugEventSystem()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_DestroyDebugEventSystem_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x00036644 File Offset: 0x00034844
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930973, XrefRangeEnd = 931007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_Update_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x00036688 File Offset: 0x00034888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 931007, XrefRangeEnd = 931011, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEnumerator RefreshRuntimeUINextFrame()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr_RefreshRuntimeUINextFrame_Private_Static_IEnumerator_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x000366D0 File Offset: 0x000348D0
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUpdater()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0003671C File Offset: 0x0003491C
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUpdater()
		{
			Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "DebugUpdater");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr);
			DebugUpdater.NativeFieldInfoPtr_s_Instance = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, "s_Instance");
			DebugUpdater.NativeFieldInfoPtr_m_Orientation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, "m_Orientation");
			DebugUpdater.NativeFieldInfoPtr_m_RuntimeUiWasVisibleLastFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, "m_RuntimeUiWasVisibleLastFrame");
			DebugUpdater.NativeMethodInfoPtr_RuntimeInit_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664451);
			DebugUpdater.NativeMethodInfoPtr_SetEnabled_Internal_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664452);
			DebugUpdater.NativeMethodInfoPtr_EnableRuntime_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664453);
			DebugUpdater.NativeMethodInfoPtr_DisableRuntime_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664454);
			DebugUpdater.NativeMethodInfoPtr_HandleInternalEventSystemComponents_Internal_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664455);
			DebugUpdater.NativeMethodInfoPtr_EnsureExactlyOneEventSystem_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664456);
			DebugUpdater.NativeMethodInfoPtr_DoAfterInputModuleUpdated_Private_IEnumerator_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664457);
			DebugUpdater.NativeMethodInfoPtr_CheckInputModuleExists_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664458);
			DebugUpdater.NativeMethodInfoPtr_CreateDebugEventSystem_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664459);
			DebugUpdater.NativeMethodInfoPtr_DestroyDebugEventSystem_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664460);
			DebugUpdater.NativeMethodInfoPtr_Update_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664461);
			DebugUpdater.NativeMethodInfoPtr_RefreshRuntimeUINextFrame_Private_Static_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664462);
			DebugUpdater.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, 100664463);
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x000022B8 File Offset: 0x000004B8
		public DebugUpdater(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x0003688C File Offset: 0x00034A8C
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x000368B7 File Offset: 0x00034AB7
		public unsafe static DebugUpdater s_Instance
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DebugUpdater.NativeFieldInfoPtr_s_Instance, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUpdater>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugUpdater.NativeFieldInfoPtr_s_Instance, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000368CC File Offset: 0x00034ACC
		// (set) Token: 0x06000B77 RID: 2935 RVA: 0x000368F4 File Offset: 0x00034AF4
		public unsafe ScreenOrientation m_Orientation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater.NativeFieldInfoPtr_m_Orientation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater.NativeFieldInfoPtr_m_Orientation)) = value;
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x00036918 File Offset: 0x00034B18
		// (set) Token: 0x06000B79 RID: 2937 RVA: 0x00036940 File Offset: 0x00034B40
		public unsafe bool m_RuntimeUiWasVisibleLastFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater.NativeFieldInfoPtr_m_RuntimeUiWasVisibleLastFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater.NativeFieldInfoPtr_m_RuntimeUiWasVisibleLastFrame)) = value;
			}
		}

		// Token: 0x0400082E RID: 2094
		private static readonly IntPtr NativeFieldInfoPtr_s_Instance;

		// Token: 0x0400082F RID: 2095
		private static readonly IntPtr NativeFieldInfoPtr_m_Orientation;

		// Token: 0x04000830 RID: 2096
		private static readonly IntPtr NativeFieldInfoPtr_m_RuntimeUiWasVisibleLastFrame;

		// Token: 0x04000831 RID: 2097
		private static readonly IntPtr NativeMethodInfoPtr_RuntimeInit_Private_Static_Void_0;

		// Token: 0x04000832 RID: 2098
		private static readonly IntPtr NativeMethodInfoPtr_SetEnabled_Internal_Static_Void_Boolean_0;

		// Token: 0x04000833 RID: 2099
		private static readonly IntPtr NativeMethodInfoPtr_EnableRuntime_Private_Static_Void_0;

		// Token: 0x04000834 RID: 2100
		private static readonly IntPtr NativeMethodInfoPtr_DisableRuntime_Private_Static_Void_0;

		// Token: 0x04000835 RID: 2101
		private static readonly IntPtr NativeMethodInfoPtr_HandleInternalEventSystemComponents_Internal_Static_Void_Boolean_0;

		// Token: 0x04000836 RID: 2102
		private static readonly IntPtr NativeMethodInfoPtr_EnsureExactlyOneEventSystem_Private_Void_0;

		// Token: 0x04000837 RID: 2103
		private static readonly IntPtr NativeMethodInfoPtr_DoAfterInputModuleUpdated_Private_IEnumerator_Action_0;

		// Token: 0x04000838 RID: 2104
		private static readonly IntPtr NativeMethodInfoPtr_CheckInputModuleExists_Private_Void_0;

		// Token: 0x04000839 RID: 2105
		private static readonly IntPtr NativeMethodInfoPtr_CreateDebugEventSystem_Private_Void_0;

		// Token: 0x0400083A RID: 2106
		private static readonly IntPtr NativeMethodInfoPtr_DestroyDebugEventSystem_Private_Void_0;

		// Token: 0x0400083B RID: 2107
		private static readonly IntPtr NativeMethodInfoPtr_Update_Private_Void_0;

		// Token: 0x0400083C RID: 2108
		private static readonly IntPtr NativeMethodInfoPtr_RefreshRuntimeUINextFrame_Private_Static_IEnumerator_0;

		// Token: 0x0400083D RID: 2109
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020000F2 RID: 242
		[ObfuscatedName("UnityEngine.Rendering.DebugUpdater/<DoAfterInputModuleUpdated>d__9")]
		public sealed class _DoAfterInputModuleUpdated_d__9 : Object
		{
			// Token: 0x06000B7A RID: 2938 RVA: 0x00036964 File Offset: 0x00034B64
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _DoAfterInputModuleUpdated_d__9(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B7B RID: 2939 RVA: 0x000369C4 File Offset: 0x00034BC4
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B7C RID: 2940 RVA: 0x00036A08 File Offset: 0x00034C08
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930779, XrefRangeEnd = 930780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700033F RID: 831
			// (get) Token: 0x06000B7D RID: 2941 RVA: 0x00036A58 File Offset: 0x00034C58
			public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B7E RID: 2942 RVA: 0x00036AB0 File Offset: 0x00034CB0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930780, XrefRangeEnd = 930786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000340 RID: 832
			// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00036AF4 File Offset: 0x00034CF4
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B80 RID: 2944 RVA: 0x00036B4C File Offset: 0x00034D4C
			// Note: this type is marked as 'beforefieldinit'.
			static _DoAfterInputModuleUpdated_d__9()
			{
				Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, "<DoAfterInputModuleUpdated>d__9");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr);
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, "<>1__state");
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, "<>2__current");
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_action = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, "action");
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, 100664464);
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, 100664465);
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, 100664466);
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, 100664467);
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, 100664468);
				DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._DoAfterInputModuleUpdated_d__9>.NativeClassPtr, 100664469);
			}

			// Token: 0x06000B81 RID: 2945 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public _DoAfterInputModuleUpdated_d__9(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700033C RID: 828
			// (get) Token: 0x06000B82 RID: 2946 RVA: 0x00036C2C File Offset: 0x00034E2C
			// (set) Token: 0x06000B83 RID: 2947 RVA: 0x00036C54 File Offset: 0x00034E54
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700033D RID: 829
			// (get) Token: 0x06000B84 RID: 2948 RVA: 0x00036C78 File Offset: 0x00034E78
			// (set) Token: 0x06000B85 RID: 2949 RVA: 0x00036CAC File Offset: 0x00034EAC
			public unsafe Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700033E RID: 830
			// (get) Token: 0x06000B86 RID: 2950 RVA: 0x00036CD4 File Offset: 0x00034ED4
			// (set) Token: 0x06000B87 RID: 2951 RVA: 0x00036D08 File Offset: 0x00034F08
			public unsafe Action action
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_action);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._DoAfterInputModuleUpdated_d__9.NativeFieldInfoPtr_action), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400083E RID: 2110
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x0400083F RID: 2111
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000840 RID: 2112
			private static readonly IntPtr NativeFieldInfoPtr_action;

			// Token: 0x04000841 RID: 2113
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000842 RID: 2114
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000843 RID: 2115
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000844 RID: 2116
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000845 RID: 2117
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000846 RID: 2118
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}

		// Token: 0x020000F3 RID: 243
		[ObfuscatedName("UnityEngine.Rendering.DebugUpdater/<RefreshRuntimeUINextFrame>d__14")]
		public sealed class _RefreshRuntimeUINextFrame_d__14 : Object
		{
			// Token: 0x06000B88 RID: 2952 RVA: 0x00036D30 File Offset: 0x00034F30
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _RefreshRuntimeUINextFrame_d__14(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000B89 RID: 2953 RVA: 0x00036D90 File Offset: 0x00034F90
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000B8A RID: 2954 RVA: 0x00036DD4 File Offset: 0x00034FD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930786, XrefRangeEnd = 930788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x17000343 RID: 835
			// (get) Token: 0x06000B8B RID: 2955 RVA: 0x00036E24 File Offset: 0x00035024
			public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B8C RID: 2956 RVA: 0x00036E7C File Offset: 0x0003507C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 930788, XrefRangeEnd = 930794, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000344 RID: 836
			// (get) Token: 0x06000B8D RID: 2957 RVA: 0x00036EC0 File Offset: 0x000350C0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000B8E RID: 2958 RVA: 0x00036F18 File Offset: 0x00035118
			// Note: this type is marked as 'beforefieldinit'.
			static _RefreshRuntimeUINextFrame_d__14()
			{
				Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUpdater>.NativeClassPtr, "<RefreshRuntimeUINextFrame>d__14");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr);
				DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr, "<>1__state");
				DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr, "<>2__current");
				DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr, 100664470);
				DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr, 100664471);
				DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr, 100664472);
				DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr, 100664473);
				DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr, 100664474);
				DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUpdater._RefreshRuntimeUINextFrame_d__14>.NativeClassPtr, 100664475);
			}

			// Token: 0x06000B8F RID: 2959 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public _RefreshRuntimeUINextFrame_d__14(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000341 RID: 833
			// (get) Token: 0x06000B90 RID: 2960 RVA: 0x00036FE4 File Offset: 0x000351E4
			// (set) Token: 0x06000B91 RID: 2961 RVA: 0x0003700C File Offset: 0x0003520C
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x17000342 RID: 834
			// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00037030 File Offset: 0x00035230
			// (set) Token: 0x06000B93 RID: 2963 RVA: 0x00037064 File Offset: 0x00035264
			public unsafe Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUpdater._RefreshRuntimeUINextFrame_d__14.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000847 RID: 2119
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000848 RID: 2120
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000849 RID: 2121
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x0400084A RID: 2122
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400084B RID: 2123
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x0400084C RID: 2124
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x0400084D RID: 2125
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x0400084E RID: 2126
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
