using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.VFX.Utility
{
	// Token: 0x0200002D RID: 45
	public class VFXMultiplePositionBinder : VFXBinderBase
	{
		// Token: 0x06000315 RID: 789 RVA: 0x0000E564 File Offset: 0x0000C764
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139010, XrefRangeEnd = 1139012, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXMultiplePositionBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000316 RID: 790 RVA: 0x0000E5B4 File Offset: 0x0000C7B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139012, XrefRangeEnd = 1139017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsValid(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXMultiplePositionBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000E628 File Offset: 0x0000C828
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139017, XrefRangeEnd = 1139040, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateBinding(VisualEffect component)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(component);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXMultiplePositionBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0000E68C File Offset: 0x0000C88C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1139101, RefRangeEnd = 1139103, XrefRangeStart = 1139040, XrefRangeEnd = 1139101, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTexture()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXMultiplePositionBinder.NativeMethodInfoPtr_UpdateTexture_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0000E6D0 File Offset: 0x0000C8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139103, XrefRangeEnd = 1139109, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), VFXMultiplePositionBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0000E728 File Offset: 0x0000C928
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1139109, XrefRangeEnd = 1139118, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VFXMultiplePositionBinder()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(VFXMultiplePositionBinder.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0000E774 File Offset: 0x0000C974
		// Note: this type is marked as 'beforefieldinit'.
		static VFXMultiplePositionBinder()
		{
			Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.VisualEffectGraph.Runtime.dll", "UnityEngine.VFX.Utility", "VFXMultiplePositionBinder");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr);
			VFXMultiplePositionBinder.NativeFieldInfoPtr_PositionMapProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, "PositionMapProperty");
			VFXMultiplePositionBinder.NativeFieldInfoPtr_PositionCountProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, "PositionCountProperty");
			VFXMultiplePositionBinder.NativeFieldInfoPtr_Targets = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, "Targets");
			VFXMultiplePositionBinder.NativeFieldInfoPtr_EveryFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, "EveryFrame");
			VFXMultiplePositionBinder.NativeFieldInfoPtr_positionMap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, "positionMap");
			VFXMultiplePositionBinder.NativeFieldInfoPtr_count = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, "count");
			VFXMultiplePositionBinder.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, 100663526);
			VFXMultiplePositionBinder.NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, 100663527);
			VFXMultiplePositionBinder.NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, 100663528);
			VFXMultiplePositionBinder.NativeMethodInfoPtr_UpdateTexture_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, 100663529);
			VFXMultiplePositionBinder.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, 100663530);
			VFXMultiplePositionBinder.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<VFXMultiplePositionBinder>.NativeClassPtr, 100663531);
		}

		// Token: 0x0600031C RID: 796 RVA: 0x0000A79C File Offset: 0x0000899C
		public VFXMultiplePositionBinder(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600031D RID: 797 RVA: 0x0000E894 File Offset: 0x0000CA94
		// (set) Token: 0x0600031E RID: 798 RVA: 0x0000E8C8 File Offset: 0x0000CAC8
		public unsafe ExposedProperty PositionMapProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_PositionMapProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_PositionMapProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600031F RID: 799 RVA: 0x0000E8F0 File Offset: 0x0000CAF0
		// (set) Token: 0x06000320 RID: 800 RVA: 0x0000E924 File Offset: 0x0000CB24
		public unsafe ExposedProperty PositionCountProperty
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_PositionCountProperty);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ExposedProperty>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_PositionCountProperty), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000E94C File Offset: 0x0000CB4C
		// (set) Token: 0x06000322 RID: 802 RVA: 0x0000E980 File Offset: 0x0000CB80
		public unsafe Il2CppReferenceArray<GameObject> Targets
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_Targets);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<GameObject>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_Targets), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000E9A8 File Offset: 0x0000CBA8
		// (set) Token: 0x06000324 RID: 804 RVA: 0x0000E9D0 File Offset: 0x0000CBD0
		public unsafe bool EveryFrame
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_EveryFrame);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_EveryFrame)) = value;
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000E9F4 File Offset: 0x0000CBF4
		// (set) Token: 0x06000326 RID: 806 RVA: 0x0000EA28 File Offset: 0x0000CC28
		public unsafe Texture2D positionMap
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_positionMap);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_positionMap), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000EA50 File Offset: 0x0000CC50
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0000EA78 File Offset: 0x0000CC78
		public unsafe int count
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_count);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(VFXMultiplePositionBinder.NativeFieldInfoPtr_count)) = value;
			}
		}

		// Token: 0x040001FF RID: 511
		private static readonly IntPtr NativeFieldInfoPtr_PositionMapProperty;

		// Token: 0x04000200 RID: 512
		private static readonly IntPtr NativeFieldInfoPtr_PositionCountProperty;

		// Token: 0x04000201 RID: 513
		private static readonly IntPtr NativeFieldInfoPtr_Targets;

		// Token: 0x04000202 RID: 514
		private static readonly IntPtr NativeFieldInfoPtr_EveryFrame;

		// Token: 0x04000203 RID: 515
		private static readonly IntPtr NativeFieldInfoPtr_positionMap;

		// Token: 0x04000204 RID: 516
		private static readonly IntPtr NativeFieldInfoPtr_count;

		// Token: 0x04000205 RID: 517
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04000206 RID: 518
		private static readonly IntPtr NativeMethodInfoPtr_IsValid_Public_Virtual_Boolean_VisualEffect_0;

		// Token: 0x04000207 RID: 519
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBinding_Public_Virtual_Void_VisualEffect_0;

		// Token: 0x04000208 RID: 520
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTexture_Private_Void_0;

		// Token: 0x04000209 RID: 521
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400020A RID: 522
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
