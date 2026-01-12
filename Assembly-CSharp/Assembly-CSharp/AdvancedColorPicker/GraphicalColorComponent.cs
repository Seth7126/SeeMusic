using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;
using UnityEngine.UI;

namespace AdvancedColorPicker
{
	// Token: 0x020003DB RID: 987
	public class GraphicalColorComponent : MaskableGraphic
	{
		// Token: 0x0600B131 RID: 45361 RVA: 0x003AAFCC File Offset: 0x003A91CC
		[CallerCount(0)]
		public unsafe virtual void Method_Protected_Abstract_Virtual_New_Void_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GraphicalColorComponent.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B132 RID: 45362 RVA: 0x003AB01C File Offset: 0x003A921C
		[CallerCount(0)]
		public unsafe void Method_Private_Void_Color_PDM_0(Color param_1)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref param_1;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicalColorComponent.NativeMethodInfoPtr_Method_Private_Void_Color_PDM_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600B133 RID: 45363 RVA: 0x003AB070 File Offset: 0x003A9270
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 418672, RefRangeEnd = 418674, XrefRangeStart = 418658, XrefRangeEnd = 418672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnDisable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GraphicalColorComponent.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17002212 RID: 8722
		// (get) Token: 0x0600B134 RID: 45364 RVA: 0x003AB0C0 File Offset: 0x003A92C0
		// (set) Token: 0x0600B137 RID: 45367 RVA: 0x003AB1B4 File Offset: 0x003A93B4
		public unsafe ColorPicker prop_ColorPicker_0
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 127531, RefRangeEnd = 127532, XrefRangeStart = 127531, XrefRangeEnd = 127532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicalColorComponent.NativeMethodInfoPtr_get_Picker_Public_get_ColorPicker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ColorPicker>(intPtr3) : null;
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 418720, RefRangeEnd = 418724, XrefRangeStart = 418693, XrefRangeEnd = 418720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicalColorComponent.NativeMethodInfoPtr_set_Picker_Public_set_Void_ColorPicker_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600B135 RID: 45365 RVA: 0x003AB118 File Offset: 0x003A9318
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 418688, RefRangeEnd = 418690, XrefRangeStart = 418674, XrefRangeEnd = 418688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnEnable()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), GraphicalColorComponent.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B136 RID: 45366 RVA: 0x003AB168 File Offset: 0x003A9368
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 418691, RefRangeEnd = 418693, XrefRangeStart = 418690, XrefRangeEnd = 418691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe GraphicalColorComponent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(GraphicalColorComponent.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600B138 RID: 45368 RVA: 0x003AB210 File Offset: 0x003A9410
		// Note: this type is marked as 'beforefieldinit'.
		static GraphicalColorComponent()
		{
			Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp.dll", "AdvancedColorPicker", "GraphicalColorComponent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr);
			GraphicalColorComponent.NativeFieldInfoPtr_picker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr, "picker");
			GraphicalColorComponent.NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr, 100691468);
			GraphicalColorComponent.NativeMethodInfoPtr_Method_Private_Void_Color_PDM_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr, 100691469);
			GraphicalColorComponent.NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr, 100691470);
			GraphicalColorComponent.NativeMethodInfoPtr_get_Picker_Public_get_ColorPicker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr, 100691471);
			GraphicalColorComponent.NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr, 100691472);
			GraphicalColorComponent.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr, 100691473);
			GraphicalColorComponent.NativeMethodInfoPtr_set_Picker_Public_set_Void_ColorPicker_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<GraphicalColorComponent>.NativeClassPtr, 100691474);
		}

		// Token: 0x0600B139 RID: 45369 RVA: 0x0011CCC8 File Offset: 0x0011AEC8
		public GraphicalColorComponent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17002211 RID: 8721
		// (get) Token: 0x0600B13A RID: 45370 RVA: 0x003AB2E0 File Offset: 0x003A94E0
		// (set) Token: 0x0600B13B RID: 45371 RVA: 0x003AB314 File Offset: 0x003A9514
		public unsafe ColorPicker picker
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicalColorComponent.NativeFieldInfoPtr_picker);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ColorPicker>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(GraphicalColorComponent.NativeFieldInfoPtr_picker), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04008FE9 RID: 36841
		private static readonly IntPtr NativeFieldInfoPtr_picker;

		// Token: 0x04008FEA RID: 36842
		private static readonly IntPtr NativeMethodInfoPtr_Method_Protected_Abstract_Virtual_New_Void_0;

		// Token: 0x04008FEB RID: 36843
		private static readonly IntPtr NativeMethodInfoPtr_Method_Private_Void_Color_PDM_0;

		// Token: 0x04008FEC RID: 36844
		private static readonly IntPtr NativeMethodInfoPtr_OnDisable_Protected_Virtual_Void_0;

		// Token: 0x04008FED RID: 36845
		private static readonly IntPtr NativeMethodInfoPtr_get_Picker_Public_get_ColorPicker_0;

		// Token: 0x04008FEE RID: 36846
		private static readonly IntPtr NativeMethodInfoPtr_OnEnable_Protected_Virtual_Void_0;

		// Token: 0x04008FEF RID: 36847
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x04008FF0 RID: 36848
		private static readonly IntPtr NativeMethodInfoPtr_set_Picker_Public_set_Void_ColorPicker_0;
	}
}
