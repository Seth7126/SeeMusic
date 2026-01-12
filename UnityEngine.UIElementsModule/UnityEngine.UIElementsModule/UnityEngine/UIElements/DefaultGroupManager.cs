using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200003A RID: 58
	public class DefaultGroupManager : Object
	{
		// Token: 0x06000277 RID: 631 RVA: 0x0000D078 File Offset: 0x0000B278
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622776, XrefRangeEnd = 622795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void OnOptionSelectionChanged(IGroupBoxOption selectedOption)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(selectedOption);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultGroupManager.NativeMethodInfoPtr_OnOptionSelectionChanged_Public_Virtual_Final_New_Void_IGroupBoxOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000D0D4 File Offset: 0x0000B2D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622795, XrefRangeEnd = 622801, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void RegisterOption(IGroupBoxOption option)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultGroupManager.NativeMethodInfoPtr_RegisterOption_Public_Virtual_Final_New_Void_IGroupBoxOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000D130 File Offset: 0x0000B330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622801, XrefRangeEnd = 622805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnregisterOption(IGroupBoxOption option)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(option);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultGroupManager.NativeMethodInfoPtr_UnregisterOption_Public_Virtual_Final_New_Void_IGroupBoxOption_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000D18C File Offset: 0x0000B38C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622805, XrefRangeEnd = 622814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultGroupManager()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultGroupManager.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000D1D8 File Offset: 0x0000B3D8
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultGroupManager()
		{
			Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DefaultGroupManager");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr);
			DefaultGroupManager.NativeFieldInfoPtr_m_GroupOptions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr, "m_GroupOptions");
			DefaultGroupManager.NativeFieldInfoPtr_m_SelectedOption = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr, "m_SelectedOption");
			DefaultGroupManager.NativeMethodInfoPtr_OnOptionSelectionChanged_Public_Virtual_Final_New_Void_IGroupBoxOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr, 100663562);
			DefaultGroupManager.NativeMethodInfoPtr_RegisterOption_Public_Virtual_Final_New_Void_IGroupBoxOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr, 100663563);
			DefaultGroupManager.NativeMethodInfoPtr_UnregisterOption_Public_Virtual_Final_New_Void_IGroupBoxOption_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr, 100663564);
			DefaultGroupManager.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultGroupManager>.NativeClassPtr, 100663565);
		}

		// Token: 0x0600027C RID: 636 RVA: 0x000022B4 File Offset: 0x000004B4
		public DefaultGroupManager(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600027D RID: 637 RVA: 0x0000D280 File Offset: 0x0000B480
		// (set) Token: 0x0600027E RID: 638 RVA: 0x0000D2B4 File Offset: 0x0000B4B4
		public unsafe List<IGroupBoxOption> m_GroupOptions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultGroupManager.NativeFieldInfoPtr_m_GroupOptions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<IGroupBoxOption>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultGroupManager.NativeFieldInfoPtr_m_GroupOptions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600027F RID: 639 RVA: 0x0000D2DC File Offset: 0x0000B4DC
		// (set) Token: 0x06000280 RID: 640 RVA: 0x0000D310 File Offset: 0x0000B510
		public unsafe IGroupBoxOption m_SelectedOption
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultGroupManager.NativeFieldInfoPtr_m_SelectedOption);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGroupBoxOption>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultGroupManager.NativeFieldInfoPtr_m_SelectedOption), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000D338 File Offset: 0x0000B538
		public IGroupBoxOption GetSelectedOption()
		{
			return this.m_SelectedOption;
		}

		// Token: 0x04000193 RID: 403
		private static readonly IntPtr NativeFieldInfoPtr_m_GroupOptions;

		// Token: 0x04000194 RID: 404
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectedOption;

		// Token: 0x04000195 RID: 405
		private static readonly IntPtr NativeMethodInfoPtr_OnOptionSelectionChanged_Public_Virtual_Final_New_Void_IGroupBoxOption_0;

		// Token: 0x04000196 RID: 406
		private static readonly IntPtr NativeMethodInfoPtr_RegisterOption_Public_Virtual_Final_New_Void_IGroupBoxOption_0;

		// Token: 0x04000197 RID: 407
		private static readonly IntPtr NativeMethodInfoPtr_UnregisterOption_Public_Virtual_Final_New_Void_IGroupBoxOption_0;

		// Token: 0x04000198 RID: 408
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
