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
	// Token: 0x020001AF RID: 431
	public class DebugUIHandlerEnumHistory : DebugUIHandlerEnumField
	{
		// Token: 0x060013F2 RID: 5106 RVA: 0x00061A88 File Offset: 0x0005FC88
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940399, XrefRangeEnd = 940435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void SetWidget(DebugUI.Widget widget)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(widget);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerEnumHistory.NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x00061AEC File Offset: 0x0005FCEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940435, XrefRangeEnd = 940453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void UpdateValueLabel()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DebugUIHandlerEnumHistory.NativeMethodInfoPtr_UpdateValueLabel_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x00061B3C File Offset: 0x0005FD3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940453, XrefRangeEnd = 940458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEnumerator RefreshAfterSanitization()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerEnumHistory.NativeMethodInfoPtr_RefreshAfterSanitization_Private_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x00061B94 File Offset: 0x0005FD94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DebugUIHandlerEnumHistory()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerEnumHistory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x00061BE0 File Offset: 0x0005FDE0
		// Note: this type is marked as 'beforefieldinit'.
		static DebugUIHandlerEnumHistory()
		{
			Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering.UI", "DebugUIHandlerEnumHistory");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr);
			DebugUIHandlerEnumHistory.NativeFieldInfoPtr_historyValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr, "historyValues");
			DebugUIHandlerEnumHistory.NativeFieldInfoPtr_xDecal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr, "xDecal");
			DebugUIHandlerEnumHistory.NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr, 100665464);
			DebugUIHandlerEnumHistory.NativeMethodInfoPtr_UpdateValueLabel_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr, 100665465);
			DebugUIHandlerEnumHistory.NativeMethodInfoPtr_RefreshAfterSanitization_Private_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr, 100665466);
			DebugUIHandlerEnumHistory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr, 100665467);
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x00061C88 File Offset: 0x0005FE88
		public DebugUIHandlerEnumHistory(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060013F8 RID: 5112 RVA: 0x00061C94 File Offset: 0x0005FE94
		// (set) Token: 0x060013F9 RID: 5113 RVA: 0x00061CC8 File Offset: 0x0005FEC8
		public unsafe Il2CppReferenceArray<Text> historyValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerEnumHistory.NativeFieldInfoPtr_historyValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Text>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerEnumHistory.NativeFieldInfoPtr_historyValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060013FA RID: 5114 RVA: 0x00061CF0 File Offset: 0x0005FEF0
		// (set) Token: 0x060013FB RID: 5115 RVA: 0x00061D0E File Offset: 0x0005FF0E
		public unsafe static float xDecal
		{
			get
			{
				float num;
				IL2CPP.il2cpp_field_static_get_value(DebugUIHandlerEnumHistory.NativeFieldInfoPtr_xDecal, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DebugUIHandlerEnumHistory.NativeFieldInfoPtr_xDecal, (void*)(&value));
			}
		}

		// Token: 0x04000E77 RID: 3703
		private static readonly IntPtr NativeFieldInfoPtr_historyValues;

		// Token: 0x04000E78 RID: 3704
		private static readonly IntPtr NativeFieldInfoPtr_xDecal;

		// Token: 0x04000E79 RID: 3705
		private static readonly IntPtr NativeMethodInfoPtr_SetWidget_Internal_Virtual_Void_Widget_0;

		// Token: 0x04000E7A RID: 3706
		private static readonly IntPtr NativeMethodInfoPtr_UpdateValueLabel_Protected_Virtual_Void_0;

		// Token: 0x04000E7B RID: 3707
		private static readonly IntPtr NativeMethodInfoPtr_RefreshAfterSanitization_Private_IEnumerator_0;

		// Token: 0x04000E7C RID: 3708
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x020001B0 RID: 432
		[ObfuscatedName("UnityEngine.Rendering.UI.DebugUIHandlerEnumHistory/<RefreshAfterSanitization>d__4")]
		public sealed class _RefreshAfterSanitization_d__4 : Object
		{
			// Token: 0x060013FC RID: 5116 RVA: 0x00061D20 File Offset: 0x0005FF20
			[CallerCount(337)]
			[CachedScanResults(RefRangeStart = 4461, RefRangeEnd = 4798, XrefRangeStart = 4461, XrefRangeEnd = 4798, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe _RefreshAfterSanitization_d__4(int param_1)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr))
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref param_1;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060013FD RID: 5117 RVA: 0x00061D80 File Offset: 0x0005FF80
			[CallerCount(14744)]
			[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_IDisposable_Dispose()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060013FE RID: 5118 RVA: 0x00061DC4 File Offset: 0x0005FFC4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940392, XrefRangeEnd = 940393, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool MoveNext()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x1700057E RID: 1406
			// (get) Token: 0x060013FF RID: 5119 RVA: 0x00061E14 File Offset: 0x00060014
			public unsafe Object System.Collections.Generic.IEnumerator<System.Object>.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001400 RID: 5120 RVA: 0x00061E6C File Offset: 0x0006006C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 940393, XrefRangeEnd = 940399, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void System_Collections_IEnumerator_Reset()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x1700057F RID: 1407
			// (get) Token: 0x06001401 RID: 5121 RVA: 0x00061EB0 File Offset: 0x000600B0
			public unsafe Object System.Collections.IEnumerator.Current
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
				}
			}

			// Token: 0x06001402 RID: 5122 RVA: 0x00061F08 File Offset: 0x00060108
			// Note: this type is marked as 'beforefieldinit'.
			static _RefreshAfterSanitization_d__4()
			{
				Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DebugUIHandlerEnumHistory>.NativeClassPtr, "<RefreshAfterSanitization>d__4");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr);
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, "<>1__state");
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Object_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, "<>2__current");
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Public_DebugUIHandlerEnumHistory_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, "<>4__this");
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr__ctor_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665468);
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665469);
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665470);
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665471);
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665472);
				DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4>.NativeClassPtr, 100665473);
			}

			// Token: 0x06001403 RID: 5123 RVA: 0x00003BB0 File Offset: 0x00001DB0
			public _RefreshAfterSanitization_d__4(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700057B RID: 1403
			// (get) Token: 0x06001404 RID: 5124 RVA: 0x00061FE8 File Offset: 0x000601E8
			// (set) Token: 0x06001405 RID: 5125 RVA: 0x00062010 File Offset: 0x00060210
			public unsafe int field_Private_Int32_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Int32_0);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
				}
			}

			// Token: 0x1700057C RID: 1404
			// (get) Token: 0x06001406 RID: 5126 RVA: 0x00062034 File Offset: 0x00060234
			// (set) Token: 0x06001407 RID: 5127 RVA: 0x00062068 File Offset: 0x00060268
			public unsafe Object field_Private_Object_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Object_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Private_Object_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700057D RID: 1405
			// (get) Token: 0x06001408 RID: 5128 RVA: 0x00062090 File Offset: 0x00060290
			// (set) Token: 0x06001409 RID: 5129 RVA: 0x000620C4 File Offset: 0x000602C4
			public unsafe DebugUIHandlerEnumHistory field_Public_DebugUIHandlerEnumHistory_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Public_DebugUIHandlerEnumHistory_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DebugUIHandlerEnumHistory>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DebugUIHandlerEnumHistory._RefreshAfterSanitization_d__4.NativeFieldInfoPtr_field_Public_DebugUIHandlerEnumHistory_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000E7D RID: 3709
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

			// Token: 0x04000E7E RID: 3710
			private static readonly IntPtr NativeFieldInfoPtr_field_Private_Object_0;

			// Token: 0x04000E7F RID: 3711
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_DebugUIHandlerEnumHistory_0;

			// Token: 0x04000E80 RID: 3712
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_0;

			// Token: 0x04000E81 RID: 3713
			private static readonly IntPtr NativeMethodInfoPtr_System_IDisposable_Dispose_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000E82 RID: 3714
			private static readonly IntPtr NativeMethodInfoPtr_MoveNext_Private_Virtual_Final_New_Boolean_0;

			// Token: 0x04000E83 RID: 3715
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_Generic_IEnumerator_System_Object__get_Current_Private_Virtual_Final_New_get_Object_0;

			// Token: 0x04000E84 RID: 3716
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_Reset_Private_Virtual_Final_New_Void_0;

			// Token: 0x04000E85 RID: 3717
			private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerator_get_Current_Private_Virtual_Final_New_get_Object_0;
		}
	}
}
