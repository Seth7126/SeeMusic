using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200001E RID: 30
	public class VFXOutputEventAbstractHandler : MonoBehaviour
	{
		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00009A18 File Offset: 0x00007C18
		public unsafe virtual bool canExecuteInEditor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXOutputEventAbstractHandler.NativeMethodInfoPtr_get_canExecuteInEditor_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00009AD0 File Offset: 0x00007CD0
		// (set) Token: 0x06000203 RID: 515 RVA: 0x00009A74 File Offset: 0x00007C74
		public unsafe VisualEffect m_VisualEffect
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 29396, RefRangeEnd = 29399, XrefRangeStart = 29396, XrefRangeEnd = 29399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXOutputEventAbstractHandler.NativeMethodInfoPtr_get_m_VisualEffect_Protected_get_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualEffect>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXOutputEventAbstractHandler.NativeMethodInfoPtr_set_m_VisualEffect_Private_set_Void_VisualEffect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00009B28 File Offset: 0x00007D28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138266, XrefRangeEnd = 1138287, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXOutputEventAbstractHandler.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00009B78 File Offset: 0x00007D78
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138287, XrefRangeEnd = 1138304, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXOutputEventAbstractHandler.NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00009BC8 File Offset: 0x00007DC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138304, XrefRangeEnd = 1138307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnOutputEventRecieved(VFXOutputEventArgs args)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(args));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXOutputEventAbstractHandler.NativeMethodInfoPtr_OnOutputEventRecieved_Private_Void_VFXOutputEventArgs_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00009C28 File Offset: 0x00007E28
		[CallerCount(0)]
		public unsafe virtual void OnVFXOutputEvent(VFXEventAttribute eventAttribute)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(eventAttribute);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXOutputEventAbstractHandler.NativeMethodInfoPtr_OnVFXOutputEvent_Public_Abstract_Virtual_New_Void_VFXEventAttribute_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00009C8C File Offset: 0x00007E8C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1138307, XrefRangeEnd = 1138312, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXOutputEventAbstractHandler()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXOutputEventAbstractHandler.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00009CD8 File Offset: 0x00007ED8
		// Note: this type is marked as 'beforefieldinit'.
		static VFXOutputEventAbstractHandler()
		{
			Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXOutputEventAbstractHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr);
			VFXOutputEventAbstractHandler.NativeFieldInfoPtr_executeInEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, "executeInEditor");
			VFXOutputEventAbstractHandler.NativeFieldInfoPtr_outputEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, "outputEvent");
			VFXOutputEventAbstractHandler.NativeFieldInfoPtr_field_Private_VisualEffect_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, "<m_VisualEffect>k__BackingField");
			VFXOutputEventAbstractHandler.NativeMethodInfoPtr_get_canExecuteInEditor_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, 100663426);
			VFXOutputEventAbstractHandler.NativeMethodInfoPtr_set_m_VisualEffect_Private_set_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, 100663427);
			VFXOutputEventAbstractHandler.NativeMethodInfoPtr_get_m_VisualEffect_Protected_get_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, 100663428);
			VFXOutputEventAbstractHandler.NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, 100663429);
			VFXOutputEventAbstractHandler.NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, 100663430);
			VFXOutputEventAbstractHandler.NativeMethodInfoPtr_OnOutputEventRecieved_Private_Void_VFXOutputEventArgs_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, 100663431);
			VFXOutputEventAbstractHandler.NativeMethodInfoPtr_OnVFXOutputEvent_Public_Abstract_Virtual_New_Void_VFXEventAttribute_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, 100663432);
			VFXOutputEventAbstractHandler.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXOutputEventAbstractHandler>.NativeClassPtr, 100663433);
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00009904 File Offset: 0x00007B04
		public VFXOutputEventAbstractHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600020C RID: 524 RVA: 0x00009DE4 File Offset: 0x00007FE4
		// (set) Token: 0x0600020D RID: 525 RVA: 0x00009E0C File Offset: 0x0000800C
		public unsafe bool executeInEditor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventAbstractHandler.NativeFieldInfoPtr_executeInEditor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventAbstractHandler.NativeFieldInfoPtr_executeInEditor)) = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00009E30 File Offset: 0x00008030
		// (set) Token: 0x0600020F RID: 527 RVA: 0x00009E64 File Offset: 0x00008064
		public unsafe ExposedProperty outputEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventAbstractHandler.NativeFieldInfoPtr_outputEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventAbstractHandler.NativeFieldInfoPtr_outputEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000210 RID: 528 RVA: 0x00009E8C File Offset: 0x0000808C
		// (set) Token: 0x06000211 RID: 529 RVA: 0x00009EC0 File Offset: 0x000080C0
		public unsafe VisualEffect field_Private_VisualEffect_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventAbstractHandler.NativeFieldInfoPtr_field_Private_VisualEffect_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualEffect>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXOutputEventAbstractHandler.NativeFieldInfoPtr_field_Private_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000147 RID: 327
		private static readonly IntPtr NativeFieldInfoPtr_executeInEditor;

		// Token: 0x04000148 RID: 328
		private static readonly IntPtr NativeFieldInfoPtr_outputEvent;

		// Token: 0x04000149 RID: 329
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualEffect_0;

		// Token: 0x0400014A RID: 330
		private static readonly IntPtr NativeMethodInfoPtr_get_canExecuteInEditor_Public_Abstract_Virtual_New_get_Boolean_0;

		// Token: 0x0400014B RID: 331
		private static readonly IntPtr NativeMethodInfoPtr_set_m_VisualEffect_Private_set_Void_VisualEffect_0;

		// Token: 0x0400014C RID: 332
		private static readonly IntPtr NativeMethodInfoPtr_get_m_VisualEffect_Protected_get_VisualEffect_0;

		// Token: 0x0400014D RID: 333
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_New_Void_0;

		// Token: 0x0400014E RID: 334
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_New_Void_0;

		// Token: 0x0400014F RID: 335
		private static readonly IntPtr NativeMethodInfoPtr_OnOutputEventRecieved_Private_Void_VFXOutputEventArgs_0;

		// Token: 0x04000150 RID: 336
		private static readonly IntPtr NativeMethodInfoPtr_OnVFXOutputEvent_Public_Abstract_Virtual_New_Void_VFXEventAttribute_0;

		// Token: 0x04000151 RID: 337
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
