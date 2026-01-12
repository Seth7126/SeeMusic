using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200003C RID: 60
	public class VFXPropertyBinder : MonoBehaviour
	{
		// Token: 0x06000404 RID: 1028 RVA: 0x000129CC File Offset: 0x00010BCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139845, XrefRangeEnd = 1139846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_OnEnable_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x00012A10 File Offset: 0x00010C10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00012A54 File Offset: 0x00010C54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1139850, RefRangeEnd = 1139851, XrefRangeStart = 1139846, XrefRangeEnd = 1139850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SafeDestroy(Object toDelete)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toDelete);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_SafeDestroy_Private_Static_Void_Object_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00012AA0 File Offset: 0x00010CA0
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1139870, RefRangeEnd = 1139873, XrefRangeStart = 1139851, XrefRangeEnd = 1139870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reload()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_Reload_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00012AE4 File Offset: 0x00010CE4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139873, XrefRangeEnd = 1139875, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_Reset_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00012B28 File Offset: 0x00010D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139875, XrefRangeEnd = 1139899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LateUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_LateUpdate_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00012B6C File Offset: 0x00010D6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139899, XrefRangeEnd = 1139901, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T AddPropertyBinder<T>() where T : VFXBinderBase
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.MethodInfoStoreGeneric_AddPropertyBinder_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00012BBC File Offset: 0x00010DBC
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 894616, RefRangeEnd = 894627, XrefRangeStart = 894616, XrefRangeEnd = 894627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe T AddParameterBinder<T>() where T : VFXBinderBase
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.MethodInfoStoreGeneric_AddParameterBinder_Public_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x00012C0C File Offset: 0x00010E0C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1139909, RefRangeEnd = 1139911, XrefRangeStart = 1139901, XrefRangeEnd = 1139909, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearPropertyBinders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_ClearPropertyBinders_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x00012C50 File Offset: 0x00010E50
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139911, XrefRangeEnd = 1139912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearParameterBinders()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_ClearParameterBinders_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00012C94 File Offset: 0x00010E94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139912, XrefRangeEnd = 1139922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemovePropertyBinder(VFXBinderBase binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_RemovePropertyBinder_Public_Void_VFXBinderBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600040F RID: 1039 RVA: 0x00012CF0 File Offset: 0x00010EF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveParameterBinder(VFXBinderBase binder)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(binder);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr_RemoveParameterBinder_Public_Void_VFXBinderBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x00012D4C File Offset: 0x00010F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139922, XrefRangeEnd = 1139929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemovePropertyBinders<T>() where T : VFXBinderBase
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.MethodInfoStoreGeneric_RemovePropertyBinders_Public_Void_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000411 RID: 1041 RVA: 0x00012D90 File Offset: 0x00010F90
		[CallerCount(0)]
		public unsafe void RemoveParameterBinders<T>() where T : VFXBinderBase
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.MethodInfoStoreGeneric_RemoveParameterBinders_Public_Void_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x00012DD4 File Offset: 0x00010FD4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<T> GetPropertyBinders<T>() where T : VFXBinderBase
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.MethodInfoStoreGeneric_GetPropertyBinders_Public_IEnumerable_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x00012E2C File Offset: 0x0001102C
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 894616, RefRangeEnd = 894627, XrefRangeStart = 894616, XrefRangeEnd = 894627, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerable<T> GetParameterBinders<T>() where T : VFXBinderBase
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.MethodInfoStoreGeneric_GetParameterBinders_Public_IEnumerable_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerable<T>>(intPtr3) : null;
		}

		// Token: 0x06000414 RID: 1044 RVA: 0x00012E84 File Offset: 0x00011084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139929, XrefRangeEnd = 1139938, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXPropertyBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x00012ED0 File Offset: 0x000110D0
		// Note: this type is marked as 'beforefieldinit'.
		static VFXPropertyBinder()
		{
			Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXPropertyBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr);
			VFXPropertyBinder.NativeFieldInfoPtr_m_ExecuteInEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, "m_ExecuteInEditor");
			VFXPropertyBinder.NativeFieldInfoPtr_m_Bindings = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, "m_Bindings");
			VFXPropertyBinder.NativeFieldInfoPtr_m_VisualEffect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, "m_VisualEffect");
			VFXPropertyBinder.NativeMethodInfoPtr_OnEnable_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663628);
			VFXPropertyBinder.NativeMethodInfoPtr_OnValidate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663629);
			VFXPropertyBinder.NativeMethodInfoPtr_SafeDestroy_Private_Static_Void_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663630);
			VFXPropertyBinder.NativeMethodInfoPtr_Reload_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663631);
			VFXPropertyBinder.NativeMethodInfoPtr_Reset_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663632);
			VFXPropertyBinder.NativeMethodInfoPtr_LateUpdate_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663633);
			VFXPropertyBinder.NativeMethodInfoPtr_AddPropertyBinder_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663634);
			VFXPropertyBinder.NativeMethodInfoPtr_AddParameterBinder_Public_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663635);
			VFXPropertyBinder.NativeMethodInfoPtr_ClearPropertyBinders_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663636);
			VFXPropertyBinder.NativeMethodInfoPtr_ClearParameterBinders_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663637);
			VFXPropertyBinder.NativeMethodInfoPtr_RemovePropertyBinder_Public_Void_VFXBinderBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663638);
			VFXPropertyBinder.NativeMethodInfoPtr_RemoveParameterBinder_Public_Void_VFXBinderBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663639);
			VFXPropertyBinder.NativeMethodInfoPtr_RemovePropertyBinders_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663640);
			VFXPropertyBinder.NativeMethodInfoPtr_RemoveParameterBinders_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663641);
			VFXPropertyBinder.NativeMethodInfoPtr_GetPropertyBinders_Public_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663642);
			VFXPropertyBinder.NativeMethodInfoPtr_GetParameterBinders_Public_IEnumerable_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663643);
			VFXPropertyBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, 100663644);
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x00009904 File Offset: 0x00007B04
		public VFXPropertyBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000417 RID: 1047 RVA: 0x00013090 File Offset: 0x00011290
		// (set) Token: 0x06000418 RID: 1048 RVA: 0x000130B8 File Offset: 0x000112B8
		public unsafe bool m_ExecuteInEditor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder.NativeFieldInfoPtr_m_ExecuteInEditor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder.NativeFieldInfoPtr_m_ExecuteInEditor)) = value;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000419 RID: 1049 RVA: 0x000130DC File Offset: 0x000112DC
		// (set) Token: 0x0600041A RID: 1050 RVA: 0x00013110 File Offset: 0x00011310
		public unsafe List<VFXBinderBase> m_Bindings
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder.NativeFieldInfoPtr_m_Bindings);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VFXBinderBase>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder.NativeFieldInfoPtr_m_Bindings), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x0600041B RID: 1051 RVA: 0x00013138 File Offset: 0x00011338
		// (set) Token: 0x0600041C RID: 1052 RVA: 0x0001316C File Offset: 0x0001136C
		public unsafe VisualEffect m_VisualEffect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder.NativeFieldInfoPtr_m_VisualEffect);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualEffect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder.NativeFieldInfoPtr_m_VisualEffect), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeFieldInfoPtr_m_ExecuteInEditor;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeFieldInfoPtr_m_Bindings;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeFieldInfoPtr_m_VisualEffect;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Private_Void_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_OnValidate_Private_Void_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_SafeDestroy_Private_Static_Void_Object_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_Reload_Private_Void_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Private_Void_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_LateUpdate_Private_Void_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_AddPropertyBinder_Public_T_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_AddParameterBinder_Public_T_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_ClearPropertyBinders_Public_Void_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_ClearParameterBinders_Public_Void_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_RemovePropertyBinder_Public_Void_VFXBinderBase_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_RemoveParameterBinder_Public_Void_VFXBinderBase_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_RemovePropertyBinders_Public_Void_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_RemoveParameterBinders_Public_Void_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_GetPropertyBinders_Public_IEnumerable_1_T_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_GetParameterBinders_Public_IEnumerable_1_T_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200003D RID: 61
		[ObfuscatedName("UnityEngine.VFX.Utility.VFXPropertyBinder/<GetPropertyBinders>d__17`1")]
		public sealed class _GetPropertyBinders_d__17<T> : Object where T : VFXBinderBase
		{
			// Token: 0x0600041D RID: 1053 RVA: 0x00013194 File Offset: 0x00011394
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _GetPropertyBinders_d__17(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x0600041E RID: 1054 RVA: 0x000131F4 File Offset: 0x000113F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600041F RID: 1055 RVA: 0x00013238 File Offset: 0x00011438
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139811, XrefRangeEnd = 1139835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000420 RID: 1056 RVA: 0x00013288 File Offset: 0x00011488
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139835, XrefRangeEnd = 1139838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void __m__Finally1()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr___m__Finally1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700015F RID: 351
			// (get) Token: 0x06000421 RID: 1057 RVA: 0x000132CC File Offset: 0x000114CC
			public unsafe T System.Collections.Generic.IEnumerator<T>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, false, true);
				}
			}

			// Token: 0x06000422 RID: 1058 RVA: 0x0001331C File Offset: 0x0001151C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139838, XrefRangeEnd = 1139844, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x17000160 RID: 352
			// (get) Token: 0x06000423 RID: 1059 RVA: 0x00013360 File Offset: 0x00011560
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06000424 RID: 1060 RVA: 0x000133B8 File Offset: 0x000115B8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139844, XrefRangeEnd = 1139845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IEnumerator<T> System_Collections_Generic_IEnumerable_T__GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<T>>(intPtr3) : null;
			}

			// Token: 0x06000425 RID: 1061 RVA: 0x00013410 File Offset: 0x00011610
			[CallerCount(0)]
			public unsafe IEnumerator System_Collections_IEnumerable_GetEnumerator()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
			}

			// Token: 0x06000426 RID: 1062 RVA: 0x00013468 File Offset: 0x00011668
			// Note: this type is marked as 'beforefieldinit'.
			static _GetPropertyBinders_d__17()
			{
				Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr = IL2CPP.il2cpp_class_from_type(Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr, "<GetPropertyBinders>d__17`1"))).MakeGenericType(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) })).TypeHandle.value);
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, "<>1__state");
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_T_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, "<>2__current");
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_Int32_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, "<>l__initialThreadId");
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Public_VFXPropertyBinder_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, "<>4__this");
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr___7__wrap1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, "<>7__wrap1");
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663645);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663646);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663647);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr___m__Finally1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663648);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663649);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663650);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663651);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663652);
				VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXPropertyBinder._GetPropertyBinders_d__17<T>>.NativeClassPtr, 100663653);
			}

			// Token: 0x06000427 RID: 1063 RVA: 0x0000300B File Offset: 0x0000120B
			public _GetPropertyBinders_d__17(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700015A RID: 346
			// (get) Token: 0x06000428 RID: 1064 RVA: 0x000135E8 File Offset: 0x000117E8
			// (set) Token: 0x06000429 RID: 1065 RVA: 0x00013610 File Offset: 0x00011810
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700015B RID: 347
			// (get) Token: 0x0600042A RID: 1066 RVA: 0x00013634 File Offset: 0x00011834
			// (set) Token: 0x0600042B RID: 1067 RVA: 0x00013660 File Offset: 0x00011860
			public unsafe T field_Private_T_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_T_0);
					return IL2CPP.PointerToValueGeneric<T>(intPtr, true, false);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr intPtr2 = intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_T_0);
					Type typeFromHandle = typeof(T);
					if (!typeFromHandle.IsValueType)
					{
						if (!string.Equals(typeFromHandle.FullName, "System.String"))
						{
							IntPtr intPtr4;
							IntPtr intPtr3 = (intPtr4 = IL2CPP.Il2CppObjectBaseToPtr(value as Il2CppObjectBase));
							if (intPtr3 != 0)
							{
								intPtr4 = intPtr3;
								if (IL2CPP.il2cpp_class_is_valuetype(IL2CPP.il2cpp_object_get_class(intPtr3)))
								{
									IntPtr intPtr5 = intPtr3;
									cpblk(intPtr2, IL2CPP.il2cpp_object_unbox(intPtr3), IL2CPP.il2cpp_class_value_size(IL2CPP.il2cpp_object_get_class(intPtr5), (UIntPtr)0));
									return;
								}
							}
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, intPtr4);
						}
						else
						{
							IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr2, IL2CPP.ManagedStringToIl2Cpp(value as string));
						}
					}
					else
					{
						*intPtr2 = value;
					}
				}
			}

			// Token: 0x1700015C RID: 348
			// (get) Token: 0x0600042C RID: 1068 RVA: 0x0001371C File Offset: 0x0001191C
			// (set) Token: 0x0600042D RID: 1069 RVA: 0x00013744 File Offset: 0x00011944
			public unsafe int field_Private_Int32_1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_Int32_1);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Private_Int32_1)) = value;
				}
			}

			// Token: 0x1700015D RID: 349
			// (get) Token: 0x0600042E RID: 1070 RVA: 0x00013768 File Offset: 0x00011968
			// (set) Token: 0x0600042F RID: 1071 RVA: 0x0001379C File Offset: 0x0001199C
			public unsafe VFXPropertyBinder field_Public_VFXPropertyBinder_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Public_VFXPropertyBinder_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VFXPropertyBinder>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr_field_Public_VFXPropertyBinder_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700015E RID: 350
			// (get) Token: 0x06000430 RID: 1072 RVA: 0x000137C4 File Offset: 0x000119C4
			// (set) Token: 0x06000431 RID: 1073 RVA: 0x000137F8 File Offset: 0x000119F8
			public unsafe List<VFXBinderBase>.Enumerator __7__wrap1
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr___7__wrap1);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<VFXBinderBase>.Enumerator>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXPropertyBinder._GetPropertyBinders_d__17<T>.NativeFieldInfoPtr___7__wrap1), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040002B2 RID: 690
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x040002B3 RID: 691
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_T_0;

			// Token: 0x040002B4 RID: 692
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_1;

			// Token: 0x040002B5 RID: 693
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_VFXPropertyBinder_0;

			// Token: 0x040002B6 RID: 694
			private static readonly IntPtr NativeFieldInfoPtr___7__wrap1;

			// Token: 0x040002B7 RID: 695
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x040002B8 RID: 696
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002B9 RID: 697
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x040002BA RID: 698
			private static readonly IntPtr NativeMethodInfoPtr___m__Finally1_Private_Void_0;

			// Token: 0x040002BB RID: 699
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_T__get_Current_Private_Virtual_Final_New_get_T_0;

			// Token: 0x040002BC RID: 700
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x040002BD RID: 701
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x040002BE RID: 702
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerable_T__GetEnumerator_Private_Virtual_Final_New_IEnumerator_1_T_0;

			// Token: 0x040002BF RID: 703
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;
		}

		// Token: 0x0200003E RID: 62
		private sealed class MethodInfoStoreGeneric_AddPropertyBinder_Public_T_0<T>
		{
			// Token: 0x040002C0 RID: 704
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VFXPropertyBinder.NativeMethodInfoPtr_AddPropertyBinder_Public_T_0, Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200003F RID: 63
		private sealed class MethodInfoStoreGeneric_AddParameterBinder_Public_T_0<T>
		{
			// Token: 0x040002C1 RID: 705
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VFXPropertyBinder.NativeMethodInfoPtr_AddParameterBinder_Public_T_0, Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000040 RID: 64
		private sealed class MethodInfoStoreGeneric_RemovePropertyBinders_Public_Void_0<T>
		{
			// Token: 0x040002C2 RID: 706
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VFXPropertyBinder.NativeMethodInfoPtr_RemovePropertyBinders_Public_Void_0, Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000041 RID: 65
		private sealed class MethodInfoStoreGeneric_RemoveParameterBinders_Public_Void_0<T>
		{
			// Token: 0x040002C3 RID: 707
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VFXPropertyBinder.NativeMethodInfoPtr_RemoveParameterBinders_Public_Void_0, Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000042 RID: 66
		private sealed class MethodInfoStoreGeneric_GetPropertyBinders_Public_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002C4 RID: 708
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VFXPropertyBinder.NativeMethodInfoPtr_GetPropertyBinders_Public_IEnumerable_1_T_0, Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x02000043 RID: 67
		private sealed class MethodInfoStoreGeneric_GetParameterBinders_Public_IEnumerable_1_T_0<T>
		{
			// Token: 0x040002C5 RID: 709
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(VFXPropertyBinder.NativeMethodInfoPtr_GetParameterBinders_Public_IEnumerable_1_T_0, Il2CppClassPointerStore<VFXPropertyBinder>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
