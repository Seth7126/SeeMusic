using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using UnityEngine.UI;

namespace UnityEngine.Rendering.UI
{
	// Token: 0x020001BE RID: 446
	public class DebugUIHandlerToggleHistory : DebugUIHandlerToggle
	{
		// Token: 0x060014DE RID: 5342 RVA: 0x00065B60 File Offset: 0x00063D60
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940918, XrefRangeEnd = 940979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetWidget(DebugUI.Widget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerToggleHistory.NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060014DF RID: 5343 RVA: 0x00065BC4 File Offset: 0x00063DC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940979, XrefRangeEnd = 941003, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateValueLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerToggleHistory.NativeMethodInfoPtr_UpdateValueLabel_FamOrAssem_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E0 RID: 5344 RVA: 0x00065C14 File Offset: 0x00063E14
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 941003, XrefRangeEnd = 941008, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator RefreshAfterSanitization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerToggleHistory.NativeMethodInfoPtr_RefreshAfterSanitization_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060014E1 RID: 5345 RVA: 0x00065C6C File Offset: 0x00063E6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerToggleHistory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerToggleHistory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060014E2 RID: 5346 RVA: 0x00065CB8 File Offset: 0x00063EB8
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIHandlerToggleHistory()
		{
			Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIHandlerToggleHistory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr);
			DebugUIHandlerToggleHistory.NativeFieldInfoPtr_historyToggles = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr, "historyToggles");
			DebugUIHandlerToggleHistory.NativeFieldInfoPtr_xDecal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr, "xDecal");
			DebugUIHandlerToggleHistory.NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr, 100665553);
			DebugUIHandlerToggleHistory.NativeMethodInfoPtr_UpdateValueLabel_FamOrAssem_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr, 100665554);
			DebugUIHandlerToggleHistory.NativeMethodInfoPtr_RefreshAfterSanitization_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr, 100665555);
			DebugUIHandlerToggleHistory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr, 100665556);
		}

		// Token: 0x060014E3 RID: 5347 RVA: 0x00065D60 File Offset: 0x00063F60
		public DebugUIHandlerToggleHistory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x060014E4 RID: 5348 RVA: 0x00065D6C File Offset: 0x00063F6C
		// (set) Token: 0x060014E5 RID: 5349 RVA: 0x00065DA0 File Offset: 0x00063FA0
		public unsafe Il2CppReferenceArray<Toggle> historyToggles
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerToggleHistory.NativeFieldInfoPtr_historyToggles);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Toggle>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerToggleHistory.NativeFieldInfoPtr_historyToggles), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x060014E6 RID: 5350 RVA: 0x00065DC8 File Offset: 0x00063FC8
		// (set) Token: 0x060014E7 RID: 5351 RVA: 0x00065DE6 File Offset: 0x00063FE6
		public unsafe static float xDecal
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerToggleHistory.NativeFieldInfoPtr_xDecal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerToggleHistory.NativeFieldInfoPtr_xDecal, (void*)(&value));
			}
		}

		// Token: 0x04000F0A RID: 3850
		private static readonly IntPtr NativeFieldInfoPtr_historyToggles;

		// Token: 0x04000F0B RID: 3851
		private static readonly IntPtr NativeFieldInfoPtr_xDecal;

		// Token: 0x04000F0C RID: 3852
		private static readonly IntPtr NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0;

		// Token: 0x04000F0D RID: 3853
		private static readonly IntPtr NativeMethodInfoPtr_UpdateValueLabel_FamOrAssem_Virtual_Void_0;

		// Token: 0x04000F0E RID: 3854
		private static readonly IntPtr NativeMethodInfoPtr_RefreshAfterSanitization_Private_IEnumerator_0;

		// Token: 0x04000F0F RID: 3855
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001BF RID: 447
		[ObfuscatedName("UnityEngine.Rendering.UI.DebugUIHandlerToggleHistory/<RefreshAfterSanitization>d__4")]
		public sealed class _RefreshAfterSanitization_d__4 : Object
		{
			// Token: 0x060014E8 RID: 5352 RVA: 0x00065DF8 File Offset: 0x00063FF8
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _RefreshAfterSanitization_d__4(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060014E9 RID: 5353 RVA: 0x00065E58 File Offset: 0x00064058
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060014EA RID: 5354 RVA: 0x00065E9C File Offset: 0x0006409C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940910, XrefRangeEnd = 940912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x170005BB RID: 1467
			// (get) Token: 0x060014EB RID: 5355 RVA: 0x00065EEC File Offset: 0x000640EC
			public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060014EC RID: 5356 RVA: 0x00065F44 File Offset: 0x00064144
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940912, XrefRangeEnd = 940918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x170005BC RID: 1468
			// (get) Token: 0x060014ED RID: 5357 RVA: 0x00065F88 File Offset: 0x00064188
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x060014EE RID: 5358 RVA: 0x00065FE0 File Offset: 0x000641E0
			// Note: this type is marked as 'beforefieldinit'.
			static _RefreshAfterSanitization_d__4()
			{
				Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUIHandlerToggleHistory>.NativeClassPtr, "<RefreshAfterSanitization>d__4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr);
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, "<>1__state");
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, "<>2__current");
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Public_DebugUIHandlerToggleHistory_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, "<>4__this");
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665557);
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665558);
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665559);
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665560);
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665561);
				DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665562);
			}

			// Token: 0x060014EF RID: 5359 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public _RefreshAfterSanitization_d__4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170005B8 RID: 1464
			// (get) Token: 0x060014F0 RID: 5360 RVA: 0x000660C0 File Offset: 0x000642C0
			// (set) Token: 0x060014F1 RID: 5361 RVA: 0x000660E8 File Offset: 0x000642E8
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x170005B9 RID: 1465
			// (get) Token: 0x060014F2 RID: 5362 RVA: 0x0006610C File Offset: 0x0006430C
			// (set) Token: 0x060014F3 RID: 5363 RVA: 0x00066140 File Offset: 0x00064340
			public unsafe Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170005BA RID: 1466
			// (get) Token: 0x060014F4 RID: 5364 RVA: 0x00066168 File Offset: 0x00064368
			// (set) Token: 0x060014F5 RID: 5365 RVA: 0x0006619C File Offset: 0x0006439C
			public unsafe DebugUIHandlerToggleHistory field_Public_DebugUIHandlerToggleHistory_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Public_DebugUIHandlerToggleHistory_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerToggleHistory>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerToggleHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Public_DebugUIHandlerToggleHistory_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000F10 RID: 3856
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000F11 RID: 3857
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000F12 RID: 3858
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DebugUIHandlerToggleHistory_0;

			// Token: 0x04000F13 RID: 3859
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000F14 RID: 3860
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000F15 RID: 3861
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000F16 RID: 3862
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000F17 RID: 3863
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000F18 RID: 3864
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
