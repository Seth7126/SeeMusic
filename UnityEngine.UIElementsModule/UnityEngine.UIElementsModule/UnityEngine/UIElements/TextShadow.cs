using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020000C0 RID: 192
	[StructLayout(2)]
	public struct TextShadow
	{
		// Token: 0x060009A0 RID: 2464 RVA: 0x00032460 File Offset: 0x00030660
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631848, XrefRangeEnd = 631852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool Equals(Object obj)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(obj);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShadow.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x000324B8 File Offset: 0x000306B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 631852, RefRangeEnd = 631854, XrefRangeStart = 631852, XrefRangeEnd = 631852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool Equals(TextShadow other)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref other;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShadow.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextShadow_0, ref this, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0003250C File Offset: 0x0003070C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 631861, RefRangeEnd = 631863, XrefRangeStart = 631854, XrefRangeEnd = 631861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override int GetHashCode()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShadow.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00032550 File Offset: 0x00030750
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 631864, RefRangeEnd = 631866, XrefRangeStart = 631863, XrefRangeEnd = 631864, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator ==(TextShadow style1, TextShadow style2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShadow.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TextShadow_TextShadow_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x000325B8 File Offset: 0x000307B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631866, RefRangeEnd = 631867, XrefRangeStart = 631866, XrefRangeEnd = 631866, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool operator !=(TextShadow style1, TextShadow style2)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref style1;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref style2;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShadow.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TextShadow_TextShadow_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00032620 File Offset: 0x00030820
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631867, XrefRangeEnd = 631879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShadow.NativeMethodInfoPtr_ToString_Public_Virtual_String_0, ref this, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0003265C File Offset: 0x0003085C
		[CallerCount(0)]
		public unsafe static TextShadow LerpUnclamped(TextShadow a, TextShadow b, float t)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref a;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref t;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextShadow.NativeMethodInfoPtr_LerpUnclamped_Internal_Static_TextShadow_TextShadow_TextShadow_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x000326D8 File Offset: 0x000308D8
		// Note: this type is marked as 'beforefieldinit'.
		static TextShadow()
		{
			Il2CppClassPointerStore<TextShadow>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextShadow");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextShadow>.NativeClassPtr);
			TextShadow.NativeFieldInfoPtr_offset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, "offset");
			TextShadow.NativeFieldInfoPtr_blurRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, "blurRadius");
			TextShadow.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, "color");
			TextShadow.NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, 100664510);
			TextShadow.NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, 100664511);
			TextShadow.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, 100664512);
			TextShadow.NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TextShadow_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, 100664513);
			TextShadow.NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TextShadow_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, 100664514);
			TextShadow.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, 100664515);
			TextShadow.NativeMethodInfoPtr_LerpUnclamped_Internal_Static_TextShadow_TextShadow_TextShadow_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, 100664516);
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x000327D0 File Offset: 0x000309D0
		public Object BoxIl2CppObject()
		{
			return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<TextShadow>.NativeClassPtr, ref this));
		}

		// Token: 0x04000705 RID: 1797
		private static readonly IntPtr NativeFieldInfoPtr_offset;

		// Token: 0x04000706 RID: 1798
		private static readonly IntPtr NativeFieldInfoPtr_blurRadius;

		// Token: 0x04000707 RID: 1799
		private static readonly IntPtr NativeFieldInfoPtr_color;

		// Token: 0x04000708 RID: 1800
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Boolean_Object_0;

		// Token: 0x04000709 RID: 1801
		private static readonly IntPtr NativeMethodInfoPtr_Equals_Public_Virtual_Final_New_Boolean_TextShadow_0;

		// Token: 0x0400070A RID: 1802
		private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

		// Token: 0x0400070B RID: 1803
		private static readonly IntPtr NativeMethodInfoPtr_op_Equality_Public_Static_Boolean_TextShadow_TextShadow_0;

		// Token: 0x0400070C RID: 1804
		private static readonly IntPtr NativeMethodInfoPtr_op_Inequality_Public_Static_Boolean_TextShadow_TextShadow_0;

		// Token: 0x0400070D RID: 1805
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x0400070E RID: 1806
		private static readonly IntPtr NativeMethodInfoPtr_LerpUnclamped_Internal_Static_TextShadow_TextShadow_TextShadow_Single_0;

		// Token: 0x0400070F RID: 1807
		[FieldOffset(0)]
		public Vector2 offset;

		// Token: 0x04000710 RID: 1808
		[FieldOffset(8)]
		public float blurRadius;

		// Token: 0x04000711 RID: 1809
		[FieldOffset(12)]
		public Color color;
	}
}
