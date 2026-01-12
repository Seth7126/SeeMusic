using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000266 RID: 614
	public sealed class ComputedTransitionProperty : ValueType
	{
		// Token: 0x0600204E RID: 8270 RVA: 0x000988EC File Offset: 0x00096AEC
		// Note: this type is marked as 'beforefieldinit'.
		static ComputedTransitionProperty()
		{
			Il2CppClassPointerStore<ComputedTransitionProperty>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ComputedTransitionProperty");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComputedTransitionProperty>.NativeClassPtr);
			ComputedTransitionProperty.NativeFieldInfoPtr_id = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionProperty>.NativeClassPtr, "id");
			ComputedTransitionProperty.NativeFieldInfoPtr_durationMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionProperty>.NativeClassPtr, "durationMs");
			ComputedTransitionProperty.NativeFieldInfoPtr_delayMs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionProperty>.NativeClassPtr, "delayMs");
			ComputedTransitionProperty.NativeFieldInfoPtr_easingCurve = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedTransitionProperty>.NativeClassPtr, "easingCurve");
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x0000679C File Offset: 0x0000499C
		public ComputedTransitionProperty(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x0009896C File Offset: 0x00096B6C
		public ComputedTransitionProperty()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComputedTransitionProperty>.NativeClassPtr))
		{
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06002051 RID: 8273 RVA: 0x00098980 File Offset: 0x00096B80
		// (set) Token: 0x06002052 RID: 8274 RVA: 0x000989A8 File Offset: 0x00096BA8
		public unsafe UnityEngine.UIElements.StyleSheets.StylePropertyId id
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedTransitionProperty.NativeFieldInfoPtr_id);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedTransitionProperty.NativeFieldInfoPtr_id)) = value;
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06002053 RID: 8275 RVA: 0x000989CC File Offset: 0x00096BCC
		// (set) Token: 0x06002054 RID: 8276 RVA: 0x000989F4 File Offset: 0x00096BF4
		public unsafe int durationMs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedTransitionProperty.NativeFieldInfoPtr_durationMs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedTransitionProperty.NativeFieldInfoPtr_durationMs)) = value;
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002055 RID: 8277 RVA: 0x00098A18 File Offset: 0x00096C18
		// (set) Token: 0x06002056 RID: 8278 RVA: 0x00098A40 File Offset: 0x00096C40
		public unsafe int delayMs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedTransitionProperty.NativeFieldInfoPtr_delayMs);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedTransitionProperty.NativeFieldInfoPtr_delayMs)) = value;
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06002057 RID: 8279 RVA: 0x00098A64 File Offset: 0x00096C64
		// (set) Token: 0x06002058 RID: 8280 RVA: 0x00098A98 File Offset: 0x00096C98
		public unsafe Func<float, float> easingCurve
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedTransitionProperty.NativeFieldInfoPtr_easingCurve);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<float, float>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedTransitionProperty.NativeFieldInfoPtr_easingCurve), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400164E RID: 5710
		private static readonly IntPtr NativeFieldInfoPtr_id;

		// Token: 0x0400164F RID: 5711
		private static readonly IntPtr NativeFieldInfoPtr_durationMs;

		// Token: 0x04001650 RID: 5712
		private static readonly IntPtr NativeFieldInfoPtr_delayMs;

		// Token: 0x04001651 RID: 5713
		private static readonly IntPtr NativeFieldInfoPtr_easingCurve;
	}
}
