using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AA RID: 682
	[Serializable]
	[StructLayout(2)]
	public struct StyleValueHandle
	{
		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x060024ED RID: 9453 RVA: 0x000AEB8C File Offset: 0x000ACD8C
		// (set) Token: 0x060024EE RID: 9454 RVA: 0x000AEBD0 File Offset: 0x000ACDD0
		public unsafe StyleValueType valueType
		{
			[CallerCount(217)]
			[CachedScanResults(RefRangeStart = 631296, RefRangeEnd = 631513, XrefRangeStart = 631296, XrefRangeEnd = 631513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueHandle.NativeMethodInfoPtr_get_valueType_Public_get_StyleValueType_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(18)]
			[CachedScanResults(RefRangeStart = 34268, RefRangeEnd = 34286, XrefRangeStart = 34268, XrefRangeEnd = 34286, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValueHandle.NativeMethodInfoPtr_set_valueType_Internal_set_Void_StyleValueType_0, ref this, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060024EF RID: 9455 RVA: 0x000AEC18 File Offset: 0x000ACE18
		// Note: this type is marked as 'beforefieldinit'.
		static StyleValueHandle()
		{
			Il2CppClassPointerStore<StyleValueHandle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "StyleValueHandle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleValueHandle>.NativeClassPtr);
			StyleValueHandle.NativeFieldInfoPtr_m_ValueType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValueHandle>.NativeClassPtr, "m_ValueType");
			StyleValueHandle.NativeFieldInfoPtr_valueIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValueHandle>.NativeClassPtr, "valueIndex");
			StyleValueHandle.NativeMethodInfoPtr_get_valueType_Public_get_StyleValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueHandle>.NativeClassPtr, 100667651);
			StyleValueHandle.NativeMethodInfoPtr_set_valueType_Internal_set_Void_StyleValueType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValueHandle>.NativeClassPtr, 100667652);
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000AEC98 File Offset: 0x000ACE98
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleValueHandle>.NativeClassPtr, ref this));
		}

		// Token: 0x040019F7 RID: 6647
		private static readonly IntPtr NativeFieldInfoPtr_m_ValueType;

		// Token: 0x040019F8 RID: 6648
		private static readonly IntPtr NativeFieldInfoPtr_valueIndex;

		// Token: 0x040019F9 RID: 6649
		private static readonly IntPtr NativeMethodInfoPtr_get_valueType_Public_get_StyleValueType_0;

		// Token: 0x040019FA RID: 6650
		private static readonly IntPtr NativeMethodInfoPtr_set_valueType_Internal_set_Void_StyleValueType_0;

		// Token: 0x040019FB RID: 6651
		[FieldOffset(0)]
		public StyleValueType m_ValueType;

		// Token: 0x040019FC RID: 6652
		[FieldOffset(4)]
		public int valueIndex;
	}
}
